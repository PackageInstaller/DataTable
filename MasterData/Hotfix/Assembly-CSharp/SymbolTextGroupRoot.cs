using System;
using System.Collections.Generic;
using UnityEngine;
using WXB;

public class SymbolTextGroupRoot : MonoBehaviour
{
	public List<SymbolText> RichTexts = new List<SymbolText>();

	private GFPSNavigableGrid LGBOIFLBMDJ;

	public Action OnHrefChangedDelegate;

	public Action OnRichTextCountChangedDelegate;

	public GFPSNavigableGrid BEMAJENILMI => LGBOIFLBMDJ;

	public int LGPAJACHNAB
	{
		get
		{
			int num = 0;
			foreach (SymbolText richText in RichTexts)
			{
				if (richText != null)
				{
					num += richText.LGPAJACHNAB;
				}
			}
			return num;
		}
	}

	public void LDLOOKIHCMO(SymbolText BBLLPDPGICL)
	{
		foreach (SymbolText richText in RichTexts)
		{
			if (richText == BBLLPDPGICL)
			{
				return;
			}
		}
		RichTexts.Add(BBLLPDPGICL);
		OnRichTextCountChangedDelegate?.Invoke();
	}

	public void LPGHBBNLIFA()
	{
		GetComponentsInChildren(RichTexts);
		foreach (SymbolText richText in RichTexts)
		{
			richText.JKMMHMNKEEP(this);
		}
		LGBOIFLBMDJ = GetComponent<GFPSNavigableGrid>();
		OnRichTextCountChangedDelegate?.Invoke();
	}

	public void JOAGKMDEIAK(SymbolText BBLLPDPGICL)
	{
		OnHrefChangedDelegate?.Invoke();
	}

	public void BPHECINOEEH(SymbolText BBLLPDPGICL, bool HLMFEMPKOEP = true)
	{
		for (int i = 0; i < RichTexts.Count; i++)
		{
			if (RichTexts.get_Item(i) == BBLLPDPGICL)
			{
				int index = RichTexts.Count - 1;
				RichTexts.set_Item(i, RichTexts.get_Item(index));
				RichTexts.RemoveAt(index);
				if (HLMFEMPKOEP)
				{
					OnRichTextCountChangedDelegate?.Invoke();
				}
				break;
			}
		}
	}
}
