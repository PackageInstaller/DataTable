using UnityEngine;
using UnityEngine.UI;

public class GNHOCDIHHHF : NAIFFOOKIGF
{
	public Animator JODIKCJCEIP;

	public Transform KNFFJDIGHPM;

	public Button JHMFOGPNHGI;

	public Button BJDPBHMGDGL;

	public Button BOCMNINGBAF;

	public Text JBNALBCLBPP;

	public Transform POHDAALIPAI;

	public Transform DEMAKMFEPDE;

	public GraphicRaycaster ILEIMGNMGCK;

	public override void BECGLGNGOJH()
	{
		EFPEFLMBJKD = GLBFMEOGCKC.GetComponent<RectTransform>();
		ILEIMGNMGCK = GLBFMEOGCKC.GetComponent<GraphicRaycaster>();
		FGEANDDHBBM = GLBFMEOGCKC.Find("Root/GrpDialog/GrpTop/GrpText/TitleText").GetComponent<Text>();
		FCMKJABEDAA = GLBFMEOGCKC.Find("Root/GrpDialog/GrpCenter/GrpText/Text_Content").GetComponent<Text>();
		KNFFJDIGHPM = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/Trans_BtnCancel").GetComponent<Transform>();
		POHDAALIPAI = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/BtnConfirm").GetComponent<Transform>();
		DEMAKMFEPDE = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/Trans_BtnGoTo").GetComponent<Transform>();
		UIContainer component = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/Trans_BtnCancel").GetComponent<UIContainer>();
		NFMCFCNNHEJ = component.BAELAHFIHKD();
		CFAPJIEOAIL = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/Trans_BtnCancel/Btn_Content/Root/GrpText/Text_Name").GetComponent<Text>();
		NFMCFCNNHEJ.onClick.AddListener(MessageBox.JOLABLNNLPK);
		UIContainer component2 = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/BtnConfirm").GetComponent<UIContainer>();
		LAFKKELAGDP = component2.BAELAHFIHKD();
		FABBDANKDNG = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/BtnConfirm/Btn_Content/Root/GrpText/Text_Name").GetComponent<Text>();
		LAFKKELAGDP.onClick.AddListener(MessageBox.HOLNGGADBOO);
		UIContainer component3 = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/Trans_BtnGoTo").GetComponent<UIContainer>();
		BOCMNINGBAF = component3.BAELAHFIHKD();
		JBNALBCLBPP = GLBFMEOGCKC.Find("Root/GrpDialog/GrpAction/Trans_BtnGoTo/Btn_Content/Root/GrpText/Text_Name").GetComponent<Text>();
		BOCMNINGBAF.onClick.AddListener(MessageBox.HOLNGGADBOO);
		JHMFOGPNHGI = GLBFMEOGCKC.Find("Root/GrpBg/Btn_Close").GetComponent<Button>();
		JHMFOGPNHGI.onClick.AddListener(MessageBox.JOLABLNNLPK);
		BJDPBHMGDGL = MHCKECCEIAH.LAHMENLJLNI(GLBFMEOGCKC.Find("Root/GrpDialog/GrpTop/GrpClose"));
		BJDPBHMGDGL.onClick.AddListener(MessageBox.JOLABLNNLPK);
		JODIKCJCEIP = GLBFMEOGCKC.Find("Root").GetComponent<Animator>();
	}

	public GNHOCDIHHHF(GameObject JNGEDDIBDCA)
	{
		//IL_0006: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (2u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < -91)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}
}
