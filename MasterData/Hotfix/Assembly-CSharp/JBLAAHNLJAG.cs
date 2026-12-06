using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBLAAHNLJAG
{
	[CompilerGenerated]
	private sealed class ENIGFEFHMLP
	{
		public RolePublicCmdData mRolePublicCmdData;

		public ENIGFEFHMLP()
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

		internal void EGDIDABKFCE(int ret)
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					mRolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(mRolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		}
	}

	private Action<int, Vector3> CLBLKEGJNCF;

	private int GBFDGLCHEBG;

	private FAKAOGGEFPN GJIOOKEJNPF;

	private JKEGHMGGLNJ IMGCJBJNGAB;

	private OLDEEANKNNL CFGGIEKCLAJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KHGHOLHKKCM;

	private Text GAPBBEOBNKF;

	private Text KGMMMCNIDNE;

	private Text CDPGIPFGCHG;

	private Text ODGBPCPCDID;

	private Text NKLHFAHFMMM;

	private Text CDLDCABKMDI;

	private Text AEAEMNGPIFA;

	private GFButton DAOFINHLLOH;

	private ScrollListChild NPOKMAKLLFI;

	private RectTransform FDKLLBNHGPN;

	private RectTransform FNDMHFBBDAB;

	private RectTransform IONBEMBKNIF;

	private RectTransform HKOEKOBNHKI;

	private RectTransform OKLDBLBAHGG;

	private RectTransform HJKKPDLPMOH;

	private RectTransform DLABECIBKKA;

	private RectTransform MKGKOFGBIHF;

	private Image GICNEIJBONM;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, KFJCEKBMONE LCMOKGNKCFN)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(LCMOKGNKCFN.JBGLLFEKJMH);
		if (fAKAOGGEFPN != null)
		{
			GJIOOKEJNPF = fAKAOGGEFPN;
			IMGCJBJNGAB = LCMOKGNKCFN.JBGLLFEKJMH.ILFMAOACBAK;
			if (CFGGIEKCLAJ == null)
			{
				CFGGIEKCLAJ = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
			}
			CFGGIEKCLAJ.PKBKGFGNFBL(fAKAOGGEFPN);
			CFGGIEKCLAJ.NHICJPKDHFC(CLPBAHLDDKC);
			KHGHOLHKKCM.text = fAKAOGGEFPN.MOLMKCBPIAH;
			GAPBBEOBNKF.text = "Lv." + fAKAOGGEFPN.CBLHHMLLKCE;
			IONBEMBKNIF.gameObject.JMHGAPHAOEO(LCMOKGNKCFN.AHPPPHNPKEJ == LIPACBGJBON.JobLeader);
			FNDMHFBBDAB.gameObject.JMHGAPHAOEO(LCMOKGNKCFN.AHPPPHNPKEJ == LIPACBGJBON.JobManager);
			FDKLLBNHGPN.gameObject.JMHGAPHAOEO(LCMOKGNKCFN.AHPPPHNPKEJ == LIPACBGJBON.JobNormal);
			KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(Singleton<AccountNetCmdHandler>.Instance.GetUID());
			bool eCACABAAFDJ = (kFJCEKBMONE.AHPPPHNPKEJ == LIPACBGJBON.JobLeader || (kFJCEKBMONE.AHPPPHNPKEJ == LIPACBGJBON.JobManager && LCMOKGNKCFN.AHPPPHNPKEJ == LIPACBGJBON.JobNormal)) && LCMOKGNKCFN.AHPPPHNPKEJ != LIPACBGJBON.JobLeader && fAKAOGGEFPN.EEKPIJAHOFK != Singleton<AccountNetCmdHandler>.Instance.GetUID();
			DAOFINHLLOH.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
			NKLHFAHFMMM.text = Singleton<BGOLELMCJCK>.Instance.NDOBBLCNAAO(LCMOKGNKCFN.IMKAMHENCMK);
			CDLDCABKMDI.text = Singleton<BGOLELMCJCK>.Instance.NDOBBLCNAAO(LCMOKGNKCFN.GNALGAMAGIF);
			HKOEKOBNHKI.gameObject.JMHGAPHAOEO(fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG);
			OKLDBLBAHGG.gameObject.JMHGAPHAOEO(!fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG);
			if (!fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG)
			{
				Singleton<BGOLELMCJCK>.Instance.MLKOIEBPNHC(AEAEMNGPIFA, LCMOKGNKCFN);
			}
			HJKKPDLPMOH.gameObject.JMHGAPHAOEO(JFDBEBMJNEE == 0);
			DLABECIBKKA.gameObject.JMHGAPHAOEO(JFDBEBMJNEE == 0);
			AKCGLEODELE();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public JBLAAHNLJAG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(DAOFINHLLOH).onClick = EBKGJOHFCCM;
	}

	private void CLPBAHLDDKC()
	{
		ENIGFEFHMLP CS_0024_003C_003E8__locals5 = new ENIGFEFHMLP();
		if (GJIOOKEJNPF.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			return;
		}
		CS_0024_003C_003E8__locals5.mRolePublicCmdData = new RolePublicCmdData(GJIOOKEJNPF, 0L);
		CS_0024_003C_003E8__locals5.mRolePublicCmdData.MIFMMLKLHLK(IMGCJBJNGAB);
		Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(CS_0024_003C_003E8__locals5.mRolePublicCmdData.FMMHLGLPKKM, (int ret) =>
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					CS_0024_003C_003E8__locals5.mRolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(CS_0024_003C_003E8__locals5.mRolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		});
	}

	public void PIKCCHICFAA(Action<int, Vector3> EKKHGACDHMG)
	{
		CLBLKEGJNCF = EKKHGACDHMG;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		KGMMMCNIDNE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type1");
		CDPGIPFGCHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type2");
		ODGBPCPCDID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type3");
		NKLHFAHFMMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WAUNum");
		CDLDCABKMDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AllAUNum");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DAOFINHLLOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Manage");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		FDKLLBNHGPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpType1");
		FNDMHFBBDAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpType2");
		IONBEMBKNIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpType3");
		HKOEKOBNHKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Online");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		HJKKPDLPMOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImgDeco");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		MKGKOFGBIHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Theme");
		GICNEIJBONM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ThemeBg");
	}

	private void EBKGJOHFCCM(GameObject PJIBLJBPEAO)
	{
		Vector3 arg = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA.WorldToScreenPoint(PJIBLJBPEAO.transform.position);
		CLBLKEGJNCF?.Invoke(GBFDGLCHEBG, arg);
	}

	private void AKCGLEODELE()
	{
		if (GJIOOKEJNPF == null || GJIOOKEJNPF.FHIJJKLFAHG == 0)
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IKHLLNMKHGP dataById = LKPKEOCIFAI.CENANFMKJCH.GetDataById(GJIOOKEJNPF.FHIJJKLFAHG);
		if (dataById == null)
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (string.IsNullOrEmpty(dataById.GMMOMGEMNBG))
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: true);
		GICNEIJBONM.sprite = dataById.JCECKOKCBHN();
	}
}
