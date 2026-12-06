using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCACOPNKDPP
{
	private List<FJPHCKPFODG> EMHPIACPDMK = new List<FJPHCKPFODG>();

	private PJAGBMJKEME IEHJGDFOIFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image IIFOGNJODMD;

	private Text DCLHIBHKHKB;

	private ScrollListChild IGDNMLNCEGL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IGDNMLNCEGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SkillDes");
	}

	public GCACOPNKDPP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void IPPHGLHMOEI(PJAGBMJKEME OAFCNJEKLJM)
	{
		IEHJGDFOIFB = OAFCNJEKLJM;
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(IEHJGDFOIFB.HMLOCELPAKD);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(dataById.AALAACBPIGA)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		List<uint> list = ((IEnumerable<uint>)repeatedField).OrderBy((Func<uint, uint>)((uint o) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			int num3 = 5;
			/*OpCode not supported: DebugBreak*/;
			if ((int)/*Error near IL_0005: Stack underflow*/ >= num3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		})).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			if (num >= EMHPIACPDMK.Count)
			{
				FJPHCKPFODG item = new FJPHCKPFODG(IGDNMLNCEGL.GHHMGPGKEBD());
				EMHPIACPDMK.Add(item);
			}
			EMHPIACPDMK.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: true);
			EMHPIACPDMK.get_Item(num).PKBKGFGNFBL(list.get_Item(num), IEHJGDFOIFB);
			BGEEAGJOFJG dataById2 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(list.get_Item(num));
			if (dataById2.GMKDHNNCNDB == IEHJGDFOIFB.GONIKGJDNIG)
			{
				GCBPHKHPKBE dataById3 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(dataById2.KLIKBGJAFLB);
				IIFOGNJODMD.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById3.HJANMMINPGN);
				DCLHIBHKHKB.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
			}
		}
		for (int num2 = list.Count; num2 < EMHPIACPDMK.Count; num2++)
		{
			EMHPIACPDMK.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
