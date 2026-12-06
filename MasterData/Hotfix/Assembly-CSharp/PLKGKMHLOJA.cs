using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLKGKMHLOJA
{
	private EKPINDPCIKI JNHABAECFAC;

	private AJOLHIHCOCD JKBOLIKCKMF;

	private List<MJHJCPICCOD> PJLFIDAFHLB = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KOAOKFEEHHA;

	private Image KNGEOLAIADA;

	private RectTransform CAFNCFCJCMD;

	private Text OLNINAMODGP;

	private Text PDBODOOLDOD;

	private RectTransform KJLEGJJEJCA;

	private Button LEJLEMFPKBI;

	public void PKBKGFGNFBL(EKPINDPCIKI LJJJGPNONDB, AJOLHIHCOCD DODLGENGAAL)
	{
		JNHABAECFAC = LJJJGPNONDB;
		JKBOLIKCKMF = DODLGENGAAL;
		KNGEOLAIADA.sprite = APCFNMEIDEM.FLBLCJAKKCJ("Img_SimCombatTutorialReward_" + JNHABAECFAC.BJHIGAPDGBP.ToString("D2"));
		PDBODOOLDOD.text = HOMJKCMHFCE.OEFJKLGKDEC(103402);
		LLEADHBMBMB();
		GIADJNADKKK();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OIPCDCPPBIO()
	{
	}

	public PLKGKMHLOJA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void GIADJNADKKK()
	{
		OLNINAMODGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		CAFNCFCJCMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		KJLEGJJEJCA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (JKBOLIKCKMF.EDLALKJILIH)
		{
			CAFNCFCJCMD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (JKBOLIKCKMF.NCJGGAEGIEC)
		{
			KJLEGJJEJCA.KJKHOEOBEPE(JLDANEKNAAH: true);
			LEJLEMFPKBI.onClick.AddListener(AAKKCGHAPFI);
		}
		else
		{
			OLNINAMODGP.KJKHOEOBEPE(JLDANEKNAAH: true);
			OLNINAMODGP.text = HOMJKCMHFCE.OEFJKLGKDEC(103408);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		CAFNCFCJCMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgComplete");
		OLNINAMODGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_TextNone");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		KJLEGJJEJCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Btn");
		LEJLEMFPKBI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Btn");
	}

	private void LLEADHBMBMB()
	{
		foreach (KeyValuePair<uint, uint> item in JNHABAECFAC.JLMBMBFEDOJ)
		{
			uint key = item.Key;
			int value = (int)item.Value;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KOAOKFEEHHA.transform, OCGOGGDCOFE: true);
			PJLFIDAFHLB.Add(mJHJCPICCOD);
			Action gLJMANKBFFB = null;
			mJHJCPICCOD.AGBIEHDPONB(dataById, value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, gLJMANKBFFB, LOJFBLFMMMJ: true, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEHACFHOMIH(JKBOLIKCKMF.EDLALKJILIH);
		}
	}

	public void MHEEICBDOEE()
	{
		PJLFIDAFHLB.Clear();
		if (!IIOABMACGMK.EJPJFEAICKE())
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CINGBNDIAGE()
	{
		foreach (MJHJCPICCOD item in PJLFIDAFHLB)
		{
			item.OEHACFHOMIH(CEBFNMDHFAA: true);
		}
		GIADJNADKKK();
	}

	private void AAKKCGHAPFI()
	{
		if (!JKBOLIKCKMF.NCJGGAEGIEC || JKBOLIKCKMF.EDLALKJILIH || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		foreach (KeyValuePair<uint, uint> item in JNHABAECFAC.JLMBMBFEDOJ)
		{
			int key = (int)item.Key;
			int value = (int)item.Value;
			if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO(key, value))
			{
				return;
			}
		}
		Singleton<KILGDGPEMBF>.Instance.IHAJKGHCJOL(JKBOLIKCKMF.BJHIGAPDGBP, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO.PDGJBGCPCDD())
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(OIPCDCPPBIO, CINGBNDIAGE);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
			}
		});
	}

	[CompilerGenerated]
	private void INJMFNPCPDD(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(OIPCDCPPBIO, CINGBNDIAGE);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
		}
	}
}
