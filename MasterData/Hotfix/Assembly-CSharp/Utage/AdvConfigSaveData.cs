using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[Serializable]
public class AdvConfigSaveData
{
	[Serializable]
	public class TaggedMasterVolume
	{
		public string tag;

		[Range(0f, 1f)]
		public float volume;

		public TaggedMasterVolume()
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
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public string tag;

		public _003C_003Ec__DisplayClass19_0()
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
			return x.tag == tag;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public string tag;

		public _003C_003Ec__DisplayClass20_0()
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

		internal bool _003CTryGetTaggedMasterVolume_003Eb__0(TaggedMasterVolume x)
		{
			return x.tag == tag;
		}
	}

	public bool isFullScreen;

	public bool isMouseWheelSendMessage = true;

	public bool isEffect = true;

	public bool isSkipUnread;

	public bool isStopSkipInSelection = true;

	[Range(0f, 1f)]
	public float messageSpeed = 0.5f;

	[Range(0f, 1f)]
	public float messageSpeedRead = 0.5f;

	[Range(0f, 1f)]
	public float autoBrPageSpeed = 0.5f;

	[Range(0f, 1f)]
	public float messageWindowTransparency = 0.3f;

	[Range(0f, 1f)]
	public float soundMasterVolume = 1f;

	[Range(0f, 1f)]
	public float bgmVolume = 0.5f;

	[Range(0f, 1f)]
	public float seVolume = 0.5f;

	[Range(0f, 1f)]
	public float ambienceVolume = 0.5f;

	[Range(0f, 1f)]
	public float voiceVolume = 0.75f;

	public VoiceStopType voiceStopType;

	public bool isAutoBrPage;

	public bool hideMessageWindowOnPlayingVoice;

	public List<TaggedMasterVolume> taggedMasterVolumeList = new List<TaggedMasterVolume>
	{
		new TaggedMasterVolume
		{
			tag = "Others",
			volume = 1f
		}
	};

	private const int VERSION0 = 0;

	private const int VERSION = 1;

	public void SetTaggedMasterVolume(string tag, float volume)
	{
		_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass19_0();
		CS_0024_003C_003E8__locals3.tag = tag;
		TaggedMasterVolume taggedMasterVolume = taggedMasterVolumeList.Find((TaggedMasterVolume x) => x.tag == CS_0024_003C_003E8__locals3.tag);
		if (taggedMasterVolume == null)
		{
			taggedMasterVolume = new TaggedMasterVolume();
			taggedMasterVolume.tag = CS_0024_003C_003E8__locals3.tag;
			taggedMasterVolumeList.Add(taggedMasterVolume);
		}
		taggedMasterVolume.volume = volume;
	}

	public bool TryGetTaggedMasterVolume(string tag, out float volume)
	{
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals2.tag = tag;
		TaggedMasterVolume taggedMasterVolume = taggedMasterVolumeList.Find((TaggedMasterVolume x) => x.tag == CS_0024_003C_003E8__locals2.tag);
		if (taggedMasterVolume == null)
		{
			volume = 0f;
			return false;
		}
		volume = taggedMasterVolume.volume;
		return true;
	}

	public virtual void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num <= 1)
		{
			isFullScreen = reader.ReadBoolean();
			isMouseWheelSendMessage = reader.ReadBoolean();
			isEffect = reader.ReadBoolean();
			isSkipUnread = reader.ReadBoolean();
			isStopSkipInSelection = reader.ReadBoolean();
			messageSpeed = reader.ReadSingle();
			autoBrPageSpeed = reader.ReadSingle();
			messageWindowTransparency = reader.ReadSingle();
			soundMasterVolume = reader.ReadSingle();
			bgmVolume = reader.ReadSingle();
			seVolume = reader.ReadSingle();
			ambienceVolume = reader.ReadSingle();
			voiceVolume = reader.ReadSingle();
			voiceStopType = (VoiceStopType)reader.ReadInt32();
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				reader.ReadBoolean();
			}
			isAutoBrPage = reader.ReadBoolean();
			if (num > 0)
			{
				messageSpeedRead = reader.ReadSingle();
				hideMessageWindowOnPlayingVoice = reader.ReadBoolean();
				int num3 = reader.ReadInt32();
				taggedMasterVolumeList.Clear();
				for (int j = 0; j < num3; j++)
				{
					TaggedMasterVolume taggedMasterVolume = new TaggedMasterVolume();
					taggedMasterVolume.tag = reader.ReadString();
					taggedMasterVolume.volume = reader.ReadSingle();
					taggedMasterVolumeList.Add(taggedMasterVolume);
				}
			}
		}
		else
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
		}
	}

	public virtual void Write(BinaryWriter writer)
	{
		writer.Write(1);
		writer.Write(isFullScreen);
		writer.Write(isMouseWheelSendMessage);
		writer.Write(isEffect);
		writer.Write(isSkipUnread);
		writer.Write(isStopSkipInSelection);
		writer.Write(messageSpeed);
		writer.Write(autoBrPageSpeed);
		writer.Write(messageWindowTransparency);
		writer.Write(soundMasterVolume);
		writer.Write(bgmVolume);
		writer.Write(seVolume);
		writer.Write(ambienceVolume);
		writer.Write(voiceVolume);
		writer.Write((int)voiceStopType);
		writer.Write(0);
		writer.Write(isAutoBrPage);
		writer.Write(messageSpeedRead);
		writer.Write(hideMessageWindowOnPlayingVoice);
		writer.Write(taggedMasterVolumeList.Count);
		foreach (TaggedMasterVolume taggedMasterVolume in taggedMasterVolumeList)
		{
			writer.Write(taggedMasterVolume.tag);
			writer.Write(taggedMasterVolume.volume);
		}
	}
}
