using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[ExecuteInEditMode]
[AddComponentMenu("Utage/Lib/UI/UguiLocalizeImage")]
public class UguiLocalizeImage : UguiLocalizeBase
{
	[Serializable]
	public class LocalizeSprite
	{
		public string language = "";

		public Sprite sprite;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public string language;

		public _003C_003Ec__DisplayClass9_0()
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

		internal bool _003CFindSprite_003Eb__0(LocalizeSprite x)
		{
			return x.language == language;
		}
	}

	[SerializeField]
	private List<LocalizeSprite> localizeSprites = new List<LocalizeSprite>();

	[NonSerialized]
	protected Sprite defaultSprite;

	private Image cachedImage;

	private List<LocalizeSprite> LocalizeSprites => localizeSprites;

	protected Image CachedImage
	{
		get
		{
			if (null == cachedImage)
			{
				cachedImage = GetComponent<Image>();
			}
			return cachedImage;
		}
	}

	protected override void RefreshSub()
	{
		if (CachedImage != null && !LanguageManagerBase.Instance.IgnoreLocalizeUiText)
		{
			CachedImage.sprite = FindSprite(LanguageManagerBase.Instance.CurrentLanguage);
		}
	}

	private Sprite FindSprite(string language)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals2.language = language;
		LocalizeSprite localizeSprite = LocalizeSprites.Find((LocalizeSprite x) => x.language == CS_0024_003C_003E8__locals2.language);
		if (localizeSprite != null)
		{
			return localizeSprite.sprite;
		}
		if (defaultSprite != null)
		{
			return defaultSprite;
		}
		if (LocalizeSprites.Count > 0)
		{
			return LocalizeSprites.get_Item(0).sprite;
		}
		return null;
	}

	protected override void InitDefault()
	{
		if (CachedImage != null)
		{
			defaultSprite = CachedImage.sprite;
		}
	}

	public override void ResetDefault()
	{
		if (CachedImage != null)
		{
			CachedImage.sprite = defaultSprite;
		}
	}
}
