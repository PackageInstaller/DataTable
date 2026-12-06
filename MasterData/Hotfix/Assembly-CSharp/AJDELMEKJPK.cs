using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJDELMEKJPK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LLJFBGEOGHE;

	private IFPCAFJHDPN ICEEOKIEEPA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private SuperGridScrollerController IHHKIIIOBCG;

	private RectTransform NLKLHGOOPHG;

	private RectTransform NNEEANDHHMG;

	private Text ALECGJNLLNK;

	private Button EKLHLCICAGO;

	private RectTransform JJGICLFADDA;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		IHHKIIIOBCG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollerController");
		NLKLHGOOPHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContent");
		NNEEANDHHMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_TextInfo");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
	}

	private void NHFEMGHNHNM()
	{
		SuperGridScrollerController iHHKIIIOBCG = IHHKIIIOBCG;
		iHHKIIIOBCG.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(iHHKIIIOBCG.FNDPOPNPFMI, new Action<LoopGridViewItem>(IMEGMNLEKDE));
		SuperGridScrollerController iHHKIIIOBCG2 = IHHKIIIOBCG;
		iHHKIIIOBCG2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(iHHKIIIOBCG2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		IHHKIIIOBCG.NDHGHLJMJKB = LKPKEOCIFAI.HJEOEEHIBHG.OCDPNOPHFFL.Count;
		IHHKIIIOBCG.OOBMAFNFHCM();
		JBPKCCPHNCO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < LKPKEOCIFAI.HJEOEEHIBHG.OCDPNOPHFFL.Count && OIAPNLFMIFI.DMLAAAJAFLL is IFPCAFJHDPN iFPCAFJHDPN)
		{
			uint num = LKPKEOCIFAI.HJEOEEHIBHG.OCDPNOPHFFL[JFDBEBMJNEE];
			iFPCAFJHDPN.PKBKGFGNFBL(num, NGDBENFKADG);
			iFPCAFJHDPN.OCJHPGDFPFE(LLJFBGEOGHE == num);
		}
	}

	public AJDELMEKJPK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LLJFBGEOGHE);
		MessageBox.KMAIKLFCPGD(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(107067), dataById.LOFOELMBDBM.EFBNCCHMFCE), (object BPHHALPPCME) =>
		{
			Singleton<HAICIEFCEOB>.Instance.FGJDOEKCEGI(LLJFBGEOGHE, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					AFLGNMIKNBO.DOMLIONKEHL lCHDHKPOFMB = new AFLGNMIKNBO.DOMLIONKEHL(new RepeatedField<PGCEMCDNEJI>
					{
						new PGCEMCDNEJI
						{
							HFECNFHCGGM = LLJFBGEOGHE
						}
					}, 0, ILHKILMMMBA: false, null);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonGetGunPanel, lCHDHKPOFMB);
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				}
			});
		});
	}

	private void NGDBENFKADG(IFPCAFJHDPN OIAPNLFMIFI)
	{
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		if (LLJFBGEOGHE == OIAPNLFMIFI.BJHIGAPDGBP)
		{
			LLJFBGEOGHE = 0u;
			ICEEOKIEEPA = null;
		}
		else
		{
			LLJFBGEOGHE = OIAPNLFMIFI.BJHIGAPDGBP;
			ICEEOKIEEPA = OIAPNLFMIFI;
			OIAPNLFMIFI.OCJHPGDFPFE(GFDABLKFBKG: true);
		}
		JBPKCCPHNCO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		LLJFBGEOGHE = 0u;
		ICEEOKIEEPA = null;
		NHFEMGHNHNM();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LLJFBGEOGHE = 0u;
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
	}

	private void JBPKCCPHNCO()
	{
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(107062), Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE, LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB);
		bool flag = Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE >= LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB;
		ALECGJNLLNK.gameObject.KLCJCELOAKB(!flag);
		NNEEANDHHMG.gameObject.KLCJCELOAKB((LLJFBGEOGHE == 0) & flag);
		EKLHLCICAGO.gameObject.EJIOKCJNFOL((LLJFBGEOGHE != 0) & flag);
		JJGICLFADDA.KJKHOEOBEPE(LLJFBGEOGHE == 0 || !flag);
	}

	[CompilerGenerated]
	private void PCFEMAKEJHJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			AFLGNMIKNBO.DOMLIONKEHL lCHDHKPOFMB = new AFLGNMIKNBO.DOMLIONKEHL(new RepeatedField<PGCEMCDNEJI>
			{
				new PGCEMCDNEJI
				{
					HFECNFHCGGM = LLJFBGEOGHE
				}
			}, 0, ILHKILMMMBA: false, null);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonGetGunPanel, lCHDHKPOFMB);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0009: Stack underflow*/>> (int)/*Error near IL_0009: Stack underflow*/;
		/*Error near IL_0009: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void OPPBFBKOGGI(object BPHHALPPCME)
	{
		Singleton<HAICIEFCEOB>.Instance.FGJDOEKCEGI(LLJFBGEOGHE, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				AFLGNMIKNBO.DOMLIONKEHL lCHDHKPOFMB = new AFLGNMIKNBO.DOMLIONKEHL(new RepeatedField<PGCEMCDNEJI>
				{
					new PGCEMCDNEJI
					{
						HFECNFHCGGM = LLJFBGEOGHE
					}
				}, 0, ILHKILMMMBA: false, null);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonGetGunPanel, lCHDHKPOFMB);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
	}
}
