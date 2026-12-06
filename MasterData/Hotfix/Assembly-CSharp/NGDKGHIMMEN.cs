using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NGDKGHIMMEN : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private Button FNHCHBKFMOK;

	private Transform NLDBMLNPBMK;

	private Button ADCDHLHHPPI;

	private Text BMPNKCMBKHN;

	private Text OPLBOMCAKOL;

	private StageBattle.Types.SLGAddtionalEvent IMLKFMPMMMB;

	private List<MEOEOMDHIDN> CHOEJJIIHAH = new List<MEOEOMDHIDN>();

	private int IEEGMCBLJFJ;

	protected override void FAGHHFMMNLH()
	{
		MHCKECCEIAH.BHFILGOOKKA(EMFFPAFKCJI, 9999);
		LuaBindingNew component = EMFFPAFKCJI.GetComponent<LuaBindingNew>();
		FNHCHBKFMOK = component.GMBACJEEACH<Button>("mBtnClose");
		NLDBMLNPBMK = component.GMBACJEEACH<Transform>("mTransBuffContent");
		ADCDHLHHPPI = MHCKECCEIAH.LAHMENLJLNI(component.JOKJKBCBJAG("mBtnLocation") as Transform);
		BMPNKCMBKHN = component.GMBACJEEACH<Text>("mTxtEnemyTips");
		OPLBOMCAKOL = component.GMBACJEEACH<Text>("mTxtEnemyName");
		ADCDHLHHPPI.onClick.AddListener(CHDPGCJGPKD);
		FNHCHBKFMOK.onClick.AddListener(FEDEEEMEKGJ);
		Singleton<MessageSystemEx>.Instance.AddListener(101144u, EHEIFOPEKGL);
		if (MDOEPDEILIN != null)
		{
			IMLKFMPMMMB = (StageBattle.Types.SLGAddtionalEvent)MDOEPDEILIN;
		}
	}

	private void MLBDNJDMGLM()
	{
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		if (!oGNDAJIEOHA.CKLEBMNFDDA)
		{
			return;
		}
		List<StageBattle.Types.SLGAddtionalEvent> list = oGNDAJIEOHA.APKALADMIMI.EEJDOMEICDN.HGLKFMHHMKL;
		IEEGMCBLJFJ = oGNDAJIEOHA.FLELAEACHCH;
		int num = 0;
		foreach (StageBattle.Types.SLGAddtionalEvent item in list)
		{
			MEOEOMDHIDN mEOEOMDHIDN = new MEOEOMDHIDN();
			mEOEOMDHIDN.OGFFHNPNCEJ(item, NLDBMLNPBMK);
			CHOEJJIIHAH.Add(mEOEOMDHIDN);
			if (IMLKFMPMMMB == null)
			{
				if (num == 0)
				{
					mEOEOMDHIDN.ICCAAPLIKOD(LIGNLLAANKI: false);
					ABIDDNCOGCI(item);
				}
			}
			else
			{
				bool flag = mEOEOMDHIDN.EODJBKACIBN() == IMLKFMPMMMB;
				mEOEOMDHIDN.ICCAAPLIKOD(!flag);
				ABIDDNCOGCI(item);
			}
			num++;
		}
	}

	private void EHEIFOPEKGL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		StageBattle.Types.SLGAddtionalEvent gMDEDPKOFIC = (StageBattle.Types.SLGAddtionalEvent)IHIJNGMLPPK.PGLIFEADPLM;
		ABIDDNCOGCI(gMDEDPKOFIC);
		foreach (MEOEOMDHIDN item in CHOEJJIIHAH)
		{
			bool flag = item.EODJBKACIBN() == IMLKFMPMMMB;
			item.ICCAAPLIKOD(!flag);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		if (BCKEDHDEJEE)
		{
			MLBDNJDMGLM();
		}
		base.HEIOIBOCHLK();
	}

	protected override void FALCDMCOLAO()
	{
		MMJCJHGDHGJ.CFNPGNKOOJG(NLDBMLNPBMK);
		ADCDHLHHPPI.onClick.RemoveListener(CHDPGCJGPKD);
		FNHCHBKFMOK.onClick.RemoveListener(FEDEEEMEKGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101144u, EHEIFOPEKGL);
		foreach (MEOEOMDHIDN item in CHOEJJIIHAH)
		{
			item.MHEEICBDOEE();
		}
		CHOEJJIIHAH.Clear();
		base.FALCDMCOLAO();
	}

	private void FEDEEEMEKGJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public NGDKGHIMMEN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void CHDPGCJGPKD()
	{
		if (IMLKFMPMMMB != null)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(IMLKFMPMMMB.Enemy.NDOJOCLFNJM);
			if (nCNLJOAEJGK != null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(221032u, nCNLJOAEJGK.DNDDFBCEICN, 3f);
				Singleton<MessageSystemEx>.Instance.SendMessage(664u, nCNLJOAEJGK.DNDDFBCEICN, null);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		}
	}

	private void ABIDDNCOGCI(StageBattle.Types.SLGAddtionalEvent GMDEDPKOFIC)
	{
		_ = Singleton<OGNDAJIEOHA>.Instance;
		string arg = ((int)GMDEDPKOFIC.TriggerRound - IEEGMCBLJFJ + 1).ToString();
		BMPNKCMBKHN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903461), arg);
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(GMDEDPKOFIC.Enemy.BJHIGAPDGBP);
		if (dataById != null)
		{
			OPLBOMCAKOL.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		}
		IMLKFMPMMMB = GMDEDPKOFIC;
	}
}
