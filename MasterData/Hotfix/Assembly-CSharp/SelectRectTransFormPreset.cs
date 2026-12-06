using System;
using System.Runtime.CompilerServices;
using UI.MultiPlatform;
using UnityEngine;

public class SelectRectTransFormPreset : MonoBehaviour
{
	[Flags]
	public enum HLOCCAMAIPP
	{
		All = 0,
		Mobile = 1,
		PlayStation = 2,
		NintendoSwitch = 4,
		PC = 8
	}

	[Serializable]
	public class RectTransFormPreset
	{
		public HLOCCAMAIPP Platform;

		public RectTransform RectTransform;

		public RectTransCopy RectTransCopy;

		public RectTransFormPreset()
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

		public void DAPDJKCPCFL()
		{
			if (!(null == RectTransform))
			{
				AHPPCKAIMPI(RectTransform);
			}
		}

		public void AHPPCKAIMPI(RectTransform AJCPPGBMDJO)
		{
			RectTransCopy.anchoredPosition = AJCPPGBMDJO.anchoredPosition;
			RectTransCopy.sizeDelta = AJCPPGBMDJO.sizeDelta;
			RectTransCopy.offsetMin = AJCPPGBMDJO.offsetMin;
			RectTransCopy.offsetMax = AJCPPGBMDJO.offsetMax;
			RectTransCopy.anchorMin = AJCPPGBMDJO.anchorMin;
			RectTransCopy.anchorMax = AJCPPGBMDJO.anchorMax;
			RectTransCopy.pivot = AJCPPGBMDJO.pivot;
			RectTransCopy.localScale = AJCPPGBMDJO.localScale;
		}
	}

	public int CurrentIndex;

	public bool IsUsed;

	public RectTransform RectTransform;

	public RectTransFormPreset[] RectTransFormPresets;

	private RectTransFormPreset NFKMJIHGBPA;

	public bool IsUsePlatform;

	public SelectRectTransFormPreset()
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

	public void NEKOCNBKDCP(int JFDBEBMJNEE)
	{
		if (RectTransFormPresets.Length > JFDBEBMJNEE)
		{
			GFKCLOFCNMA(RectTransFormPresets[JFDBEBMJNEE].RectTransCopy);
		}
	}

	private void GFKCLOFCNMA(RectTransCopy GNDIHMNLKLI)
	{
		RectTransform.offsetMin = GNDIHMNLKLI.offsetMin;
		RectTransform.offsetMax = GNDIHMNLKLI.offsetMax;
		RectTransform.anchorMin = GNDIHMNLKLI.anchorMin;
		RectTransform.anchorMax = GNDIHMNLKLI.anchorMax;
		RectTransform.pivot = GNDIHMNLKLI.pivot;
		RectTransform.anchoredPosition = GNDIHMNLKLI.anchoredPosition;
		RectTransform.sizeDelta = GNDIHMNLKLI.sizeDelta;
		RectTransform.localScale = GNDIHMNLKLI.localScale;
	}

	private void JOIDHDMLHHC()
	{
		if (!IsUsePlatform)
		{
			GPEEJMNDAOL();
			return;
		}
		int adapterPlatform = (int)GameRoot.Instance.AdapterPlatform;
		RectTransFormPreset[] rectTransFormPresets = RectTransFormPresets;
		foreach (RectTransFormPreset rectTransFormPreset in rectTransFormPresets)
		{
			if (rectTransFormPreset.Platform == HLOCCAMAIPP.All)
			{
				NFKMJIHGBPA = rectTransFormPreset;
				return;
			}
			int platform = (int)rectTransFormPreset.Platform;
			if ((adapterPlatform & platform) != 0)
			{
				NFKMJIHGBPA = rectTransFormPreset;
				return;
			}
		}
		GPEEJMNDAOL();
	}

	public void JFHDBHCDIMH()
	{
		if (NFKMJIHGBPA != null)
		{
			RectTransCopy rectTransCopy = NFKMJIHGBPA.RectTransCopy;
			GFKCLOFCNMA(rectTransCopy);
		}
	}

	[CompilerGenerated]
	private void GPEEJMNDAOL()
	{
		if (RectTransFormPresets != null && RectTransFormPresets.Length != 0)
		{
			NFKMJIHGBPA = RectTransFormPresets[0];
		}
	}

	public void GGKJCGLJEKO(bool AFFPIGLGINB)
	{
		IsUsed = AFFPIGLGINB;
		if (IsUsed)
		{
			JOIDHDMLHHC();
			JFHDBHCDIMH();
		}
	}
}
