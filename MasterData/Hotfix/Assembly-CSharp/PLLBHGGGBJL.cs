using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class PLLBHGGGBJL
{
	private GameObject AAFLPOEJELP;

	private Transform KLPGFNDEGJJ;

	private Text GOLAOIABNFD;

	private Text IMGJCKONECM;

	private Text JIFEBAJMEEG;

	private Button GELJCKBHANP;

	private Button IDEGHNMGLJJ;

	private Button LHEPEPJIIFC;

	private Button OCPCNKCCLEC;

	private Animator ANJDCPMPNAG;

	private int OOLPAAIEAAJ = 1;

	private Action<int> HGFDEGLCFPL;

	private AJKNCHEJGEA LJEFNMPCFPK;

	private VoiceSelectionDialog_Gamepad EDDGHMEEFIJ;

	private void LJLDPFBDFLA()
	{
		OOLPAAIEAAJ = 2;
		IDEGHNMGLJJ.interactable = false;
		GELJCKBHANP.interactable = true;
		if (LHEPEPJIIFC != null)
		{
			LHEPEPJIIFC.interactable = true;
		}
	}

	public PLLBHGGGBJL(GameObject BPNAMLNEDMJ)
	{
		AAFLPOEJELP = BPNAMLNEDMJ;
		KLPGFNDEGJJ = AAFLPOEJELP.transform;
	}

	public void FMNPIBMJGPF()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			EDDGHMEEFIJ = KLPGFNDEGJJ.gameObject.GGIKAPJFCNL<VoiceSelectionDialog_Gamepad>();
			EDDGHMEEFIJ.COLDJCAAFOG();
		}
	}

	private void FNKKLBPNIKE()
	{
		OOLPAAIEAAJ = 1;
		GELJCKBHANP.interactable = false;
		IDEGHNMGLJJ.interactable = true;
		if (LHEPEPJIIFC != null)
		{
			LHEPEPJIIFC.interactable = true;
		}
	}

	public void KDAKDFPOBIP(int JFDBEBMJNEE)
	{
		switch (JFDBEBMJNEE)
		{
		case 1:
			FNKKLBPNIKE();
			break;
		case 2:
			LJLDPFBDFLA();
			break;
		case 3:
			BJCCJCMKEBB();
			break;
		}
	}

	private void BJCCJCMKEBB()
	{
		OOLPAAIEAAJ = 3;
		if (LHEPEPJIIFC != null)
		{
			LHEPEPJIIFC.interactable = false;
		}
		IDEGHNMGLJJ.interactable = true;
		GELJCKBHANP.interactable = true;
	}

	[CompilerGenerated]
	private void IBHGBMELOBN(object DMLAAAJAFLL)
	{
		HGFDEGLCFPL?.Invoke(OOLPAAIEAAJ);
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		GOLAOIABNFD.text = FGEANDDHBBM;
	}

	public void BECGLGNGOJH(string IBAPAHJJGCJ, string NMFMCIGCHPL, string DGLMLBKOAGM, string FGEANDDHBBM, string LBAGFFMFJLC, string DGHIOOJCBNJ, string LAFKKELAGDP, Action<int> CAEMJOJBBLP)
	{
		HGFDEGLCFPL = CAEMJOJBBLP;
		GOLAOIABNFD = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpTop/GrpText/TitleText").GetComponent<Text>();
		GOLAOIABNFD.text = FGEANDDHBBM;
		IMGJCKONECM = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/GrpText/Text_Content").GetComponent<Text>();
		IMGJCKONECM.text = LBAGFFMFJLC;
		JIFEBAJMEEG = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/GrpTip/Text_Tip").GetComponent<Text>();
		JIFEBAJMEEG.text = DGHIOOJCBNJ;
		OCPCNKCCLEC = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpAction/BtnConfirm/Btn_Confirm").GetComponent<Button>();
		OCPCNKCCLEC.onClick.AddListener(GBNMEDNDDCO);
		OCPCNKCCLEC.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>().text = LAFKKELAGDP;
		Transform transform = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/Btn_VoiceSel_1");
		if (transform == null)
		{
			transform = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/GrpBtn/Btn_VoiceSel_1");
		}
		GELJCKBHANP = transform.GetComponent<Button>();
		GELJCKBHANP.onClick.AddListener(FNKKLBPNIKE);
		GELJCKBHANP.transform.Find("Root/Text_Name").GetComponent<Text>().text = IBAPAHJJGCJ;
		Transform transform2 = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/Btn_VoiceSel_2");
		if (transform2 == null)
		{
			transform2 = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/GrpBtn/Btn_VoiceSel_2");
		}
		IDEGHNMGLJJ = transform2.GetComponent<Button>();
		IDEGHNMGLJJ.onClick.AddListener(LJLDPFBDFLA);
		IDEGHNMGLJJ.transform.Find("Root/Text_Name").GetComponent<Text>().text = NMFMCIGCHPL;
		if (!string.IsNullOrEmpty(DGLMLBKOAGM))
		{
			Transform transform3 = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/GrpBtn/Btn_VoiceSel_3");
			if (transform3 != null)
			{
				LHEPEPJIIFC = transform3.GetComponent<Button>();
				LHEPEPJIIFC.onClick.AddListener(BJCCJCMKEBB);
				LHEPEPJIIFC.transform.Find("Root/Text_Name").GetComponent<Text>().text = DGLMLBKOAGM;
				transform3.gameObject.SetActive(value: true);
			}
		}
		ANJDCPMPNAG = KLPGFNDEGJJ.transform.Find("Root").GetComponent<Animator>();
		ANJDCPMPNAG.Rebind();
		if (LJEFNMPCFPK != null && !LJEFNMPCFPK.LLLONELJNAG)
		{
			LJEFNMPCFPK.OFCHJEBIIKP();
			LJEFNMPCFPK = null;
		}
	}

	public void NLIODEOLIOF(string FCMKJABEDAA)
	{
		IMGJCKONECM.text = FCMKJABEDAA;
	}

	private void GBNMEDNDDCO()
	{
		ANJDCPMPNAG.SetTrigger("ComDialog_FadeOut");
		if (LJEFNMPCFPK != null && !LJEFNMPCFPK.LLLONELJNAG)
		{
			LJEFNMPCFPK.OFCHJEBIIKP();
		}
		LJEFNMPCFPK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.33f, (object DMLAAAJAFLL) =>
		{
			HGFDEGLCFPL?.Invoke(OOLPAAIEAAJ);
		});
	}

	public void ENGADFKMDHK()
	{
		if (AAFLPOEJELP != null)
		{
			UnityEngine.Object.Destroy(AAFLPOEJELP);
		}
	}
}
