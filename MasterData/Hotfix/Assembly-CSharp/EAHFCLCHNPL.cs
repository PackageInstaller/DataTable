using System;
using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using UnityEngine;

public class EAHFCLCHNPL
{
	public enum PDGBGJBODJB
	{
		None = 0,
		ActionBinding = 1,
		CanvasGroupCache = 2,
		TransformNavigableItem = 3,
		RichTextHrefSelectable = 4,
		SwitchElementContext = 5,
		RichTextHrefGroupSelectable = 6,
		HoldInteraction = 7,
		SymbolTextGroupHrefSelectable = 8,
		HashSet_NavigableGridBase = 9,
		HashSet_HIDInputActionBinding = 10,
		UIGamepadExtension = 11,
		AutoGridCore = 31,
		GFButtonGroupGridCore = 32,
		RichTextGridCore = 33,
		RichTextGroupGridCore = 34,
		ScrollListChildGridCore = 35,
		SuperChatGridCore = 36,
		SuperGridCore = 37,
		SymbolTextGridCore = 38,
		VirtualListExGridCore = 39,
		VirtualListGridCore = 40,
		ComplexGridCore = 41
	}

	private Dictionary<PDGBGJBODJB, global::NKIIHPJNLHE<FGICJGNGFLB>> NCPGNBPDFDE = new Dictionary<PDGBGJBODJB, global::NKIIHPJNLHE<FGICJGNGFLB>>();

	public static string PGDNMAEDMMK()
	{
		EAHFCLCHNPL nFAPJNHNLKI = Singleton<NNIJOGMCHKA>.Instance.NFAPJNHNLKI;
		StringBuilder stringBuilder = new StringBuilder();
		string[] names = Enum.GetNames(typeof(PDGBGJBODJB));
		foreach (string text in names)
		{
			if (nFAPJNHNLKI.NCPGNBPDFDE.TryGetValue((PDGBGJBODJB)Enum.Parse(typeof(PDGBGJBODJB), text), out var value))
			{
				stringBuilder.Append(text.ToString()).Append($": Count-{value.PLOJGEPEHHL} \n");
			}
		}
		return stringBuilder.ToString();
	}

	public static MFDFFBDCLOO MELJHACHKMH()
	{
		return CPHAJOBJLKL(PDGBGJBODJB.SwitchElementContext) as MFDFFBDCLOO;
	}

	public static void MGBABOEPEIH(FGICJGNGFLB EKKHGACDHMG)
	{
		EAHFCLCHNPL nFAPJNHNLKI = Singleton<NNIJOGMCHKA>.Instance.NFAPJNHNLKI;
		if (EKKHGACDHMG != null && EKKHGACDHMG.FEDNPAPIMFJ())
		{
			EKKHGACDHMG.GGMBBFPLMHH();
			nFAPJNHNLKI.NCPGNBPDFDE.get_Item(EKKHGACDHMG.IBAJPAAAHLK()).KGCAKNEOCGF(EKKHGACDHMG);
		}
	}

	public static FGICJGNGFLB CPHAJOBJLKL(PDGBGJBODJB PAPJDGEPNMB)
	{
		EAHFCLCHNPL nFAPJNHNLKI = Singleton<NNIJOGMCHKA>.Instance.NFAPJNHNLKI;
		if (nFAPJNHNLKI == null)
		{
			return null;
		}
		FGICJGNGFLB fGICJGNGFLB = null;
		if (!nFAPJNHNLKI.NCPGNBPDFDE.ContainsKey(PAPJDGEPNMB))
		{
			nFAPJNHNLKI.NCPGNBPDFDE.set_Item(PAPJDGEPNMB, new global::NKIIHPJNLHE<FGICJGNGFLB>());
		}
		if (nFAPJNHNLKI.NCPGNBPDFDE.get_Item(PAPJDGEPNMB).PLOJGEPEHHL > 0)
		{
			fGICJGNGFLB = nFAPJNHNLKI.NCPGNBPDFDE.get_Item(PAPJDGEPNMB).KMDEGGEEDPL();
			if (fGICJGNGFLB == null)
			{
				Debug.LogError("Unknown??" + PAPJDGEPNMB);
			}
		}
		else
		{
			switch (PAPJDGEPNMB)
			{
			case PDGBGJBODJB.ActionBinding:
				fGICJGNGFLB = new HIDInputActionBinding(NDLPBGGFIIO.HACJFDKDGEB.None);
				break;
			case PDGBGJBODJB.CanvasGroupCache:
				fGICJGNGFLB = new IGCLMODGCII();
				break;
			case PDGBGJBODJB.TransformNavigableItem:
				fGICJGNGFLB = new JDNNDBKCCHO();
				break;
			case PDGBGJBODJB.RichTextHrefSelectable:
				fGICJGNGFLB = new EMBNEFCNLFN();
				break;
			case PDGBGJBODJB.SwitchElementContext:
				fGICJGNGFLB = new MFDFFBDCLOO();
				break;
			case PDGBGJBODJB.RichTextHrefGroupSelectable:
				fGICJGNGFLB = new JLBAIFONCFO();
				break;
			case PDGBGJBODJB.SymbolTextGroupHrefSelectable:
				fGICJGNGFLB = new HIMLFDJAKHD();
				break;
			case PDGBGJBODJB.HashSet_NavigableGridBase:
				fGICJGNGFLB = new CHEGJBILHEL();
				break;
			case PDGBGJBODJB.HashSet_HIDInputActionBinding:
				fGICJGNGFLB = new CFGPNIGDMFP();
				break;
			case PDGBGJBODJB.AutoGridCore:
				fGICJGNGFLB = new DJMOMKMJGHG();
				break;
			case PDGBGJBODJB.GFButtonGroupGridCore:
				fGICJGNGFLB = new LLDNFEEACPD();
				break;
			case PDGBGJBODJB.RichTextGridCore:
				fGICJGNGFLB = new PEHBFJGEKAL();
				break;
			case PDGBGJBODJB.RichTextGroupGridCore:
				fGICJGNGFLB = new HKOANGAOOLE();
				break;
			case PDGBGJBODJB.ScrollListChildGridCore:
				fGICJGNGFLB = new FEACHEGDOPE();
				break;
			case PDGBGJBODJB.SuperChatGridCore:
				fGICJGNGFLB = new OHCKJAAEOLE();
				break;
			case PDGBGJBODJB.SuperGridCore:
				fGICJGNGFLB = new BLDMLMLCDJM();
				break;
			case PDGBGJBODJB.SymbolTextGridCore:
				fGICJGNGFLB = new FMMFBECCLHP();
				break;
			case PDGBGJBODJB.VirtualListExGridCore:
				fGICJGNGFLB = new GCMJMMECOGN();
				break;
			case PDGBGJBODJB.VirtualListGridCore:
				fGICJGNGFLB = new PKCMNFEOLNO();
				break;
			case PDGBGJBODJB.ComplexGridCore:
				fGICJGNGFLB = new KNFODIJGCOC();
				break;
			case PDGBGJBODJB.UIGamepadExtension:
				fGICJGNGFLB = new LIGPPKBKAII();
				break;
			}
			fGICJGNGFLB?.HAPEFBNPIIL();
		}
		fGICJGNGFLB.GGMBBFPLMHH();
		return fGICJGNGFLB;
	}

	public static T CPHAJOBJLKL<T>(PDGBGJBODJB PAPJDGEPNMB) where T : class, FGICJGNGFLB
	{
		return CPHAJOBJLKL(PAPJDGEPNMB) as T;
	}
}
