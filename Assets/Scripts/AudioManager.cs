using System;
using UnityEngine;

namespace Emberline
{
    /// <summary>Original procedural chiptune + effects: no licensed music or external audio dependencies.</summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        private const int SampleRate = 22050;
        private AudioSource music, sfx;
        private AudioClip jump, boost, land, pickup, hurt, checkpoint, victory, theme;
        private float volume = .55f;
        private bool muted;
        public float Volume { get { return volume; } }
        public bool Muted { get { return muted; } }

        private void Awake()
        {
            Instance=this;
            music=gameObject.AddComponent<AudioSource>();
            music.loop=true; music.playOnAwake=false; music.spatialBlend=0f;
            sfx=gameObject.AddComponent<AudioSource>();
            sfx.spatialBlend=0f;
            jump=MakeTone("Jump",440,680,.17f,.32f,false);
            boost=MakeTone("Aerial boost",620,1060,.22f,.29f,false);
            land=MakeTone("Landing",185,90,.10f,.18f,true);
            pickup=MakeTone("Light spark",690,1120,.23f,.25f,false);
            hurt=MakeTone("Damage",330,90,.31f,.30f,true);
            checkpoint=MakeTone("Checkpoint",525,790,.52f,.32f,false);
            victory=MakeTone("Beacon restored",550,1100,1.20f,.36f,false);
            theme=MakeMusic();
            music.clip=theme; RefreshVolume(); music.Play();
        }
        private static AudioClip MakeTone(string name,float first,float last,float duration,float gain,bool noisy)
        {
            int samples=Mathf.RoundToInt(SampleRate*duration);
            float[] data=new float[samples];
            System.Random rng=new System.Random(123+(int)first);
            double phase=0;
            for (int i=0;i<samples;i++)
            {
                float t=(float)i/samples;
                double f=Mathf.Lerp(first,last,t);
                phase+=2.0*Math.PI*f/SampleRate;
                double raw=Math.Sin(phase)+.16*Math.Sin(phase*2);
                if (noisy) raw=.74*raw+.26*(rng.NextDouble()*2-1);
                data[i]=(float)raw*gain*Mathf.Sin(Mathf.PI*t)*Mathf.Pow(1-t,.38f);
            }
            AudioClip c=AudioClip.Create(name,samples,1,SampleRate,false);
            c.SetData(data,0);return c;
        }
        private static AudioClip MakeMusic()
        {
            // 16-second looping, original 110 BPM-ish modal melody. Smooth, restrained and low-cost.
            float seconds=16f;
            int total=(int)(SampleRate*seconds);
            float[] pcm=new float[total];
            int[] melody={64,67,71,76,74,71,67,69,71,67,64,62,64,67,69,71,
                76,74,71,67,69,71,74,76,79,76,74,71,69,67,64,62};
            int[] bass={40,40,43,43,45,45,38,38};
            for (int n=0;n<melody.Length;n++)
                AddNote(pcm,n*.5f,.43f,melody[n],.11f,0f);
            for (int n=0;n<bass.Length;n++)
                AddNote(pcm,n*2f,1.60f,bass[n],.075f,.5f);
            for (int n=0;n<32;n++)
                AddNote(pcm,n*.5f,.09f,100,.018f,1f);
            AudioClip c=AudioClip.Create("Original Skyway Theme",total,1,SampleRate,false);
            c.SetData(pcm,0);return c;
        }
        private static void AddNote(float[] data,float start,float duration,int midi,float gain,float percussion)
        {
            int from=(int)(start*SampleRate),count=(int)(duration*SampleRate);
            double hz=440.0*Math.Pow(2,(midi-69)/12.0);
            System.Random random=new System.Random(17+midi+from);
            for (int i=0;i<count && from+i<data.Length;i++)
            {
                float t=(float)i/count;
                double wave=percussion>0.9f ? (random.NextDouble()*2-1) :
                    (percussion>0 ? Math.Sin(2*Math.PI*hz*i/SampleRate)*.85 :
                    Math.Sin(2*Math.PI*hz*i/SampleRate)+.20*Math.Sin(4*Math.PI*hz*i/SampleRate));
                float envelope=Mathf.Min(1f,t*16f)*Mathf.Pow(1f-t,percussion>.9f?3f:1.4f);
                data[from+i]+= (float)wave*gain*envelope;
            }
        }
        private void RefreshVolume()
        {
            if (music != null) music.volume=muted?0f:volume*.6f;
            // The pause-menu mute specifically silences music, not critical feedback SFX.
            if (sfx != null) sfx.volume=Mathf.Clamp01(volume+.17f);
        }
        public void SetVolume(float v) { volume=Mathf.Clamp01(v);RefreshVolume(); }
        public void ToggleMute() { muted=!muted;RefreshVolume(); }
        public void PlayJump(bool boosted) { sfx.PlayOneShot(boosted?boost:jump); }
        public void PlayLand(){sfx.PlayOneShot(land);}
        public void PlayCollect(){sfx.PlayOneShot(pickup);}
        public void PlayHurt(){sfx.PlayOneShot(hurt);}
        public void PlayCheckpoint(){sfx.PlayOneShot(checkpoint);}
        public void PlayWin(){sfx.PlayOneShot(victory);}
    }
}
