using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Sound/SoundAudioPlayer")]
internal class SoundAudioPlayer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public string audioName;

		public SoundAudioPlayer _003C_003E4__this;

		public _003C_003Ec__DisplayClass45_0()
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

		internal bool _003CRead_003Eb__0(SoundAudio x)
		{
			if (x != _003C_003E4__this.FadeOutAudio)
			{
				return x.gameObject.name == audioName;
			}
			return false;
		}
	}

	private const int Version = 0;

	internal string Label { get; private set; }

	internal SoundGroup Group { get; set; }

	public SoundAudio Audio { get; private set; }

	private SoundAudio FadeOutAudio { get; set; }

	private List<SoundAudio> AudioList { get; set; }

	private List<SoundAudio> CurrentFrameAudioList { get; set; }

	public bool IsLoading => AudioList.Exists((SoundAudio x) => x.IsLoading);

	internal void Init(string label, SoundGroup group)
	{
		Group = group;
		Label = label;
		AudioList = new List<SoundAudio>();
		CurrentFrameAudioList = new List<SoundAudio>();
	}

	private void OnDestroy()
	{
		Group.Remove(Label);
	}

	internal void Remove(SoundAudio audio)
	{
		AudioList.Remove(audio);
		if (Group.AutoDestoryPlayer && AudioList.Count == 0)
		{
			Object.Destroy(gameObject);
		}
	}

	public bool IsStop()
	{
		foreach (SoundAudio audio in AudioList)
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
		foreach (SoundAudio audio in AudioList)
		{
			if (audio != null && audio.IsPlaying())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsWaitingDelay()
	{
		foreach (SoundAudio audio in AudioList)
		{
			if (audio != null && audio.IsWaitingDelay())
			{
				return true;
			}
		}
		return false;
	}

	public bool ClearWaitingTime()
	{
		foreach (SoundAudio audio in AudioList)
		{
			if (audio != null)
			{
				audio.ClearWaitingTime();
			}
		}
		return false;
	}

	public bool IsPlayingLoop()
	{
		foreach (SoundAudio audio in AudioList)
		{
			if (audio != null && audio.IsPlayingLoop())
			{
				return true;
			}
		}
		return false;
	}

	private void LateUpdate()
	{
		CurrentFrameAudioList.Clear();
	}

	internal void Play(SoundData data, float fadeInTime, float fadeOutTime)
	{
		switch (data.PlayMode)
		{
		case SoundPlayMode.Add:
			PlayAdd(data, fadeInTime, fadeOutTime);
			break;
		case SoundPlayMode.Replay:
			PlayFade(data, fadeInTime, fadeOutTime, corssFade: true);
			break;
		case SoundPlayMode.NotPlaySame:
			if (!(Audio != null) || !Audio.IsPlaying(data.Clip))
			{
				PlayFade(data, fadeInTime, fadeOutTime, corssFade: false);
			}
			break;
		}
	}

	private void PlayAdd(SoundData data, float fadeInTime, float fadeOutTime)
	{
		foreach (SoundAudio currentFrameAudio in CurrentFrameAudioList)
		{
			if (currentFrameAudio != null && currentFrameAudio.IsEqualClip(data.Clip))
			{
				return;
			}
		}
		SoundAudio soundAudio = CreateNewAudio(data);
		soundAudio.Play(fadeInTime);
		CurrentFrameAudioList.Add(soundAudio);
	}

	private void PlayFade(SoundData data, float fadeInTime, float fadeOutTime, bool corssFade)
	{
		if (FadeOutAudio != null)
		{
			Object.Destroy(FadeOutAudio.gameObject);
		}
		if (Audio == null)
		{
			Audio = CreateNewAudio(data);
			Audio.Play(fadeInTime);
			return;
		}
		FadeOutAudio = Audio;
		Audio = CreateNewAudio(data);
		FadeOutAudio.FadeOut(fadeOutTime);
		if (corssFade)
		{
			Audio.Play(fadeInTime);
		}
		else if (Audio != null)
		{
			Audio.Play(fadeInTime, fadeOutTime);
		}
	}

	private SoundAudio CreateNewAudio(SoundData soundData)
	{
		SoundAudio soundAudio = LHNGKALMHLN.DOGLFBDIPAA<SoundAudio>(transform, soundData.Name);
		soundAudio.Init(this, soundData);
		AudioList.Add(soundAudio);
		return soundAudio;
	}

	public void Stop(float fadeTime)
	{
		foreach (SoundAudio audio in AudioList)
		{
			if (!(audio == null))
			{
				audio.FadeOut(fadeTime);
			}
		}
	}

	public void Pause()
	{
		foreach (SoundAudio audio in AudioList)
		{
			if (!(audio == null))
			{
				audio.Pause();
			}
		}
	}

	public void Resume()
	{
		foreach (SoundAudio audio in AudioList)
		{
			if (!(audio == null))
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
		foreach (SoundAudio audio in AudioList)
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
			_003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass45_0();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				if (reader.ReadBoolean())
				{
					SoundData soundData = new SoundData();
					reader.LLINGPAECFD(soundData.Read);
					Play(soundData, 0.1f, 0f);
				}
			}
			CS_0024_003C_003E8__locals5.audioName = reader.ReadString();
			if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals5.audioName))
			{
				Audio = AudioList.Find((SoundAudio x) => x != CS_0024_003C_003E8__locals5._003C_003E4__this.FadeOutAudio && x.gameObject.name == CS_0024_003C_003E8__locals5.audioName);
			}
			if (Group.AutoDestoryPlayer && AudioList.Count == 0)
			{
				Object.Destroy(gameObject);
			}
		}
		else
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
		}
	}

	public SoundAudioPlayer()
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
