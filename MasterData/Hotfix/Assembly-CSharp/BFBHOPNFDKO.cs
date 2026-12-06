using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal class BFBHOPNFDKO : NMLFELCLBME
{
	private RectTransform HFIPFIJPNDL;

	private RectTransform MPIJNJIAOMB;

	private Image GEIMLLHGDCC;

	private Text DCLHIBHKHKB;

	private Text MECHKOLEEEN;

	private Text GAPBBEOBNKF;

	private Button CDMHCAJBMCM;

	private Image JACADCHOLAN;

	private Image JLJOHOMBBEP;

	private ScrollListChild INCDIOFHGBK;

	private Text JEFNCPAIKOK;

	private Button BHMBNPHKLKN;

	private ScrollListChild LGGFPJCAEEH;

	private Animator IIELBLPBLKC;

	[CompilerGenerated]
	private JIOEMOJGLOI NGGLIJKDAJF__BackingField;

	[CompilerGenerated]
	private long KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private uint DIPNLCDEDGF__BackingField;

	private Action<BFBHOPNFDKO> ICOMKANJKCH;

	private Action<BFBHOPNFDKO> JMGILALIPHO;

	private Action<BFBHOPNFDKO> JPBPKPHINKP;

	private Action<BFBHOPNFDKO> KHAAKJAGLOG;

	private bool KAKLDOEMKAD;

	private PIIEKBFAJFM NKABNBLEBND;

	public JIOEMOJGLOI GBEIGCDOACF
	{
		[CompilerGenerated]
		get
		{
			return NGGLIJKDAJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGGLIJKDAJF__BackingField = value;
		}
	}

	public long OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJKMABMGCE__BackingField = value;
		}
	}

	public uint MGHHIKEPMBM
	{
		[CompilerGenerated]
		get
		{
			return DIPNLCDEDGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DIPNLCDEDGF__BackingField = value;
		}
	}

	public void PMIBPHFKOAG(bool NMBFAHLNFFF)
	{
		BHMBNPHKLKN.enabled = NMBFAHLNFFF;
	}

	public void LINKLEHOKJE(uint HIHOPLBLHGM)
	{
		MGHHIKEPMBM = HIHOPLBLHGM;
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
		OMPKIALFHKL = dataById.PLGPDIPMBIF;
		GBEIGCDOACF = JIOEMOJGLOI.Preset;
		NKABNBLEBND.PKBKGFGNFBL(dataById.FEEFMPNHIOM);
		MHCKECCEIAH.BOCIIACNIHB(BHMBNPHKLKN).onBeginDrag = BONEDDNPILJ;
		MHCKECCEIAH.BOCIIACNIHB(BHMBNPHKLKN).onDrag = OnDrag;
		MHCKECCEIAH.BOCIIACNIHB(BHMBNPHKLKN).onEndDrag = DIHJNMIPNJM;
	}

	protected override void IBFLLHDMMKE()
	{
		LGGFPJCAEEH.PNIJEOPHBEE();
		ICOMKANJKCH = null;
		JMGILALIPHO = null;
		JPBPKPHINKP = null;
		KHAAKJAGLOG = null;
		GBEIGCDOACF = JIOEMOJGLOI.None;
		OMPKIALFHKL = 0L;
		INCDIOFHGBK.PNIJEOPHBEE();
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM);
		buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Remove(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(JCHIPHEOOJO));
		base.IBFLLHDMMKE();
	}

	private void JCHIPHEOOJO(GameObject PJIBLJBPEAO)
	{
		if (GBEIGCDOACF == JIOEMOJGLOI.Preset)
		{
			Singleton<BAOMMGKLFOI>.Instance.HIIIEHMKNEK(MGHHIKEPMBM, 0u);
			return;
		}
		EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(OMPKIALFHKL);
		Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(hFFBNOLPGEK);
	}

	public void FPJAMOLLBHO(bool DOGCAADHEGM)
	{
		IIELBLPBLKC.ResetTrigger("Highlighted");
		IIELBLPBLKC.ResetTrigger("Disabled");
		IIELBLPBLKC.ResetTrigger("Normal");
		if (DOGCAADHEGM)
		{
			IIELBLPBLKC.SetTrigger("Highlighted");
		}
		else if (LNHBGBEAHIP)
		{
			IIELBLPBLKC.SetTrigger("Disabled");
		}
		else
		{
			IIELBLPBLKC.SetTrigger("Normal");
		}
	}

	public void CCCEDIBMMAM()
	{
	}

	public async void AKPGFBCHOBE()
	{
	}

	public RectTransform PJAAFIACCHN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA7*/;
	}

	public override void OOBMAFNFHCM()
	{
		CDMHCAJBMCM.KJKHOEOBEPE(OMPKIALFHKL != 0);
		HFIPFIJPNDL.KJKHOEOBEPE(OMPKIALFHKL != 0);
		MPIJNJIAOMB.KJKHOEOBEPE(OMPKIALFHKL == 0);
		if (OMPKIALFHKL != 0L)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OMPKIALFHKL);
			string dODKGCADFJN = "Assets/_UI/UIRes/Atlas/Icon/Avatar/Avatar_Half_" + dataById.FKDGELDHGHP + ".png";
			GEIMLLHGDCC.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			if (GBEIGCDOACF == JIOEMOJGLOI.Preset)
			{
				MECHKOLEEEN.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)MGHHIKEPMBM).ToString();
				HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(MGHHIKEPMBM);
				JEFNCPAIKOK.text = dataById2.MFEDIPDEJIO.ToString();
				INCDIOFHGBK.KJKHOEOBEPE(dataById2.MFEDIPDEJIO != 0);
				GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), dataById2.JJDBINEHHEK);
			}
			else
			{
				MECHKOLEEEN.text = Singleton<JPNCPBHPNLA>.Instance.BDFLCJKHCDF(OMPKIALFHKL, 0uL).ToString();
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(OMPKIALFHKL);
				JEFNCPAIKOK.text = eOICOPLMKAL.MFEDIPDEJIO.ToString();
				INCDIOFHGBK.KJKHOEOBEPE(eOICOPLMKAL.MFEDIPDEJIO != 0);
				GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), eOICOPLMKAL.JJDBINEHHEK);
			}
			NKABNBLEBND.PKBKGFGNFBL(dataById.FEEFMPNHIOM);
			JACADCHOLAN.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
			JLJOHOMBBEP.sprite = APCFNMEIDEM.NICJEEFJIAD(dataById.NLICOIEBJDC);
		}
	}

	public BFBHOPNFDKO(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BHMBNPHKLKN = componentInChildren.GMBACJEEACH<Button>("mBtn_Self");
		HFIPFIJPNDL = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Avatar");
		MPIJNJIAOMB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Add");
		GEIMLLHGDCC = componentInChildren.GMBACJEEACH<Image>("mImage_Char");
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		MECHKOLEEEN = componentInChildren.GMBACJEEACH<Text>("mText_Power");
		GAPBBEOBNKF = componentInChildren.GMBACJEEACH<Text>("mText_Lv");
		CDMHCAJBMCM = componentInChildren.GMBACJEEACH<Button>("mBtn_Info");
		JACADCHOLAN = componentInChildren.GMBACJEEACH<Image>("mImg_Rank");
		JLJOHOMBBEP = componentInChildren.GMBACJEEACH<Image>("mImg_Duty");
		INCDIOFHGBK = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_Stage");
		LGGFPJCAEEH = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_Element");
		IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
		JEFNCPAIKOK = INCDIOFHGBK.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
		NKABNBLEBND = new PIIEKBFAJFM(LGGFPJCAEEH.JBJILGPFMHJ());
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM);
		buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Combine(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(JCHIPHEOOJO));
	}

	public void NIJCKENBIHJ()
	{
		OMPKIALFHKL = 0L;
		MGHHIKEPMBM = 0u;
		GBEIGCDOACF = JIOEMOJGLOI.None;
		if (KAKLDOEMKAD)
		{
			KHAAKJAGLOG?.Invoke(this);
		}
		KAKLDOEMKAD = false;
		MHCKECCEIAH.BOCIIACNIHB(BHMBNPHKLKN).onBeginDrag = null;
		MHCKECCEIAH.BOCIIACNIHB(BHMBNPHKLKN).onDrag = null;
		MHCKECCEIAH.BOCIIACNIHB(BHMBNPHKLKN).onEndDrag = null;
	}

	private void DIHJNMIPNJM(GameObject PJIBLJBPEAO)
	{
		if (!KAKLDOEMKAD)
		{
			ICGIBJMKKJL.HCACLDKOOCC("isDraging = false ,没有开始拖拽怎么结束，程序检查逻辑");
			return;
		}
		KAKLDOEMKAD = false;
		JPBPKPHINKP?.Invoke(this);
	}

	private void OnDrag(GameObject PJIBLJBPEAO)
	{
		if (!KAKLDOEMKAD)
		{
			ICGIBJMKKJL.HCACLDKOOCC("isDraging = false ,没有开始拖拽，程序检查逻辑");
		}
		else
		{
			JMGILALIPHO?.Invoke(this);
		}
	}

	public int KMNBMCKCJCN()
	{
		if (OMPKIALFHKL == 0L)
		{
			return 0;
		}
		if (GBEIGCDOACF == JIOEMOJGLOI.Preset)
		{
			return Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)MGHHIKEPMBM);
		}
		return Singleton<JPNCPBHPNLA>.Instance.BDFLCJKHCDF(OMPKIALFHKL, 0uL);
	}

	public void CLGLOJDHKHN(Action<BFBHOPNFDKO> ICOMKANJKCH, Action<BFBHOPNFDKO> JMGILALIPHO, Action<BFBHOPNFDKO> JPBPKPHINKP, Action<BFBHOPNFDKO> KHAAKJAGLOG)
	{
		this.ICOMKANJKCH = ICOMKANJKCH;
		this.JMGILALIPHO = JMGILALIPHO;
		this.JPBPKPHINKP = JPBPKPHINKP;
		this.KHAAKJAGLOG = KHAAKJAGLOG;
	}

	private void BONEDDNPILJ(GameObject PJIBLJBPEAO)
	{
		if (KAKLDOEMKAD)
		{
			ICGIBJMKKJL.HCACLDKOOCC("isDraging = true ,不能重复触发的，程序检查逻辑");
			return;
		}
		KAKLDOEMKAD = true;
		ICOMKANJKCH?.Invoke(this);
	}
}
