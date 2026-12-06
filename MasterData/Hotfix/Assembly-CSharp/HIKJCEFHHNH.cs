using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HIKJCEFHHNH
{
	private class ODBLMILMCDK
	{
		private Transform MEHMCAHFOKB;

		private Text CCLNEGHMPOF;

		private Text ENAKGLKIOLA;

		private Text GANGLENLCIJ;

		private CMNMBFLLOEL DNCKBKMADAG;

		public void BNMIMODLHDJ(bool GJNONNLBMBE = false)
		{
			FPNPPHIPMGF(IDJOLHPECMD: false, GJNONNLBMBE);
		}

		public ODBLMILMCDK(GameObject JKJAHFAKHKB, Transform NMAAHBADPEI)
		{
			MEHMCAHFOKB = Object.Instantiate(JKJAHFAKHKB, NMAAHBADPEI, worldPositionStays: false).transform;
			LuaBindingNew component = MEHMCAHFOKB.GetComponent<LuaBindingNew>();
			CCLNEGHMPOF = component.GMBACJEEACH<Text>("mText_Name");
			ENAKGLKIOLA = component.GMBACJEEACH<Text>("mText_Des");
			GANGLENLCIJ = component.GMBACJEEACH<Text>("mText_Type");
			MEHMCAHFOKB.gameObject.SetActive(value: false);
		}

		public void FPNPPHIPMGF(bool IDJOLHPECMD, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
		{
			if (DNCKBKMADAG == null)
			{
				DNCKBKMADAG = new CMNMBFLLOEL(MEHMCAHFOKB.gameObject, BNNFHJFCMOF: false);
			}
			if (IDJOLHPECMD)
			{
				DNCKBKMADAG.FJCKNDEFDKB(HFHBKAIPEHN);
			}
			else
			{
				DNCKBKMADAG.AKPGFBCHOBE(GJNONNLBMBE);
			}
		}

		public void FJCKNDEFDKB(BALGKLDJEIK AKPAGLOPLFL, bool HFHBKAIPEHN = true)
		{
			if (AKPAGLOPLFL != null)
			{
				FPNPPHIPMGF(IDJOLHPECMD: true, GJNONNLBMBE: false, HFHBKAIPEHN);
				HFJGCOAAHHK hFJGCOAAHHK = AKPAGLOPLFL.HNOBDDMAMNP;
				CCLNEGHMPOF.text = JPKBLHJDOAI.MEKONCAOKFG(hFJGCOAAHHK.MOLMKCBPIAH);
				ENAKGLKIOLA.text = JPKBLHJDOAI.MEKONCAOKFG(hFJGCOAAHHK.PAKFMFAOPBL);
				GANGLENLCIJ.text = MODEFEMEHIF.CGBACGMANAP;
			}
		}
	}

	private List<ODBLMILMCDK> FKOLEPHDBKA;

	private GameObject PGDBDHFKPMC;

	private Transform LCKDCMCAAKE;

	private List<BALGKLDJEIK> NAGACCNPGJB;

	private List<BALGKLDJEIK> MPNAGIOKFKC;

	public void HHCFHJJGPMA(bool JMIBAFKJDJF, NCNLJOAEJGK AHPBDLGGLLM, ref bool IDJOLHPECMD, bool FKHACDIJPEH = true)
	{
		foreach (ODBLMILMCDK item in FKOLEPHDBKA)
		{
			item.BNMIMODLHDJ();
		}
		IDJOLHPECMD = false;
		if (!JMIBAFKJDJF)
		{
			return;
		}
		MPNAGIOKFKC.Clear();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.CBALHGAKCHN(AHPBDLGGLLM, NAGACCNPGJB);
		foreach (BALGKLDJEIK item2 in NAGACCNPGJB)
		{
			HFJGCOAAHHK hFJGCOAAHHK = item2.HNOBDDMAMNP;
			if (!item2.LADOMFNPHAO && !hFJGCOAAHHK.ABNKINHJJGO && hFJGCOAAHHK.PAKFMFAOPBL != null && !string.IsNullOrEmpty(hFJGCOAAHHK.PAKFMFAOPBL.EFBNCCHMFCE))
			{
				MPNAGIOKFKC.Add(item2);
			}
		}
		int count = MPNAGIOKFKC.Count;
		int count2 = FKOLEPHDBKA.Count;
		IDJOLHPECMD = count > 0;
		for (int i = 0; i < count2 && i < count; i++)
		{
			BALGKLDJEIK aKPAGLOPLFL = MPNAGIOKFKC.get_Item(i);
			FKOLEPHDBKA.get_Item(i).FJCKNDEFDKB(aKPAGLOPLFL, FKHACDIJPEH);
		}
		int num = count - count2;
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				ODBLMILMCDK oDBLMILMCDK = new ODBLMILMCDK(PGDBDHFKPMC, LCKDCMCAAKE);
				FKOLEPHDBKA.Add(oDBLMILMCDK);
				BALGKLDJEIK aKPAGLOPLFL2 = MPNAGIOKFKC.get_Item(count2 + j);
				oDBLMILMCDK.FJCKNDEFDKB(aKPAGLOPLFL2, FKHACDIJPEH);
			}
		}
	}

	public void FPNPPHIPMGF(bool IDJOLHPECMD, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
	{
		foreach (ODBLMILMCDK item in FKOLEPHDBKA)
		{
			item.FPNPPHIPMGF(IDJOLHPECMD, GJNONNLBMBE, HFHBKAIPEHN);
		}
	}

	public HIKJCEFHHNH(GameObject KDHJIKGODKG, Transform HPJNLNJFDIB)
	{
		FKOLEPHDBKA = new List<ODBLMILMCDK>();
		PGDBDHFKPMC = KDHJIKGODKG;
		LCKDCMCAAKE = HPJNLNJFDIB;
		NAGACCNPGJB = new List<BALGKLDJEIK>();
		MPNAGIOKFKC = new List<BALGKLDJEIK>();
	}
}
