using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace Utage;

[AddComponentMenu("Utage/Lib/Sound/SoundManager")]
public class SoundManager : MonoBehaviour, IBinaryIO
{
	[Serializable]
	public class TaggedMasterVolume
	{
		[SerializeField]
		private string tag;

		[Range(0f, 1f)]
		[SerializeField]
		private float volume = 1f;

		public string Tag
		{
			get
			{
				return tag;
			}
			set
			{
				tag = value;
			}
		}

		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}
	}

	[Serializable]
	public class SoundManagerEvent : UnityEvent<SoundManager>
	{
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public string tag;

		public _003C_003Ec__DisplayClass31_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CSetTaggedMasterVolume_003Eb__0(TaggedMasterVolume x)
		{
			return x.Tag == tag;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass109_0
	{
		public string characterLabel;

		public _003C_003Ec__DisplayClass109_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CPlayVoice_003Eb__0(TaggedMasterVolume x)
		{
			return x.Tag == characterLabel;
		}
	}

	public const string IdBgm = "Bgm";

	public const string IdAmbience = "Ambience";

	public const string IdVoice = "Voice";

	public const string IdSe = "Se";

	private static SoundManager instance;

	[SerializeField]
	[Range(0f, 1f)]
	private float masterVolume = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float videoVolume = 1f;

	[SerializeField]
	private List<TaggedMasterVolume> taggedMasterVolumes = new List<TaggedMasterVolume>();

	public const string TaggedMasterVolumeOthers = "Others";

	[SerializeField]
	[Range(0f, 1f)]
	private float duckVolume = 0.5f;

	[SerializeField]
	[Range(0f, 1f)]
	private float duckFadeTime = 0.1f;

	[SerializeField]
	private float defaultFadeTime = 0.2f;

	[SerializeField]
	private float defaultVoiceFadeTime = 0.05f;

	[SerializeField]
	private float defaultFadeOutDelay;

	[Range(0f, 1f)]
	[SerializeField]
	private float defaultVolume = 1f;

	[SerializeField]
	private SoundPlayMode voicePlayMode = SoundPlayMode.Replay;

	[SerializeField]
	private SoundPlayMode ambiencePlayMode = SoundPlayMode.NotPlaySame;

	[SerializeField]
	private SoundManagerEvent onCreateSoundSystem = new SoundManagerEvent();

	private SoundManagerSystemInterface system;

	private Dictionary<string, string> _speakerInOneVoice = new Dictionary<string, string>();

	public float MasterVolume
	{
		get
		{
			return masterVolume;
		}
		set
		{
			masterVolume = value;
		}
	}

	public float VideoVolume
	{
		get
		{
			return videoVolume;
		}
		set
		{
			videoVolume = value;
		}
	}

	public float BgmVolume
	{
		get
		{
			return System.GetMasterVolume("Bgm");
		}
		set
		{
			System.SetMasterVolume("Bgm", value);
		}
	}

	public float AmbienceVolume
	{
		get
		{
			return System.GetMasterVolume("Ambience");
		}
		set
		{
			System.SetMasterVolume("Ambience", value);
		}
	}

	public float VoiceVolume
	{
		get
		{
			return System.GetMasterVolume("Voice");
		}
		set
		{
			System.SetMasterVolume("Voice", value);
		}
	}

	public float SeVolume
	{
		get
		{
			return System.GetMasterVolume("Se");
		}
		set
		{
			System.SetMasterVolume("Se", value);
		}
	}

	public List<TaggedMasterVolume> TaggedMasterVolumes => taggedMasterVolumes;

	public bool MultiVoice
	{
		get
		{
			return System.IsMultiPlay("Voice");
		}
		set
		{
			System.SetMultiPlay("Voice", value);
		}
	}

	public float DuckVolume
	{
		get
		{
			return duckVolume;
		}
		set
		{
			duckVolume = value;
		}
	}

	public float DuckFadeTime
	{
		get
		{
			return duckFadeTime;
		}
		set
		{
			duckFadeTime = value;
		}
	}

	public float DefaultFadeTime
	{
		get
		{
			return defaultFadeTime;
		}
		set
		{
			TryChangeFloat(ref defaultFadeTime, value);
		}
	}

	public float DefaultVoiceFadeTime
	{
		get
		{
			return defaultVoiceFadeTime;
		}
		set
		{
			TryChangeFloat(ref defaultVoiceFadeTime, value);
		}
	}

	public float DefaultFadeOutDelay
	{
		get
		{
			return defaultFadeOutDelay;
		}
		set
		{
			TryChangeFloat(ref defaultFadeOutDelay, value);
		}
	}

	public float DefaultVolume
	{
		get
		{
			return defaultVolume;
		}
		set
		{
			TryChangeFloat(ref defaultVolume, value);
		}
	}

	public string CurrentVoiceCharacterLabel { get; set; }

	public SoundPlayMode VoicePlayMode
	{
		get
		{
			return voicePlayMode;
		}
		set
		{
			voicePlayMode = value;
		}
	}

	public SoundPlayMode AmbiencePlayMode
	{
		get
		{
			return ambiencePlayMode;
		}
		set
		{
			ambiencePlayMode = value;
		}
	}

	public SoundManagerEvent OnCreateSoundSystem
	{
		get
		{
			return onCreateSoundSystem;
		}
		set
		{
			onCreateSoundSystem = value;
		}
	}

	public SoundManagerSystemInterface System
	{
		get
		{
			if (system == null)
			{
				OnCreateSoundSystem.Invoke(this);
				if (system == null)
				{
					system = new SoundManagerSystem();
				}
				List<string> saveStreamNameList = new List<string>(new string[2] { "Bgm", "Ambience" });
				system.Init(this, saveStreamNameList);
			}
			return system;
		}
		set
		{
			system = value;
		}
	}

	public SoundManagerSystemInterfaceEx SystemEx => System as SoundManagerSystemInterfaceEx;

	public bool IsLoading => System.IsLoading;

	public string SaveKey
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public static SoundManager GetInstance()
	{
		if (null == instance)
		{
			instance = UnityEngine.Object.FindObjectOfType<SoundManager>();
		}
		return instance;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	public void SetTaggedMasterVolume(string tag, float volmue)
	{
		_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass31_0();
		CS_0024_003C_003E8__locals3.tag = tag;
		TaggedMasterVolume taggedMasterVolume = TaggedMasterVolumes.Find((TaggedMasterVolume x) => x.Tag == CS_0024_003C_003E8__locals3.tag);
		if (taggedMasterVolume == null)
		{
			TaggedMasterVolumes.Add(new TaggedMasterVolume
			{
				Tag = CS_0024_003C_003E8__locals3.tag,
				Volume = volmue
			});
		}
		else
		{
			taggedMasterVolume.Volume = volmue;
		}
	}

	private bool TryChangeFloat(ref float volume, float value)
	{
		if (Mathf.Approximately(volume, value))
		{
			return false;
		}
		volume = value;
		return true;
	}

	public void PlayBgm(AudioClip clip, bool isLoop)
	{
		System.Play("Bgm", "Bgm", new SoundData(clip, SoundPlayMode.Replay, DefaultVolume, isLoop), 0f, DefaultFadeTime, null);
	}

	public void PlayBgm(AudioClip clip, float introTime)
	{
		SoundData soundData = new SoundData(clip, SoundPlayMode.Replay, DefaultVolume, isLoop: true);
		soundData.IntroTime = introTime;
		System.Play("Bgm", "Bgm", soundData, 0f, DefaultFadeTime, null);
	}

	public void PlayBgm(AssetFile file, string label = "Bgm")
	{
		PlayBgm(file, label, 0f, DefaultFadeTime);
	}

	public void PlayBgm(AssetFile file, string label, float fadeInTime, float fadeOutTime)
	{
		PlayBgm(file, label, DefaultVolume, fadeInTime, fadeOutTime, null);
	}

	public void PlayBgm(AssetFile file, string label, float volume, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		System.Play("Bgm", label, new SoundData(file, SoundPlayMode.Replay, volume, isLoop: true), fadeInTime, fadeOutTime, onComplete);
	}

	public void StopBgm()
	{
		StopBgm(DefaultFadeTime, DefaultFadeOutDelay);
	}

	public void StopBgm(float fadeTime, float delay)
	{
		System.StopGroup("Bgm", fadeTime, delay);
	}

	public bool IsPlayingBgm()
	{
		if (SystemEx == null)
		{
			return false;
		}
		return SystemEx.IsPlaying("Bgm");
	}

	public void PlayAmbience(AssetFile file, bool isLoop)
	{
		PlayAmbience(file, "Ambience", isLoop, 0f, DefaultFadeTime, null);
	}

	public void PlayAmbience(AssetFile file, string label, bool isLoop, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		PlayAmbience(file, label, DefaultVolume, isLoop, fadeInTime, fadeOutTime, onComplete);
	}

	public void PlayAmbience(AssetFile file, string label, float volume, bool isLoop, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		System.Play("Ambience", label, new SoundData(file, ambiencePlayMode, volume, isLoop), fadeInTime, fadeOutTime, onComplete);
	}

	public void PlayAmbience(AudioClip clip, bool isLoop)
	{
		PlayAmbience(clip, isLoop, 0f, DefaultFadeTime);
	}

	public void PlayAmbience(AudioClip clip, bool isLoop, float fadeInTime, float fadeOutTime)
	{
		System.Play("Ambience", "Ambience", new SoundData(clip, ambiencePlayMode, DefaultVolume, isLoop), fadeInTime, fadeOutTime, null);
	}

	public void StopAmbience()
	{
		StopAmbience(DefaultFadeTime, DefaultFadeOutDelay);
	}

	public void StopAmbience(float fadeTime, float delay)
	{
		System.StopGroup("Ambience", fadeTime, delay);
	}

	public bool IsPlayingAmbience(string label)
	{
		if (System == null)
		{
			return false;
		}
		return System.IsPlaying("Ambience", label);
	}

	public void SetVoiceOtherSpeaker(string mainCharacter, List<string> otherSpeakers)
	{
		if (_speakerInOneVoice.Count > 0)
		{
			_speakerInOneVoice.Clear();
		}
		if (otherSpeakers == null || otherSpeakers.Count == 0)
		{
			return;
		}
		foreach (string otherSpeaker in otherSpeakers)
		{
			_speakerInOneVoice.Add(otherSpeaker, mainCharacter);
		}
	}

	public void PlayVoice(string characterLabel, AssetFile file)
	{
		PlayVoice(characterLabel, file, isLoop: false);
	}

	public void PlayVoice(string characterLabel, AssetFile file, float fadeInTime, float fadeOutTime)
	{
		PlayVoice(characterLabel, file, DefaultVolume, isLoop: false, fadeInTime, fadeOutTime, null);
	}

	public void PlayVoice(string characterLabel, AssetFile file, bool isLoop)
	{
		PlayVoice(characterLabel, file, DefaultVolume, isLoop, 0f, DefaultVoiceFadeTime, null);
	}

	public void PlayVoice(string characterLabel, AssetFile file, float volume, bool isLoop)
	{
		PlayVoice(characterLabel, file, volume, isLoop, 0f, DefaultVoiceFadeTime, null);
	}

	public void PlayVoice(string characterLabel, AssetFile file, float volume, bool isLoop, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		PlayVoice(characterLabel, new SoundData(file, VoicePlayMode, volume, isLoop), fadeInTime, fadeOutTime, onComplete);
	}

	public void PlayVoice(string characterLabel, AudioClip clip, bool isLoop)
	{
		PlayVoice(characterLabel, clip, isLoop, 0f, DefaultVoiceFadeTime);
	}

	public void PlayVoice(string characterLabel, AudioClip clip, bool isLoop, float fadeInTime, float fadeOutTime)
	{
		PlayVoice(characterLabel, new SoundData(clip, VoicePlayMode, DefaultVolume, isLoop), fadeInTime, fadeOutTime, null);
	}

	public void PlayVoice(string characterLabel, SoundData data, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		_003C_003Ec__DisplayClass109_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass109_0();
		CS_0024_003C_003E8__locals5.characterLabel = characterLabel;
		CurrentVoiceCharacterLabel = CS_0024_003C_003E8__locals5.characterLabel;
		data.Tag = (TaggedMasterVolumes.Exists((TaggedMasterVolume x) => x.Tag == CS_0024_003C_003E8__locals5.characterLabel) ? CS_0024_003C_003E8__locals5.characterLabel : "Others");
		System.Play("Voice", CS_0024_003C_003E8__locals5.characterLabel, data, fadeInTime, fadeOutTime, onComplete);
	}

	public void StopVoice()
	{
		StopVoice(DefaultVoiceFadeTime, DefaultFadeOutDelay);
	}

	public void StopVoice(float fadeTime, float delay)
	{
		System.StopGroup("Voice", fadeTime, delay);
	}

	public void StopVoiceIgnoreLoop()
	{
		StopVoiceIgnoreLoop(DefaultVoiceFadeTime, DefaultFadeOutDelay);
	}

	public void StopVoiceIgnoreLoop(float fadeTime, float delay)
	{
		System.StopGroupIgnoreLoop("Voice", fadeTime, delay);
	}

	public void StopVoice(string characterLabel, float delay)
	{
		StopVoice(characterLabel, DefaultVoiceFadeTime);
	}

	public void StopVoice(string characterLabel, float fadeTime, float delay)
	{
		System.Stop("Voice", characterLabel, fadeTime, delay);
	}

	public bool IsPlayingVoice()
	{
		return IsPlayingVoice(CurrentVoiceCharacterLabel);
	}

	internal bool IsPlayingVoice(string characterLabel)
	{
		if (characterLabel == null)
		{
			return false;
		}
		if (System.IsPlaying("Voice", characterLabel))
		{
			return true;
		}
		if (_speakerInOneVoice.TryGetValue(characterLabel, out var value) && System.IsPlaying("Voice", value))
		{
			return true;
		}
		return false;
	}

	internal bool IsPreparingVoice()
	{
		return IsPreparingVoice(CurrentVoiceCharacterLabel);
	}

	internal bool IsPreparingVoice(string characterLabel)
	{
		if (characterLabel == null)
		{
			return false;
		}
		return (System as Adx2LeSoundManagerSystem).IsPreparing("Voice", characterLabel);
	}

	internal float GetCurrentCharacterVoiceSamplesVolume()
	{
		return GetVoiceSamplesVolume(CurrentVoiceCharacterLabel);
	}

	internal float GetVoiceSamplesVolume(string characterLabel)
	{
		return System.GetSamplesVolume("Voice", characterLabel);
	}

	public void PlaySe(AssetFile file, string label = "", SoundPlayMode playMode = SoundPlayMode.Add, bool isLoop = false)
	{
		PlaySe(file, DefaultVolume, label, playMode, isLoop);
	}

	public void PlaySe(AssetFile file, float volume, string label = "", SoundPlayMode playMode = SoundPlayMode.Add, bool isLoop = false, float fadeInTime = 0f, float fadeOutTime = 0f, Action onComplete = null)
	{
		if (string.IsNullOrEmpty(label))
		{
			label = file.Sound.name;
		}
		System.Play("Se", label, new SoundData(file, playMode, volume, isLoop), fadeInTime, fadeOutTime, onComplete);
	}

	public void PlaySe(AudioClip clip, string label = "", SoundPlayMode playMode = SoundPlayMode.Add, bool isLoop = false)
	{
		PlaySe(clip, DefaultVolume, label, playMode, isLoop);
	}

	public void PlaySe(AudioClip clip, float volume, string label = "", SoundPlayMode playMode = SoundPlayMode.Add, bool isLoop = false)
	{
		if (string.IsNullOrEmpty(label))
		{
			label = clip.name;
		}
		System.Play("Se", label, new SoundData(clip, playMode, volume, isLoop), 0f, 0.02f, null);
	}

	public void StopSe(string label, float fadeTime, float delay)
	{
		System.Stop("Se", label, fadeTime, delay);
	}

	public void StopSeAll(float fadeTime, float delay)
	{
		System.StopGroup("Se", fadeTime, delay);
	}

	public bool IsPlayingSe()
	{
		if (SystemEx == null)
		{
			return false;
		}
		return SystemEx.IsPlaying("Se");
	}

	public bool IsPlayingSe(string label)
	{
		return System.IsPlaying("Se", label);
	}

	public void SetGroupVolume(string groupName, float volume, float fadeTime = 0f, float delay = 0f)
	{
		System.SetGroupVolume(groupName, volume, fadeTime, delay);
	}

	public float GetGroupVolume(string groupName)
	{
		return System.GetGroupVolume(groupName);
	}

	public void StopGroups(string[] groups)
	{
		StopGroups(groups, DefaultFadeTime, DefaultFadeOutDelay);
	}

	public void StopGroups(string[] groups, float fadeTime, float delay)
	{
		foreach (string groupName in groups)
		{
			System.StopGroup(groupName, fadeTime, delay);
		}
	}

	public void PauseGroups(string[] groups)
	{
		foreach (string groupName in groups)
		{
			System.PauseGroup(groupName);
		}
	}

	public void ResumeGroups(string[] groups)
	{
		foreach (string groupName in groups)
		{
			System.ResumeGroup(groupName);
		}
	}

	public void StopAll()
	{
		StopAll(DefaultFadeTime, DefaultFadeOutDelay);
	}

	public void StopAll(float fadeTime, float delay)
	{
		System.StopAll(fadeTime, delay);
	}

	internal bool IsWaitingDelay(string groupName, string label)
	{
		return System.IsWaitingDelay(groupName, label);
	}

	internal void ClearWaitingTime(string groupName, string label)
	{
		System.ClearWaitingTime(groupName, label);
	}

	public void StopAllLoop()
	{
		StopAllLoop(DefaultFadeTime, DefaultFadeOutDelay);
	}

	public void StopAllLoop(float fadeTime, float delay)
	{
		System.StopAllLoop(fadeTime, delay);
	}

	public void OnWrite(BinaryWriter writer)
	{
		System.WriteSaveData(writer);
	}

	public void OnRead(BinaryReader reader)
	{
		System.ReadSaveDataBuffer(reader);
	}
}
