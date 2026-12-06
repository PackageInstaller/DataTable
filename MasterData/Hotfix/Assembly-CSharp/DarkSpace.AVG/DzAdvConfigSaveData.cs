using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DarkSpace.AVG;

[Serializable]
public class DzAdvConfigSaveData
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
	private sealed class DMKFMICCHOP
	{
		public string tag;

		public DMKFMICCHOP()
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

		internal bool FPKDIECAPCJ(TaggedMasterVolume x)
		{
			return x.tag == tag;
		}
	}

	[CompilerGenerated]
	private sealed class HBCDEACPNEB
	{
		public string tag;

		internal bool APGFHGBLOOI(TaggedMasterVolume x)
		{
			return x.tag == tag;
		}

		public HBCDEACPNEB()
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

	public ODLCBOAGJDH voiceStopType;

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

	public void HGIFIPEGKDL(string LCHEENAAGGA, float NGIIIJKBPKB)
	{
		DMKFMICCHOP CS_0024_003C_003E8__locals3 = new DMKFMICCHOP();
		CS_0024_003C_003E8__locals3.tag = LCHEENAAGGA;
		TaggedMasterVolume taggedMasterVolume = taggedMasterVolumeList.Find((TaggedMasterVolume x) => x.tag == CS_0024_003C_003E8__locals3.tag);
		if (taggedMasterVolume == null)
		{
			taggedMasterVolume = new TaggedMasterVolume();
			taggedMasterVolume.tag = CS_0024_003C_003E8__locals3.tag;
			taggedMasterVolumeList.Add(taggedMasterVolume);
		}
		taggedMasterVolume.volume = NGIIIJKBPKB;
	}

	public bool HNNFBCNEPCD(string LCHEENAAGGA, out float NGIIIJKBPKB)
	{
		HBCDEACPNEB CS_0024_003C_003E8__locals2 = new HBCDEACPNEB();
		CS_0024_003C_003E8__locals2.tag = LCHEENAAGGA;
		TaggedMasterVolume taggedMasterVolume = taggedMasterVolumeList.Find((TaggedMasterVolume x) => x.tag == CS_0024_003C_003E8__locals2.tag);
		if (taggedMasterVolume == null)
		{
			NGIIIJKBPKB = 0f;
			return false;
		}
		NGIIIJKBPKB = taggedMasterVolume.volume;
		return true;
	}
}
