using System.Text;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class IAOCHJDBKLN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GameObject CHACLAKJJDD;

	private GameObject KLBJPEEAAFA;

	private GameObject HFFAPBFLEDK;

	private GameObject OIFEMNBHCOJ;

	private GameObject KHKCDAEGEOA;

	private GameObject OMHMKCGEOMG;

	private GameObject GLFMLGCIADH;

	private GameObject LMCHJEKKPDP;

	private GameObject CFPKPNBGKHF;

	private GameObject KCIBIPOACHI;

	private Text PCDGAAPHMPL;

	private GameObject KDNKOHIIHFB;

	private GameObject LOJILHMOOMC;

	private GameObject DALPMMPFECP;

	private GameObject GGMBBFPLMHH;

	private GameObject MMABMKNFHBL;

	private InputField CKNCGJIJADO;

	private GameObject GJIFDNLEKAD;

	private Toggle LEGGLDIIOOI;

	private FEKEBOEHCEH DGGKJLAPOAN;

	private void FMJCAONMDDD(GameObject BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAutoLevelTestPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
	}

	private void HJHDDLKDLGK(GameObject BPNAMLNEDMJ)
	{
		if (DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM) != null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAutoLevelTestPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
			if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(38, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITestDebugLogPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			}
			Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM));
		}
	}

	private void BNIEMBPDKKJ(GameObject BPNAMLNEDMJ)
	{
		DGGKJLAPOAN.GLMCAEMBPPJ(uint.Parse(CKNCGJIJADO.text));
		PLBBKJLKILB();
	}

	private void PLBBKJLKILB()
	{
		if (DGGKJLAPOAN.PFNJHIGPEEN == FPBBCHCFICF.None)
		{
			LOJILHMOOMC.SetActive(value: true);
			KDNKOHIIHFB.SetActive(value: true);
			DALPMMPFECP.SetActive(value: true);
			PCDGAAPHMPL.text = "现在没有开启任何测试";
			MMABMKNFHBL.SetActive(value: false);
			return;
		}
		MMABMKNFHBL.SetActive(value: true);
		if (DGGKJLAPOAN.KPECFMDAACM == 0)
		{
			LOJILHMOOMC.SetActive(value: false);
		}
		else if (DGGKJLAPOAN.KPECFMDAACM == DGGKJLAPOAN.GEMMGAOHNKD.Count - 1)
		{
			KDNKOHIIHFB.SetActive(value: false);
		}
		else if (DGGKJLAPOAN.KPECFMDAACM >= DGGKJLAPOAN.GEMMGAOHNKD.Count)
		{
			KDNKOHIIHFB.SetActive(value: false);
			DALPMMPFECP.SetActive(value: false);
		}
		else
		{
			LOJILHMOOMC.SetActive(value: true);
			KDNKOHIIHFB.SetActive(value: true);
			DALPMMPFECP.SetActive(value: true);
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (DGGKJLAPOAN.KPECFMDAACM == 0)
		{
			stringBuilder.Append("没有前一关的数据\n");
		}
		else
		{
			stringBuilder.Append("前一关数据:\nstageid:" + DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM - 1).IHCHOJFOAAJ + "\n关卡名：" + JPKBLHJDOAI.MEKONCAOKFG(DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM - 1).LOFOELMBDBM) + "\n关卡通关目标：" + JPKBLHJDOAI.MEKONCAOKFG(DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM - 1).JAHKKHCNIIK) + "\n");
		}
		if (DGGKJLAPOAN.KPECFMDAACM >= DGGKJLAPOAN.GEMMGAOHNKD.Count)
		{
			stringBuilder.Append("\n没有当前选中的数据，测试已完成\n");
		}
		else
		{
			stringBuilder.Append("\n当前选中关数据:\nstageid:" + DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM).IHCHOJFOAAJ + "\n关卡名：" + JPKBLHJDOAI.MEKONCAOKFG(DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM).LOFOELMBDBM) + "\n关卡通关目标：" + JPKBLHJDOAI.MEKONCAOKFG(DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM).JAHKKHCNIIK) + "\n");
		}
		PCDGAAPHMPL.text = stringBuilder.ToString();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MMABMKNFHBL.SetActive(value: false);
		PLBBKJLKILB();
		PPDHGIFLOHK();
	}

	private void JOFAGAHFAIK(GameObject BPNAMLNEDMJ)
	{
		if (DGGKJLAPOAN.KPECFMDAACM - 1 >= 0 && DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM - 1) != null)
		{
			DGGKJLAPOAN.KPECFMDAACM--;
			PLBBKJLKILB();
		}
		else
		{
			Debug.LogError("前面的关卡已经没有了");
		}
	}

	public void CFAEKAPHDNF(bool IMBDBDFDNLH)
	{
		if (!IMBDBDFDNLH)
		{
			if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(38, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITestDebugLogPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			}
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITestDebugLogPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAutoLevelTestPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
		}
	}

	private void FPFGNECJIJM(GameObject BPNAMLNEDMJ)
	{
		if (DGGKJLAPOAN.KPECFMDAACM + 1 < DGGKJLAPOAN.GEMMGAOHNKD.Count && DGGKJLAPOAN.GEMMGAOHNKD.get_Item(DGGKJLAPOAN.KPECFMDAACM + 1) != null)
		{
			DGGKJLAPOAN.KPECFMDAACM++;
			PLBBKJLKILB();
		}
		else
		{
			Debug.LogError("后面的关卡已经没有了");
		}
	}

	private void NABFBPHDIDG(GameObject BPNAMLNEDMJ)
	{
		if (DGGKJLAPOAN.PFNJHIGPEEN == FPBBCHCFICF.None)
		{
			Debug.LogError("已经为无测试状态");
			return;
		}
		DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.None);
		DGGKJLAPOAN.KPECFMDAACM = 0;
		DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.None;
		MMABMKNFHBL.SetActive(value: false);
		PLBBKJLKILB();
		PPDHGIFLOHK();
	}

	private void MGNCDFAMIPM(GameObject BPNAMLNEDMJ)
	{
		if (DGGKJLAPOAN.PFNJHIGPEEN != FPBBCHCFICF.None)
		{
			Debug.LogError("已在运行相应的跑测，请勿重复点击" + DGGKJLAPOAN.PFNJHIGPEEN);
			return;
		}
		switch (BPNAMLNEDMJ.name)
		{
		case "StoryBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Story;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Story);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "HardmodeBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Hard;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Hard);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "GoldBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Gold;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Gold);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "ExpBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Exp;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Exp);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "DailyBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Daily;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Daily);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "WeaponBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Weapon;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Weapon);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "WeeklyBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Week;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Week);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "TowerBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.Tower;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Tower);
			MMABMKNFHBL.SetActive(value: true);
			break;
		case "AllBattle_Btn":
			DGGKJLAPOAN.PFNJHIGPEEN = FPBBCHCFICF.All;
			DGGKJLAPOAN.CPABKKAHHKM(FPBBCHCFICF.Tower);
			MMABMKNFHBL.SetActive(value: true);
			break;
		default:
			Debug.LogError("无效的点击");
			break;
		}
		DGGKJLAPOAN.KPECFMDAACM = 0;
		PLBBKJLKILB();
		PPDHGIFLOHK();
	}

	public IAOCHJDBKLN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		DGGKJLAPOAN = FEKEBOEHCEH.IMEHFOJFKKB;
		DGGKJLAPOAN.FGCEFJACDMB();
		Transform transform = MLLNNPOCEDM.transform;
		LEGGLDIIOOI = transform.Find("DebugToggle").gameObject.GetComponent<Toggle>();
		CHACLAKJJDD = transform.Find("BackButton").gameObject;
		EventTriggerListener.GMBACJEEACH(CHACLAKJJDD).onClick = FMJCAONMDDD;
		KLBJPEEAAFA = transform.Find("StoryBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(KLBJPEEAAFA).onClick = MGNCDFAMIPM;
		HFFAPBFLEDK = transform.Find("HardmodeBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(HFFAPBFLEDK).onClick = MGNCDFAMIPM;
		OIFEMNBHCOJ = transform.Find("GoldBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(OIFEMNBHCOJ).onClick = MGNCDFAMIPM;
		KHKCDAEGEOA = transform.Find("ExpBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(KHKCDAEGEOA).onClick = MGNCDFAMIPM;
		OMHMKCGEOMG = transform.Find("DailyBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(OMHMKCGEOMG).onClick = MGNCDFAMIPM;
		CFPKPNBGKHF = transform.Find("WeaponBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(CFPKPNBGKHF).onClick = MGNCDFAMIPM;
		LMCHJEKKPDP = transform.Find("WeeklyBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(LMCHJEKKPDP).onClick = MGNCDFAMIPM;
		GLFMLGCIADH = transform.Find("TowerBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(GLFMLGCIADH).onClick = MGNCDFAMIPM;
		KCIBIPOACHI = transform.Find("AllBattle_Btn").gameObject;
		EventTriggerListener.GMBACJEEACH(KCIBIPOACHI).onClick = MGNCDFAMIPM;
		PCDGAAPHMPL = transform.Find("Testinfo").GetComponent<Text>();
		KDNKOHIIHFB = transform.Find("SelectIndex/NextStage").gameObject;
		EventTriggerListener.GMBACJEEACH(KDNKOHIIHFB).onClick = FPFGNECJIJM;
		GGMBBFPLMHH = transform.Find("SelectIndex/Reset").gameObject;
		EventTriggerListener.GMBACJEEACH(GGMBBFPLMHH).onClick = NABFBPHDIDG;
		LOJILHMOOMC = transform.Find("SelectIndex/PreStage").gameObject;
		EventTriggerListener.GMBACJEEACH(LOJILHMOOMC).onClick = JOFAGAHFAIK;
		DALPMMPFECP = transform.Find("SelectIndex/TestCurStage").gameObject;
		EventTriggerListener.GMBACJEEACH(DALPMMPFECP).onClick = HJHDDLKDLGK;
		MMABMKNFHBL = transform.Find("SelectIndex").gameObject;
		CKNCGJIJADO = transform.Find("SelectIndex/InputField").GetComponent<InputField>();
		GJIFDNLEKAD = transform.Find("SelectIndex/Commit").gameObject;
		EventTriggerListener.GMBACJEEACH(GJIFDNLEKAD).onClick = BNIEMBPDKKJ;
		LEGGLDIIOOI.isOn = Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(37, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		LEGGLDIIOOI.onValueChanged.AddListener(CFAEKAPHDNF);
	}

	private void PPDHGIFLOHK()
	{
		KLBJPEEAAFA.SetActive(value: false);
		HFFAPBFLEDK.SetActive(value: false);
		OIFEMNBHCOJ.SetActive(value: false);
		KHKCDAEGEOA.SetActive(value: false);
		OMHMKCGEOMG.SetActive(value: false);
		GLFMLGCIADH.SetActive(value: false);
		CFPKPNBGKHF.SetActive(value: false);
		LMCHJEKKPDP.SetActive(value: false);
		KCIBIPOACHI.SetActive(value: false);
		switch (DGGKJLAPOAN.PFNJHIGPEEN)
		{
		case FPBBCHCFICF.None:
			KLBJPEEAAFA.SetActive(value: true);
			HFFAPBFLEDK.SetActive(value: true);
			OIFEMNBHCOJ.SetActive(value: true);
			KHKCDAEGEOA.SetActive(value: true);
			OMHMKCGEOMG.SetActive(value: true);
			GLFMLGCIADH.SetActive(value: true);
			KCIBIPOACHI.SetActive(value: true);
			CFPKPNBGKHF.SetActive(value: true);
			LMCHJEKKPDP.SetActive(value: true);
			break;
		case FPBBCHCFICF.Story:
			KLBJPEEAAFA.SetActive(value: true);
			break;
		case FPBBCHCFICF.Hard:
			HFFAPBFLEDK.SetActive(value: true);
			break;
		case FPBBCHCFICF.Gold:
			OIFEMNBHCOJ.SetActive(value: true);
			break;
		case FPBBCHCFICF.Exp:
			KHKCDAEGEOA.SetActive(value: true);
			break;
		case FPBBCHCFICF.Daily:
			OMHMKCGEOMG.SetActive(value: true);
			break;
		case FPBBCHCFICF.Tower:
			GLFMLGCIADH.SetActive(value: true);
			break;
		case FPBBCHCFICF.Weapon:
			CFPKPNBGKHF.SetActive(value: true);
			break;
		case FPBBCHCFICF.Week:
			LMCHJEKKPDP.SetActive(value: true);
			break;
		case FPBBCHCFICF.All:
			KCIBIPOACHI.SetActive(value: true);
			break;
		}
	}
}
