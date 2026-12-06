using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class OKJAEEFKANL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum AKAEIDDGFMK
	{
		normal,
		SkilldidntAllrelase,
		error
	}

	private Text FAFHHANFBKF;

	private GameObject GMGAKPLGPJB;

	private Text GCALBGDKLEA;

	private GameObject IEHAHAIJGOI;

	private GameObject EGKPLGJFMFM;

	private Text HMIJDBFBMJL;

	private GameObject ICNPDDBHCOG;

	private GameObject EMOKAOOEKEJ;

	private GameObject KEDAGGPGPHP;

	private GameObject JNAPGKNPNLG;

	private GameObject LKNDLBCBFMK;

	private FEKEBOEHCEH DGGKJLAPOAN;

	private List<string> AENFLHHCOKN;

	private float FBALENCNIMD;

	private float BKFDDKDMDFJ;

	private bool GBDJPBFPMOJ;

	private bool NFNPHJMKDHO;

	private float PJGHHDKPGFI;

	private bool DEGFLEKKMCL;

	private List<uint> KKBHEAHGIJI;

	private int EGJDDMCBANP;

	protected OGNDAJIEOHA IMGJCKONECM = Singleton<OGNDAJIEOHA>.Instance;

	private List<uint> DMNJEMIJCHE;

	private void PNEJMFEDOKE()
	{
		GCALBGDKLEA.text = "";
		GCALBGDKLEA.text += "当前未使用技能Id ：\n";
		StringBuilder stringBuilder = new StringBuilder();
		foreach (uint item in DMNJEMIJCHE)
		{
			stringBuilder.Append("id:" + item + "\n");
		}
		GCALBGDKLEA.text += stringBuilder.ToString();
	}

	private void FGHCAAIIIOH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<HCMEGELGGDA> list = new List<HCMEGELGGDA>();
		List<HCMEGELGGDA> list2 = new List<HCMEGELGGDA>();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(StageSide.Player1, list);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(StageSide.Player2, list2);
		List<HCMEGELGGDA> list3 = new List<HCMEGELGGDA>();
		list3.AddRange(list);
		list3.AddRange(list2);
		foreach (HCMEGELGGDA item in list3)
		{
			HKGPJAKNMDP hKGPJAKNMDP = item.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill);
			if (hKGPJAKNMDP != null && !DMNJEMIJCHE.Contains(hKGPJAKNMDP.IMMLAELBCLA))
			{
				DMNJEMIJCHE.Add(hKGPJAKNMDP.IMMLAELBCLA);
			}
			hKGPJAKNMDP = item.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill);
			if (hKGPJAKNMDP != null && !DMNJEMIJCHE.Contains(hKGPJAKNMDP.IMMLAELBCLA))
			{
				DMNJEMIJCHE.Add(hKGPJAKNMDP.IMMLAELBCLA);
			}
			hKGPJAKNMDP = item.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill2);
			if (hKGPJAKNMDP != null && !DMNJEMIJCHE.Contains(hKGPJAKNMDP.IMMLAELBCLA))
			{
				DMNJEMIJCHE.Add(hKGPJAKNMDP.IMMLAELBCLA);
			}
			hKGPJAKNMDP = item.PMLGOPCMMLM(JBIKOJNGKIP.SuperSkill);
			if (hKGPJAKNMDP != null && !DMNJEMIJCHE.Contains(hKGPJAKNMDP.IMMLAELBCLA))
			{
				DMNJEMIJCHE.Add(hKGPJAKNMDP.IMMLAELBCLA);
			}
		}
		HEMMCNGGHCH.PBOABAMAOFD(ENINKFIDFBJ, EAJJHEHKJAO);
		IEHAHAIJGOI.SetActive(value: true);
		DEGFLEKKMCL = true;
		Singleton<MessageSystemEx>.Instance.AddListener(636u, NJHKEBFINGE);
		ICNPDDBHCOG.SetActive(value: false);
		PNEJMFEDOKE();
	}

	protected override void FAGHHFMMNLH()
	{
		DGGKJLAPOAN = FEKEBOEHCEH.IMEHFOJFKKB;
		Transform transform = MLLNNPOCEDM.transform;
		FAFHHANFBKF = transform.Find("ErrorLog/Scroll View/Viewport/ErrorLogText").GetComponent<Text>();
		GMGAKPLGPJB = transform.Find("ErrorLog").gameObject;
		GCALBGDKLEA = transform.Find("SkillInfoText").GetComponent<Text>();
		IEHAHAIJGOI = transform.Find("SkillInfoText").gameObject;
		EGKPLGJFMFM = transform.Find("WinButton").gameObject;
		HMIJDBFBMJL = transform.Find("WinButton/WinButtonText").GetComponent<Text>();
		EventTriggerListener.GMBACJEEACH(EGKPLGJFMFM).onClick = PNPEPPMDDPG;
		ICNPDDBHCOG = transform.Find("BirthGrid").gameObject;
		EMOKAOOEKEJ = transform.Find("BirthGrid/BirthGrid1_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(EMOKAOOEKEJ).onClick = CMBFIAAKFCD;
		KEDAGGPGPHP = transform.Find("BirthGrid/BirthGrid2_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(KEDAGGPGPHP).onClick = CMBFIAAKFCD;
		JNAPGKNPNLG = transform.Find("BirthGrid/BirthGrid3_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(JNAPGKNPNLG).onClick = CMBFIAAKFCD;
		LKNDLBCBFMK = transform.Find("BirthGrid/BirthGrid4_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(LKNDLBCBFMK).onClick = CMBFIAAKFCD;
		EGKPLGJFMFM.SetActive(value: false);
		GMGAKPLGPJB.SetActive(value: false);
		IEHAHAIJGOI.SetActive(value: false);
		ICNPDDBHCOG.SetActive(value: false);
		AENFLHHCOKN = new List<string>();
		DMNJEMIJCHE = new List<uint>();
		KKBHEAHGIJI = new List<uint>();
		Singleton<MessageSystemEx>.Instance.AddListener(601u, HKCLEOAAFJN);
		Singleton<MessageSystemEx>.Instance.AddListener(69u, FGHCAAIIIOH);
		Singleton<MessageSystemEx>.Instance.AddListener(101139u, JOCDAKJOIGK);
		Singleton<MessageSystemEx>.Instance.AddListener(101163u, HKCLEOAAFJN);
		Singleton<MessageSystemEx>.Instance.AddListener(101162u, HKCLEOAAFJN);
	}

	public OKJAEEFKANL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void NLOMEKAMLGJ(AKAEIDDGFMK EELCFJLJJIL)
	{
		switch (EELCFJLJJIL)
		{
		case AKAEIDDGFMK.normal:
			HMIJDBFBMJL.text = "关卡id:" + IMGJCKONECM.PLIAKPIMEOB.IHCHOJFOAAJ + "\n胜利类型：正常胜利\n";
			break;
		case AKAEIDDGFMK.SkilldidntAllrelase:
			HMIJDBFBMJL.text = "关卡id:" + IMGJCKONECM.PLIAKPIMEOB.IHCHOJFOAAJ + "\n胜利类型：技能未释放完成，但未卡死，可查看截图查看未释放技能id\n";
			break;
		case AKAEIDDGFMK.error:
			HMIJDBFBMJL.text = "关卡id:" + IMGJCKONECM.PLIAKPIMEOB.IHCHOJFOAAJ + "\n胜利类型：有严重卡死bug，但仍能呼出ui，程序未崩溃\n";
			break;
		}
		EGKPLGJFMFM.SetActive(value: true);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HEMMCNGGHCH.APBNOPOMBLJ();
		Singleton<MessageSystemEx>.Instance.RemoveListener(636u, NJHKEBFINGE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(69u, FGHCAAIIIOH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(601u, HKCLEOAAFJN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101139u, JOCDAKJOIGK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101163u, HKCLEOAAFJN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101162u, HKCLEOAAFJN);
	}

	private void EAJJHEHKJAO(string FJPEDDJOIPP, string OKCDJEBPNLL)
	{
		PJGHHDKPGFI = 0f;
	}

	private void JOCDAKJOIGK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ICNPDDBHCOG.SetActive(value: true);
		EMOKAOOEKEJ.SetActive(value: false);
		KEDAGGPGPHP.SetActive(value: false);
		JNAPGKNPNLG.SetActive(value: false);
		LKNDLBCBFMK.SetActive(value: false);
		HHJMIOFNAOC gGOAFPJADHM = IMGJCKONECM.MKFKIGOPDGB.GGOAFPJADHM;
		HNOIJIAPLAD hNOIJIAPLAD = IMGJCKONECM.PLIAKPIMEOB;
		EGJDDMCBANP = (int)hNOIJIAPLAD.OFPNIJOJJPE;
		string[] array = gGOAFPJADHM.FHAKNGFCEGG.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		foreach (string dCAPJGFNDFA in array)
		{
			LMCGCNEBIEH lMCGCNEBIEH = new LMCGCNEBIEH(dCAPJGFNDFA);
			KKBHEAHGIJI.Add((uint)lMCGCNEBIEH.OGCDMPENHOI);
		}
		switch (KKBHEAHGIJI.Count)
		{
		case 1:
			EMOKAOOEKEJ.SetActive(value: true);
			break;
		case 2:
			EMOKAOOEKEJ.SetActive(value: true);
			KEDAGGPGPHP.SetActive(value: true);
			break;
		case 3:
			EMOKAOOEKEJ.SetActive(value: true);
			KEDAGGPGPHP.SetActive(value: true);
			JNAPGKNPNLG.SetActive(value: true);
			break;
		case 4:
			EMOKAOOEKEJ.SetActive(value: true);
			KEDAGGPGPHP.SetActive(value: true);
			JNAPGKNPNLG.SetActive(value: true);
			LKNDLBCBFMK.SetActive(value: true);
			break;
		case 0:
			Debug.LogError("检查对应关卡的stagecogfigdata是否合法");
			break;
		default:
			EMOKAOOEKEJ.SetActive(value: true);
			KEDAGGPGPHP.SetActive(value: true);
			JNAPGKNPNLG.SetActive(value: true);
			LKNDLBCBFMK.SetActive(value: true);
			break;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (GBDJPBFPMOJ && !GMGAKPLGPJB.activeInHierarchy)
		{
			BKFDDKDMDFJ += Time.deltaTime;
		}
		if (NFNPHJMKDHO)
		{
			FBALENCNIMD += Time.deltaTime;
		}
		if (DEGFLEKKMCL)
		{
			PJGHHDKPGFI += Time.deltaTime;
		}
		if (PJGHHDKPGFI > 120f)
		{
			Debug.LogError("游戏进程疑似卡死，将尝试执行直接胜利");
			DEGFLEKKMCL = false;
			PJGHHDKPGFI = 0f;
		}
	}

	private void NJHKEBFINGE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (DMNJEMIJCHE.Count == 0)
		{
			NLOMEKAMLGJ(AKAEIDDGFMK.normal);
		}
		else if (IMGJCKONECM.FLELAEACHCH >= 6 || IMGJCKONECM.FLELAEACHCH >= EGJDDMCBANP - 1)
		{
			NLOMEKAMLGJ(AKAEIDDGFMK.SkilldidntAllrelase);
		}
		else if (DMNJEMIJCHE.Contains((uint)IHIJNGMLPPK.NGKDJOAJPGD))
		{
			DMNJEMIJCHE.Remove((uint)IHIJNGMLPPK.NGKDJOAJPGD);
			PNEJMFEDOKE();
		}
	}

	private void ENINKFIDFBJ(string FJPEDDJOIPP, string OKCDJEBPNLL)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (AENFLHHCOKN.Count == 0 && DGGKJLAPOAN.GEMMGAOHNKD != null)
		{
			GBDJPBFPMOJ = true;
			stringBuilder.Append("当前关卡ID:  " + DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM).IHCHOJFOAAJ + "\n");
		}
		else
		{
			stringBuilder.Append("当前关卡ID:  " + IMGJCKONECM.PLIAKPIMEOB.IHCHOJFOAAJ + "\n");
		}
		stringBuilder.Append($"[{HEMMCNGGHCH.JCNEEEEHPJA()}]  {FJPEDDJOIPP}\n");
		stringBuilder.Append(OKCDJEBPNLL + "\n");
		AENFLHHCOKN.Add(stringBuilder.ToString());
	}

	private void PNPEPPMDDPG(GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.activeInHierarchy)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(230003u, this);
			PDOCNHDPILG.DLPJCGHFIBL("执行游戏直接胜利命令！");
			if (DGGKJLAPOAN.GEMMGAOHNKD != null)
			{
				DGGKJLAPOAN.KPECFMDAACM++;
			}
			BPNAMLNEDMJ.SetActive(value: false);
		}
		else
		{
			Debug.LogError("无效的点击");
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITestDebugLogPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	private void CMBFIAAKFCD(GameObject BPNAMLNEDMJ)
	{
		switch (BPNAMLNEDMJ.name)
		{
		case "BirthGrid1_Btn":
			Singleton<MessageSystemEx>.Instance.SendMessage(101155u, KKBHEAHGIJI.get_Item(0));
			break;
		case "BirthGrid2_Btn":
			Singleton<MessageSystemEx>.Instance.SendMessage(101155u, KKBHEAHGIJI.get_Item(1));
			break;
		case "BirthGrid3_Btn":
			Singleton<MessageSystemEx>.Instance.SendMessage(101155u, KKBHEAHGIJI.get_Item(2));
			break;
		case "BirthGrid4_Btn":
			Singleton<MessageSystemEx>.Instance.SendMessage(101155u, KKBHEAHGIJI.get_Item(3));
			break;
		}
	}

	private void HKCLEOAAFJN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(636u, NJHKEBFINGE);
		EGKPLGJFMFM.SetActive(value: false);
		GMGAKPLGPJB.SetActive(value: false);
		IEHAHAIJGOI.SetActive(value: false);
		ICNPDDBHCOG.SetActive(value: false);
		AENFLHHCOKN.Clear();
		DMNJEMIJCHE.Clear();
		KKBHEAHGIJI.Clear();
		HEMMCNGGHCH.APBNOPOMBLJ();
	}
}
