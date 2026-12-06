using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class NJBJOMLGMAB
{
	public string MOLMKCBPIAH;

	public List<NNJEGDEENLO> PNEHGJGMHPK;

	[CompilerGenerated]
	private bool FFJJLGAIDFG__BackingField;

	[CompilerGenerated]
	private NJBJOMLGMAB MDNNKIFKMOO__BackingField;

	[CompilerGenerated]
	private List<NJBJOMLGMAB> PONFGNGLPCB__BackingField = new List<NJBJOMLGMAB>();

	private uint LNHAMKADLBK;

	private uint HEGOPIFBOCL;

	public bool HEBKMDGGMBK
	{
		[CompilerGenerated]
		get
		{
			return FFJJLGAIDFG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFJJLGAIDFG__BackingField = value;
		}
	}

	public NJBJOMLGMAB MJKGBIBNEHC
	{
		[CompilerGenerated]
		get
		{
			return MDNNKIFKMOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDNNKIFKMOO__BackingField = value;
		}
	}

	public List<NJBJOMLGMAB> CEDNHAHGMLL
	{
		[CompilerGenerated]
		get
		{
			return PONFGNGLPCB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PONFGNGLPCB__BackingField = value;
		}
	}

	public uint FMGBEOFMIDM => LNHAMKADLBK + HEGOPIFBOCL;

	private bool EINCHKIMIAJ()
	{
		if (PNEHGJGMHPK != null && PNEHGJGMHPK.Count > 0)
		{
			for (int i = 0; i < PNEHGJGMHPK.Count; i++)
			{
				if (!PNEHGJGMHPK.get_Item(i).MENCPPOGDBP(this))
				{
					return false;
				}
			}
		}
		return true;
	}

	public string ALNAPIPHBLP(NJBJOMLGMAB NMHIDLMLBHE)
	{
		string text = NMHIDLMLBHE.MOLMKCBPIAH;
		NJBJOMLGMAB nJBJOMLGMAB = NMHIDLMLBHE;
		while (nJBJOMLGMAB.MJKGBIBNEHC != null)
		{
			nJBJOMLGMAB = nJBJOMLGMAB.MJKGBIBNEHC;
			text = $"{nJBJOMLGMAB.MOLMKCBPIAH}/{text}";
		}
		return text;
	}

	private void JNCAFNCJPMD()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*// /*Error near IL_0004: Stack underflow*/;
		/*Error near IL_0004: Invalid branch target*/;
	}

	public void CEGLPBPHALD()
	{
		BKPOJHCIOGD((int)LNHAMKADLBK);
		LNHAMKADLBK = 0u;
		for (int i = 0; i < CEDNHAHGMLL.Count; i++)
		{
			CEDNHAHGMLL.get_Item(i).CEGLPBPHALD();
		}
	}

	public void GJOFPCJDLCK()
	{
		HEBKMDGGMBK = false;
		for (int i = 0; i < CEDNHAHGMLL.Count; i++)
		{
			CEDNHAHGMLL.get_Item(i).GJOFPCJDLCK();
		}
	}

	public void EFNKABBDJLN()
	{
		HEBKMDGGMBK = true;
		if (MJKGBIBNEHC != null)
		{
			MJKGBIBNEHC.JNCAFNCJPMD();
		}
	}

	public void CDGBJPIFIIN(NJBJOMLGMAB NMHIDLMLBHE)
	{
		MJKGBIBNEHC = NMHIDLMLBHE;
		if (!NMHIDLMLBHE.CEDNHAHGMLL.Contains(this))
		{
			NMHIDLMLBHE.CEDNHAHGMLL.Add(this);
		}
	}

	public void ENGLIKKKHOB(int PLBJLNMMDCI)
	{
		LNHAMKADLBK = (uint)(LNHAMKADLBK + PLBJLNMMDCI);
		if (MJKGBIBNEHC != null)
		{
			MJKGBIBNEHC.BKPOJHCIOGD(PLBJLNMMDCI);
		}
	}

	public void BIPKJDNKIMD()
	{
		for (int i = 0; i < CEDNHAHGMLL.Count; i++)
		{
			CEDNHAHGMLL.get_Item(i).MJKGBIBNEHC = null;
		}
		CEDNHAHGMLL.Clear();
	}

	public void GGMBBFPLMHH()
	{
		MOLMKCBPIAH = "";
		PNEHGJGMHPK = null;
		HEBKMDGGMBK = false;
		MJKGBIBNEHC = null;
		CEDNHAHGMLL.Clear();
		LNHAMKADLBK = 0u;
		HEGOPIFBOCL = 0u;
	}

	public void GCCONEJODBG()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*// /*Error near IL_0004: Stack underflow*/;
		/*Error near IL_0004: Invalid branch target*/;
	}

	public void LNILLCFJMOJ(NJBJOMLGMAB NMHIDLMLBHE)
	{
		NMHIDLMLBHE.MJKGBIBNEHC = this;
		CEDNHAHGMLL.Add(NMHIDLMLBHE);
	}

	public void GFPAMDNHMFG(NJBJOMLGMAB NMHIDLMLBHE)
	{
		NMHIDLMLBHE.MJKGBIBNEHC = null;
		if (CEDNHAHGMLL.Contains(NMHIDLMLBHE))
		{
			CEDNHAHGMLL.Remove(NMHIDLMLBHE);
		}
	}

	private void BKPOJHCIOGD(int PLBJLNMMDCI)
	{
		HEGOPIFBOCL = (uint)(HEGOPIFBOCL + PLBJLNMMDCI);
	}

	public void FLDJANOOMJI()
	{
		if (MJKGBIBNEHC.CEDNHAHGMLL.Contains(this))
		{
			MJKGBIBNEHC.CEDNHAHGMLL.Remove(this);
		}
		MJKGBIBNEHC = null;
	}
}
