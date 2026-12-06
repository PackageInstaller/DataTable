using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class LBCCEJJHPBL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text LIJHOIDIKBE;

	private Text IMKNDNCOJMB;

	private SmoothMask BOLABKBLEEL;

	private Text JIPLKIOJCBJ;

	private CEMMFAGMBBM.AJIFLNNCBCG DCNCKLOKFJM;

	private CEMMFAGMBBM KJLGBDPPDOH;

	public LBCCEJJHPBL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		KJLGBDPPDOH = (CEMMFAGMBBM)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		BOLABKBLEEL = MLLNNPOCEDM.transform.Find("Root/GrpBottom/Slider/AreaMask").GetComponent<SmoothMask>();
		if (BOLABKBLEEL != null)
		{
			BOLABKBLEEL.FillAmount = 0f;
		}
		JIPLKIOJCBJ = MLLNNPOCEDM.transform.Find("Root/GrpBottom/Slider/NumText/Text_UpdateNumber").GetComponent<Text>();
		IMKNDNCOJMB = MLLNNPOCEDM.transform.Find("Root/GrpBottom/LoadingText/Text_Num").GetComponent<Text>();
		LIJHOIDIKBE = MLLNNPOCEDM.transform.Find("Root/GrpBottom/LoadingText/Text_Name").GetComponent<Text>();
		DPAMIIJGJDB(CEMMFAGMBBM.AJIFLNNCBCG.Downloading);
	}

	protected override void LKOLLIOIEBI()
	{
		switch (DCNCKLOKFJM)
		{
		case CEMMFAGMBBM.AJIFLNNCBCG.Downloading:
			if (KJLGBDPPDOH.GBJAKENCAAA())
			{
				KJLGBDPPDOH.CECOBJBHBGA();
				DPAMIIJGJDB(CEMMFAGMBBM.AJIFLNNCBCG.CalculateMd5);
				BOLABKBLEEL.FillAmount = 1f;
				if (JIPLKIOJCBJ != null)
				{
					JIPLKIOJCBJ.text = "100%";
				}
				long num = KJLGBDPPDOH.NPPNHNAHGFF() / 1024 / 1024;
				IMKNDNCOJMB.text = $"[{num}MB/{num}MB]";
			}
			else
			{
				BOLABKBLEEL.FillAmount = KJLGBDPPDOH.AAJJEFCHHEO();
				if (JIPLKIOJCBJ != null)
				{
					JIPLKIOJCBJ.text = Mathf.FloorToInt(KJLGBDPPDOH.AAJJEFCHHEO() * 100f) + "%";
				}
				IMKNDNCOJMB.text = $"[{KJLGBDPPDOH.NIBCCJHDOKG() / 1024 / 1024}MB/{KJLGBDPPDOH.NPPNHNAHGFF() / 1024 / 1024}MB]";
			}
			break;
		case CEMMFAGMBBM.AJIFLNNCBCG.CalculateMd5:
			KJLGBDPPDOH.LKDHGMAEBKI();
			if (KJLGBDPPDOH.JMMMGMMFLNN())
			{
				KJLGBDPPDOH.JLAEICKHJAJ();
				DPAMIIJGJDB(CEMMFAGMBBM.AJIFLNNCBCG.UnZip);
			}
			break;
		case CEMMFAGMBBM.AJIFLNNCBCG.UnZip:
			KJLGBDPPDOH.IJKKNMGNEDI();
			if (KJLGBDPPDOH.EEKHENGNOEL())
			{
				DPAMIIJGJDB(CEMMFAGMBBM.AJIFLNNCBCG.Finish);
				BOLABKBLEEL.FillAmount = 1f;
				if (JIPLKIOJCBJ != null)
				{
					JIPLKIOJCBJ.text = "100%";
				}
				IMKNDNCOJMB.text = $"{KJLGBDPPDOH.HMAEGCOBEND()}/{KJLGBDPPDOH.HMAEGCOBEND()}";
			}
			else
			{
				BOLABKBLEEL.FillAmount = KJLGBDPPDOH.KABNDCDKIEJ();
				if (JIPLKIOJCBJ != null)
				{
					JIPLKIOJCBJ.text = Mathf.FloorToInt(KJLGBDPPDOH.KABNDCDKIEJ() * 100f) + "%";
				}
				IMKNDNCOJMB.text = $"{KJLGBDPPDOH.OCDIALAOAGC()}/{KJLGBDPPDOH.HMAEGCOBEND()}";
			}
			break;
		case CEMMFAGMBBM.AJIFLNNCBCG.Finish:
			KJLGBDPPDOH.FDGDNCIGGFN();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			DCNCKLOKFJM = CEMMFAGMBBM.AJIFLNNCBCG.None;
			break;
		case CEMMFAGMBBM.AJIFLNNCBCG.None:
			break;
		}
	}

	private void EFPAEFDILLE(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void DPAMIIJGJDB(CEMMFAGMBBM.AJIFLNNCBCG DCNCKLOKFJM)
	{
		this.DCNCKLOKFJM = DCNCKLOKFJM;
		switch (DCNCKLOKFJM)
		{
		case CEMMFAGMBBM.AJIFLNNCBCG.Downloading:
			LIJHOIDIKBE.text = HOMJKCMHFCE.OEFJKLGKDEC(901050);
			break;
		case CEMMFAGMBBM.AJIFLNNCBCG.UnZip:
			LIJHOIDIKBE.text = HOMJKCMHFCE.OEFJKLGKDEC(901051);
			break;
		case CEMMFAGMBBM.AJIFLNNCBCG.Finish:
			LIJHOIDIKBE.text = HOMJKCMHFCE.OEFJKLGKDEC(901052);
			break;
		case CEMMFAGMBBM.AJIFLNNCBCG.CalculateMd5:
			break;
		}
	}

	public override void CBBBACEDFIK(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
	{
		BFNMHCFDELN = APPKLJPNHMB.LoadResource;
		string text = "InnerRes/HotUpdateRes/UIUpdatePanelV2";
		GameObject gameObject = Resources.Load(text) as GameObject;
		if (!(gameObject == null))
		{
			GameObject pDPDNNHGBML = Object.Instantiate(gameObject);
			KHFKMDGIENM(text, pDPDNNHGBML, null, GGFGOGAMPAF: true);
			CALAGKJPPDG.HHJFKIFEALP();
		}
	}
}
