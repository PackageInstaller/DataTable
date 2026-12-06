using System;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;
using Utage;

public class HMCAFCPAKNJ : NNADPDJJFJG, PMDBIAKBPFN, KHAEOHBLLBD
{
	public enum AGOEHMBPEPP
	{
		Default,
		Backlog,
		HideMessageWindow,
		AllSkip
	}

	protected AGOEHMBPEPP KEMDCAFBJFC;

	[CompilerGenerated]
	private PointerEventData JBHHGKOJEMB__BackingField;

	[CompilerGenerated]
	private bool HBKEBFMJAMC__BackingField;

	[CompilerGenerated]
	private bool OICKBIFJGBA__BackingField;

	[CompilerGenerated]
	private bool KIEBHAGIKBA__BackingField;

	[CompilerGenerated]
	private bool BNKOAPFHGIB__BackingField;

	public DMMHPGIICKJ APOFDHCHOON => new DMMHPGIICKJ();

	public virtual AGOEHMBPEPP OFCHBADIANN
	{
		get
		{
			return PKLHLHFFCLD;
		}
		set
		{
			if (PKLHLHFFCLD != value)
			{
				CBJOGHBKAEC(value);
			}
		}
	}

	private AGOEHMBPEPP PKLHLHFFCLD
	{
		get
		{
			return KEMDCAFBJFC;
		}
		set
		{
			KEMDCAFBJFC = value;
			ICGIBJMKKJL.HCACLDKOOCC($"SetUISys = {value}");
		}
	}

	public PointerEventData HBHEFMJPAFP
	{
		[CompilerGenerated]
		get
		{
			return JBHHGKOJEMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBHHGKOJEMB__BackingField = value;
		}
	}

	public virtual bool KKMPIAHOALP => HBHEFMJPAFP != null;

	public virtual bool JPHPDBJFEHG
	{
		[CompilerGenerated]
		get
		{
			return HBKEBFMJAMC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBKEBFMJAMC__BackingField = value;
		}
	}

	public virtual bool PCJNCJNPFEP
	{
		[CompilerGenerated]
		get
		{
			return OICKBIFJGBA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OICKBIFJGBA__BackingField = value;
		}
	}

	public virtual bool ILIAOPELLPH
	{
		[CompilerGenerated]
		get
		{
			return KIEBHAGIKBA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIEBHAGIKBA__BackingField = value;
		}
	}

	public bool ILAMAPGJIHO
	{
		get
		{
			if (!IPKNKIEHOME)
			{
				if (!ILIAOPELLPH)
				{
					return AFCNKFAELJK.DFHENCCJMJB.CLBCBMHCDLA;
				}
				return true;
			}
			return false;
		}
	}

	public bool IPKNKIEHOME
	{
		[CompilerGenerated]
		get
		{
			return BNKOAPFHGIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNKOAPFHGIB__BackingField = value;
		}
	}

	[Obsolete]
	public bool PGFBCNEONGP => !ILIAOPELLPH;

	[Obsolete]
	public bool GDBMJIDKDIC
	{
		get
		{
			if (!ILIAOPELLPH)
			{
				return AFCNKFAELJK.DFHENCCJMJB.CLBCBMHCDLA;
			}
			return true;
		}
	}

	public string BLFEEBACAFL
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	[CompilerGenerated]
	private void MHJHJCLDCEB()
	{
		APOFDHCHOON.KGBBMLIFHGN();
		if (PKLHLHFFCLD == AGOEHMBPEPP.Default)
		{
			APOFDHCHOON.DHKOJBGNNEJ();
			APOFDHCHOON.JMNFPADCPCM();
			APOFDHCHOON.CAPFBLKPEDA();
		}
		else if (PKLHLHFFCLD == AGOEHMBPEPP.HideMessageWindow)
		{
			if (AdvEngineController.IMEHFOJFKKB.isAutoPlay)
			{
				APOFDHCHOON.BJFJDDEEIIF();
			}
			else
			{
				APOFDHCHOON.CAPFBLKPEDA();
			}
		}
	}

	public void KBIEPEIGKDF()
	{
		KJKOIOIOPPG();
		PCJNCJNPFEP = false;
	}

	public void Update()
	{
		bool flag = (AFCNKFAELJK.AKFBPHIKGDJ.HNOADIPJNGM && InputUtil.IsInputScrollWheelDown()) || InputUtil.IsInputKeyboadReturnDown() || InputUtil.IsInputKeyboardSpaceDown();
		switch (OFCHBADIANN)
		{
		case AGOEHMBPEPP.HideMessageWindow:
			if (InputUtil.IsMouseRightButtonDown())
			{
				OFCHBADIANN = AGOEHMBPEPP.Default;
			}
			break;
		case AGOEHMBPEPP.Default:
			if (ILIAOPELLPH)
			{
				AFCNKFAELJK.HFHHKHIGFJG.ILLEHGEPANM();
			}
			if (ILIAOPELLPH || AFCNKFAELJK.DFHENCCJMJB.OENFKGLOONJ)
			{
				if (InputUtil.IsMouseRightButtonDown())
				{
					OFCHBADIANN = AGOEHMBPEPP.HideMessageWindow;
				}
				else if (flag)
				{
					AFCNKFAELJK.HFHHKHIGFJG.IMDDCDJCNMI();
					JPHPDBJFEHG = true;
				}
			}
			else if (flag)
			{
				JPHPDBJFEHG = false;
			}
			break;
		case AGOEHMBPEPP.Backlog:
		case AGOEHMBPEPP.AllSkip:
			break;
		}
	}

	public void ENGADFKMDHK()
	{
		APOFDHCHOON.KGBBMLIFHGN();
		APOFDHCHOON.IAFJFMGGKBL();
	}

	protected override void PLLKFFFOLML(bool BKKFILIGFIP)
	{
		ENGADFKMDHK();
	}

	public virtual void LPEGGCCNIFM()
	{
		ILIAOPELLPH = false;
	}

	private void OnInput()
	{
		switch (OFCHBADIANN)
		{
		case AGOEHMBPEPP.HideMessageWindow:
			OFCHBADIANN = AGOEHMBPEPP.Default;
			if (!AFCNKFAELJK.AKFBPHIKGDJ.IGBHOCONEEK && AFCNKFAELJK.HFHHKHIGFJG.CLHDGOPDAPO)
			{
				AFCNKFAELJK.HFHHKHIGFJG.IMDDCDJCNMI();
			}
			break;
		case AGOEHMBPEPP.Default:
			OFCHBADIANN = AGOEHMBPEPP.Default;
			if (AFCNKFAELJK.AKFBPHIKGDJ.IGBHOCONEEK)
			{
				AFCNKFAELJK.AKFBPHIKGDJ.DJOIMEOOKMD();
			}
			else if (ILIAOPELLPH && !AFCNKFAELJK.AKFBPHIKGDJ.IGBHOCONEEK)
			{
				AFCNKFAELJK.HFHHKHIGFJG.IMDDCDJCNMI();
			}
			break;
		case AGOEHMBPEPP.Backlog:
		case AGOEHMBPEPP.AllSkip:
			break;
		}
	}

	protected void CBJOGHBKAEC(AGOEHMBPEPP BMIPMKCIHPM)
	{
		switch (BMIPMKCIHPM)
		{
		case AGOEHMBPEPP.AllSkip:
			APOFDHCHOON.NJHANHAAGED();
			APOFDHCHOON.IAFJFMGGKBL();
			APOFDHCHOON.IMGGGNEMPPG();
			AFCNKFAELJK.AKFBPHIKGDJ.IGBHOCONEEK = false;
			break;
		case AGOEHMBPEPP.HideMessageWindow:
			APOFDHCHOON.IAFJFMGGKBL();
			AFCNKFAELJK.AKFBPHIKGDJ.IGBHOCONEEK = false;
			if (!AFCNKFAELJK.AKFBPHIKGDJ.IGBHOCONEEK && AFCNKFAELJK.HFHHKHIGFJG.CLHDGOPDAPO)
			{
				AFCNKFAELJK.HFHHKHIGFJG.IMDDCDJCNMI();
			}
			AFCNKFAELJK.COICFJGIJMP.EBHJKJACFCB.JFDGPGHLCKL(() =>
			{
				APOFDHCHOON.KGBBMLIFHGN();
				if (PKLHLHFFCLD == AGOEHMBPEPP.Default)
				{
					APOFDHCHOON.DHKOJBGNNEJ();
					APOFDHCHOON.JMNFPADCPCM();
					APOFDHCHOON.CAPFBLKPEDA();
				}
				else if (PKLHLHFFCLD == AGOEHMBPEPP.HideMessageWindow)
				{
					if (AdvEngineController.IMEHFOJFKKB.isAutoPlay)
					{
						APOFDHCHOON.BJFJDDEEIIF();
					}
					else
					{
						APOFDHCHOON.CAPFBLKPEDA();
					}
				}
			});
			break;
		case AGOEHMBPEPP.Default:
			APOFDHCHOON.DHKOJBGNNEJ();
			APOFDHCHOON.JMNFPADCPCM();
			APOFDHCHOON.BJIAAOJALON();
			APOFDHCHOON.CAPFBLKPEDA();
			break;
		}
		PKLHLHFFCLD = BMIPMKCIHPM;
	}

	public virtual void JCFOHGPFPIK(PointerEventData DMLAAAJAFLL)
	{
		HBHEFMJPAFP = DMLAAAJAFLL;
		JPHPDBJFEHG = true;
	}

	public void PGGIPMNNIKI()
	{
		CBJOGHBKAEC(AGOEHMBPEPP.Default);
	}

	public HMCAFCPAKNJ()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (0 - /*Error near IL_0003: Stack underflow*/>= /*Error near IL_0003: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void HGJBECPBFHG(BaseEventData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null || !(DMLAAAJAFLL is PointerEventData) || (DMLAAAJAFLL as PointerEventData).button == PointerEventData.InputButton.Left)
		{
			OnInput();
		}
	}

	public virtual void KJKOIOIOPPG()
	{
		HBHEFMJPAFP = null;
		JPHPDBJFEHG = false;
	}

	public virtual void OKHCLLMCOJD()
	{
		ILIAOPELLPH = false;
	}

	public virtual void PHKNECEDHDE()
	{
		ILIAOPELLPH = true;
	}

	public virtual void BOOANDLFHCI()
	{
		IPKNKIEHOME = false;
		ILIAOPELLPH = false;
	}

	internal virtual void LCHADFJJPHI()
	{
		IPKNKIEHOME = true;
	}

	internal virtual void LIEOPMCNPOJ()
	{
		IPKNKIEHOME = false;
	}

	public virtual void IOKLMPJNDNL()
	{
		ILIAOPELLPH = false;
	}
}
