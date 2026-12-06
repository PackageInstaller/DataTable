using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKANDNDBLEI
{
	private Action<int, OJCKAPJJMJO> AAGGPDNEFEN;

	private int GBFDGLCHEBG;

	private OJCKAPJJMJO AOCNKHIMABL;

	private List<MJHJCPICCOD> HKHDFAGOPLN = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild ECGBDKGILCI;

	private RectTransform HDNOCBKKKCH;

	private GFButton DIPMBCDIKNC;

	public JKANDNDBLEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(DIPMBCDIKNC).onClick = FKKHFNPNKLA;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, OJCKAPJJMJO ILIEJECHCID, Action<int, OJCKAPJJMJO> PGBMBKHNDAC)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		AOCNKHIMABL = ILIEJECHCID;
		AAGGPDNEFEN = PGBMBKHNDAC;
		ALECGJNLLNK.text = AOCNKHIMABL.KDJGOMNJJDG.ToString();
		GDANBLNFMNO gDANBLNFMNO = Singleton<BNBBMLJDNKF>.Instance.DGDGFEGHLPG(AOCNKHIMABL);
		Dictionary<uint, uint> dictionary = ILIEJECHCID.AGIAEBKPEIM.OrderBy((KeyValuePair<uint, uint> kv) => kv.Key).ToDictionary((KeyValuePair<uint, uint> kv) => kv.Key, (KeyValuePair<uint, uint> kv) => kv.Value);
		for (int num = 0; num < HKHDFAGOPLN.Count; num++)
		{
			HKHDFAGOPLN.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		int num2 = 0;
		foreach (KeyValuePair<uint, uint> item2 in dictionary)
		{
			if (num2 >= HKHDFAGOPLN.Count)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(ECGBDKGILCI.GHHMGPGKEBD());
				HKHDFAGOPLN.Add(item);
			}
			HKHDFAGOPLN.get_Item(num2).OEFDOBHINHI(item2.Key, (int)item2.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: true);
			HKHDFAGOPLN.get_Item(num2).FPNPPHIPMGF(JMIBAFKJDJF: true);
			HKHDFAGOPLN.get_Item(num2).FJMNGEOGJKF(gDANBLNFMNO == GDANBLNFMNO.Received);
			if (gDANBLNFMNO == GDANBLNFMNO.CanReceive)
			{
				HKHDFAGOPLN.get_Item(num2).PPCLPDHBEPJ((MJHJCPICCOD BPNAMLNEDMJ) =>
				{
					FKKHFNPNKLA(null);
				});
			}
			num2++;
		}
		HDNOCBKKKCH.KJKHOEOBEPE(gDANBLNFMNO == GDANBLNFMNO.CanReceive);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ECGBDKGILCI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Item");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DIPMBCDIKNC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyCleanlinessVitalityListItem");
	}

	[CompilerGenerated]
	private void NBHJJFJFBIB(MJHJCPICCOD BPNAMLNEDMJ)
	{
		FKKHFNPNKLA(null);
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		AAGGPDNEFEN?.Invoke(GBFDGLCHEBG, AOCNKHIMABL);
	}
}
