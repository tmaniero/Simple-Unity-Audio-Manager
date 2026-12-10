using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JSAM
{
    [AddComponentMenu("AudioManager/Audio Music Zone")]
    public class AudioMusicZone : BaseAudioMusicFeedback
    {
        [System.Serializable]
        public class MusicZone
        {
            public Vector3 Position;
            public float MaxDistance;
            public float MinDistance;
        }

        public bool autoPlay = true;
        public bool keepPlayingWhenAway;

        public List<MusicZone> MusicZones = new List<MusicZone>();
        private List<MusicZone> MusicZonesDynamic = new List<MusicZone>();

        Transform Listener => AudioManager.AudioListener.transform;

        MusicChannelHelper helper;

        public MusicChannelHelper ChannelHelper => helper;

        public void StopAudio()
        {
            if (helper == null)
                return;
            helper.Stop(true);
        }

        public void PlayAudio()
        {
            helper = AudioManager.PlayMusic(audio, null, helper);
            helper.Reserved = true;
        }

        public void PauseAudio()
        {
            if (helper != null)
            {
                var source = helper.AudioSource;
                if (source != null)
                {
                    source.Pause();
                }
            }
        }

        public void ResumeAudio()
        {
            if (helper != null)
            {
                var source = helper.AudioSource;
                if (source != null)
                {
                    source.Play();
                }
            }
        }

        public void ChangeAudio(MusicFileObject audioFile)
        {
            if (helper != null)
            {
                bool playing = helper.AudioSource != null ? helper.AudioSource.isPlaying : false;
                if (playing) helper.Stop(true);
                helper.AssignNewFile(audioFile);
                helper.SetSpatializationTarget(null);
                if (playing) helper.Play();
            }
            audio = audioFile;
        }

        public float GetAudioSourceVolume()
        {
            float volume = 0f;
            if (helper != null)
            {
                var source = helper.AudioSource;
                if (source != null)
                {
                    volume = source.volume; 
                }
            }
            return volume;
        }

        public void SetAudioSourceVolume(float volume)
        {
            if (helper != null)
            {
                var source = helper.AudioSource;
                if (source != null)
                {
                    source.volume = volume;
                }
            }
        }

        private void Start()
        {
            if (autoPlay && keepPlayingWhenAway)
            {
                PlayAudio();
            }
        }

        private void OnDestroy()
        {
            StopAudio();
        }

        public MusicZone AllocMusicZone()
        {
            var mzone = new MusicZone();

            MusicZonesDynamic.Add(mzone);

            return mzone;
        }

        public void FreeMusicZone(MusicZone mzone)
        {
            if (MusicZonesDynamic.Count == 0)
                return;
            MusicZonesDynamic.Remove(mzone);
        }

        // Update is called once per frame
        void Update()
        {
            float loudest = 0;
            for (int i = 0; i < MusicZones.Count + MusicZonesDynamic.Count; i++)
            {
                var z = i < MusicZones.Count ? MusicZones[i] : MusicZonesDynamic[i - MusicZones.Count];
                float dist = Vector3.Distance(Listener.position, z.Position);
                if (dist <= z.MaxDistance)
                {
                    if (autoPlay && !helper)
                    {
                        PlayAudio();
                    }

                    if (dist <= z.MinDistance)
                    {
                        // Set to the max volume
                        if (helper) helper.AudioSource.volume = AudioManager.InternalInstance.ModifiedMusicVolume * audio.relativeVolume;
                        return; // Can't be beat
                    }
                    else
                    {
                        float distanceFactor = Mathf.InverseLerp(z.MaxDistance, z.MinDistance, dist);
                        float newVol = AudioManager.InternalInstance.ModifiedMusicVolume * audio.relativeVolume * distanceFactor;
                        if (newVol > loudest) loudest = newVol;
                    }
                }
            }
            if (helper) helper.AudioSource.volume = loudest;
        }
    }
}