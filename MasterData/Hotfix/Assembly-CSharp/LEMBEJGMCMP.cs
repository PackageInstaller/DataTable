using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LEMBEJGMCMP : global::IEHFMHJIOKH<BAENDFGEOBE>
{
	private Text MDPHBEDHNFI;

	private Text HKBFFCPCLEB;

	private Text ODBKPPCJABF;

	private ScrollListChild KOAOKFEEHHA;

	private IHBNPFJGMGN LMANJJDFNHP;

	private MJHJCPICCOD GEOKMPFJKPN;

	public void OKNNKCNEFCA(bool KGLHBNLBMMA)
	{
		LMANJJDFNHP.OKNNKCNEFCA(KGLHBNLBMMA);
	}

	protected override void IBFLLHDMMKE()
	{
		GEOKMPFJKPN.MHEEICBDOEE();
	}

	public void BPLDFJKIHIP(bool KGLHBNLBMMA)
	{
		LMANJJDFNHP.BPLDFJKIHIP(KGLHBNLBMMA);
	}

	public void BKLNOBHICGJ(Action OKGKBFHAJIE, Action GCJPMPHCKAN)
	{
		LMANJJDFNHP.EDPDJGIADKN(OKGKBFHAJIE);
		LMANJJDFNHP.GKBIDJLDNNP(GCJPMPHCKAN);
	}

	public LEMBEJGMCMP(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
		HKBFFCPCLEB = componentInChildren.GMBACJEEACH<Text>("mText_Detail");
		ODBKPPCJABF = componentInChildren.GMBACJEEACH<Text>("mText_Tips");
		KOAOKFEEHHA = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		RectTransform iIHMKDNGOAA = componentInChildren.GMBACJEEACH<RectTransform>("mObj_GrpViewSwitch");
		LMANJJDFNHP = new IHBNPFJGMGN(iIHMKDNGOAA);
		KOAOKFEEHHA.PNIJEOPHBEE();
		Transform iIHMKDNGOAA2 = KOAOKFEEHHA.JBJILGPFMHJ();
		GEOKMPFJKPN = new MJHJCPICCOD(iIHMKDNGOAA2);
	}

	public override void OOBMAFNFHCM()
	{
		if (JPCDKDEOKMG == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in JPCDKDEOKMG.OHDGDCALNGB)
		{
			uint key = item.Key;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			if (dataById == null)
			{
				break;
			}
			ECMAIKAJMOI eCMAIKAJMOI = IKNJDCOHGPN.GMBACJEEACH().DBLDNHLFAPJ(JPCDKDEOKMG.IHCHOJFOAAJ);
			MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			Color color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
			MDPHBEDHNFI.color = color;
			HKBFFCPCLEB.text = dataById.BDMPMGPJDOH.EFBNCCHMFCE;
			string text = null;
			switch (eCMAIKAJMOI)
			{
			case ECMAIKAJMOI.NotComplete:
				text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381125), JPCDKDEOKMG.JJDBINEHHEK);
				break;
			case ECMAIKAJMOI.CanReceive:
				text = HOMJKCMHFCE.OEFJKLGKDEC(381126);
				break;
			case ECMAIKAJMOI.Received:
				text = HOMJKCMHFCE.OEFJKLGKDEC(381117);
				break;
			}
			ODBKPPCJABF.text = text;
			GEOKMPFJKPN.OEFDOBHINHI(key, (int)item.Value, 0L);
			GEOKMPFJKPN.FJMNGEOGJKF(eCMAIKAJMOI == ECMAIKAJMOI.Received);
		}
	}
}
