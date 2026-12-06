using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLOOPEAJHHA
{
	[CompilerGenerated]
	private sealed class JCKBBLFOMBJ
	{
		public RolePublicCmdData mRolePublicCmdData;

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

		public JCKBBLFOMBJ()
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
	}

	private int GBFDGLCHEBG;

	private FAKAOGGEFPN GJIOOKEJNPF;

	private OLDEEANKNNL CFGGIEKCLAJ;

	private KFJCEKBMONE EIKAGBHBNJB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BLBFIJLIHHD;

	private Text BHGCLHPHHKJ;

	private Text AEAEMNGPIFA;

	private ScrollListChild HECHEGEIDBF;

	private RectTransform OALEEFBJFDC;

	private RectTransform POOBKBJMHLF;

	private RectTransform EANBBJGBNLB;

	private RectTransform MJNBAAAOAFE;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BLBFIJLIHHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_Friend");
		BHGCLHPHHKJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_Guild");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		HECHEGEIDBF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Avatar");
		OALEEFBJFDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType1");
		POOBKBJMHLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType2");
		EANBBJGBNLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType3");
		MJNBAAAOAFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImgLine");
	}

	public FLOOPEAJHHA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CLPBAHLDDKC()
	{
		JCKBBLFOMBJ CS_0024_003C_003E8__locals7 = new JCKBBLFOMBJ();
		if (GJIOOKEJNPF.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			return;
		}
		CS_0024_003C_003E8__locals7.mRolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(EIKAGBHBNJB.EEKPIJAHOFK);
		if (CS_0024_003C_003E8__locals7.mRolePublicCmdData == null)
		{
			CS_0024_003C_003E8__locals7.mRolePublicCmdData = new RolePublicCmdData(GJIOOKEJNPF, 0L);
		}
		CS_0024_003C_003E8__locals7.mRolePublicCmdData.MIFMMLKLHLK(EIKAGBHBNJB.JBGLLFEKJMH.ILFMAOACBAK);
		Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(CS_0024_003C_003E8__locals7.mRolePublicCmdData.FMMHLGLPKKM, (int ret) =>
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					CS_0024_003C_003E8__locals7.mRolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(CS_0024_003C_003E8__locals7.mRolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		});
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, KFJCEKBMONE LCMOKGNKCFN, int CCFNJIAIHMB)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		EIKAGBHBNJB = LCMOKGNKCFN;
		FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(LCMOKGNKCFN.JBGLLFEKJMH);
		if (fAKAOGGEFPN != null)
		{
			GJIOOKEJNPF = fAKAOGGEFPN;
			if (CFGGIEKCLAJ == null)
			{
				CFGGIEKCLAJ = new OLDEEANKNNL(HECHEGEIDBF.GHHMGPGKEBD());
			}
			CFGGIEKCLAJ.PKBKGFGNFBL(fAKAOGGEFPN);
			CFGGIEKCLAJ.NHICJPKDHFC(CLPBAHLDDKC);
			CFGGIEKCLAJ.HGLGGKOKINM(GJIOOKEJNPF.EEKPIJAHOFK != Singleton<AccountNetCmdHandler>.Instance.GetUID());
			RolePublicCmdData rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(LCMOKGNKCFN.EEKPIJAHOFK);
			if (rolePublicCmdData != null && rolePublicCmdData.IOAGMPDHOMG != null && rolePublicCmdData.IOAGMPDHOMG.Length > 0)
			{
				BLBFIJLIHHD.text = rolePublicCmdData.IOAGMPDHOMG;
				BLBFIJLIHHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BHGCLHPHHKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			else
			{
				BHGCLHPHHKJ.text = fAKAOGGEFPN.MOLMKCBPIAH;
				BLBFIJLIHHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				BHGCLHPHHKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			EANBBJGBNLB.gameObject.JMHGAPHAOEO(LCMOKGNKCFN.AHPPPHNPKEJ == LIPACBGJBON.JobLeader);
			POOBKBJMHLF.gameObject.JMHGAPHAOEO(LCMOKGNKCFN.AHPPPHNPKEJ == LIPACBGJBON.JobManager);
			OALEEFBJFDC.gameObject.JMHGAPHAOEO(LCMOKGNKCFN.AHPPPHNPKEJ == LIPACBGJBON.JobNormal);
			if (!fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG)
			{
				Singleton<BGOLELMCJCK>.Instance.MLKOIEBPNHC(AEAEMNGPIFA, LCMOKGNKCFN);
				AEAEMNGPIFA.color = BJELBPNBMGF.JPDCCPKBBJJ("737275");
			}
			else
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(390081);
				AEAEMNGPIFA.color = BJELBPNBMGF.JPDCCPKBBJJ("00b28e");
			}
			MJNBAAAOAFE.gameObject.JMHGAPHAOEO(JFDBEBMJNEE != CCFNJIAIHMB - 1);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
