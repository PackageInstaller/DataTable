using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MNELBJIPADM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[GFFHCFGPBIM]
	private delegate bool LMAJLMDEKJG(uint ANJKFOCKCLA, bool JMOONBCMPME);

	[GFFHCFGPBIM]
	private delegate bool HFACBJDNFBN(uint ANJKFOCKCLA, uint JCLLOLCLEPP);

	[GFFHCFGPBIM]
	private delegate bool OBOGGKJFHJK(uint KOKKEMABOMA, uint KKNJLNOCKJM, bool JGBJLEADJML);

	private MKKFBLBNOOI LDCPNIMIOBP;

	private uint LNGNBCELHPL;

	private readonly List<JDEBPHNNPBC> PIIDHCGEAEN = new List<JDEBPHNNPBC>();

	private JDEBPHNNPBC FKHCODJAIIE;

	private readonly uint LCHENBJHKIC = 1u;

	private uint NMMFLPGDDGE;

	private uint IHHCCEMMCIJ;

	private uint KDAPGJPGOLO;

	private uint OHJKFELDNMC;

	private uint HJAOPDINJLL;

	private readonly uint DHIFIDLAAEN = 1u;

	private uint FKOLFHKINPK;

	private uint CPBGELMMGLG;

	private Color FGEJHAJIIOG;

	private readonly LMAJLMDEKJG IOADDMDGDHI;

	private readonly HFACBJDNFBN EPGPNNDAEBM;

	private readonly OBOGGKJFHJK JGMBPINPOCH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text OIEFHCGAAOA;

	private Text EHJJHDDOCPM;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Button DFKHKPJCBEP;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Button GDAFPBPJKPG;

	private Button DODANKLOPFJ;

	private Button MEINNPALLAK;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private SuperGridScrollerController FAGLNACEJIG;

	private Slider CLABLAFDPMP;

	private RectTransform MKHIDAGGAKH;

	private Image IHOKAIMKAEC;

	private RectTransform HJGKGIHMBKB;

	private RectTransform AHCINNGMJGD;

	private RectTransform DLKGNKNFGEA;

	private Text BALPIFAECBK;

	private GFButton BBCLFFGKABF;

	private RectTransform EPBLDKDDJKK;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reduce");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Increase");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		FAGLNACEJIG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpLvUpRewardList");
		CLABLAFDPMP = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		IHOKAIMKAEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CostIcon");
		HJGKGIHMBKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCenter");
		AHCINNGMJGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpConsume");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		BBCLFFGKABF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Now");
		EPBLDKDDJKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvUpLock");
	}

	[CompilerGenerated]
	private void IPOIFOKIHNL(GameObject PJIBLJBPEAO)
	{
		KMDKMOLFDNP();
	}

	[CompilerGenerated]
	private void HFJCJEFHFMH(GameObject PJIBLJBPEAO)
	{
		NEOJFEDFGJF();
	}

	[CompilerGenerated]
	private void FHDMKFAGGLP(GameObject PJIBLJBPEAO)
	{
		JOGAIAJNPHA();
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	[CompilerGenerated]
	private void KAONLHNGLPN(GameObject PJIBLJBPEAO)
	{
		ACMGMJDGJHH();
	}

	private void OLLEDPOHGGM()
	{
		JBNNJKJALMM(-1);
	}

	[CompilerGenerated]
	private void MDHGMKIBBFD(GameObject PJIBLJBPEAO)
	{
		MMMDEODLIFA();
	}

	private void JBNNJKJALMM(int INBEPFFJIJG)
	{
		long num = KDAPGJPGOLO + INBEPFFJIJG;
		if (num > NMMFLPGDDGE)
		{
			Debug.LogError("targetRaidLevel > _maxRaidLevel in UIControlFightRaidDialog.ChangeRaidLevel()!");
			num = NMMFLPGDDGE;
		}
		if (num < LCHENBJHKIC)
		{
			Debug.LogError("targetRaidLevel < _minRaidLevel in UIControlFightRaidDialog.ChangeRaidLevel()!");
			num = LCHENBJHKIC;
		}
		KDAPGJPGOLO = (uint)num;
		HJGKGIHMBKB.gameObject.SetActive(value: false);
		HJGKGIHMBKB.gameObject.SetActive(value: true);
		FHGGBFPEHON();
	}

	private void CLKHFDPOICI(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
			{
				NHGFCGPKFNB = NHGFCGPKFNB
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
		}
		else
		{
			Debug.LogError($"ret == {FBALCCPOKGO} in UIControlFightRaidDialog.OnRaidCallback()!");
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void KIHFBEBELMJ(float INBEPFFJIJG)
	{
		KALBBNKJAAN((int)(CLABLAFDPMP.value - (float)CPBGELMMGLG));
	}

	[CompilerGenerated]
	private void DFKIMPFHAAK(GameObject PJIBLJBPEAO)
	{
		ACMGMJDGJHH();
	}

	public MNELBJIPADM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void POGLKBACFCM()
	{
		if (CPBGELMMGLG == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.FJHELPGOLFH(601).ToString());
			return;
		}
		if (IHHCCEMMCIJ != KDAPGJPGOLO)
		{
			Debug.LogError($"_currentRaidLevel:{IHHCCEMMCIJ} != _currentSelectedRaidLevel:{KDAPGJPGOLO}" + "in UIControlFightRaidDialog.OnClickBtnRaid()!");
			return;
		}
		_ = OHJKFELDNMC;
		_ = 101;
		for (int i = 0; i < FKHCODJAIIE.MEKJKBDHJDG.OMLJOLDNBOE.Count; i++)
		{
			_ = FKHCODJAIIE.MEKJKBDHJDG.OMLJOLDNBOE[i];
			_ = FKHCODJAIIE.MEKJKBDHJDG.DNKINNAGKKE[i];
		}
		EKLHLCICAGO.interactable = false;
		Singleton<JMFPODHBGBC>.Instance.FPJJAIBPNAD(LDCPNIMIOBP.BJHIGAPDGBP, CPBGELMMGLG, CLKHFDPOICI);
	}

	[CompilerGenerated]
	private void OKLKHEIMFEC(float INBEPFFJIJG)
	{
		KIHFBEBELMJ(INBEPFFJIJG);
	}

	private void NEOJFEDFGJF()
	{
		KALBBNKJAAN(-1);
	}

	private void FHGGBFPEHON()
	{
		FKHCODJAIIE = PIIDHCGEAEN.get_Item((int)(KDAPGJPGOLO - 1));
		GAPBBEOBNKF.text = FKHCODJAIIE.MOLMKCBPIAH.EFBNCCHMFCE;
		OHJKFELDNMC = FKHCODJAIIE.HNGACEDKJOA.Keys.First();
		HJAOPDINJLL = FKHCODJAIIE.HNGACEDKJOA.Values.First();
		FAGLNACEJIG.FHFAPLPACHG(FKHCODJAIIE.MEKJKBDHJDG.OMLJOLDNBOE.Count);
		FAGLNACEJIG.OOBMAFNFHCM();
		if (KDAPGJPGOLO < IHHCCEMMCIJ)
		{
			EPBLDKDDJKK.gameObject.SetActive(value: false);
			AHCINNGMJGD.gameObject.SetActive(value: false);
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			MKHIDAGGAKH.gameObject.SetActive(value: false);
			BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(3300114, PIIDHCGEAEN.get_Item((int)(NMMFLPGDDGE - 1)).MOLMKCBPIAH.EFBNCCHMFCE);
		}
		else if (KDAPGJPGOLO > IHHCCEMMCIJ)
		{
			EPBLDKDDJKK.gameObject.SetActive(value: true);
			AHCINNGMJGD.gameObject.SetActive(value: false);
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			MKHIDAGGAKH.gameObject.SetActive(value: false);
			BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(3300115, LNGNBCELHPL, PIIDHCGEAEN.get_Item((int)(NMMFLPGDDGE - 1)).AJHCLIPHIDA);
		}
		else
		{
			EPBLDKDDJKK.gameObject.SetActive(value: false);
			AHCINNGMJGD.gameObject.SetActive(value: true);
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			MKHIDAGGAKH.gameObject.SetActive(value: true);
			CLABLAFDPMP.minValue = DHIFIDLAAEN;
			CLABLAFDPMP.maxValue = FKOLFHKINPK;
			CLABLAFDPMP.value = CLABLAFDPMP.minValue;
			IEPKCLBBHAJ.text = DHIFIDLAAEN.ToString();
			NMOACOHKBKM.text = FKOLFHKINPK.ToString();
			CPBGELMMGLG = DHIFIDLAAEN;
		}
		NDHJMEADGPD.gameObject.SetActive(KDAPGJPGOLO > LCHENBJHKIC);
		NMLPJKFKOEG.gameObject.SetActive(KDAPGJPGOLO < NMMFLPGDDGE);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			JFDKKEDGBAE jFDKKEDGBAE = (JFDKKEDGBAE)MMCIMBBDCPD.CEGOMBCLFEM;
			if (jFDKKEDGBAE != null)
			{
				LDCPNIMIOBP = jFDKKEDGBAE.BFBOANGGIMC;
				FKOLFHKINPK = jFDKKEDGBAE.OELDCEMENIB;
				LNGNBCELHPL = jFDKKEDGBAE.LPCLHAAFECG;
			}
			else
			{
				Debug.LogError("param == null in UIControlFightRaidDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIControlFightRaidDialog.OnInit()!");
		}
		foreach (uint item in LKPKEOCIFAI.CPNPIFJJGAJ.GetDataById(LDCPNIMIOBP.DDNIBBPBPMK).BJHIGAPDGBP)
		{
			JDEBPHNNPBC dataById = LKPKEOCIFAI.CJMJBOMGCOC.GetDataById(item);
			if (LNGNBCELHPL >= dataById.AJHCLIPHIDA)
			{
				IHHCCEMMCIJ = dataById.CBLHHMLLKCE;
			}
			PIIDHCGEAEN.Add(dataById);
		}
		NMMFLPGDDGE = (uint)PIIDHCGEAEN.Count;
		if (NMMFLPGDDGE == 0)
		{
			Debug.LogError("_maxRaidLevel == 0 in UIControlFightRaidDialog.OnInit()!");
		}
		KDAPGJPGOLO = IHHCCEMMCIJ;
		FGEJHAJIIOG = EHJJHDDOCPM.color;
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ACMGMJDGJHH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ACMGMJDGJHH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(DODANKLOPFJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			NEOJFEDFGJF();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MEINNPALLAK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KMDKMOLFDNP();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NDHJMEADGPD.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OLLEDPOHGGM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NMLPJKFKOEG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JOGAIAJNPHA();
		};
		ButtonEventTriggerListener.GMBACJEEACH(BBCLFFGKABF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MMMDEODLIFA();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ACMGMJDGJHH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			POGLKBACFCM();
		};
		CLABLAFDPMP.onValueChanged.AddListener((float INBEPFFJIJG) =>
		{
			KIHFBEBELMJ(INBEPFFJIJG);
		});
		SuperGridScrollerController fAGLNACEJIG = FAGLNACEJIG;
		fAGLNACEJIG.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(fAGLNACEJIG.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController fAGLNACEJIG2 = FAGLNACEJIG;
		fAGLNACEJIG2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(fAGLNACEJIG2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		FHGGBFPEHON();
		GJADOKBMBPA();
	}

	private void KMDKMOLFDNP()
	{
		KALBBNKJAAN(1);
	}

	private void MMMDEODLIFA()
	{
		JBNNJKJALMM((int)(IHHCCEMMCIJ - KDAPGJPGOLO));
	}

	private void GJADOKBMBPA()
	{
		OIEFHCGAAOA.text = CPBGELMMGLG.ToString();
		CLABLAFDPMP.value = CPBGELMMGLG;
		DODANKLOPFJ.interactable = CPBGELMMGLG != DHIFIDLAAEN;
		MEINNPALLAK.interactable = CPBGELMMGLG != FKOLFHKINPK;
		IHOKAIMKAEC.sprite = APCFNMEIDEM.JDOODAFMHIC(OHJKFELDNMC);
		EHJJHDDOCPM.text = (HJAOPDINJLL * CPBGELMMGLG).ToString();
		EHJJHDDOCPM.color = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(OHJKFELDNMC, MDNIILLFDAD: false, 0L) >= HJAOPDINJLL * CPBGELMMGLG) ? FGEJHAJIIOG : OGHFECDKBND.PKGCJACBLPD);
	}

	[CompilerGenerated]
	private void DNCFJBMFOFJ()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.BattleDialogRefresh, this, null);
	}

	[CompilerGenerated]
	private void KMMGOALBFOJ(GameObject PJIBLJBPEAO)
	{
		POGLKBACFCM();
	}

	[CompilerGenerated]
	private void LBMFBNNOMMG(GameObject PJIBLJBPEAO)
	{
		OLLEDPOHGGM();
	}

	private void KALBBNKJAAN(int INBEPFFJIJG)
	{
		long num = CPBGELMMGLG + INBEPFFJIJG;
		if (num > FKOLFHKINPK)
		{
			num = FKOLFHKINPK;
		}
		if (num < DHIFIDLAAEN)
		{
			num = DHIFIDLAAEN;
		}
		CPBGELMMGLG = (uint)num;
		GJADOKBMBPA();
	}

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		((MJHJCPICCOD)FJBGLHBOJJI.DMLAAAJAFLL).OEFDOBHINHI(FKHCODJAIIE.MEKJKBDHJDG.OMLJOLDNBOE[JFDBEBMJNEE], (int)FKHCODJAIIE.MEKJKBDHJDG.DNKINNAGKKE[JFDBEBMJNEE], 0L);
	}

	[CompilerGenerated]
	private void FBHEPLEBGNF(GameObject PJIBLJBPEAO)
	{
		ACMGMJDGJHH();
	}

	private void NHGFCGPKFNB()
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.BattleDialogRefresh, this, null);
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void JOGAIAJNPHA()
	{
		JBNNJKJALMM(1);
	}
}
