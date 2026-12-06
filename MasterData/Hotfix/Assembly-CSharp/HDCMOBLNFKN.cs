using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDCMOBLNFKN : LAFHHMMEIFI
{
	[CompilerGenerated]
	private sealed class DAJLDFJDDLL
	{
		public HDCMOBLNFKN _003C_003E4__this;

		public int stateValue;

		public DAJLDFJDDLL()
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

		internal void CBIJPOFCKPK(object _)
		{
			_003C_003E4__this.FMNDKPEGHCO.SetInteger(GGKJCGLJEKO, stateValue);
		}
	}

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private uint LBDGPDDJFGL;

	private IONLBPFBHCB AEIHLNILLBN;

	private bool CFHOEEMHMPB;

	private bool JMIBAFKJDJF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Text JLANDIPLNBF;

	private RectTransform HDNOCBKKKCH;

	private Animator FMNDKPEGHCO;

	private Text KEADBOFJHHM;

	private Text IOJJCACFOOB;

	private Text JAHBDFGFLME;

	private Button KLAODEHKLGD;

	private RectTransform IJPOPPFFODF;

	private RectTransform BHCMDDJFMHB;

	private Text CHIIKNKNFKH;

	private Text HELGLFGLFHC;

	private GFButton FAMNBDNMICB;

	private GFButton DMGCNJIGMNI;

	public override void HEKGDJBHLCE()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((short)unchecked((uint)checked((short)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void CBNHIAGIGNK()
	{
		JMIBAFKJDJF = false;
		base.CBNHIAGIGNK();
	}

	private void DKOBKGGBFPB(GameObject ILBHDFODPJI)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		uint num = Singleton<GAGOEMAOEOB>.Instance.AJGCCJJMBOE(LBDGPDDJFGL);
		if (!uint.TryParse(dataById.IMIEEMKCOIF, out var result))
		{
			LoggerHelper.Error($"Activity({FNGJOOCFPDL}) config param3({dataById.IMIEEMKCOIF}) isn't an integer, the min price will be 0");
		}
		if (result < num)
		{
			LMJHFHGMNOA.HHBMFIGECNL lCHDHKPOFMB = new LMJHFHGMNOA.HHBMFIGECNL
			{
				BBADBPKMNDA = FNGJOOCFPDL,
				LBDGPDDJFGL = LBDGPDDJFGL
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISkinBargainBuyDialog, lCHDHKPOFMB);
			return;
		}
		KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById2.AGIAEBKPEIM);
		uint pJKJJMPGAJL = 0u;
		for (int i = 0; i < list.Count; i++)
		{
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(list.get_Item(i).IMJMMNPMIEH);
			if (dataById3.PAPJDGEPNMB == 13)
			{
				pJKJJMPGAJL = (uint)dataById3.FJOHFBDLKDH[0];
				break;
			}
		}
		DPAHFGLAJGK.KMCOJAJKKKK kMCOJAJKKKK = new DPAHFGLAJGK.KMCOJAJKKKK(pJKJJMPGAJL, dataById2.LCHJEDDDPLP);
		kMCOJAJKKKK.JIKMHHMOFHD = Singleton<GAGOEMAOEOB>.Instance.CBHELCKBLBK(LBDGPDDJFGL);
		kMCOJAJKKKK.CIJCGLFHPIH(() =>
		{
			Singleton<GAGOEMAOEOB>.Instance.KANIBGJLAED(FNGJOOCFPDL, LBDGPDDJFGL);
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, kMCOJAJKKKK);
	}

	public override void OHFINPJHGHO()
	{
		JMIBAFKJDJF = true;
		AEIHLNILLBN = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		uint.TryParse(AEIHLNILLBN.NEFPHCKAMHC, out LBDGPDDJFGL);
		DCLHIBHKHKB.text = AEIHLNILLBN.MOLMKCBPIAH.EFBNCCHMFCE;
		JLANDIPLNBF.text = AEIHLNILLBN.OMIBMHHMEMM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		AEJEIBINCPP();
		Singleton<GAGOEMAOEOB>.Instance.JDKGBIKFKBN(FNGJOOCFPDL);
	}

	private void JFKPAMJJNPF(int FMKJPNOACLH)
	{
		DAJLDFJDDLL CS_0024_003C_003E8__locals4 = new DAJLDFJDDLL();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.stateValue = FMKJPNOACLH;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.FMNDKPEGHCO.SetInteger(GGKJCGLJEKO, CS_0024_003C_003E8__locals4.stateValue);
		});
	}

	private void AJADEGGCNOK()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FAMNBDNMICB).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DMGCNJIGMNI).onClick = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(5011u, MEACJELGAHE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5012u, NFOEJMACLFP);
	}

	private void EJLFEFIKMJD(GameObject ILBHDFODPJI)
	{
		Singleton<GAGOEMAOEOB>.Instance.KPAINPNLFCE(FNGJOOCFPDL);
	}

	[CompilerGenerated]
	private void NKIOOLLADPO()
	{
		Singleton<GAGOEMAOEOB>.Instance.KANIBGJLAED(FNGJOOCFPDL, LBDGPDDJFGL);
	}

	private void AOOAGFJMOIO()
	{
		uint num = Singleton<GAGOEMAOEOB>.Instance.AJGCCJJMBOE(LBDGPDDJFGL);
		JFKPAMJJNPF(0);
		KEADBOFJHHM.text = AEIHLNILLBN.IMIEEMKCOIF;
		CHIIKNKNFKH.text = num.ToString();
		HELGLFGLFHC.KJKHOEOBEPE(JLDANEKNAAH: false);
		IJPOPPFFODF.KJKHOEOBEPE(JLDANEKNAAH: true);
		BHCMDDJFMHB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void AKNLBDADNGN(GameObject ILBHDFODPJI)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL).AGIAEBKPEIM);
		uint num = 0u;
		for (int i = 0; i < list.Count; i++)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(list.get_Item(i).IMJMMNPMIEH);
			if (dataById.PAPJDGEPNMB == 13)
			{
				num = (uint)dataById.FJOHFBDLKDH[0];
				break;
			}
		}
		if (num == 0)
		{
			LoggerHelper.Error($"配置的商品(id: {LBDGPDDJFGL})里面不包含皮肤，请检查配表");
			return;
		}
		uint gLMHFKJLMDP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num).AFALBEJNOGK;
		IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
		{
			GLMHFKJLMDP = gLMHFKJLMDP,
			NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIClothesPreview,
			OPKMALFJPLH = num
		};
		FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(gLMHFKJLMDP, num, jKDLNFGCMHA);
		Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
	}

	private void NFOEJMACLFP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (JMIBAFKJDJF)
		{
			AEJEIBINCPP();
		}
	}

	private void AEJEIBINCPP()
	{
		if (Singleton<GAGOEMAOEOB>.Instance.MBJDDDOOAKG(LBDGPDDJFGL))
		{
			NBLMJDHCJBD();
		}
		else if (Singleton<GAGOEMAOEOB>.Instance.EOJMDFBCMHJ(LBDGPDDJFGL) != 0)
		{
			NCDKNFFMGDM();
		}
		else
		{
			AOOAGFJMOIO();
		}
		CFHOEEMHMPB = false;
	}

	[CompilerGenerated]
	private void IJCMEFPOAPE(object BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((short)unchecked((uint)checked((short)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MEACJELGAHE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!JMIBAFKJDJF || !(IHIJNGMLPPK.NGKDJOAJPGD is EFDNPMPHOHD.NLKNHPGDKJB.HLAJGBKMLBA hLAJGBKMLBA) || CFHOEEMHMPB || hLAJGBKMLBA.MFBEFLKHIHE != LBDGPDDJFGL)
		{
			return;
		}
		CFHOEEMHMPB = true;
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(279007), HOMJKCMHFCE.OEFJKLGKDEC(279008), MessageBox.MNHIMMPCGOE.eMidBtn, (object BPHHALPPCME) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((short)unchecked((uint)checked((short)/*Error near IL_0003: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	private void NBLMJDHCJBD()
	{
		uint num = Singleton<GAGOEMAOEOB>.Instance.AJGCCJJMBOE(LBDGPDDJFGL);
		uint num2 = Singleton<GAGOEMAOEOB>.Instance.GBDPLFKJECP(LBDGPDDJFGL);
		JFKPAMJJNPF(2);
		KEADBOFJHHM.text = num.ToString();
		IOJJCACFOOB.text = (num2 - num).ToString();
		JAHBDFGFLME.text = HOMJKCMHFCE.OEFJKLGKDEC(279002, Singleton<GAGOEMAOEOB>.Instance.EOJMDFBCMHJ(LBDGPDDJFGL));
		IJPOPPFFODF.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHCMDDJFMHB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void PEFEECLIDJG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FAMNBDNMICB).onClick = EJLFEFIKMJD;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = DKOBKGGBFPB;
		MHCKECCEIAH.DCCGIKDBLPO(DMGCNJIGMNI).onClick = AKNLBDADNGN;
		Singleton<MessageSystemEx>.Instance.AddListener(5011u, MEACJELGAHE);
		Singleton<MessageSystemEx>.Instance.AddListener(5012u, NFOEJMACLFP);
	}

	public override void FALCDMCOLAO()
	{
		JMIBAFKJDJF = false;
		AJADEGGCNOK();
		base.FALCDMCOLAO();
	}

	private void NCDKNFFMGDM()
	{
		uint num = Singleton<GAGOEMAOEOB>.Instance.AJGCCJJMBOE(LBDGPDDJFGL);
		uint num2 = Singleton<GAGOEMAOEOB>.Instance.GBDPLFKJECP(LBDGPDDJFGL);
		JFKPAMJJNPF(1);
		KEADBOFJHHM.text = AEIHLNILLBN.IMIEEMKCOIF;
		IOJJCACFOOB.text = (num2 - num).ToString();
		JAHBDFGFLME.text = HOMJKCMHFCE.OEFJKLGKDEC(279002, Singleton<GAGOEMAOEOB>.Instance.EOJMDFBCMHJ(LBDGPDDJFGL));
		CHIIKNKNFKH.text = num.ToString();
		HELGLFGLFHC.text = num2.ToString();
		HELGLFGLFHC.KJKHOEOBEPE(JLDANEKNAAH: true);
		IJPOPPFFODF.KJKHOEOBEPE(JLDANEKNAAH: true);
		BHCMDDJFMHB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FMNDKPEGHCO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_AssistState");
		KEADBOFJHHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetPrice");
		IOJJCACFOOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DisccountPrice");
		JAHBDFGFLME = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AssistInfo");
		KLAODEHKLGD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Purchase");
		IJPOPPFFODF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PurchaseRoot");
		BHCMDDJFMHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FinishRoot");
		CHIIKNKNFKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RealPrice");
		HELGLFGLFHC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OriginPrice");
		FAMNBDNMICB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Assist");
		DMGCNJIGMNI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkinDetail");
	}

	public HDCMOBLNFKN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PEFEECLIDJG();
	}
}
