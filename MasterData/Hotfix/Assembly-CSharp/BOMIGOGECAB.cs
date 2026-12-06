using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOMIGOGECAB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MKKFBLBNOOI LDCPNIMIOBP;

	private HPPHKKKPFKF MKIAKIDCMOJ;

	private int FMGIFLDLPLJ = -1;

	private readonly int JKJNONCKIBE;

	private uint DGLFPDAECOP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EEJNDEGDCKD;

	private Text MJMIPKLNPOA;

	private Text MPKCOJMEAIO;

	private Text FLLDIEMNNNK;

	private Text AHIJIJGANHC;

	private Button DFKHKPJCBEP;

	private GFButton NLALDHGMEFJ;

	private GFButton HILCJOFGADC;

	private GFButton AOBPNDAIAAO;

	private GFButton LKCDBAIEFKO;

	private Button GDAFPBPJKPG;

	private Text GAPBBEOBNKF;

	private Text NLEOHFMBJJE;

	private RectTransform OHNGCMJGFDI;

	private RectTransform LADIKPKLBBH;

	private RectTransform FNALCBCFBAL;

	private RectTransform AFAALCNEABC;

	private RectTransform OEFCOEKLHDI;

	private Button KGPELNCJHAK;

	private RectTransform GKDDENBLEGI;

	private RectTransform HDNOCBKKKCH;

	private void IDCHMNHMOIB()
	{
		PDKLGOFHEIJ lCHDHKPOFMB = new PDKLGOFHEIJ(LDCPNIMIOBP);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightScoresQuestDialog, lCHDHKPOFMB);
	}

	[CompilerGenerated]
	private void ADNJOFGPGNM(GameObject PJIBLJBPEAO)
	{
		DNIPEHOADLF();
	}

	private void CABPGOAPKBI()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(3300128), null, (object BPNAMLNEDMJ) =>
		{
			Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: false, (int FBALCCPOKGO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -108;
				/*Error near IL_0004: Unknown opcode: 0xFD*/;
			});
			NBKOHDJGFFN lCHDHKPOFMB = new NBKOHDJGFFN(JPKBLHJDOAI.MEKONCAOKFG(LDCPNIMIOBP.MOLMKCBPIAH));
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightSettlementCompleteDialog, lCHDHKPOFMB);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	[CompilerGenerated]
	private void DHKLPABKPNJ(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAD*/;
	}

	[CompilerGenerated]
	private void BCCJPFICBNH(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAD*/;
	}

	[CompilerGenerated]
	private void GKMBDNKLFPD(GameObject PJIBLJBPEAO)
	{
		CABPGOAPKBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			MJAMCFAOMLH mJAMCFAOMLH = (MJAMCFAOMLH)MMCIMBBDCPD.CEGOMBCLFEM;
			if (mJAMCFAOMLH != null)
			{
				LDCPNIMIOBP = mJAMCFAOMLH.BFBOANGGIMC;
			}
			else
			{
				Debug.LogError("param == null in UIControlFightInfiniteBattleDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIControlFightInfiniteBattleDialog.OnInit()!");
		}
		EEJNDEGDCKD.text = JPKBLHJDOAI.MEKONCAOKFG(LDCPNIMIOBP.MOLMKCBPIAH);
		AFAALCNEABC.gameObject.SetActive(LDCPNIMIOBP.NOEDJOGOIAD != 0 && LDCPNIMIOBP.BHAJPJNBPGD != 0);
		FLLDIEMNNNK.text = LDCPNIMIOBP.NOEDJOGOIAD.ToString();
		AHIJIJGANHC.text = LDCPNIMIOBP.BHAJPJNBPGD.ToString();
		KGPELNCJHAK.gameObject.SetActive(value: true);
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAD*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAD*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(HILCJOFGADC.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KOACAKIOMLM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AOBPNDAIAAO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CABPGOAPKBI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(LKCDBAIEFKO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JOIDNIPOEAB();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NLALDHGMEFJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IDCHMNHMOIB();
		};
		ButtonEventTriggerListener.GMBACJEEACH(KGPELNCJHAK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DNIPEHOADLF();
		};
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.BattleDialogOpen, this, null);
		OOBMAFNFHCM(null);
	}

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void DOJMLJNIDPF(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -108;
		/*Error near IL_0004: Unknown opcode: 0xFD*/;
	}

	private void Start(uint EIFGBEACIOA)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(EIFGBEACIOA);
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(EIFGBEACIOA);
		StageOther stageOther = new StageOther();
		stageOther.ControlFight = new LCDPPDDNNMK();
		stageOther.ControlFight.NIGNAOPNOIE = LDCPNIMIOBP.BJHIGAPDGBP;
		stageOther.ControlFight.AABOHNOOMCM = EIFGBEACIOA;
		Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(dataById, hBPIDIGCCAA, EIFGBEACIOA, GOLHHIBEAII: false, stageOther);
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MKIAKIDCMOJ = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(LDCPNIMIOBP.BJHIGAPDGBP);
		if (MKIAKIDCMOJ == null)
		{
			Debug.LogError($"_stageData == null for _indexData.Id:{LDCPNIMIOBP.BJHIGAPDGBP} in UIControlFightInfiniteBattleDialog.Refresh()");
			return;
		}
		if (MKIAKIDCMOJ.KBOKOCEAPNN != 0)
		{
			for (int i = 0; i < MKIAKIDCMOJ.NAFMLNDGLNP.Count; i++)
			{
				if (MKIAKIDCMOJ.NAFMLNDGLNP[i].ODMAPFKNDAO == MKIAKIDCMOJ.KBOKOCEAPNN)
				{
					FMGIFLDLPLJ = i;
				}
			}
		}
		else
		{
			FMGIFLDLPLJ = -1;
		}
		DGLFPDAECOP = MKIAKIDCMOJ.NAFMLNDGLNP[JKJNONCKIBE].ODMAPFKNDAO;
		if (FMGIFLDLPLJ == -1)
		{
			OHNGCMJGFDI.gameObject.SetActive(value: false);
			LADIKPKLBBH.gameObject.SetActive(value: false);
			FNALCBCFBAL.gameObject.SetActive(value: true);
		}
		else
		{
			OHNGCMJGFDI.gameObject.SetActive(value: true);
			LADIKPKLBBH.gameObject.SetActive(value: true);
			FNALCBCFBAL.gameObject.SetActive(value: false);
		}
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DGLFPDAECOP);
		if (dataById != null)
		{
			GAPBBEOBNKF.text = ((dataById.EOKOKEOPBGK == 0) ? "" : HOMJKCMHFCE.OEFJKLGKDEC(803, dataById.EOKOKEOPBGK.ToString()));
		}
		else
		{
			Debug.LogError($"stageData == null for _currentSubStageId:{DGLFPDAECOP} in UIControlFightInfiniteBattleDialog.Refresh()!");
		}
		MJMIPKLNPOA.text = MKIAKIDCMOJ.JNMBCMFDCOD.ToString();
		MPKCOJMEAIO.text = Singleton<JMFPODHBGBC>.Instance.CCINEKHPKMK().ToString();
		OEFCOEKLHDI.gameObject.SetActive(LDCPNIMIOBP.MBHMNIEFNAN != 0);
		NLEOHFMBJJE.text = MKIAKIDCMOJ.LBPJKPPNHCF + "/" + LDCPNIMIOBP.MBHMNIEFNAN;
		if (Singleton<JMFPODHBGBC>.Instance.AFHDNEHHEBE(LDCPNIMIOBP.BJHIGAPDGBP))
		{
			HDNOCBKKKCH.gameObject.SetActive(value: true);
			GKDDENBLEGI.gameObject.SetActive(value: false);
		}
		else if (Singleton<JMFPODHBGBC>.Instance.EFJGGLONHIE(LDCPNIMIOBP.BJHIGAPDGBP))
		{
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			GKDDENBLEGI.gameObject.SetActive(value: true);
		}
		else
		{
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			GKDDENBLEGI.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void GGNEKLGCNKE(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -108;
		/*Error near IL_0004: Unknown opcode: 0xFD*/;
	}

	[CompilerGenerated]
	private void NJEGBPNKGDO(object BPNAMLNEDMJ)
	{
		Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: true, (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -108;
			/*Error near IL_0004: Unknown opcode: 0xFD*/;
		});
	}

	private void JOIDNIPOEAB()
	{
		if (LDCPNIMIOBP.MBHMNIEFNAN == 0 || MKIAKIDCMOJ.LBPJKPPNHCF != 0)
		{
			Start(DGLFPDAECOP);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(3300032));
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EEJNDEGDCKD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Boss");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		MPKCOJMEAIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreMax");
		FLLDIEMNNNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumInitialPower");
		AHIJIJGANHC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumConsumePower");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		NLALDHGMEFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ScoresReward");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		AOBPNDAIAAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Settlement");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Start");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		NLEOHFMBJJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Times");
		OHNGCMJGFDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReset");
		LADIKPKLBBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSettlement");
		FNALCBCFBAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStart");
		AFAALCNEABC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpElectric");
		OEFCOEKLHDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimes");
		KGPELNCJHAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpQuery");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	private void DNIPEHOADLF()
	{
		NNCBAFBAFMB nNCBAFBAFMB = MKIAKIDCMOJ.NAFMLNDGLNP.First();
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(nNCBAFBAFMB.ODMAPFKNDAO);
		HHJMIOFNAOC dataById2 = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.EBIJGBFLIBJ);
		Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)dataById2.IHBBCFGAKCH.First(), (int)dataById.DEEHHMGDHMB);
	}

	[CompilerGenerated]
	private void MJJOIMIOOLO(object BPNAMLNEDMJ)
	{
		Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: false, (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -108;
			/*Error near IL_0004: Unknown opcode: 0xFD*/;
		});
		NBKOHDJGFFN lCHDHKPOFMB = new NBKOHDJGFFN(JPKBLHJDOAI.MEKONCAOKFG(LDCPNIMIOBP.MOLMKCBPIAH));
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightSettlementCompleteDialog, lCHDHKPOFMB);
	}

	[CompilerGenerated]
	private void NKOKFMHNNEL(GameObject PJIBLJBPEAO)
	{
		IDCHMNHMOIB();
	}

	private void KOACAKIOMLM()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(3300046), null, (object BPNAMLNEDMJ) =>
		{
			Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: true, (int FBALCCPOKGO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -108;
				/*Error near IL_0004: Unknown opcode: 0xFD*/;
			});
		});
	}

	[CompilerGenerated]
	private void FFMFINMPMCP(GameObject PJIBLJBPEAO)
	{
		JOIDNIPOEAB();
	}

	public BOMIGOGECAB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void NONLCFNILFN(GameObject PJIBLJBPEAO)
	{
		KOACAKIOMLM();
	}
}
