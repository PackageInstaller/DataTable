using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class LNMLCPEBJMB : IKAHHEBGKBG
{
	[CompilerGenerated]
	private readonly FEAOJHGABFL EAAKCCPJALE__BackingField;

	[CompilerGenerated]
	private List<GameObject> CIFHGLNOOLB__BackingField;

	[CompilerGenerated]
	private readonly int ICKIBIFGHLF__BackingField;

	[CompilerGenerated]
	private LMDJLIKFEAJ BPJFLLJJOIN__BackingField;

	[CompilerGenerated]
	private MHLDCAEMOMJ FEPHDPECLNK__BackingField;

	public FEAOJHGABFL DLDBBPBFGFI
	{
		[CompilerGenerated]
		get
		{
			return EAAKCCPJALE__BackingField;
		}
	}

	protected List<GameObject> AKEBICOHFDP
	{
		[CompilerGenerated]
		get
		{
			return CIFHGLNOOLB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CIFHGLNOOLB__BackingField = value;
		}
	}

	public IList<GameObject> PLJKOLLJAPP => AKEBICOHFDP;

	public int FOJAPDMNOAP
	{
		[CompilerGenerated]
		get
		{
			return ICKIBIFGHLF__BackingField;
		}
	}

	public LMDJLIKFEAJ MDHIPPIJHOI
	{
		[CompilerGenerated]
		get
		{
			return BPJFLLJJOIN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BPJFLLJJOIN__BackingField = value;
		}
	}

	public MHLDCAEMOMJ MBGAGEAOCBB
	{
		[CompilerGenerated]
		get
		{
			return FEPHDPECLNK__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FEPHDPECLNK__BackingField = value;
		}
	}

	public virtual void GCOIBHGFMOC(bool HBBIHLOGEDB = false)
	{
	}

	public virtual void MMNMNCIDEPN(bool JMIBAFKJDJF)
	{
		foreach (GameObject item in AKEBICOHFDP)
		{
			item.KJKHOEOBEPE(JMIBAFKJDJF);
		}
	}

	public virtual void FHLHFDAOHPE()
	{
		MMNMNCIDEPN(JMIBAFKJDJF: true);
	}

	protected LNMLCPEBJMB(FEAOJHGABFL OLIOHPIGCIM, int KHHMKPDJKPG)
	{
		EAAKCCPJALE__BackingField = OLIOHPIGCIM;
		ICKIBIFGHLF__BackingField = KHHMKPDJKPG;
	}
}
