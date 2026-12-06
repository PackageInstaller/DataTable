using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPHOLPOJJFM
{
	private uint IHCHOJFOAAJ;

	private List<MJHJCPICCOD> OEBGDILGMMH = new List<MJHJCPICCOD>();

	private Action<uint> LBIHAHBLBAJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text ALECGJNLLNK;

	private Text EGGFMCMCMOK;

	private Button NMLEDDFACCG;

	private Button NIBLGLHHJDN;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform GMJGMENDLDL;

	private RectTransform KKMMGECEJFO;

	private Image EOAAGAGMPAC;

	public void FMLOJIJGJJI()
	{
		KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: false);
		GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: false);
		NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: false);
		NIBLGLHHJDN.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, IHCHOJFOAAJ);
		if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, IHCHOJFOAAJ))
		{
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (flag)
		{
			NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void IMDFBOMDFPI(Action<uint> JJKNCOLEFOO)
	{
		LBIHAHBLBAJ = JJKNCOLEFOO;
	}

	private string IMJFABCIOOI(uint IDAHIFJIBNO, uint JDDJFLGAFHK)
	{
		if (IDAHIFJIBNO >= JDDJFLGAFHK)
		{
			IDAHIFJIBNO = JDDJFLGAFHK;
			return $"<color=#d67849>{IDAHIFJIBNO}/{JDDJFLGAFHK}</color>";
		}
		return $"<color=#d67849>{IDAHIFJIBNO}</color>/<color=#5C4940>{JDDJFLGAFHK}</color>";
	}

	public void MHEEICBDOEE()
	{
	}

	public MPHOLPOJJFM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = IHFNCJFDNOJ;
	}

	private void IHFNCJFDNOJ(GameObject ILBHDFODPJI)
	{
		LBIHAHBLBAJ?.Invoke(IHCHOJFOAAJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		NIBLGLHHJDN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoOn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KKMMGECEJFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
		EOAAGAGMPAC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Progress");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		this.IHCHOJFOAAJ = IHCHOJFOAAJ;
		OOCKBIMPEMO dataById = LKPKEOCIFAI.BLINLKLMOBJ.GetDataById(IHCHOJFOAAJ);
		ACHMCPDFFNM.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		EGGFMCMCMOK.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, dataById.IHCHOJFOAAJ);
		uint num2 = dataById.HBKAGACFDJP;
		ALECGJNLLNK.text = IMJFABCIOOI(num, num2);
		EOAAGAGMPAC.fillAmount = (float)num / (float)num2;
		foreach (MJHJCPICCOD item in OEBGDILGMMH)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		int num3 = 0;
		foreach (KeyValuePair<uint, uint> item2 in dataById.EMPMEEGDDMO)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (num3 < OEBGDILGMMH.Count)
			{
				mJHJCPICCOD = OEBGDILGMMH.get_Item(num3);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD().GetComponent<RectTransform>());
				OEBGDILGMMH.Add(mJHJCPICCOD);
			}
			uint key = item2.Key;
			uint value = item2.Value;
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.AGBIEHDPONB(dataById2, (int)value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			num3++;
		}
	}
}
