using System;
using System.Collections.Generic;
using UnityEngine;

namespace TAU.Presentation
{
    /// <summary>
    /// Manages menu/office background music, UI clicks, and unique per-character voice blips.
    /// Volume preferences are persisted via PlayerPrefs.
    /// </summary>
    public sealed class TauAudioManager : MonoBehaviour
    {
        private const string KeyMasterVol = "TAU_MasterVol";
        private const string KeyMusicVol = "TAU_MusicVol";
        private const string KeyVoiceVol = "TAU_VoiceVol";

        [Serializable]
        public sealed class CharacterVoiceEntry
        {
            public string id;
            public AudioClip clip;
            [Range(0.85f, 1.15f)] public float basePitch = 1f;
        }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Music & UI")]
        [SerializeField] private AudioClip bgmMenu;
        [SerializeField] private AudioClip bgmOffice;
        [SerializeField] private AudioClip sfxClick;

        [Header("Character Voices")]
        [SerializeField] private CharacterVoiceEntry[] characterVoices;

        private readonly Dictionary<string, CharacterVoiceEntry> voiceMap = new Dictionary<string, CharacterVoiceEntry>(StringComparer.Ordinal);

        public float MasterVolume { get; private set; } = 0.9f;
        public float MusicVolume { get; private set; } = 0.45f;
        public float VoiceVolume { get; private set; } = 0.85f;

        private void Awake()
        {
            EnsureSources();
            if (characterVoices != null)
            {
                foreach (var v in characterVoices)
                {
                    if (v != null && !string.IsNullOrEmpty(v.id))
                        voiceMap[v.id] = v;
                }
            }

            MasterVolume = PlayerPrefs.GetFloat(KeyMasterVol, 0.9f);
            MusicVolume = PlayerPrefs.GetFloat(KeyMusicVol, 0.45f);
            VoiceVolume = PlayerPrefs.GetFloat(KeyVoiceVol, 0.85f);
            ApplyVolumes();
        }

        private void EnsureSources()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        public void SetMasterVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyMasterVol, MasterVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyMusicVol, MusicVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void SetVoiceVolume(float value)
        {
            VoiceVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyVoiceVol, VoiceVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            if (musicSource != null)
                musicSource.volume = MasterVolume * MusicVolume;
            if (sfxSource != null)
                sfxSource.volume = MasterVolume * VoiceVolume;
        }

        public void PlayMenuMusic()
        {
            PlayMusicClip(bgmMenu);
        }

        public void PlayOfficeMusic()
        {
            PlayMusicClip(bgmOffice);
        }

        private void PlayMusicClip(AudioClip clip)
        {
            EnsureSources();
            if (clip == null) return;
            if (musicSource.clip == clip && musicSource.isPlaying) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            ApplyVolumes();
            musicSource.Play();
        }

        public void PlayClick()
        {
            if (sfxSource == null || sfxClick == null) return;
            sfxSource.pitch = UnityEngine.Random.Range(0.96f, 1.04f);
            sfxSource.PlayOneShot(sfxClick, MasterVolume * VoiceVolume * 0.7f);
        }

        public void PlayVoiceBlip(string characterId)
        {
            if (sfxSource == null || string.IsNullOrEmpty(characterId)) return;
            if (!voiceMap.TryGetValue(characterId, out var entry) || entry.clip == null) return;
            sfxSource.pitch = entry.basePitch * UnityEngine.Random.Range(0.94f, 1.06f);
            sfxSource.PlayOneShot(entry.clip, MasterVolume * VoiceVolume);
        }
    }
}
