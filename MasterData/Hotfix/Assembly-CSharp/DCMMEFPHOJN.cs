using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCMMEFPHOJN
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	private Action<int> JKEHPFJFLLO;

	private bool OEDLBAHOGDB;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LGIJLGKEHGO;

	private Animator EOBHELMIIEL;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private Image NGKKLLIHJPG;

	private Image JHJOPCCDEON;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public void MPJLIKCKPBC(Action<int> FAPMMFAGJFE)
	{
		JKEHPFJFLLO = FAPMMFAGJFE;
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
	}

	public DCMMEFPHOJN(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = LFOBCGNGCPB;
	}

	public void OOBMAFNFHCM()
	{
		bool active = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(BJHIGAPDGBP).KGLGPCKECDN.Count > 0 && IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.HOGGEIMCDPG(BJHIGAPDGBP);
		HDNOCBKKKCH.gameObject.SetActive(active);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		KEPPEMGMLGD dataById = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(BJHIGAPDGBP);
		if (dataById == null)
		{
			return;
		}
		if (IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.IAGMEBGALIO(IHCHOJFOAAJ))
		{
			DCLHIBHKHKB.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
			if (dataById.JAPGHBLFAKE == 1)
			{
				HACMGHNIMIE("Normal");
			}
			else
			{
				HACMGHNIMIE("SideStory");
			}
			EOBHELMIIEL.SetBool("Bool", value: false);
		}
		else
		{
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(382008);
			HACMGHNIMIE("Lock");
			EOBHELMIIEL.SetBool("Bool", value: true);
		}
		OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NGKKLLIHJPG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconNormal");
		JHJOPCCDEON = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconSelected");
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		JKEHPFJFLLO?.Invoke(JGHOMMNALCB);
	}

	private void HACMGHNIMIE(string JJHIEGJDPCP)
	{
		NGKKLLIHJPG.sprite = APCFNMEIDEM.INFDKHBCLGO("Icon_Rogue2Event_" + JJHIEGJDPCP);
		JHJOPCCDEON.sprite = APCFNMEIDEM.INFDKHBCLGO("Icon_Rogue2Event_" + JJHIEGJDPCP + "_Sel");
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (OEDLBAHOGDB != AEGBDPPNNHC)
		{
			OEDLBAHOGDB = AEGBDPPNNHC;
			LGIJLGKEHGO.interactable = !OEDLBAHOGDB;
		}
	}
}
