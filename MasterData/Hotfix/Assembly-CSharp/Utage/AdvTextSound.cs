using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Extra/AdvTextSound")]
public class AdvTextSound : MonoBehaviour
{
	public enum Type
	{
		Time,
		CharacterCount
	}

	[Serializable]
	public class SoundInfo
	{
		public string key;

		public AudioClip sound;

		public SoundInfo()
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
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public AdvPage page;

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

		internal bool _003CGetSe_003Eb__0(SoundInfo x)
		{
			return x.key == page.CharacterLabel;
		}
	}

	[SerializeField]
	private bool disable;

	[SerializeField]
	protected AdvEngine engine;

	public Type type;

	public AudioClip defaultSound;

	public List<SoundInfo> soundInfoList = new List<SoundInfo>();

	public int intervalCount = 3;

	public float intervalTime = 0.1f;

	private float lastTime;

	private int lastCharacterCount;

	public bool Disable
	{
		get
		{
			return disable;
		}
		set
		{
			disable = value;
		}
	}

	public AdvEngine Engine => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	private void Awake()
	{
		Engine.Page.OnBeginPage.AddListener(OnBeginPage);
		Engine.Page.OnUpdateSendChar.AddListener(OnUpdateSendChar);
	}

	private void OnBeginPage(AdvPage page)
	{
		lastTime = 0f;
		lastCharacterCount = -intervalCount;
	}

	private void OnUpdateSendChar(AdvPage page)
	{
		if (CheckPlaySe(page))
		{
			AudioClip se = GetSe(page);
			if (se != null)
			{
				SoundManager.GetInstance().PlaySe(se);
				lastCharacterCount = page.CurrentTextLength;
				lastTime = page.Engine.Time.Time;
			}
		}
	}

	private bool CheckPlaySe(AdvPage page)
	{
		if (Disable)
		{
			return false;
		}
		if (page.CurrentTextLength == lastCharacterCount)
		{
			return false;
		}
		switch (type)
		{
		case Type.Time:
			if (page.Engine.Time.Time - lastTime > intervalTime)
			{
				return true;
			}
			break;
		case Type.CharacterCount:
			if (page.CurrentTextLength >= lastCharacterCount + intervalCount)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private AudioClip GetSe(AdvPage page)
	{
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals2.page = page;
		SoundInfo soundInfo = soundInfoList.Find((SoundInfo x) => x.key == CS_0024_003C_003E8__locals2.page.CharacterLabel);
		if (soundInfo == null)
		{
			return defaultSound;
		}
		return soundInfo.sound;
	}
}
