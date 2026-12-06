using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using GF2.UI;
using Google.Protobuf.Collections;
using MICASDK;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBNNPJMKCBL : GBLPLBHLLMP
{
	[CompilerGenerated]
	private sealed class POKBBECBKCC
	{
		public JBNNPJMKCBL _003C_003E4__this;

		public bool hasRewardLevelInfo;

		public bool isGet;

		public Action<MJHJCPICCOD> _003C_003E9__0;

		public POKBBECBKCC()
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

		internal void GOKOILAGLLI(MJHJCPICCOD commonItem)
		{
			_003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, hasRewardLevelInfo, isGet);
		}
	}

	[CompilerGenerated]
	private sealed class ANAIBNEAPBK
	{
		public JBNNPJMKCBL _003C_003E4__this;

		public bool isBase;

		public bool hasRewardLevelInfo;

		public bool isGet;

		public Action<MJHJCPICCOD> _003C_003E9__0;

		internal void IOPIKLCJBMM(MJHJCPICCOD commonItem)
		{
			_003C_003E4__this.CFHIPHDPNFF(commonItem, isBase, hasRewardLevelInfo, isGet);
		}

		public ANAIBNEAPBK()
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

	private RectTransform PFJLPJLMNPG;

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

	private GFButton HAMEBBNPGCJ;

	private Text MBKFGBHFBAO;

	private RectTransform LCJBOPKNICI;

	private RectTransform NJLPDBCNGDN;

	private void JPOLPEHODEC(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		Dictionary<int, uint> dictionary2 = new Dictionary<int, uint>();
		CBLGHACLOKH.EJJLNKCOOKD(dictionary, dictionary2);
		if (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF == INCOCGJCMFI.Base)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassReceiveDialogV3);
			return;
		}
		if (dictionary.Count > 0 || dictionary2.Count > 0)
		{
			CBLGHACLOKH.BIKEAGGNKOO = PNNKLEKEGNE.BpOneKey;
			GGPDEHLKGJJ gGPDEHLKGJJ = new GGPDEHLKGJJ();
			foreach (KeyValuePair<int, uint> item3 in dictionary)
			{
				PPHIKOMMHJB item = new PPHIKOMMHJB
				{
					HFECNFHCGGM = item3.Value,
					BAGOAGCKDPI = true,
					CBLHHMLLKCE = item3.Key
				};
				gGPDEHLKGJJ.LFMDPFKOOMA.Add(item);
			}
			foreach (KeyValuePair<int, uint> item4 in dictionary2)
			{
				PPHIKOMMHJB item2 = new PPHIKOMMHJB
				{
					HFECNFHCGGM = item4.Value,
					BAGOAGCKDPI = false,
					CBLHHMLLKCE = item4.Key
				};
				gGPDEHLKGJJ.LFMDPFKOOMA.Add(item2);
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassRewardBoxDialog, gGPDEHLKGJJ);
			return;
		}
		Singleton<AFAFONNFOPA>.Instance.OOOFIFJDEME(Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF, 0u, HBDLCJFLECG.GetTypeAll, (int errorCode) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		});
	}

	public JBNNPJMKCBL(Transform IIHMKDNGOAA, RectTransform PFJLPJLMNPG)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = LBAOLIPKPGO;
		MHCKECCEIAH.DCCGIKDBLPO(JCKECNGHMNB).onClick = LBAOLIPKPGO;
		MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = KJPNPFONFML;
		MHCKECCEIAH.DCCGIKDBLPO(PPHOJFFLOEO).onClick = JPOLPEHODEC;
		MHCKECCEIAH.DCCGIKDBLPO(FJAFPNNICOK).onClick = JPDNIKPEAHJ;
		MHCKECCEIAH.DCCGIKDBLPO(GAAOFDEJJLM).onClick = FDCKHJAAEDK;
		MHCKECCEIAH.DCCGIKDBLPO(HAMEBBNPGCJ).onClick = ICMMOLFFGOK;
		uint num = Singleton<AGGGDPHMFMI>.Instance.FOMCDLLHKEN();
		HAMEBBNPGCJ.KJKHOEOBEPE(num != 0);
		CHEFBCECBOF.FNDPOPNPFMI = KFPHNKPNIPP;
		CHEFBCECBOF.PLPAJEHLGFB = IBKHNIKNMJB;
		CHEFBCECBOF.PJLNOJGLAJF += (List<LoopGridViewItem> obj) =>
		{
			/*Error: Metadata token must be either a methoddef, memberref or methodspec*/;
		};
		BKLNOBHICGJ();
		if (JCKECNGHMNB != null)
		{
			Transform transform = JCKECNGHMNB.transform.Find("BtnKey_PS");
			if (transform != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, JCKECNGHMNB, transform.GetComponent<RectTransform>());
			}
		}
		if (HODGBGKGAPM != null)
		{
			Transform transform2 = HODGBGKGAPM.transform.Find("BtnKey_PS");
			if (transform2 != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, HODGBGKGAPM, transform2.GetComponent<RectTransform>());
			}
		}
		if (PPHOJFFLOEO != null)
		{
			Transform transform3 = PPHOJFFLOEO.transform.Find("BtnKey_PS");
			if (transform3 != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, PPHOJFFLOEO, transform3.GetComponent<RectTransform>());
			}
		}
		this.PFJLPJLMNPG = PFJLPJLMNPG;
	}

	private void MDKCNBMHKMB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return;
		}
		CPEOCHIFMLN = JFDBEBMJNEE;
		if (JFDBEBMJNEE >= Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO - 2)
		{
			LDEBAOJPBDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + MCLCJHCMAOK);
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

	public void AKPGFBCHOBE()
	{
		IIELBLPBLKC.Rebind();
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	private void FJCKNDEFDKB()
	{
		uint num = Singleton<AGGGDPHMFMI>.Instance.FOMCDLLHKEN();
		NJLPDBCNGDN.KJKHOEOBEPE(num != 0);
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (mKMCNLGKGJO == null)
		{
			return;
		}
		uint num2 = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num2);
		if (dataById == null)
		{
			return;
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass/Main");
		DFBNGFMIFPP = mKMCNLGKGJO.ONICPOLHFEP;
		ENHJEFJOCBK();
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		if (GGNNICINCMJ.FristShow == CBLGHACLOKH.BMAHNMEKGJN)
		{
			CHEFBCECBOF.NDHGHLJMJKB = (int)(dataById.BNMOFKOHMOO + 1);
		}
		int val = ((Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB == dataById.BNMOFKOHMOO) ? Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB : (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB - 3));
		if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB == dataById.BNMOFKOHMOO)
		{
			bool flag = Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, (uint)Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB);
			bool flag2 = Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: true, (uint)Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB);
			if (flag & flag2)
			{
				val = Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB + 1;
			}
		}
		val = Math.Max(val, 0);
		val = (int)Math.Min(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO, val);
		if (GGNNICINCMJ.FristShow == CBLGHACLOKH.BMAHNMEKGJN || GGNNICINCMJ.ClickTab == CBLGHACLOKH.BMAHNMEKGJN || GGNNICINCMJ.OnTop == CBLGHACLOKH.BMAHNMEKGJN)
		{
			CHEFBCECBOF.CHMBEHKCGJE(val);
			if (CBLGHACLOKH.BMAHNMEKGJN == GGNNICINCMJ.FristShow)
			{
				CBLGHACLOKH.BMAHNMEKGJN = GGNNICINCMJ.None;
			}
		}
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		ABFJBFIIGFE.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.Base);
		JCKECNGHMNB.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne);
		HODGBGKGAPM.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.Base);
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<AFAFONNFOPA>.Instance.CEACAKHIHKN);
		FJAFPNNICOK.interactable = iNCOCGJCMFI == INCOCGJCMFI.Base;
		OIPBBKAMALJ.gameObject.JMHGAPHAOEO(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo);
		LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
		MBKFGBHFBAO.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (iNCOCGJCMFI)
		{
		case INCOCGJCMFI.Base:
		{
			BGPGOMLEFBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			CIFLGCMOOFL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.IGHEDGIKLDA);
			if (lDLDDKKCPLH2 != null)
			{
				GMDNGJAEOBJ.text = lDLDDKKCPLH2.EBPAKPNIJJE();
			}
			HOEEDENLMHN hOEEDENLMHN = CBLGHACLOKH.GFFPJINGBPH(num2);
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
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.KLBCJGMNILB);
			int num3 = 0;
			if (lDLDDKKCPLH != null && lDLDDKKCPLH.KFLGEBPKECI() == GMALPIDMFKE.DiscountTicket)
			{
				num3 = 1;
			}
			if (num3 > 0)
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
				MBKFGBHFBAO.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (lDLDDKKCPLH != null)
				{
					JDJKFDGCPJN jDJKFDGCPJN = lDLDDKKCPLH.HMOKBLLDINC();
					if (jDJKFDGCPJN != null)
					{
						GMDNGJAEOBJ.text = jDJKFDGCPJN.IMBGCEDBICP;
						MBKFGBHFBAO.text = jDJKFDGCPJN.PBLEOLLEPFM;
					}
				}
			}
			else if (lDLDDKKCPLH != null)
			{
				GMDNGJAEOBJ.text = lDLDDKKCPLH.NPAELKKBLIA();
			}
			break;
		}
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		PMLHOFEIGCJ iMBDBDFDNLH = new PMLHOFEIGCJ(OIAPNLFMIFI.transform, PFJLPJLMNPG);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as PMLHOFEIGCJ).PKBKGFGNFBL(JFDBEBMJNEE, 1);
		IBDBBODLIML = JFDBEBMJNEE;
		EEMDMIHPKBH = IBDBBODLIML > GHCOJMKOEPB;
		PHAFGBGLBPJ(JFDBEBMJNEE);
		GHCOJMKOEPB = JFDBEBMJNEE;
	}

	public void CCCEDIBMMAM()
	{
		IIELBLPBLKC.Rebind();
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	private void FDCKHJAAEDK(GameObject PJIBLJBPEAO)
	{
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		NOJFDMMAJIA nOJFDMMAJIA = new NOJFDMMAJIA();
		if (iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo)
		{
			nOJFDMMAJIA.LHDBHFGNLEJ = FGGJKGEPHKN.Unlock;
		}
		else
		{
			nOJFDMMAJIA.LHDBHFGNLEJ = FGGJKGEPHKN.Lock;
		}
		AKPGFBCHOBE();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassPromotionPanel, nOJFDMMAJIA);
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

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1151u, DBKJAAJLLAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1184u, CONFGLFGPBC);
	}

	private void DBKJAAJLLAO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<AFAFONNFOPA>.Instance.CEACAKHIHKN);
		ENHJEFJOCBK();
	}

	public void FJCKNDEFDKB(bool OFMJFDHMOBG)
	{
		OOBMAFNFHCM(OFMJFDHMOBG);
	}

	private void ICMMOLFFGOK(GameObject PJIBLJBPEAO)
	{
		string platformUrl = ClientConfig.GetPlatformUrl("mica_h5_duo_bp_web_url");
		if (platformUrl == null)
		{
			ClientConfig.TryRequireOssResUrl();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			return;
		}
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1151u, DBKJAAJLLAO);
		Singleton<MessageSystemEx>.Instance.AddListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.AddListener(1184u, CONFGLFGPBC);
	}

	private void JPDNIKPEAHJ(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Invalid branch target*/;
		}
	}

	public void OOBMAFNFHCM(bool DBBDAAEOGJN)
	{
		FJCKNDEFDKB();
		MDKCNBMHKMB(CPEOCHIFMLN);
		if (!(CHEFBCECBOF == null))
		{
			CHEFBCECBOF.OOBMAFNFHCM();
		}
	}

	private void CONFGLFGPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(CHEFBCECBOF == null))
		{
			CHEFBCECBOF.NDHGHLJMJKB = (int)(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO + 1);
			MDKCNBMHKMB(CPEOCHIFMLN);
			ENHJEFJOCBK();
			CHEFBCECBOF.CHMBEHKCGJE(Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB - 3);
		}
	}

	private MJHJCPICCOD MECOOOGCJOH(Transform NMMILDIJDLE, MJHJCPICCOD IIAFALNHEHI, MapField<uint, uint> AGIAEBKPEIM, bool GMBJCDEDILC, bool MHDDDGAGCPM)
	{
		ANAIBNEAPBK CS_0024_003C_003E8__locals15 = new ANAIBNEAPBK();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.isBase = GMBJCDEDILC;
		if (IIAFALNHEHI == null)
		{
			IIAFALNHEHI = new MJHJCPICCOD(NMMILDIJDLE, OCGOGGDCOFE: true);
		}
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		CS_0024_003C_003E8__locals15.hasRewardLevelInfo = Singleton<AFAFONNFOPA>.Instance.NLDIEBOKMDP.TryGetValue((uint)MCLCJHCMAOK, out var _);
		CS_0024_003C_003E8__locals15.isGet = Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(CS_0024_003C_003E8__locals15.isBase, (uint)MCLCJHCMAOK);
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

	private void KGDGPBMKNGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MDKCNBMHKMB(CPEOCHIFMLN);
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<AFAFONNFOPA>.Instance.CEACAKHIHKN);
		if (Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO != Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB)
		{
			if (Singleton<AFAFONNFOPA>.Instance.NAOHOCOFNIP < Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.POHKEEJENDH)
			{
				UITweenManager.IHLDOMCGNIF(GJMJBJBOALH, (float)Singleton<AFAFONNFOPA>.Instance.NAOHOCOFNIP * 1f / (float)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.POHKEEJENDH, (float)Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.POHKEEJENDH, 0.5f, 1, () =>
				{
					//IL_0001: Invalid comparison between Unknown and I4
					//IL_0007: Invalid comparison between Unknown and I4
					if ((int)/*Error near IL_0003: Stack underflow*/ < 5)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000c: Stack underflow*/ < 51)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_000c: Unknown opcode: 0xEE*/;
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

	private void ENHJEFJOCBK()
	{
		LEMECBFMLJF.text = HOMJKCMHFCE.OEFJKLGKDEC(192087);
		ACGLEOGCEBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ACGLEOGCEBB.text = "<color=#F0AF14>" + Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA + "</color>/" + Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.POHKEEJENDH;
		GJMJBJBOALH.fillAmount = (float)Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.POHKEEJENDH;
		if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB == Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			LEMECBFMLJF.text = HOMJKCMHFCE.OEFJKLGKDEC(102224);
			ACGLEOGCEBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			GJMJBJBOALH.fillAmount = 1f;
		}
		if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB > 0)
		{
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB:D2}";
		}
		else
		{
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB;
		}
		Singleton<AFAFONNFOPA>.Instance.NAOHOCOFNIP = Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA;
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
			CBLGHACLOKH.BIKEAGGNKOO = PNNKLEKEGNE.BpSingle;
			GGPDEHLKGJJ gGPDEHLKGJJ = new GGPDEHLKGJJ();
			gGPDEHLKGJJ.LFMDPFKOOMA.Add(new PPHIKOMMHJB
			{
				HFECNFHCGGM = KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ,
				BAGOAGCKDPI = GMBJCDEDILC,
				CBLHHMLLKCE = MCLCJHCMAOK
			});
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassRewardBoxDialog, gGPDEHLKGJJ);
			return;
		}
		if (GMBJCDEDILC)
		{
			Singleton<AFAFONNFOPA>.Instance.OOOFIFJDEME(INCOCGJCMFI.Base, (uint)MCLCJHCMAOK, HBDLCJFLECG.GetTypeNone, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
					});
				}
			});
			return;
		}
		Singleton<AFAFONNFOPA>.Instance.OOOFIFJDEME(Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF, (uint)MCLCJHCMAOK, HBDLCJFLECG.GetTypeNone, (int ret) =>
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				});
			}
		});
	}

	private void PHAFGBGLBPJ(int JFDBEBMJNEE)
	{
		int num = 0;
		num = (CBLGHACLOKH.DFOKDAMPGLB = ((!EEMDMIHPKBH) ? (IBDBBODLIML + JDDFHDLEILD.transform.childCount - 1) : IBDBBODLIML));
		FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
		while ((FOLBNEGFAKJ == null || (FOLBNEGFAKJ != null && FOLBNEGFAKJ.BOJBKLPJDMB == 1)) && num <= Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			num++;
			FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num);
		}
		MCLCJHCMAOK = num;
		if (MCLCJHCMAOK > Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			MCLCJHCMAOK = (int)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO;
			FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + MCLCJHCMAOK, ignoreEmpty: true);
		}
		LDEBAOJPBDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MDKCNBMHKMB(JFDBEBMJNEE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LBAOLIPKPGO(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Invalid branch target*/;
		}
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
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
		HAMEBBNPGCJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Team");
		MBKFGBHFBAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeNum");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		NJLPDBCNGDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Team");
	}

	private void KJPNPFONFML(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassBoughtDialogV3);
	}

	private void GCGAOOKMPLM(Transform NMMILDIJDLE, HOEEDENLMHN LKAOMIPMJNG, bool MHDDDGAGCPM)
	{
		POKBBECBKCC CS_0024_003C_003E8__locals11 = new POKBBECBKCC();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		CS_0024_003C_003E8__locals11.hasRewardLevelInfo = Singleton<AFAFONNFOPA>.Instance.NLDIEBOKMDP.TryGetValue((uint)MCLCJHCMAOK, out var _);
		CS_0024_003C_003E8__locals11.isGet = Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, (uint)MCLCJHCMAOK);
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
}
