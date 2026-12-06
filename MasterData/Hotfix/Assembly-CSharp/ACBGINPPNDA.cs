using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ACBGINPPNDA : LAFHHMMEIFI
{
	public const int MKHCPMEKOBC = 3;

	private long JCLIANGLPBP;

	private List<MJHJCPICCOD> GLDNHPMNLLD = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Component MLFEFOEBGHP;

	private Component JANNAICKDJP;

	private Button MFOACPGPPMN;

	private RectTransform GDBADMBODGN;

	private RectTransform AMHIJDNANLG;

	private RectTransform EFBGLJOAAEH;

	private GFButton OGIFLEFHDFE;

	private GFButton AIPBNCDFPMP;

	private ScrollListChild JLBFFDBJBKG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC) && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			int iHCHOJFOAAJ = int.Parse(dataById.BIHHIMKLKGC);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(iHCHOJFOAAJ);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_RewardList");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<Component>("mScroll_Reward");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		GDBADMBODGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_All");
		AMHIJDNANLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Several");
		EFBGLJOAAEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Part");
		OGIFLEFHDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type");
		AIPBNCDFPMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Part");
		JLBFFDBJBKG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mList_Rewards");
	}

	private void BNOBNKBCHME(GameObject PJIBLJBPEAO)
	{
		GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JCLIANGLPBP), GNHHLMOFCEC.LIDIICAHPEO.RepalceableModel);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
	}

	private void CEMCKIJMNLN()
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JCLIANGLPBP);
		AMHIJDNANLG.KJKHOEOBEPE(dataById != null && dataById.EEFGDPDICBM == 2);
		EFBGLJOAAEH.KJKHOEOBEPE(dataById != null && dataById.JAIEIHPFGKG == 1 && Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById));
		if (OGIFLEFHDFE != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(OGIFLEFHDFE).onClick = HGKMLDJKHPG;
		}
		if (AIPBNCDFPMP != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(AIPBNCDFPMP).onClick = BNOBNKBCHME;
		}
	}

	public override void FALCDMCOLAO()
	{
		if (GLDNHPMNLLD == null)
		{
			return;
		}
		foreach (MJHJCPICCOD item in GLDNHPMNLLD)
		{
			item?.MHEEICBDOEE();
		}
		GLDNHPMNLLD.Clear();
	}

	private void OJCCDAKGFGH()
	{
		HELKEILIGGJ hELKEILIGGJ = new HELKEILIGGJ();
		hELKEILIGGJ.EGMMPPMFOHG = FNGJOOCFPDL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hELKEILIGGJ, checked((int code) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Not a type handle*/;
		}));
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OHFINPJHGHO();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		if (long.TryParse(dataById.OJFMFJLEDPN, out var result))
		{
			JCLIANGLPBP = result;
			CEMCKIJMNLN();
		}
		else
		{
			ODPJACLKNDN();
		}
		MBKJMCHIMMD();
	}

	private void HGKMLDJKHPG(GameObject PJIBLJBPEAO)
	{
		GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JCLIANGLPBP));
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
	}

	public ACBGINPPNDA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void ODPJACLKNDN()
	{
		AMHIJDNANLG.KJKHOEOBEPE(JLDANEKNAAH: false);
		GDBADMBODGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		EFBGLJOAAEH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void MBKJMCHIMMD()
	{
		uint num = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(FNGJOOCFPDL).BJHIGAPDGBP[0];
		IDHAOOPBNPL dataById = LKPKEOCIFAI.OBKMHBMKKKP.GetDataById(num);
		if (GLDNHPMNLLD == null)
		{
			GLDNHPMNLLD = new List<MJHJCPICCOD>();
		}
		foreach (MJHJCPICCOD item in GLDNHPMNLLD)
		{
			item?.MHEEICBDOEE();
		}
		GLDNHPMNLLD.Clear();
		Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var _, out var APEJLAGPNBJ);
		for (int i = 0; i < dataById.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
		{
			uint num2 = dataById.MJBEIBBKNIN.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = dataById.MJBEIBBKNIN.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(JLBFFDBJBKG.transform, OCGOGGDCOFE: true);
			GLDNHPMNLLD.Add(mJHJCPICCOD);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
			if (APEJLAGPNBJ == 0)
			{
				mJHJCPICCOD.AGBIEHDPONB(dataById2, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, OJCCDAKGFGH, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: false);
				mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: true);
			}
			else
			{
				mJHJCPICCOD.AGBIEHDPONB(dataById2, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: true);
				mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: false);
			}
		}
	}
}
