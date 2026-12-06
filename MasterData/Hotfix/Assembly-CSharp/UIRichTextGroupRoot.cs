using System;
using System.Collections.Generic;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;

public class UIRichTextGroupRoot : MonoBehaviour
{
	public List<UIRichText> RichTexts = new List<UIRichText>();

	private GFPSNavigableGrid LGBOIFLBMDJ;

	private int OJGBCOEAIBC;

	public Action OnHrefChangedDelegate;

	public Action OnRichTextCountChangedDelegate;

	public GFPSNavigableGrid BEMAJENILMI => LGBOIFLBMDJ;

	public int LGPAJACHNAB
	{
		get
		{
			int num = 0;
			foreach (UIRichText richText in RichTexts)
			{
				if (richText != null)
				{
					num += richText.LGPAJACHNAB;
				}
			}
			return num;
		}
	}

	public void LPGHBBNLIFA()
	{
		GetComponentsInChildren(RichTexts);
		foreach (UIRichText richText in RichTexts)
		{
			richText.JKMMHMNKEEP(this);
		}
		LGBOIFLBMDJ = GetComponent<GFPSNavigableGrid>();
		OnRichTextCountChangedDelegate?.Invoke();
	}

	public void JOAGKMDEIAK(UIRichText BBLLPDPGICL)
	{
		OnHrefChangedDelegate?.Invoke();
	}

	public void MLKCLAHLBAD()
	{
		if (OJGBCOEAIBC != 0 && Time.frameCount - OJGBCOEAIBC >= 1)
		{
			HCBIEMENENB();
			OJGBCOEAIBC = 0;
		}
	}

	public void LDLOOKIHCMO(UIRichText BBLLPDPGICL)
	{
		foreach (UIRichText richText in RichTexts)
		{
			if (richText == BBLLPDPGICL)
			{
				return;
			}
		}
		RichTexts.Add(BBLLPDPGICL);
		HCBIEMENENB();
		OnRichTextCountChangedDelegate?.Invoke();
		OJGBCOEAIBC = Time.frameCount;
	}

	public void HCBIEMENENB()
	{
		RichTexts.Sort((UIRichText a, UIRichText b) => (a.transform.position.y <= b.transform.position.y) ? 1 : (-1));
	}

	public void BPHECINOEEH(UIRichText BBLLPDPGICL, bool HLMFEMPKOEP = true)
	{
		OJGBCOEAIBC = Time.frameCount;
		for (int i = 0; i < RichTexts.Count; i++)
		{
			if (RichTexts.get_Item(i) == BBLLPDPGICL)
			{
				int index = RichTexts.Count - 1;
				RichTexts.set_Item(i, RichTexts.get_Item(index));
				RichTexts.RemoveAt(index);
				HCBIEMENENB();
				if (HLMFEMPKOEP)
				{
					OnRichTextCountChangedDelegate?.Invoke();
				}
				break;
			}
		}
	}
}
