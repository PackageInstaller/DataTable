using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHPEGFKDONB
{
	[CompilerGenerated]
	private sealed class LINGFICPFAB
	{
		public int i1;

		public KHPEGFKDONB _003C_003E4__this;

		public LINGFICPFAB()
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

		internal void BKCCEEPOPLL(GameObject go)
		{
			_003C_003E4__this.MLENGMIAAJN(i1);
		}
	}

	private LOJAADGAMAF DOOKDDOEPED;

	private IFHGDIKDEGJ LFEJAICLDNI;

	private List<PLJKGHBCCNC> HDBJFBIFAFI = new List<PLJKGHBCCNC>();

	private List<ALDMODNHLAJ> IACCBHBNPOA = new List<ALDMODNHLAJ>();

	private List<uint> BPNCCMPJLBK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text BENCIODCELI;

	private Button BEFALNFCLDM;

	private Button FIHEPHAHMNG;

	private Button HCNPONHMCOI;

	private Button PBDMPGAILNC;

	private Button HNDHOOEGFJC;

	private Button EDPOCMKHKAK;

	private Button FMCEAEFPBJB;

	private Button BEIOKIIILEA;

	private Button GAAPHNDJLLE;

	private Button MCPHPGBBMGB;

	private Button FPMOJAFAOBM;

	private Button EEJNJBPHJKE;

	private Button HAAHKLPLLFM;

	private Button EGHIDPHBJFA;

	public void PKBKGFGNFBL(LOJAADGAMAF DOOKDDOEPED, IFHGDIKDEGJ LFEJAICLDNI)
	{
		this.DOOKDDOEPED = DOOKDDOEPED;
		BPNCCMPJLBK = Singleton<GAIMAAJAEGN>.Instance.PMOKKLEKJKH();
		this.LFEJAICLDNI = LFEJAICLDNI;
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(LFEJAICLDNI.LOFOELMBDBM);
		BENCIODCELI.text = JPKBLHJDOAI.MEKONCAOKFG(LFEJAICLDNI.CKDEHPPKOEB);
		foreach (uint item in LKPKEOCIFAI.DECDAEHLEBB.GetDataById(LFEJAICLDNI.KGGMGNODPBD).BJHIGAPDGBP)
		{
			PLJKGHBCCNC dataById = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(item);
			HDBJFBIFAFI.Add(dataById);
		}
		DAOBIIBOCAN();
	}

	private void DAOBIIBOCAN()
	{
		for (int i = 0; i < IACCBHBNPOA.Count; i++)
		{
			ALDMODNHLAJ aLDMODNHLAJ = IACCBHBNPOA.get_Item(i);
			if (i < HDBJFBIFAFI.Count)
			{
				aLDMODNHLAJ.PKBKGFGNFBL(this, HDBJFBIFAFI.get_Item(i).IHCHOJFOAAJ, DOOKDDOEPED.HODCKBLKPNL.PJGLDKEOBNI);
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public bool CHLCBMGIDNK(uint NAJIIMOICOE)
	{
		return BPNCCMPJLBK.Contains(NAJIIMOICOE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		BEFALNFCLDM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel1");
		FIHEPHAHMNG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel2");
		HCNPONHMCOI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel3");
		PBDMPGAILNC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel4");
		HNDHOOEGFJC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel5");
		EDPOCMKHKAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel6");
		FMCEAEFPBJB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel7");
		BEIOKIIILEA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel8");
		GAAPHNDJLLE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel9");
		MCPHPGBBMGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel10");
		FPMOJAFAOBM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel11");
		EEJNJBPHJKE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel12");
		HAAHKLPLLFM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel13");
		EGHIDPHBJFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevel14");
	}

	public KHPEGFKDONB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IACCBHBNPOA.Add(new ALDMODNHLAJ(BEFALNFCLDM.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(FIHEPHAHMNG.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(HCNPONHMCOI.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(PBDMPGAILNC.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(HNDHOOEGFJC.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(EDPOCMKHKAK.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(FMCEAEFPBJB.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(BEIOKIIILEA.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(GAAPHNDJLLE.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(MCPHPGBBMGB.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(FPMOJAFAOBM.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(EEJNJBPHJKE.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(HAAHKLPLLFM.transform));
		IACCBHBNPOA.Add(new ALDMODNHLAJ(EGHIDPHBJFA.transform));
		for (int i = 0; i < IACCBHBNPOA.Count; i++)
		{
			LINGFICPFAB CS_0024_003C_003E8__locals4 = new LINGFICPFAB();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.i1 = i;
			ButtonEventTriggerListener.GMBACJEEACH(IACCBHBNPOA.get_Item(i).MJLBLFMILPK()).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.MLENGMIAAJN(CS_0024_003C_003E8__locals4.i1);
			};
		}
	}

	private void MLENGMIAAJN(int EGFHHKANAJM)
	{
		if (EGFHHKANAJM >= IACCBHBNPOA.Count)
		{
			return;
		}
		ALDMODNHLAJ aLDMODNHLAJ = IACCBHBNPOA.get_Item(EGFHHKANAJM);
		if (!aLDMODNHLAJ.AEMBKGEGPNE || !aLDMODNHLAJ.KPEGDNEHICJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL(aLDMODNHLAJ.DOENJMFOPIF);
			return;
		}
		uint nAJIIMOICOE = aLDMODNHLAJ.NAJIIMOICOE;
		KIBKCPAOLHM.EGHPFMHBCLN lCHDHKPOFMB = new KIBKCPAOLHM.EGHPFMHBCLN(EGFHHKANAJM, nAJIIMOICOE, LFEJAICLDNI.IHCHOJFOAAJ);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMotorcycleLevelInfoDialog, lCHDHKPOFMB);
		if (!BPNCCMPJLBK.Contains(nAJIIMOICOE))
		{
			BPNCCMPJLBK.Add(nAJIIMOICOE);
		}
		Singleton<GAIMAAJAEGN>.Instance.LEBPGINMLOI(BPNCCMPJLBK);
		DAOBIIBOCAN();
		DOOKDDOEPED.OCNFPDPBFMF();
	}
}
