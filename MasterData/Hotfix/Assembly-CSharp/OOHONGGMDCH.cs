using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOHONGGMDCH
{
	private List<uint> JONNKNHHILO = new List<uint>();

	private List<uint> IAOGDHBEHKC = new List<uint>();

	private List<string> FKJNDJFECAC = new List<string>();

	private int JJDBINEHHEK;

	private uint FNLBLLNACJK;

	private uint HBJLOGLAMDP;

	private MHJLIKCPLAK HIBAODKBFPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NMLAAJIJKFD;

	private Image MGEDGHNCIAE;

	private RectTransform BKPPDHDDHII;

	private Component HMOBMDCNOLG;

	private Text DNJDEAPHCKG;

	private Image OKIBCJPDNPI;

	private RectTransform PDJECJLBDLD;

	private Text OBGGEHIHMLO;

	private Animator OKFLJFIDGIM;

	private Text PCIIBDAHOAK;

	private GFButton KMOEFLLKHHA;

	private Image MFBAGCMNEOO;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NMLAAJIJKFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_GrpScore");
		MGEDGHNCIAE = EBPOFLJGDIC.GMBACJEEACH<Image>("m_ScoreIcon");
		BKPPDHDDHII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_GrpEnemyNum");
		HMOBMDCNOLG = EBPOFLJGDIC.GMBACJEEACH<Component>("m_GrpScoreText");
		DNJDEAPHCKG = EBPOFLJGDIC.GMBACJEEACH<Text>("m_GrpScoreTextNum");
		OKIBCJPDNPI = EBPOFLJGDIC.GMBACJEEACH<Image>("m_Icon");
		PDJECJLBDLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_LayOut");
		OBGGEHIHMLO = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TextAllScore");
		OKFLJFIDGIM = EBPOFLJGDIC.GMBACJEEACH<Animator>("m_Animator");
		PCIIBDAHOAK = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_NumReward");
		KMOEFLLKHHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("BtnScoreDetail");
		MFBAGCMNEOO = EBPOFLJGDIC.GMBACJEEACH<Image>("Icon_Item");
	}

	public OOHONGGMDCH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.WorldBoss != null)
		{
			HBJLOGLAMDP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.WorldBoss.KPHCPDGPJBC;
			FNLBLLNACJK = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.WorldBoss.PHFCPKNENHD;
		}
		JJDBINEHHEK = 0;
		JONNKNHHILO.Clear();
		IAOGDHBEHKC.Clear();
		FKJNDJFECAC.Clear();
		PDJECJLBDLD.gameObject.SetActive(value: false);
		DNJDEAPHCKG.text = "0";
		OBGGEHIHMLO.text = "0";
		PCIIBDAHOAK.text = "0";
		GNJCLHEMBNI();
		EDCPAHMMPKP(null);
		KMOEFLLKHHA.onClick.AddListener(GHBPCDDGILO);
	}

	private void IEHIOEDNFAH()
	{
		for (int i = 1; i < JONNKNHHILO.Count; i++)
		{
			uint num = JONNKNHHILO.get_Item(i);
			string value = FKJNDJFECAC.get_Item(i);
			uint value2 = IAOGDHBEHKC.get_Item(i);
			int num2 = i;
			while (num2 > 0 && JONNKNHHILO.get_Item(num2 - 1) >= num)
			{
				JONNKNHHILO.set_Item(num2, JONNKNHHILO.get_Item(num2 - 1));
				FKJNDJFECAC.set_Item(num2, FKJNDJFECAC.get_Item(num2 - 1));
				IAOGDHBEHKC.set_Item(num2, IAOGDHBEHKC.get_Item(num2 - 1));
				num2--;
			}
			JONNKNHHILO.set_Item(num2, num);
			FKJNDJFECAC.set_Item(num2, value);
			IAOGDHBEHKC.set_Item(num2, value2);
		}
	}

	public void MHEEICBDOEE()
	{
		JONNKNHHILO.Clear();
		IAOGDHBEHKC.Clear();
		FKJNDJFECAC.Clear();
		KMOEFLLKHHA.onClick.RemoveListener(GHBPCDDGILO);
	}

	private void GNJCLHEMBNI()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(HBJLOGLAMDP);
		if (dataById == null)
		{
			LoggerHelper.Error($"InitScore Error1 = {HBJLOGLAMDP}");
			return;
		}
		uint.TryParse(dataById.NEFPHCKAMHC, out var result);
		HIBAODKBFPJ = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(result);
		if (HIBAODKBFPJ == null)
		{
			LoggerHelper.Error($"InitScore Error2 = {HIBAODKBFPJ}");
			return;
		}
		uint num = HIBAODKBFPJ.PJNEHDNBLOL;
		OJNEHPBJOMA dataById2 = LKPKEOCIFAI.MBNMAAKDPEP.GetDataById(num);
		if (dataById2 == null)
		{
			LoggerHelper.Error($"InitScore Error3 = {num}");
			return;
		}
		uint key = HIBAODKBFPJ.INMCLHFMOMD;
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			LIHCODLJIHA dataById3 = LKPKEOCIFAI.HLBEBDAMFFM.GetDataById(item);
			if (dataById3 != null)
			{
				JONNKNHHILO.Add(dataById3.EGPHPDPKBGL);
				FKJNDJFECAC.Add(dataById3.OAHHPBPBHIC);
				dataById3.MJBEIBBKNIN.TryGetValue(key, out var value);
				IAOGDHBEHKC.Add(value);
			}
		}
		NMLAAJIJKFD.gameObject.SetActive(value: true);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(HIBAODKBFPJ.INMCLHFMOMD);
		if (oIJFLKHENML != null)
		{
			MFBAGCMNEOO.sprite = APCFNMEIDEM.NKNPPPJIJLH(oIJFLKHENML.GPCAEFFCAME);
		}
		IEHIOEDNFAH();
	}

	public void EDCPAHMMPKP(MJDGGFCLNLM IOJPEFJHEJM, bool FEFFIGKPGFD = false)
	{
		if (JONNKNHHILO.Count <= 0)
		{
			LoggerHelper.Error("UpdatePoint Error1");
			return;
		}
		uint num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		int num2 = 0;
		for (int i = 0; i < JONNKNHHILO.Count; i++)
		{
			if (num >= JONNKNHHILO.get_Item(i))
			{
				num2 = i;
			}
		}
		JJDBINEHHEK = num2 + 1;
		PDJECJLBDLD.gameObject.SetActive(num2 != JONNKNHHILO.Count - 1);
		DNJDEAPHCKG.text = num.ToString();
		OBGGEHIHMLO.text = JONNKNHHILO.get_Item((num2 + 1 <= JONNKNHHILO.Count - 1) ? (num2 + 1) : 0).ToString();
		OKIBCJPDNPI.sprite = APCFNMEIDEM.CBCCOEEJCOB(FKJNDJFECAC.get_Item(num2));
		uint num3 = IAOGDHBEHKC.get_Item(num2);
		if (num > HIBAODKBFPJ.BHFAEAPFLME)
		{
			foreach (KeyValuePair<uint, uint> item in HIBAODKBFPJ.JMPDBBFKALH)
			{
				num3 += (num - HIBAODKBFPJ.BHFAEAPFLME) / HIBAODKBFPJ.AENPHEFPABL * item.Value;
			}
		}
		PCIIBDAHOAK.text = num3.ToString();
	}

	private void GHBPCDDGILO()
	{
		if (HIBAODKBFPJ != null)
		{
			APDCPECLNOM.BDAMPMGHHOH lCHDHKPOFMB = new APDCPECLNOM.BDAMPMGHHOH
			{
				MDDNBMECBEA = HIBAODKBFPJ.BJHIGAPDGBP
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossGradeRewardDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}
}
