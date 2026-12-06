using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class INJDCLNILNO : GBLPLBHLLMP
{
	[CompilerGenerated]
	private sealed class EIADLPNDPGP
	{
		public INJDCLNILNO _003C_003E4__this;

		public bool hasRewardLevelInfo;

		public bool isGet;

		public Action<MJHJCPICCOD> _003C_003E9__0;

		internal void GOKOILAGLLI(MJHJCPICCOD commonItem)
		{
			_003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, hasRewardLevelInfo, isGet);
		}

		public EIADLPNDPGP()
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

	[CompilerGenerated]
	private sealed class AFKCJNCKJHB
	{
		public INJDCLNILNO _003C_003E4__this;

		public bool isBase;

		public bool hasRewardLevelInfo;

		public bool isGet;

		public Action<MJHJCPICCOD> _003C_003E9__0;

		public AFKCJNCKJHB()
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

		internal void IOPIKLCJBMM(MJHJCPICCOD commonItem)
		{
			_003C_003E4__this.CFHIPHDPNFF(commonItem, isBase, hasRewardLevelInfo, isGet);
		}
	}

	private int GHCOJMKOEPB;

	private int IBDBBODLIML;

	private bool EEMDMIHPKBH = true;

	private int DLDJNOBKMAF;

	private int MCLCJHCMAOK;

	private HOEEDENLMHN FOLBNEGFAKJ;

	private int CPEOCHIFMLN = -1;

	private MJHJCPICCOD OMEPAANIMOH;

	private MJHJCPICCOD OEOEAENPJGB;

	private List<MJHJCPICCOD> ABBEFKFDCIJ = new List<MJHJCPICCOD>();

	private long DFBNGFMIFPP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABFJBFIIGFE;

	private Text DCLHIBHKHKB;

	private Text MDJHMONOKAJ;

	private Text GAPBBEOBNKF;

	private Text ACGLEOGCEBB;

	private Text ALECGJNLLNK;

	private Button HODGBGKGAPM;

	private Button JCKECNGHMNB;

	private GFButton BBFLFFAIFLJ;

	private GFButton FJAFPNNICOK;

	private Image GJMJBJBOALH;

	private SuperGridScrollerController CHEFBCECBOF;

	private Button PPHOJFFLOEO;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild GCPOGFDJGOK;

	private ScrollListChild JINIKNFIPEA;

	private RectTransform LDEBAOJPBDI;

	private Text LEMECBFMLJF;

	private Animator POKMALJEKNG;

	private AutoScrollFade FMJIFCJMGDJ;

	private Animator IIELBLPBLKC;

	private RectTransform BGPGOMLEFBP;

	private RectTransform CIFLGCMOOFL;

	private GFButton GAAOFDEJJLM;

	private Text GMDNGJAEOBJ;

	private Image KGLMMHAHOKO;

	private Text ALMPFELLJJF;

	private RectTransform OIPBBKAMALJ;

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	private void PHAFGBGLBPJ(int JFDBEBMJNEE)
	{
		int num = 0;
		num = (POPBKJOCPNH.DFOKDAMPGLB = ((!EEMDMIHPKBH) ? (IBDBBODLIML + JDDFHDLEILD.transform.childCount - 1) : IBDBBODLIML));
		FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
		while ((FOLBNEGFAKJ == null || (FOLBNEGFAKJ != null && FOLBNEGFAKJ.BOJBKLPJDMB == 1)) && num <= Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			num++;
			FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num);
		}
		MCLCJHCMAOK = num;
		if (MCLCJHCMAOK > Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			MCLCJHCMAOK = (int)Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO;
			FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + MCLCJHCMAOK, ignoreEmpty: true);
		}
		LDEBAOJPBDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MDKCNBMHKMB(JFDBEBMJNEE);
	}

	private void ENHJEFJOCBK()
	{
		LEMECBFMLJF.text = HOMJKCMHFCE.OEFJKLGKDEC(192087);
		ACGLEOGCEBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ACGLEOGCEBB.text = "<color=#F0AF14>" + Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA + "</color>/" + Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.POHKEEJENDH;
		GJMJBJBOALH.fillAmount = (float)Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.POHKEEJENDH;
		if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB == Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			LEMECBFMLJF.text = HOMJKCMHFCE.OEFJKLGKDEC(102224);
			ACGLEOGCEBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			GJMJBJBOALH.fillAmount = 1f;
		}
		if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB > 0)
		{
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB:D2}";
		}
		else
		{
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB;
		}
		Singleton<OPGCIHCJCFK>.Instance.NAOHOCOFNIP = Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA;
	}

	private void CFHIPHDPNFF(MJHJCPICCOD KDHJIKGODKG, bool GMBJCDEDILC, bool FGHPJNKLJLD, bool FJGDAJNAHEN)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ);
		if (!FGHPJNKLJLD || FJGDAJNAHEN)
		{
			NLMJDPDDGON.JLKLAKGIIAK(KDHJIKGODKG.JPCDKDEOKMG, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)KDHJIKGODKG.BDAJNBJMNKM(), null, LEOJMAMPPDH: true);
			return;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
		{
			POPBKJOCPNH.BIKEAGGNKOO = JFFEAFNCKDN.BpSingle;
			DFPFMBPDGOM dFPFMBPDGOM = new DFPFMBPDGOM();
			dFPFMBPDGOM.LFMDPFKOOMA.Add(new IFCKMMPKKGO
			{
				HFECNFHCGGM = KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ,
				BAGOAGCKDPI = GMBJCDEDILC,
				CBLHHMLLKCE = MCLCJHCMAOK
			});
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcRewardBoxDialog, dFPFMBPDGOM);
			return;
		}
		if (GMBJCDEDILC)
		{
			Singleton<OPGCIHCJCFK>.Instance.OOOFIFJDEME(INCOCGJCMFI.Base, (uint)MCLCJHCMAOK, HBDLCJFLECG.GetTypeNone, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
					{
						_ = 4;
						/*Error near IL_0001: Unknown opcode: 0xEC*/;
					});
				}
			});
			return;
		}
		Singleton<OPGCIHCJCFK>.Instance.OOOFIFJDEME(Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF, (uint)MCLCJHCMAOK, HBDLCJFLECG.GetTypeNone, (int ret) =>
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					_ = 4;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				});
			}
		});
	}

	private void JPDNIKPEAHJ(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}
		/*Error near IL_0013: Unknown opcode: 0x24*/;
	}

	private void DBKJAAJLLAO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<OPGCIHCJCFK>.Instance.CEACAKHIHKN);
		ENHJEFJOCBK();
	}

	private void LBAOLIPKPGO(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}
		/*Error near IL_0013: Unknown opcode: 0x24*/;
	}

	private void KGDGPBMKNGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MDKCNBMHKMB(CPEOCHIFMLN);
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<OPGCIHCJCFK>.Instance.CEACAKHIHKN);
		if (Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO != Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB)
		{
			if (Singleton<OPGCIHCJCFK>.Instance.NAOHOCOFNIP < Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.POHKEEJENDH)
			{
				UITweenManager.IHLDOMCGNIF(GJMJBJBOALH, (float)Singleton<OPGCIHCJCFK>.Instance.NAOHOCOFNIP * 1f / (float)Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.POHKEEJENDH, (float)Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.POHKEEJENDH, 0.5f, 1, () =>
				{
					Singleton<OPGCIHCJCFK>.Instance.NAOHOCOFNIP = Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA;
				});
			}
			else
			{
				ENHJEFJOCBK();
			}
		}
		else
		{
			ENHJEFJOCBK();
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41903u, DBKJAAJLLAO);
		Singleton<MessageSystemEx>.Instance.AddListener(41907u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.AddListener(41907u, CONFGLFGPBC);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HODGBGKGAPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Unlock");
		JCKECNGHMNB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Promote");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
		FJAFPNNICOK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Paid");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		CHEFBCECBOF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVList_GrpRightList");
		PPHOJFFLOEO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GetAll");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		GCPOGFDJGOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem");
		JINIKNFIPEA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem1");
		LDEBAOJPBDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecailRewardRoot");
		LEMECBFMLJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExpHint");
		POKMALJEKNG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Add");
		FMJIFCJMGDJ = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mMonoScrollerFadeManager");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		BGPGOMLEFBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint1");
		CIFLGCMOOFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint2");
		GAAOFDEJJLM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtnDetail");
		GMDNGJAEOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cost");
		KGLMMHAHOKO = EBPOFLJGDIC.GMBACJEEACH<Image>("mGrpHint_Icon");
		ALMPFELLJJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mGrpHint_Text");
		OIPBBKAMALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAction");
	}

	public void AKPGFBCHOBE()
	{
		IIELBLPBLKC.Rebind();
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	public void FJCKNDEFDKB(bool OFMJFDHMOBG)
	{
		OOBMAFNFHCM(OFMJFDHMOBG);
	}

	public void OOBMAFNFHCM(bool DBBDAAEOGJN)
	{
		FJCKNDEFDKB();
	}

	private void CONFGLFGPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(CHEFBCECBOF == null))
		{
			CHEFBCECBOF.NDHGHLJMJKB = (int)(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO + 1);
			MDKCNBMHKMB(CPEOCHIFMLN);
			ENHJEFJOCBK();
			CHEFBCECBOF.CHMBEHKCGJE(Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB - 3);
		}
	}

	private void FJCKNDEFDKB()
	{
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
		if (mKMCNLGKGJO == null)
		{
			return;
		}
		uint num = Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePass");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePassMain");
		DFBNGFMIFPP = mKMCNLGKGJO.ONICPOLHFEP;
		ENHJEFJOCBK();
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		if (MGNOGBAHNIK.FristShow == POPBKJOCPNH.BMAHNMEKGJN)
		{
			CHEFBCECBOF.NDHGHLJMJKB = (int)(dataById.BNMOFKOHMOO + 1);
		}
		int val = ((Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB == dataById.BNMOFKOHMOO) ? Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB : (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB - 3));
		if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB == dataById.BNMOFKOHMOO)
		{
			bool flag = Singleton<OPGCIHCJCFK>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, (uint)Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB);
			bool flag2 = Singleton<OPGCIHCJCFK>.Instance.IEEBNAPNGMO(BPLAIKECKJD: true, (uint)Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB);
			if (flag & flag2)
			{
				val = Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB + 1;
			}
		}
		val = Math.Max(val, 0);
		val = (int)Math.Min(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO, val);
		if (MGNOGBAHNIK.FristShow == POPBKJOCPNH.BMAHNMEKGJN || MGNOGBAHNIK.ClickTab == POPBKJOCPNH.BMAHNMEKGJN || MGNOGBAHNIK.OnTop == POPBKJOCPNH.BMAHNMEKGJN)
		{
			CHEFBCECBOF.CHMBEHKCGJE(val);
			if (POPBKJOCPNH.BMAHNMEKGJN == MGNOGBAHNIK.FristShow)
			{
				POPBKJOCPNH.BMAHNMEKGJN = MGNOGBAHNIK.None;
			}
		}
		INCOCGJCMFI iNCOCGJCMFI = Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF;
		ABFJBFIIGFE.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.Base);
		JCKECNGHMNB.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne);
		HODGBGKGAPM.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.Base);
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<OPGCIHCJCFK>.Instance.CEACAKHIHKN);
		FJAFPNNICOK.interactable = iNCOCGJCMFI == INCOCGJCMFI.Base;
		OIPBBKAMALJ.gameObject.JMHGAPHAOEO(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo);
		switch (iNCOCGJCMFI)
		{
		case INCOCGJCMFI.Base:
		{
			BGPGOMLEFBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			CIFLGCMOOFL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.FGDGPHODPKH);
			if (lDLDDKKCPLH2 != null)
			{
				GMDNGJAEOBJ.text = lDLDDKKCPLH2.EBPAKPNIJJE();
			}
			HOEEDENLMHN hOEEDENLMHN = POPBKJOCPNH.GFFPJINGBPH(num);
			if (hOEEDENLMHN != null)
			{
				foreach (KeyValuePair<uint, uint> item in hOEEDENLMHN.LCMNOPGILLF)
				{
					uint key = item.Key;
					uint value = item.Value;
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
					KGLMMHAHOKO.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById2.HJANMMINPGN);
					ALMPFELLJJF.text = "×" + value;
				}
				break;
			}
			BGPGOMLEFBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		}
		case INCOCGJCMFI.AdvanceOne:
		{
			BGPGOMLEFBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CIFLGCMOOFL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.NMNMKCANGEN);
			if (lDLDDKKCPLH != null)
			{
				GMDNGJAEOBJ.text = lDLDDKKCPLH.NPAELKKBLIA();
			}
			break;
		}
		}
	}

	private void MDKCNBMHKMB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return;
		}
		CPEOCHIFMLN = JFDBEBMJNEE;
		if (JFDBEBMJNEE >= Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO - 2)
		{
			LDEBAOJPBDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + MCLCJHCMAOK);
		if (dataById != null)
		{
			bool mHDDDGAGCPM = dataById.FOIDCGONOKG == "1";
			ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), $"{MCLCJHCMAOK:D2}");
			if (FOLBNEGFAKJ != null)
			{
				OMEPAANIMOH = MECOOOGCJOH(GCPOGFDJGOK.transform, OMEPAANIMOH, FOLBNEGFAKJ.INIJCFJPPFG, GMBJCDEDILC: true, mHDDDGAGCPM);
				GCGAOOKMPLM(JINIKNFIPEA.transform, FOLBNEGFAKJ, mHDDDGAGCPM);
			}
		}
	}

	private void KJPNPFONFML(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void JPOLPEHODEC(GameObject PJIBLJBPEAO)
	{
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		Dictionary<int, uint> dictionary2 = new Dictionary<int, uint>();
		POPBKJOCPNH.EJJLNKCOOKD(dictionary, dictionary2);
		if (Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF == INCOCGJCMFI.Base)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcReceiveDialogV3);
			return;
		}
		if (dictionary.Count > 0 || dictionary2.Count > 0)
		{
			POPBKJOCPNH.BIKEAGGNKOO = JFFEAFNCKDN.BpOneKey;
			DFPFMBPDGOM dFPFMBPDGOM = new DFPFMBPDGOM();
			foreach (KeyValuePair<int, uint> item3 in dictionary)
			{
				IFCKMMPKKGO item = new IFCKMMPKKGO
				{
					HFECNFHCGGM = item3.Value,
					BAGOAGCKDPI = true,
					CBLHHMLLKCE = item3.Key
				};
				dFPFMBPDGOM.LFMDPFKOOMA.Add(item);
			}
			foreach (KeyValuePair<int, uint> item4 in dictionary2)
			{
				IFCKMMPKKGO item2 = new IFCKMMPKKGO
				{
					HFECNFHCGGM = item4.Value,
					BAGOAGCKDPI = false,
					CBLHHMLLKCE = item4.Key
				};
				dFPFMBPDGOM.LFMDPFKOOMA.Add(item2);
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcRewardBoxDialog, dFPFMBPDGOM);
			return;
		}
		Singleton<OPGCIHCJCFK>.Instance.OOOFIFJDEME(Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF, 0u, HBDLCJFLECG.GetTypeAll, (int errorCode) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		});
	}

	public void LKOLLIOIEBI()
	{
		if (MDJHMONOKAJ != null && !HNPDKPBBNJF.HKAJBNMPFNJ(MDJHMONOKAJ))
		{
			string text = NJLJGIPKOMP.DPNHHMCGAOC(DFBNGFMIFPP);
			if (text == "")
			{
				MDJHMONOKAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(192120);
			}
			else
			{
				MDJHMONOKAJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192026), text);
			}
		}
	}

	public void CCCEDIBMMAM()
	{
		IIELBLPBLKC.Rebind();
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	public INJDCLNILNO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = LBAOLIPKPGO;
		MHCKECCEIAH.DCCGIKDBLPO(JCKECNGHMNB).onClick = LBAOLIPKPGO;
		MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = KJPNPFONFML;
		MHCKECCEIAH.DCCGIKDBLPO(PPHOJFFLOEO).onClick = JPOLPEHODEC;
		MHCKECCEIAH.DCCGIKDBLPO(FJAFPNNICOK).onClick = JPDNIKPEAHJ;
		MHCKECCEIAH.DCCGIKDBLPO(GAAOFDEJJLM).onClick = FDCKHJAAEDK;
		CHEFBCECBOF.FNDPOPNPFMI = KFPHNKPNIPP;
		CHEFBCECBOF.PLPAJEHLGFB = IBKHNIKNMJB;
		CHEFBCECBOF.PJLNOJGLAJF += (List<LoopGridViewItem> obj) =>
		{
			POPBKJOCPNH.IEHPBGPBNPG = 0;
		};
		BKLNOBHICGJ();
	}

	private void GCGAOOKMPLM(Transform NMMILDIJDLE, HOEEDENLMHN LKAOMIPMJNG, bool MHDDDGAGCPM)
	{
		EIADLPNDPGP CS_0024_003C_003E8__locals11 = new EIADLPNDPGP();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		INCOCGJCMFI iNCOCGJCMFI = Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF;
		CS_0024_003C_003E8__locals11.hasRewardLevelInfo = Singleton<OPGCIHCJCFK>.Instance.NLDIEBOKMDP.TryGetValue((uint)MCLCJHCMAOK, out var _);
		CS_0024_003C_003E8__locals11.isGet = Singleton<OPGCIHCJCFK>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, (uint)MCLCJHCMAOK);
		RepeatedField<uint> repeatedField = LKAOMIPMJNG.FJAKANCAHKB.OMLJOLDNBOE;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (i >= ABBEFKFDCIJ.Count)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(NMMILDIJDLE, OCGOGGDCOFE: true);
				ABBEFKFDCIJ.Add(item);
			}
			MJHJCPICCOD mJHJCPICCOD = ABBEFKFDCIJ.get_Item(i);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			uint num = repeatedField[i];
			uint iNBEPFFJIJG = LKAOMIPMJNG.FJAKANCAHKB.DNKINNAGKKE[i];
			CS_0024_003C_003E8__locals11.hasRewardLevelInfo = CS_0024_003C_003E8__locals11.hasRewardLevelInfo && iNCOCGJCMFI != INCOCGJCMFI.Base;
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(num, GCKPICGHAPN: true);
			mJHJCPICCOD.AGBIEHDPONB(oEDJAIAEONJ, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: false);
			mJHJCPICCOD.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, CS_0024_003C_003E8__locals11.hasRewardLevelInfo, CS_0024_003C_003E8__locals11.isGet);
			});
			if (CS_0024_003C_003E8__locals11.hasRewardLevelInfo)
			{
				mJHJCPICCOD.NEKENOLFAJM(OLNJLCGMCGL: false);
				mJHJCPICCOD.LIECKMJFODD(!CS_0024_003C_003E8__locals11.isGet);
			}
			else
			{
				mJHJCPICCOD.NEKENOLFAJM(OLNJLCGMCGL: true);
				mJHJCPICCOD.MMGENNMKPJJ();
			}
			mJHJCPICCOD.EMEKLHGJJBL(MHDDDGAGCPM);
			mJHJCPICCOD.FJMNGEOGJKF(CS_0024_003C_003E8__locals11.isGet);
			mJHJCPICCOD.NKIFDEBDADN(NMBFAHLNFFF: false);
		}
		for (int num2 = LKAOMIPMJNG.FJAKANCAHKB.OMLJOLDNBOE.Count; num2 < ABBEFKFDCIJ.Count; num2++)
		{
			ABBEFKFDCIJ.get_Item(num2).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as GOGKMBEMHIB).PKBKGFGNFBL(JFDBEBMJNEE, 1);
		IBDBBODLIML = JFDBEBMJNEE;
		EEMDMIHPKBH = IBDBBODLIML > GHCOJMKOEPB;
		PHAFGBGLBPJ(JFDBEBMJNEE);
		GHCOJMKOEPB = JFDBEBMJNEE;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private MJHJCPICCOD MECOOOGCJOH(Transform NMMILDIJDLE, MJHJCPICCOD IIAFALNHEHI, MapField<uint, uint> AGIAEBKPEIM, bool GMBJCDEDILC, bool MHDDDGAGCPM)
	{
		AFKCJNCKJHB CS_0024_003C_003E8__locals15 = new AFKCJNCKJHB();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.isBase = GMBJCDEDILC;
		if (IIAFALNHEHI == null)
		{
			IIAFALNHEHI = new MJHJCPICCOD(NMMILDIJDLE, OCGOGGDCOFE: true);
		}
		INCOCGJCMFI iNCOCGJCMFI = Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF;
		CS_0024_003C_003E8__locals15.hasRewardLevelInfo = Singleton<OPGCIHCJCFK>.Instance.NLDIEBOKMDP.TryGetValue((uint)MCLCJHCMAOK, out var _);
		CS_0024_003C_003E8__locals15.isGet = Singleton<OPGCIHCJCFK>.Instance.IEEBNAPNGMO(CS_0024_003C_003E8__locals15.isBase, (uint)MCLCJHCMAOK);
		foreach (KeyValuePair<uint, uint> item in AGIAEBKPEIM)
		{
			uint key = item.Key;
			uint value2 = item.Value;
			if (!CS_0024_003C_003E8__locals15.isBase)
			{
				CS_0024_003C_003E8__locals15.hasRewardLevelInfo = CS_0024_003C_003E8__locals15.hasRewardLevelInfo && iNCOCGJCMFI != INCOCGJCMFI.Base;
			}
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(key, GCKPICGHAPN: true);
			IIAFALNHEHI.AGBIEHDPONB(oEDJAIAEONJ, (int)value2, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			IIAFALNHEHI.LIECKMJFODD(JMIBAFKJDJF: false);
			IIAFALNHEHI.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.CFHIPHDPNFF(commonItem, CS_0024_003C_003E8__locals15.isBase, CS_0024_003C_003E8__locals15.hasRewardLevelInfo, CS_0024_003C_003E8__locals15.isGet);
			});
			if (CS_0024_003C_003E8__locals15.hasRewardLevelInfo)
			{
				IIAFALNHEHI.NEKENOLFAJM(OLNJLCGMCGL: false);
				IIAFALNHEHI.LIECKMJFODD(!CS_0024_003C_003E8__locals15.isGet);
			}
			else
			{
				IIAFALNHEHI.NEKENOLFAJM(OLNJLCGMCGL: true);
				IIAFALNHEHI.MMGENNMKPJJ();
			}
			IIAFALNHEHI.EMEKLHGJJBL(MHDDDGAGCPM);
			IIAFALNHEHI.FJMNGEOGJKF(CS_0024_003C_003E8__locals15.isGet);
			IIAFALNHEHI.NKIFDEBDADN(NMBFAHLNFFF: false);
		}
		return IIAFALNHEHI;
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41903u, DBKJAAJLLAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41907u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41907u, CONFGLFGPBC);
	}

	private void FDCKHJAAEDK(GameObject PJIBLJBPEAO)
	{
		INCOCGJCMFI iNCOCGJCMFI = Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF;
		NHADJBMNOEC nHADJBMNOEC = new NHADJBMNOEC();
		if (iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo)
		{
			nHADJBMNOEC.LHDBHFGNLEJ = GNCFEIJPFME.Unlock;
		}
		else
		{
			nHADJBMNOEC.LHDBHFGNLEJ = GNCFEIJPFME.Lock;
		}
		AKPGFBCHOBE();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcPromotionPanel, nHADJBMNOEC);
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		GOGKMBEMHIB iMBDBDFDNLH = new GOGKMBEMHIB(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
