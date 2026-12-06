using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LEJDCIKKILE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MKKFBLBNOOI LDCPNIMIOBP;

	private HPPHKKKPFKF MKIAKIDCMOJ;

	private uint PDJCGFJMLIK;

	private uint NENNDNLJCKE;

	private readonly List<HMPJHAJHCPL> GMOPEGIHFJH = new List<HMPJHAJHCPL>();

	private readonly List<OEJNNDOLAMF> NMAOFCOFKKM = new List<OEJNNDOLAMF>();

	private readonly List<uint> OOAEMBHADKC = new List<uint>();

	private Tweener CNPANDPECGB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DGFOMAACNIP;

	private Text CMACKACINPN;

	private Text HGBEGJOOHJC;

	private Text MILMBHBKGMO;

	private Text NJPEOGMLDNM;

	private Text PHEDDBFGJPP;

	private Button DFKHKPJCBEP;

	private GFButton GGMOOAPGDEF;

	private Button GDAFPBPJKPG;

	private Button OICMKNAKEKC;

	private Button BKHMFAGOGON;

	private SuperGridScrollerController BMIEADHDMOH;

	private SuperGridScrollerController GBEILKILEGF;

	private Image HPCKLOCNBFE;

	private RectTransform IOPGBINEBBF;

	private RectTransform NLAOAJCBEBO;

	private RectTransform FOCFJHAFIMD;

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void LHDFNNAFLEI(float DEFOAMHMDLH)
	{
		HPCKLOCNBFE.fillAmount = DEFOAMHMDLH;
	}

	private void NOPDLKLEFGP(float CJKIMHCCNEJ)
	{
		if (CNPANDPECGB != null)
		{
			DOTween.Kill(CNPANDPECGB);
		}
		CNPANDPECGB = DOTween.To(() => HPCKLOCNBFE.fillAmount, (float DEFOAMHMDLH) =>
		{
			HPCKLOCNBFE.fillAmount = DEFOAMHMDLH;
		}, CJKIMHCCNEJ, 1f);
	}

	private void DHJAKDMMOBE()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.RewardStatusChanged, null, null);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DGFOMAACNIP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumTaskScore");
		CMACKACINPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumTaskMax");
		HGBEGJOOHJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBattleScore");
		MILMBHBKGMO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBattleMax");
		NJPEOGMLDNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumTotalScore");
		PHEDDBFGJPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumTotalMax");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OICMKNAKEKC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InfoTask");
		BKHMFAGOGON = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InfoBattle");
		BMIEADHDMOH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_Task");
		GBEILKILEGF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_Reward");
		HPCKLOCNBFE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ProgressBar");
		IOPGBINEBBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskEmpty");
		NLAOAJCBEBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardEmpty");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
	}

	[CompilerGenerated]
	private void GKOIGODOEPP(GameObject PJIBLJBPEAO)
	{
		OEPPNEBFDNL(null);
	}

	private void FMNDOIBBNCO(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		((DEMNJMMKBOL)FJBGLHBOJJI.DMLAAAJAFLL).AGBIEHDPONB(NMAOFCOFKKM.get_Item(JFDBEBMJNEE));
	}

	[CompilerGenerated]
	private void MOCAPGKPBPK(GameObject PJIBLJBPEAO)
	{
		LMJJNLIEEKO();
	}

	public LEJDCIKKILE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GMOPEGIHFJH.Sort((HMPJHAJHCPL NNOKFFAGFFM, HMPJHAJHCPL CLBGADEPDOL) => HAAAGNOHHDK(NNOKFFAGFFM, CLBGADEPDOL));
		MKIAKIDCMOJ = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(LDCPNIMIOBP.BJHIGAPDGBP);
		uint num = MKIAKIDCMOJ.JNMBCMFDCOD;
		int num2 = 0;
		foreach (HMPJHAJHCPL item in GMOPEGIHFJH)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item.NCJEBBJBGDG) == PNJFNFMIEAA.Received)
			{
				num2 += (int)item.KMJELMJOPGD.ICGIOOANFAI;
			}
		}
		long num3 = num - num2;
		NJPEOGMLDNM.text = ((num == 0 && LDCPNIMIOBP.EJHLDJMMOCH + LDCPNIMIOBP.KPHNDBDKJAB == 0) ? "-" : num.ToString());
		DGFOMAACNIP.text = ((num2 <= 0 && LDCPNIMIOBP.EJHLDJMMOCH == 0) ? "-" : num2.ToString());
		HGBEGJOOHJC.text = ((num3 <= 0 && LDCPNIMIOBP.KPHNDBDKJAB == 0) ? "-" : num3.ToString());
		BMIEADHDMOH.CHMBEHKCGJE(0);
		BMIEADHDMOH.OOBMAFNFHCM();
		GBEILKILEGF.CHMBEHKCGJE(0);
		GBEILKILEGF.OOBMAFNFHCM();
		uint num4 = 0u;
		OOAEMBHADKC.Clear();
		foreach (OEJNNDOLAMF item2 in NMAOFCOFKKM)
		{
			if (item2.GGPLDOMPEAJ.FMGBEOFMIDM > num4)
			{
				num4 = item2.GGPLDOMPEAJ.FMGBEOFMIDM;
			}
			DIOOFOPGADF dIOOFOPGADF = Singleton<JIOGEJPBIEP>.Instance.MEJECKHFAJK(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item2.AIBKBCOCBHJ);
			if (num >= item2.GGPLDOMPEAJ.FMGBEOFMIDM && dIOOFOPGADF != DIOOFOPGADF.Received)
			{
				OOAEMBHADKC.Add(item2.AIBKBCOCBHJ);
			}
		}
		if (num4 != 0)
		{
			float num5 = (float)math.min(num, num4) / (float)num4;
			if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD.ToString() == "taskChanged")
			{
				NOPDLKLEFGP(num5);
			}
			else
			{
				HPCKLOCNBFE.fillAmount = num5;
			}
		}
		else
		{
			Debug.LogError("maxProgress <= 0 in UIControlFightScoresQuestDialog.Refresh()");
		}
		if (OOAEMBHADKC.Count == 0)
		{
			NLAOAJCBEBO.gameObject.SetActive(value: true);
			FOCFJHAFIMD.gameObject.SetActive(value: false);
		}
		else
		{
			NLAOAJCBEBO.gameObject.SetActive(value: false);
			FOCFJHAFIMD.gameObject.SetActive(value: true);
		}
	}

	[CompilerGenerated]
	private int DHDICCIFOHG(HMPJHAJHCPL NNOKFFAGFFM, HMPJHAJHCPL CLBGADEPDOL)
	{
		return HAAAGNOHHDK(NNOKFFAGFFM, CLBGADEPDOL);
	}

	[CompilerGenerated]
	private void NPONELLBBMF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MNGEOBJPKIL(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		((PCFNOJNKPKO)FJBGLHBOJJI.DMLAAAJAFLL).AGBIEHDPONB(GMOPEGIHFJH.get_Item(JFDBEBMJNEE));
	}

	[CompilerGenerated]
	private void BGLAGMNKFFE(int CLPIBAHMDDP)
	{
		DHJAKDMMOBE();
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
	}

	private void NAPMEGBHPBE(LoopGridViewItem FJBGLHBOJJI)
	{
		DEMNJMMKBOL iMBDBDFDNLH = new DEMNJMMKBOL(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GMOPEGIHFJH.Clear();
		BMIEADHDMOH.FNDPOPNPFMI = null;
		BMIEADHDMOH.PLPAJEHLGFB = null;
		NMAOFCOFKKM.Clear();
		GBEILKILEGF.FNDPOPNPFMI = null;
		GBEILKILEGF.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.RewardItemClick, OEPPNEBFDNL);
	}

	private void BHFNHEFKPEI()
	{
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(3300092), HOMJKCMHFCE.OEFJKLGKDEC(int.Parse(LDCPNIMIOBP.EIPOANPLGHL)));
	}

	private void OEPPNEBFDNL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, OOAEMBHADKC.ToArray(), (int CLPIBAHMDDP) =>
		{
			DHJAKDMMOBE();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		});
	}

	private void LMJJNLIEEKO()
	{
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(3300091), HOMJKCMHFCE.OEFJKLGKDEC(int.Parse(LDCPNIMIOBP.NGLAIHELGOE)));
	}

	[CompilerGenerated]
	private void FPABMLAFMEE(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BFCALFDIPGG(GameObject PJIBLJBPEAO)
	{
		BHFNHEFKPEI();
	}

	private int HAAAGNOHHDK(HMPJHAJHCPL NNOKFFAGFFM, HMPJHAJHCPL CLBGADEPDOL)
	{
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, NNOKFFAGFFM.NCJEBBJBGDG);
		PNJFNFMIEAA pNJFNFMIEAA2 = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, CLBGADEPDOL.NCJEBBJBGDG);
		if (pNJFNFMIEAA < pNJFNFMIEAA2)
		{
			return -1;
		}
		if (pNJFNFMIEAA > pNJFNFMIEAA2)
		{
			return 1;
		}
		if (NNOKFFAGFFM.NCJEBBJBGDG < CLBGADEPDOL.NCJEBBJBGDG)
		{
			return -1;
		}
		if (NNOKFFAGFFM.NCJEBBJBGDG > CLBGADEPDOL.NCJEBBJBGDG)
		{
			return 1;
		}
		return 0;
	}

	[CompilerGenerated]
	private float HLCPJEBHFMB()
	{
		return HPCKLOCNBFE.fillAmount;
	}

	private void GPHDOIDEAEM(LoopGridViewItem FJBGLHBOJJI)
	{
		PCFNOJNKPKO iMBDBDFDNLH = new PCFNOJNKPKO(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			PDKLGOFHEIJ pDKLGOFHEIJ = (PDKLGOFHEIJ)MMCIMBBDCPD.CEGOMBCLFEM;
			if (pDKLGOFHEIJ != null)
			{
				LDCPNIMIOBP = pDKLGOFHEIJ.BFBOANGGIMC;
			}
			else
			{
				Debug.LogError("param == null in UIControlFightScoresQuestDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIControlFightScoresQuestDialog.OnInit()!");
		}
		PHEDDBFGJPP.text = ((LDCPNIMIOBP.EJHLDJMMOCH + LDCPNIMIOBP.KPHNDBDKJAB == 0) ? "-" : (LDCPNIMIOBP.EJHLDJMMOCH + LDCPNIMIOBP.KPHNDBDKJAB).ToString());
		CMACKACINPN.text = ((LDCPNIMIOBP.EJHLDJMMOCH == 0) ? "-" : LDCPNIMIOBP.EJHLDJMMOCH.ToString());
		MILMBHBKGMO.text = ((LDCPNIMIOBP.KPHNDBDKJAB == 0) ? "-" : LDCPNIMIOBP.KPHNDBDKJAB.ToString());
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(OICMKNAKEKC.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BHFNHEFKPEI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(BKHMFAGOGON.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LMJJNLIEEKO();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GGMOOAPGDEF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OEPPNEBFDNL(null);
		};
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.RewardItemClick, OEPPNEBFDNL);
		PDJCGFJMLIK = LDCPNIMIOBP.ACHCCCDNPPM;
		if (PDJCGFJMLIK == 0)
		{
			IOPGBINEBBF.gameObject.SetActive(value: true);
		}
		else
		{
			LIGJMEELLJJ dataById = LKPKEOCIFAI.CAKJJCLJCAF.GetDataById(PDJCGFJMLIK);
			if (dataById != null)
			{
				IOPGBINEBBF.gameObject.SetActive(value: false);
				foreach (uint item2 in dataById.BJHIGAPDGBP)
				{
					MOODOJDJEEL dataById2 = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(item2);
					GMOPEGIHFJH.Add(new HMPJHAJHCPL(item2, dataById2));
				}
			}
			else
			{
				Debug.LogError("taskIds == null in UIControlFightScoresQuestDialog.OnInit()");
			}
		}
		BMIEADHDMOH.FNDPOPNPFMI = GPHDOIDEAEM;
		BMIEADHDMOH.PLPAJEHLGFB = MNGEOBJPKIL;
		BMIEADHDMOH.FHFAPLPACHG(GMOPEGIHFJH.Count);
		NENNDNLJCKE = LDCPNIMIOBP.FEDLEJAAFMH;
		EPKNBONLLAI dataById3 = LKPKEOCIFAI.FKPJCFAOMEP.GetDataById(NENNDNLJCKE);
		foreach (uint item3 in dataById3.BJHIGAPDGBP)
		{
			JBBELMPDNEK dataById4 = LKPKEOCIFAI.CENOKLMNMLA.GetDataById(item3);
			OEJNNDOLAMF item = new OEJNNDOLAMF(LDCPNIMIOBP, item3, dataById4, dataById3.BJHIGAPDGBP);
			NMAOFCOFKKM.Add(item);
		}
		GBEILKILEGF.FNDPOPNPFMI = NAPMEGBHPBE;
		GBEILKILEGF.PLPAJEHLGFB = FMNDOIBBNCO;
		GBEILKILEGF.FHFAPLPACHG(NMAOFCOFKKM.Count);
		OOBMAFNFHCM(null);
	}
}
