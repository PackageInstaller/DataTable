using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OKCNCIJMEBE
{
	[CompilerGenerated]
	private sealed class CGNEJENLODH
	{
		public RolePublicCmdData mRolePublicCmdData;

		public CGNEJENLODH()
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

	private bool DGJOPNPHALA;

	private int GBFDGLCHEBG;

	private Action<int, bool> IJMIFNHIMHL;

	private Action<int> LHOFPIGGLGE;

	private FAKAOGGEFPN GJIOOKEJNPF;

	private JKEGHMGGLNJ IMGCJBJNGAB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KHGHOLHKKCM;

	private Text GAPBBEOBNKF;

	private Text AEAEMNGPIFA;

	private GFButton PPHNJBLEHPM;

	private GFButton CGMFDIEJJII;

	private Button KGLJMHCFNAP;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild NPOKMAKLLFI;

	private RectTransform HKOEKOBNHKI;

	private RectTransform OKLDBLBAHGG;

	private RectTransform PBJDFAHLOKH;

	private RectTransform DHFCFMBIDMP;

	private RectTransform HDNOCBKKKCH;

	private RectTransform NLLBHLGLOOG;

	private void NGIFAJHGHHA(GameObject PJIBLJBPEAO)
	{
		IJMIFNHIMHL?.Invoke(GBFDGLCHEBG, arg2: false);
	}

	public void MHEEICBDOEE()
	{
	}

	public void LLIOKINJPDI(int JFDBEBMJNEE, HJJCNPKOOOE INHIHHIGFJM, int OKKOEBKNMBO)
	{
		DGJOPNPHALA = true;
		GBFDGLCHEBG = JFDBEBMJNEE;
		FAKAOGGEFPN oOOGHJHIOOK = AccountNetCmdHandler.MBOFIKPHPBM(INHIHHIGFJM.JBGLLFEKJMH);
		JBKLKDKPBHM(oOOGHJHIOOK);
		IMGCJBJNGAB = INHIHHIGFJM.JBGLLFEKJMH.ILFMAOACBAK;
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(INHIHHIGFJM.OLFBMNHBNCI > OKKOEBKNMBO);
		PBJDFAHLOKH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		DHFCFMBIDMP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	private void OMGBOGCJCHG(GameObject PJIBLJBPEAO)
	{
		IJMIFNHIMHL?.Invoke(GBFDGLCHEBG, arg2: true);
	}

	public void MBCDINBFGLE(Action<int> EKKHGACDHMG)
	{
		LHOFPIGGLGE = EKKHGACDHMG;
	}

	public void FAOCMHEPBJM(bool NJBADGCCGDA)
	{
		NLLBHLGLOOG.gameObject.JMHGAPHAOEO(NJBADGCCGDA);
		KGLJMHCFNAP.gameObject.JMHGAPHAOEO(!NJBADGCCGDA);
	}

	private void LDALGAGACLI(GameObject PJIBLJBPEAO)
	{
		LHOFPIGGLGE?.Invoke(GBFDGLCHEBG);
	}

	private void JBKLKDKPBHM(FAKAOGGEFPN OOOGHJHIOOK)
	{
		if (OOOGHJHIOOK != null)
		{
			GJIOOKEJNPF = OOOGHJHIOOK;
			KHGHOLHKKCM.text = OOOGHJHIOOK.MOLMKCBPIAH;
			GAPBBEOBNKF.text = "Lv." + OOOGHJHIOOK.CBLHHMLLKCE;
			OLDEEANKNNL oLDEEANKNNL = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
			oLDEEANKNNL.PKBKGFGNFBL(OOOGHJHIOOK);
			oLDEEANKNNL.NHICJPKDHFC(CLPBAHLDDKC);
			HKOEKOBNHKI.gameObject.JMHGAPHAOEO(OOOGHJHIOOK.OFCHBADIANN.BPGJCDADCCG);
			OKLDBLBAHGG.gameObject.JMHGAPHAOEO(!OOOGHJHIOOK.OFCHBADIANN.BPGJCDADCCG);
			if (!OOOGHJHIOOK.OFCHBADIANN.BPGJCDADCCG)
			{
				Singleton<BGOLELMCJCK>.Instance.MLKOIEBPNHC(AEAEMNGPIFA, OOOGHJHIOOK);
			}
		}
	}

	private void CLPBAHLDDKC()
	{
		CGNEJENLODH CS_0024_003C_003E8__locals5 = new CGNEJENLODH();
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

	public void LDFKGAAOFGF(int JFDBEBMJNEE, RolePublicCmdData IJADJAEMHJE)
	{
		DGJOPNPHALA = false;
		GBFDGLCHEBG = JFDBEBMJNEE;
		JBKLKDKPBHM(IJADJAEMHJE.OJMMBKNFBDC);
		IMGCJBJNGAB = IJADJAEMHJE.ILFMAOACBAK;
		PBJDFAHLOKH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		DHFCFMBIDMP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		FAOCMHEPBJM(Singleton<BGOLELMCJCK>.Instance.EJNEFFOFCNA.IndexOf(IJADJAEMHJE.OJMMBKNFBDC.EEKPIJAHOFK) > -1);
	}

	public OKCNCIJMEBE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(PPHNJBLEHPM).onClick = NGIFAJHGHHA;
		MHCKECCEIAH.DCCGIKDBLPO(CGMFDIEJJII).onClick = OMGBOGCJCHG;
		MHCKECCEIAH.DCCGIKDBLPO(KGLJMHCFNAP).onClick = LDALGAGACLI;
	}

	public void LGEHLCCAICP(Action<int, bool> EKKHGACDHMG)
	{
		IJMIFNHIMHL = EKKHGACDHMG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PPHNJBLEHPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Refuse");
		CGMFDIEJJII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Agree");
		KGLJMHCFNAP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInvite");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		HKOEKOBNHKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Online");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		PBJDFAHLOKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpVerify");
		DHFCFMBIDMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpInvite");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NLLBHLGLOOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Invited");
	}
}
