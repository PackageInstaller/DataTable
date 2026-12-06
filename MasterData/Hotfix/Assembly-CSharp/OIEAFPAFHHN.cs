using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIEAFPAFHHN
{
	[CompilerGenerated]
	private sealed class ADOLGBFPGBE
	{
		public OIEAFPAFHHN _003C_003E4__this;

		public bool isUnlockWeapon;

		public Action callback;

		internal void IONALCKIEOG(string s, UnityEngine.Object o, object arg3)
		{
			_003C_003E4__this.PIHHNALLFAB.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public ADOLGBFPGBE()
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

		internal void AHJGIHDPLNG(GameObject o)
		{
			if (!isUnlockWeapon)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(Singleton<AccountNetCmdHandler>.Instance.FEEPAFNLGHL(PIMBOIHDNAI.GundetailWeapon)));
				Singleton<MessageSystemEx>.Instance.SendMessage(301084u, null);
			}
			else
			{
				callback?.Invoke();
			}
		}
	}

	private CCLIEPEBJPB EFFHJMDBPBN;

	private EOICOPLMKAL BHADJBBLBDL;

	private Color DJAOMDAJHCM = new Color(122f / 255f, 124f / 255f, 127f / 255f, 1f);

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MLMOLALDHOL;

	private GFButton MPDJMDIHPFE;

	private Image PIHHNALLFAB;

	private Image IEINAIADHGD;

	private Component JGODLPKCPGA;

	private RectTransform CMOKFAMFDIG;

	private RectTransform HCCCMKBBEIF;

	private RectTransform OBEMFJMKBLG;

	private Image PMIFHILLFCF;

	private RectTransform NGAHDLCHJLE;

	private Image DEAACEKKILK;

	private RectTransform NABPEJGNHFA;

	private RectTransform CIKEGCKNNMO;

	public void PKBKGFGNFBL(EOICOPLMKAL HFFBNOLPGEK, Action JJKNCOLEFOO)
	{
		ADOLGBFPGBE CS_0024_003C_003E8__locals9 = new ADOLGBFPGBE();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		BHADJBBLBDL = HFFBNOLPGEK;
		EFFHJMDBPBN = HFFBNOLPGEK.GOOJKACKHMK;
		CS_0024_003C_003E8__locals9.isUnlockWeapon = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeapon);
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpart);
		CMOKFAMFDIG.KJKHOEOBEPE((EFFHJMDBPBN.HONDMKDLIFG.Count > 0) & flag);
		NGAHDLCHJLE.KJKHOEOBEPE(!CS_0024_003C_003E8__locals9.isUnlockWeapon);
		NABPEJGNHFA.KJKHOEOBEPE(CS_0024_003C_003E8__locals9.isUnlockWeapon);
		CIKEGCKNNMO.KJKHOEOBEPE(EFFHJMDBPBN.OLEDCHBCNBE);
		MLMOLALDHOL.text = EFFHJMDBPBN.CBLHHMLLKCE.ToString();
		IEINAIADHGD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)EFFHJMDBPBN.IILPPJKCLIO, IEINAIADHGD.color.a);
		DEAACEKKILK.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)EFFHJMDBPBN.IILPPJKCLIO, DEAACEKKILK.color.a);
		PIHHNALLFAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		APCFNMEIDEM.FBEMIFIJIFI(PIHHNALLFAB, EFFHJMDBPBN.JKBFIAPPDKF.NOAHFPNCGBI, (string s, UnityEngine.Object o, object arg3) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.PIHHNALLFAB.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
		MPDJMDIHPFE.enabled = CS_0024_003C_003E8__locals9.callback != null;
		MHCKECCEIAH.DCCGIKDBLPO(MPDJMDIHPFE.gameObject).onClick = (GameObject o) =>
		{
			if (!CS_0024_003C_003E8__locals9.isUnlockWeapon)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(Singleton<AccountNetCmdHandler>.Instance.FEEPAFNLGHL(PIMBOIHDNAI.GundetailWeapon)));
				Singleton<MessageSystemEx>.Instance.SendMessage(301084u, null);
			}
			else
			{
				CS_0024_003C_003E8__locals9.callback?.Invoke();
			}
		};
		OBEMFJMKBLG.KJKHOEOBEPE(JLDANEKNAAH: true);
		KOHOOBALENF.FJNDJDPCFMI(PMIFHILLFCF, EFFHJMDBPBN.ABNCCEFKMDP, EFFHJMDBPBN.IJFOLBMLCGD, true);
		RectTransform cMOKFAMFDIG = CMOKFAMFDIG;
		RepeatedField<uint> repeatedField = EFFHJMDBPBN.HONDMKDLIFG;
		for (int num = 0; num < cMOKFAMFDIG.childCount; num++)
		{
			Transform child = cMOKFAMFDIG.GetChild(num);
			if (num >= repeatedField.Count)
			{
				child.KJKHOEOBEPE(JLDANEKNAAH: false);
				continue;
			}
			Image component = child.Find("Img_QualityColor").GetComponent<Image>();
			PACDLCIAFCK pACDLCIAFCK = EFFHJMDBPBN.JLMDPNLJOCM(num);
			component.KJKHOEOBEPE(pACDLCIAFCK != null);
			component.color = ((pACDLCIAFCK == null) ? DJAOMDAJHCM : HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL));
		}
		if (BHADJBBLBDL != null)
		{
			int num2 = 0;
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeapon))
			{
				num2 += Singleton<KOBBPNOHLFJ>.Instance.DELHDAAOGJI(BHADJBBLBDL.HOHEFNPLCLH, BHADJBBLBDL.OMPKIALFHKL);
				num2 += EFFHJMDBPBN.INEPFMGLALK();
			}
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpart))
			{
				num2 += Singleton<JPNCPBHPNLA>.Instance.ELOHFPJBFPL(BHADJBBLBDL);
			}
			HCCCMKBBEIF.KJKHOEOBEPE(num2 > 0);
			HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(num2 > 0);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MLMOLALDHOL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelNum");
		MPDJMDIHPFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrWeaponItemV3");
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		IEINAIADHGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponQualityLine");
		JGODLPKCPGA = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_WeaponStage");
		CMOKFAMFDIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartsEquipe");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		OBEMFJMKBLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BreakNum");
		PMIFHILLFCF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BreakNum");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		CIKEGCKNNMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkinIcon");
	}

	public OIEAFPAFHHN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
