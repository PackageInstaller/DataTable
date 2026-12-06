using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class BMILEENNJDD : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private Text OPJALGPNDCJ;

	private Transform JPFBCOOKIKM;

	private GameObject DKDMKGGLKHO;

	private int GCHJGGIHPNI;

	public BMILEENNJDD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Not a type handle*/;
	}

	private void MPMAHEBJICB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GCHJGGIHPNI = Convert.ToInt32(IHIJNGMLPPK.NGKDJOAJPGD);
	}

	private void MIJLHLPJHGP()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110u, MPMAHEBJICB);
		if (DKDMKGGLKHO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DKDMKGGLKHO);
			DKDMKGGLKHO = null;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KIGIFPPMDJM kIGIFPPMDJM = MDOEPDEILIN as KIGIFPPMDJM;
		GBNIEFMANKP dataById = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(kIGIFPPMDJM.KCOMKDFAKMH);
		OPJALGPNDCJ.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		for (int i = 0; i < kIGIFPPMDJM.ACAHCHMDFHE.Length; i++)
		{
			LBJPEKAOIOD dataById2 = LKPKEOCIFAI.PNAOBMAGJLO.GetDataById(kIGIFPPMDJM.ACAHCHMDFHE[i]);
			GameObject gameObject = UnityEngine.Object.Instantiate(DKDMKGGLKHO, JPFBCOOKIKM, worldPositionStays: false);
			BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "GrpTextTittle/Text_SkillName").text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.BJCDJCJFPNF);
			BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "Text_Description").text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.DINPPPAHJCF);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		DKDMKGGLKHO = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/CombatEnemyCampInfoItemV2.Prefab");
		OPJALGPNDCJ = BJELBPNBMGF.HFDJAMHIMAA<Text>(KMJIHGABOMM, "Root/GrpDialog/GrpTop/GrpText/Text_TitleText");
		JPFBCOOKIKM = KMJIHGABOMM.Find("Root/GrpDialog/GrpCenter/GrpAffixList/Viewport/Content");
		Button button = MHCKECCEIAH.LAHMENLJLNI(BJELBPNBMGF.HFDJAMHIMAA<Transform>(KMJIHGABOMM, "Root/GrpDialog/GrpTop/GrpClose"));
		Button button2 = BJELBPNBMGF.HFDJAMHIMAA<Button>(KMJIHGABOMM, "Root/GrpBg/Btn_Close");
		button.onClick.AddListener(MIJLHLPJHGP);
		button2.onClick.AddListener(MIJLHLPJHGP);
		Singleton<MessageSystemEx>.Instance.AddListener(1110u, MPMAHEBJICB);
	}
}
