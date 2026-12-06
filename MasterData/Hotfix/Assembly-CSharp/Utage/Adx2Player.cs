using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Sound/Adx2Player")]
internal class Adx2Player : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public string audioName;

		public _003C_003Ec__DisplayClass49_0()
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

		internal bool _003CRead_003Eb__0(Adx2Audio x)
		{
			return x.gameObject.name == audioName;
		}
	}

	private const int Version = 0;

	internal string Label { get; private set; }

	internal Adx2Group Group { get; set; }

	public Adx2Audio Audio { get; private set; }

	public bool CanDestroy { get; set; }

	private Adx2Audio FadeOutAudio { get; set; }

	private List<Adx2Audio> AudioList { get; set; }

	private List<Adx2Audio> CurrentFrameAudioList { get; set; }

	internal void Init(string label, Adx2Group group)
	{
		Group = group;
		Label = label;
		AudioList = new List<Adx2Audio>();
		CurrentFrameAudioList = new List<Adx2Audio>();
	}

	private void OnDestroy()
	{
		Group.Remove(Label);
	}

	internal void Remove(Adx2Audio audio)
	{
		AudioList.Remove(audio);
		if ((Group.AutoDestoryPlayer && AudioList.Count == 0) || CanDestroy)
		{
			if (Group.SoundManagerSystem.Adx2LeForUtage.DebugLog)
			{
				Debug.Log($"Player Destroy !! CanDestroy: {CanDestroy} AudioList.Count:{AudioList.Count}");
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public bool IsStop()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (audio != null)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsPlaying()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (audio != null && audio.IsPlaying())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPreparing()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (audio != null && audio.IsPreparing())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPlayingLoop()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (audio != null && audio.IsPlayingLoop())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsWaitingDelay()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (audio != null && audio.IsWaitingDelay())
			{
				return true;
			}
		}
		return false;
	}

	public void ClearWaitingTime()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			audio.ClearWaitingTime();
		}
	}

	public void ChangeVolume(float to, float fadeTime, float delay)
	{
		foreach (Adx2Audio audio in AudioList)
		{
			audio.ChangeVolume(to, fadeTime, delay);
		}
	}

	private void LateUpdate()
	{
		CurrentFrameAudioList.Clear();
	}

	internal void Play(SoundData data, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		switch (data.PlayMode)
		{
		case SoundPlayMode.Add:
			PlayAdd(data, fadeInTime, fadeOutTime, onComplete);
			break;
		case SoundPlayMode.Replay:
			PlayFade(data, fadeInTime, fadeOutTime, corssFade: true, onComplete);
			break;
		case SoundPlayMode.NotPlaySame:
			if (!(Audio != null) || !Audio.IsPlaying(data))
			{
				PlayFade(data, fadeInTime, fadeOutTime, corssFade: false, onComplete);
			}
			break;
		}
	}

	private void PlayAdd(SoundData data, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		Adx2Audio adx2Audio = CreateNewAudio(data);
		adx2Audio.Play(fadeInTime, fadeOutTime, onComplete);
		CurrentFrameAudioList.Add(adx2Audio);
	}

	private void PlayFade(SoundData data, float fadeInTime, float fadeOutTime, bool corssFade, Action onComplete)
	{
		if (FadeOutAudio != null)
		{
			UnityEngine.Object.Destroy(FadeOutAudio.gameObject);
		}
		if (Audio == null)
		{
			Audio = CreateNewAudio(data);
			Audio.Play(fadeInTime, fadeOutTime, onComplete);
			return;
		}
		FadeOutAudio = Audio;
		Audio = CreateNewAudio(data);
		FadeOutAudio.FadeOut(fadeOutTime);
		if (corssFade)
		{
			Audio.Play(fadeInTime, fadeOutTime, onComplete);
		}
		else if (Audio != null)
		{
			Audio.Play(fadeInTime, fadeOutTime, onComplete);
		}
	}

	private Adx2Audio CreateNewAudio(SoundData soundData)
	{
		Adx2Audio adx2Audio = LHNGKALMHLN.DOGLFBDIPAA<Adx2Audio>(transform, soundData.Name);
		adx2Audio.Init(this, soundData);
		AudioList.Add(adx2Audio);
		return adx2Audio;
	}

	public void Stop(float fadeTime, float delay)
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (!(audio == null))
			{
				audio.FadeOut(fadeTime, delay);
			}
		}
	}

	public void Pause()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (!(audio == null) && !audio.IsPlayingLoop())
			{
				audio.Pause();
			}
		}
	}

	public void Resume()
	{
		foreach (Adx2Audio audio in AudioList)
		{
			if (!(audio == null) && !audio.IsPlayingLoop())
			{
				audio.Resume();
			}
		}
	}

	internal float GetSamplesVolume()
	{
		if (!IsPlaying())
		{
			return 0f;
		}
		return Audio.GetSamplesVolume();
	}

	internal void Write(BinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(AudioList.Count);
		foreach (Adx2Audio audio in AudioList)
		{
			bool enableSave = audio.EnableSave;
			writer.Write(enableSave);
			if (enableSave)
			{
				writer.DDMIGMGFADP(audio.Data.Write);
			}
		}
		writer.Write((Audio == null) ? "" : Audio.gameObject.name);
	}

	internal void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num <= 0)
		{
			_003C_003Ec__DisplayClass49_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass49_0();
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				if (reader.ReadBoolean())
				{
					SoundData soundData = new SoundData();
					reader.LLINGPAECFD(soundData.Read);
					Play(soundData, 0.1f, 0f, null);
				}
			}
			CS_0024_003C_003E8__locals3.audioName = reader.ReadString();
			if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals3.audioName))
			{
				Audio = AudioList.Find((Adx2Audio x) => x.gameObject.name == CS_0024_003C_003E8__locals3.audioName);
			}
			if (Group.AutoDestoryPlayer && AudioList.Count == 0)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		else
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
		}
	}

	public Adx2Player()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
