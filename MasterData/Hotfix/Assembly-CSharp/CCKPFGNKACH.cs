using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CCKPFGNKACH : LAFHHMMEIFI
{
	private enum OIDLPAHBNMB
	{
		None,
		CanReceive1,
		CanReceive2,
		Received1,
		Received2
	}

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private const string EAEMICJOLLF = "mica_h5_duo_bp_web_url";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private GFButton GHDMDAPFCCB;

	private RectTransform HFGHFMJGDEH;

	private RectTransform CHGOIJCENGM;

	private RectTransform DMPDIBNGDCG;

	private RectTransform PHBEKHJKJIF;

	private RectTransform BEEMBNCDDMP;

	private GFButton HAMEBBNPGCJ;

	private ScrollListChild FAALMOIFKAC;

	private void OKCIDFPCPOB(OIDLPAHBNMB DCNCKLOKFJM)
	{
		BHFEBIIJJEC dataById = LKPKEOCIFAI.MJKAHKIKDGI.GetDataById(FNGJOOCFPDL);
		MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
		JHDGFPINPLC.Add(mJHJCPICCOD);
		foreach (KeyValuePair<uint, uint> item in dataById.AGIAEBKPEIM)
		{
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ, (int)item.Value);
			mJHJCPICCOD.FJMNGEOGJKF(DCNCKLOKFJM == OIDLPAHBNMB.Received1 || DCNCKLOKFJM == OIDLPAHBNMB.Received2);
			mJHJCPICCOD.LIECKMJFODD(DCNCKLOKFJM == OIDLPAHBNMB.CanReceive1 || DCNCKLOKFJM == OIDLPAHBNMB.CanReceive2);
			if (DCNCKLOKFJM == OIDLPAHBNMB.CanReceive1 || DCNCKLOKFJM == OIDLPAHBNMB.CanReceive2)
			{
				mJHJCPICCOD.PPCLPDHBEPJ(KFBHCFFBMMG);
			}
		}
		MJHJCPICCOD mJHJCPICCOD2 = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
		JHDGFPINPLC.Add(mJHJCPICCOD2);
		foreach (KeyValuePair<uint, uint> item2 in dataById.AGIAEBKPEIM)
		{
			OIJFLKHENML oEDJAIAEONJ2 = HOMJKCMHFCE.OMFPOKKFHHO(item2.Key);
			mJHJCPICCOD2.GIPDDBFAEND(oEDJAIAEONJ2, (int)item2.Value);
			mJHJCPICCOD2.FJMNGEOGJKF(DCNCKLOKFJM == OIDLPAHBNMB.Received2);
			mJHJCPICCOD2.LIECKMJFODD(DCNCKLOKFJM == OIDLPAHBNMB.CanReceive2);
			if (DCNCKLOKFJM == OIDLPAHBNMB.CanReceive2)
			{
				mJHJCPICCOD2.PPCLPDHBEPJ(KFBHCFFBMMG);
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void HIHIEKLAHEC()
	{
		Singleton<AGGGDPHMFMI>.Instance.MCHJIMPCOEK.OFCHBADIANN = HPGFGHDACOG.CENILLOGPNH.ADNBEAJHJLO.Got;
		PPLLHILLAJP();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42301u, PLNHOBGDKMK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42303u, JPOHPGGCLLI);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void KFBHCFFBMMG(MJHJCPICCOD BPNAMLNEDMJ)
	{
		Singleton<AGGGDPHMFMI>.Instance.ODEHIGGPCFF(FNGJOOCFPDL, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					Singleton<AGGGDPHMFMI>.Instance.MCHJIMPCOEK.OFCHBADIANN = HPGFGHDACOG.CENILLOGPNH.ADNBEAJHJLO.Got;
					PPLLHILLAJP();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void JHKHFNDLGGP(GameObject PJIBLJBPEAO)
	{
		string platformUrl = ClientConfig.GetPlatformUrl("mica_h5_duo_bp_web_url");
		if (platformUrl == null)
		{
			ClientConfig.TryRequireOssResUrl();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			return;
		}
		OIIOOCMHDAO.AMFGFCBLEDG(11u, FNGJOOCFPDL);
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
	}

	public CCKPFGNKACH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		Singleton<MessageSystemEx>.Instance.AddListener(42301u, PLNHOBGDKMK);
		Singleton<MessageSystemEx>.Instance.AddListener(42303u, JPOHPGGCLLI);
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		HFGHFMJGDEH.transform.localPosition = Vector3.zero;
	}

	private void JJKOFCLBIHM()
	{
		bool flag = Singleton<AGGGDPHMFMI>.Instance.FFAKDLIJIMO;
		bool flag2 = Singleton<AGGGDPHMFMI>.Instance.JBNOKKLAKGD;
		DMPDIBNGDCG.KJKHOEOBEPE(flag);
		CHGOIJCENGM.KJKHOEOBEPE(!flag);
		BEEMBNCDDMP.KJKHOEOBEPE(flag2);
		PHBEKHJKJIF.KJKHOEOBEPE(!flag2);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void HMHABBIGMCM(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29101))
		{
			return;
		}
		if (!Singleton<AFAFONNFOPA>.Instance.LKGHDPDFPGJ())
		{
			GHNBFGMBPMD.MEHAAEBGLAJ(113047);
			return;
		}
		Singleton<AFAFONNFOPA>.Instance.JHNLMAPOJPH((int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<AFAFONNFOPA>.Instance.HAIOFEPBHKH();
			}
		});
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		HNPDKPBBNJF.FPNPPHIPMGF(GHDMDAPFCCB.transform.parent, iNCOCGJCMFI != INCOCGJCMFI.AdvanceOne && iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo);
		MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = HMHABBIGMCM;
		MHCKECCEIAH.DCCGIKDBLPO(HAMEBBNPGCJ).onClick = JHKHFNDLGGP;
		OIDLPAHBNMB dCNCKLOKFJM = OIDLPAHBNMB.None;
		if (Singleton<AGGGDPHMFMI>.Instance.MCHJIMPCOEK != null)
		{
			HPGFGHDACOG mCHJIMPCOEK = Singleton<AGGGDPHMFMI>.Instance.MCHJIMPCOEK;
			if (mCHJIMPCOEK.OFCHBADIANN == HPGFGHDACOG.CENILLOGPNH.ADNBEAJHJLO.Got)
			{
				if (mCHJIMPCOEK.CBLHHMLLKCE == HPGFGHDACOG.CENILLOGPNH.JBGEKJBDPAJ.Normal)
				{
					dCNCKLOKFJM = OIDLPAHBNMB.Received1;
				}
				else if (mCHJIMPCOEK.CBLHHMLLKCE == HPGFGHDACOG.CENILLOGPNH.JBGEKJBDPAJ.Extra)
				{
					dCNCKLOKFJM = OIDLPAHBNMB.Received2;
				}
			}
			else if (mCHJIMPCOEK.OFCHBADIANN == HPGFGHDACOG.CENILLOGPNH.ADNBEAJHJLO.None)
			{
				if (mCHJIMPCOEK.CBLHHMLLKCE == HPGFGHDACOG.CENILLOGPNH.JBGEKJBDPAJ.Normal)
				{
					dCNCKLOKFJM = OIDLPAHBNMB.CanReceive1;
				}
				else if (mCHJIMPCOEK.CBLHHMLLKCE == HPGFGHDACOG.CENILLOGPNH.JBGEKJBDPAJ.Extra)
				{
					dCNCKLOKFJM = OIDLPAHBNMB.CanReceive2;
				}
			}
		}
		FFOIIHJFIBC();
		OKCIDFPCPOB(dCNCKLOKFJM);
		JJKOFCLBIHM();
	}

	private void PLNHOBGDKMK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PPLLHILLAJP();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
		Singleton<AGGGDPHMFMI>.Instance.PKLFJJDGHPC(FNGJOOCFPDL);
		Singleton<AGGGDPHMFMI>.Instance.NNJMKEEIBMA(HIJEFPEKGKG: true);
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CHGOIJCENGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnFinish_Friend");
		DMPDIBNGDCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished_Friend");
		PHBEKHJKJIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnFinish_Buy");
		BEEMBNCDDMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished_Buy");
		HAMEBBNPGCJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Team");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	private void JPOHPGGCLLI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JJKOFCLBIHM();
	}

	[CompilerGenerated]
	private void NCMGNABPHCP(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				Singleton<AGGGDPHMFMI>.Instance.MCHJIMPCOEK.OFCHBADIANN = HPGFGHDACOG.CENILLOGPNH.ADNBEAJHJLO.Got;
				PPLLHILLAJP();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PPLLHILLAJP();
		Singleton<AGGGDPHMFMI>.Instance.NNJMKEEIBMA(HIJEFPEKGKG: true);
	}
}
