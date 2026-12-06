using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIFFOEFKDCG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Action ANJOHJCAHBJ;

	private Action DFPPCAAKGGD;

	private Action OKPKIKKEOAB;

	private PBAGCMJFFDJ LOCOPFKAMLB;

	private readonly List<MJHJCPICCOD> KKABKMHIAMB = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FKBAHDIEMHH;

	private RectTransform ELFOKGEGEKL;

	private Text MDPHBEDHNFI;

	private Text JLANDIPLNBF;

	private Image JLAOPHIJGLJ;

	private Text ALECGJNLLNK;

	private Image NBFEFCFLMIG;

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		OKPKIKKEOAB?.Invoke();
		OKPKIKKEOAB = null;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KLDHPECOMOF dataById = LKPKEOCIFAI.IHJNICFJENP.GetDataById(LOCOPFKAMLB.JIPCCPADALL);
		ALECGJNLLNK.text = $"0{dataById.OAFDODKIJFG}";
		JLANDIPLNBF.text = DIBEIBGHBFJ(dataById.HLKLAPDKCLH.EFBNCCHMFCE);
		CLHFHGJABNF dataById2 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN);
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Avatar/Avatar_Whole_" + dataById2.CPCIGENDBLJ);
		NBFEFCFLMIG.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Avatar/Avatar_Whole_" + dataById2.CPCIGENDBLJ);
		HLJGLJDHNLF();
	}

	[CompilerGenerated]
	private void BCCJPFICBNH(GameObject PJIBLJBPEAO)
	{
		ANAFJFGEGDI();
	}

	private void ANAFJFGEGDI()
	{
		try
		{
			DFPPCAAKGGD?.Invoke();
		}
		catch (Exception arg)
		{
			Debug.LogError($"Exception:{arg} in UIRegressV2RewardDialog.OnConfirmClicked() callback");
		}
		finally
		{
			DFPPCAAKGGD = null;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			Singleton<MessageSystemEx>.Instance.SendMessage(1805u, null);
		}
	}

	private void HLJGLJDHNLF()
	{
		if (LOCOPFKAMLB?.NBGJBKAKGMN == null)
		{
			return;
		}
		foreach (CPCHHGOFGPK.DFADGOHHMJC item in LOCOPFKAMLB.NBGJBKAKGMN)
		{
			PGCEMCDNEJI fFHELMIJJNE = item.FFHELMIJJNE;
			if (fFHELMIJJNE != null && fFHELMIJJNE.HFECNFHCGGM != 200 && HOMJKCMHFCE.OMFPOKKFHHO(fFHELMIJJNE.HFECNFHCGGM) != null)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FKBAHDIEMHH.GHHMGPGKEBD());
				ECAMLKLEOHL.PKIJDNIBIIC(mJHJCPICCOD, fFHELMIJJNE, item.PGCIBMAGMCI, item.CLKKKGMFCLD, item.OCIDOHDCKOC);
				KKABKMHIAMB.Add(mJHJCPICCOD);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FKBAHDIEMHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Daily");
		ELFOKGEGEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Daily");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NBFEFCFLMIG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarBig");
	}

	private void NDIHJJIOHMJ()
	{
		foreach (MJHJCPICCOD item in KKABKMHIAMB)
		{
			item?.MHEEICBDOEE();
		}
		KKABKMHIAMB.Clear();
	}

	public static string DIBEIBGHBFJ(string EFAOABPGIJN)
	{
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			return EFAOABPGIJN;
		}
		return EFAOABPGIJN.Replace(' ', '\u00a0');
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LOCOPFKAMLB = ECAMLKLEOHL.JGKADBFGEHF(MMCIMBBDCPD.CEGOMBCLFEM);
		if (LOCOPFKAMLB != null)
		{
			ANJOHJCAHBJ = LOCOPFKAMLB.FLENMJFHPKK;
			DFPPCAAKGGD = LOCOPFKAMLB.APMIGDHILLE;
			OKPKIKKEOAB = LOCOPFKAMLB.GJNCJNCJIGG;
		}
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ANAFJFGEGDI();
		};
	}

	public FIFFOEFKDCG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		ANJOHJCAHBJ?.Invoke();
		ANJOHJCAHBJ = null;
		DFPPCAAKGGD = null;
		NDIHJJIOHMJ();
		try
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1383u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(5000u, null);
		}
		catch (Exception arg)
		{
			Debug.LogError($"Exception:{arg} in UIRegressV2RewardDialog.OnClose()");
		}
	}
}
