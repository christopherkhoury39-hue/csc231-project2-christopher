using System.Collections.Generic;
using UnityEngine;

namespace Emberline
{
    /// <summary>Editable, data-driven Level 1. Change the segment arrays to rework the stage.</summary>
    public class LevelBuilder : MonoBehaviour
    {
        public const float EndX = 239f;
        // A 2-5 minute first-playthrough layout: lessons -> small test -> checkpoint -> finale.
        private readonly Vector2[] floorRanges = {
            new Vector2(0,30),new Vector2(34,62),new Vector2(68,100),
            new Vector2(104,135),new Vector2(141,170),new Vector2(174,205),new Vector2(211,239)
        };
        private readonly Vector3[] ledges = {
            new Vector3(13,2.2f,3),new Vector3(26,2.3f,3),
            new Vector3(40,2.1f,4),new Vector3(54,2.3f,4),
            new Vector3(71,2.3f,3),new Vector3(86,3.0f,4),new Vector3(97,2.1f,3),
            new Vector3(112,2.3f,3),new Vector3(127,2.8f,4),
            new Vector3(147,2.5f,4),new Vector3(162,2.2f,3),
            new Vector3(180,2.4f,4),new Vector3(197,3.0f,4),
            new Vector3(215,2.2f,3),new Vector3(224,2.8f,4)
        };

        public PlayerController CreateLevel()
        {
            gameObject.name = "LEVEL 1 - Emberline Skyway";
            foreach (Vector2 range in floorRanges) BuildFloor((int)range.x, (int)range.y);
            foreach (Vector3 ledge in ledges) BuildLedge((int)ledge.x, ledge.y, (int)ledge.z);
            SpawnHazards(); SpawnCollectibles(); SpawnDecorations();
            SpawnCheckpoint(118f);
            SpawnGoal(234f);
            return SpawnPlayer(new Vector2(3f,1.1f));
        }
        private GameObject Child(string name, Vector3 position)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(transform);
            obj.transform.position = position;
            return obj;
        }
        private void BuildFloor(int start, int end)
        {
            var group = Child("Ground_" + start + "_" + end, Vector3.zero);
            var colliderObject = new GameObject("Solid collision (ground)");
            colliderObject.transform.SetParent(group.transform);
            colliderObject.transform.position = new Vector3((start + end) * .5f, -.5f);
            colliderObject.layer = 8;
            var box = colliderObject.AddComponent<BoxCollider2D>(); box.size = new Vector2(end-start,1f);
            for (int x = start; x < end; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    var tile = new GameObject("Stone " + x + ":" + y);
                    tile.transform.SetParent(group.transform);
                    tile.transform.position = new Vector3(x+.5f, -.5f-y);
                    SpriteBank.Attach(tile, y==0 ? "Tiles/ground_top" : "Tiles/ground_body", -4);
                }
            }
        }
        private void BuildLedge(int x, float height, int width)
        {
            var parent = Child("Floating bridge " + x, Vector3.zero);
            for (int i=0; i<width; i++)
            {
                var go = new GameObject("Bridge tile " + i);
                go.transform.SetParent(parent.transform);
                go.transform.position = new Vector3(x+i+.5f,height-.5f);
                SpriteBank.Attach(go, "Tiles/platform", -2);
            }
            var solid = new GameObject("Solid collision (ledge)");
            solid.layer = 8;
            solid.transform.SetParent(parent.transform);
            solid.transform.position = new Vector3(x+width*.5f,height-.5f);
            var col = solid.AddComponent<BoxCollider2D>(); col.size = new Vector2(width, 1f);
        }
        private PlayerController SpawnPlayer(Vector2 start)
        {
            GameObject go = Child("Kip - Player", start);
            SpriteBank.Attach(go,"Hero/kip_idle_0",10);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<PlayerVisuals>();
            PlayerController player = go.AddComponent<PlayerController>();
            player.Initialize();
            return player;
        }
        private void Spike(float x)
        {
            var go = Child("Hazard - Ember Thorns",new Vector3(x,.27f));
            SpriteBank.Attach(go,"Props/spikes",4);
            var col=go.AddComponent<BoxCollider2D>(); col.isTrigger=true;
            col.size=new Vector2(.85f,.47f); col.offset=new Vector2(0,-.07f);
            go.AddComponent<Hazard>().Initialize(false,0f,0f,0f);
        }
        private void Sentinel(float x, float maxTravel, float phase)
        {
            var go=Child("Hazard - Patrol Sentinel",new Vector3(x,1.0f));
            SpriteBank.Attach(go,"Enemies/sentinel_0",6);
            var col=go.AddComponent<CircleCollider2D>();col.isTrigger=true;col.radius=.38f;
            go.AddComponent<Hazard>().Initialize(true,maxTravel,1.15f,phase);
        }
        private void SpawnHazards()
        {
            foreach (float x in new[] { 21.5f, 42.5f, 43.5f, 92.5f, 110.5f,
                130.5f, 151.5f, 152.5f, 185.5f, 217.5f, 218.5f }) Spike(x);
            Sentinel(81f,2.7f,.7f);
            Sentinel(158f,3.3f,1.2f);
            Sentinel(192f,3.5f,2.1f);
            Sentinel(224f,2f,.3f);
        }
        private void Spark(float x, float y, float phase)
        {
            var go=Child("Collectible - Light Spark",new Vector3(x,y));
            SpriteBank.Attach(go,"Props/spark_0",7);
            go.transform.localScale=Vector3.one*.52f;
            go.AddComponent<CircleCollider2D>();
            go.AddComponent<Collectible>().Initialize(phase);
        }
        private void SpawnCollectibles()
        {
            float[] xs = {7,11,16,19,25,28,35,38,47,51,57,61,69,73,77,84,89,
                96,105,109,114,121,125,133,143,149,155,165,176,181,189,196,201,212,
                219,226,231};
            for (int i=0;i<xs.Length;i++)
            {
                float y = i%5==2 ? 3.65f : (i%4==1 ? 2.0f : 1.3f);
                // Place difficult gems at the upper route; most are on the main path.
                Spark(xs[i],y,i*.58f);
            }
            // A few intentional arcs over the longest gaps, rewarding the second jump.
            Spark(65f,4f,0f); Spark(137.5f,4f,1f); Spark(208f,4.1f,2f);
        }
        private void SpawnCheckpoint(float x)
        {
            var go = Child("Checkpoint - Saved Beacon", new Vector3(x,1.19f));
            SpriteBank.Attach(go,"Props/checkpoint_off",5);
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<Checkpoint>().Initialize(new Vector2(x+1.75f,1.05f));
        }
        private void SpawnGoal(float x)
        {
            var go=Child("Goal - Last Beacon",new Vector3(x,1.75f));
            SpriteBank.Attach(go,"Props/beacon_0",5);
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<GoalBeacon>();
        }
        private void SpawnDecorations()
        {
            // Non-interactive lamps support navigation and maintain a readable silhouette.
            foreach (int x in new[] {5,18,36,49,71,107,115,123,143,171,179,201,213,230})
            {
                var go=Child("Ambient lantern", new Vector3(x,.85f));
                SpriteBank.Attach(go,"Props/lamp",-1);
            }
        }
    }
}
