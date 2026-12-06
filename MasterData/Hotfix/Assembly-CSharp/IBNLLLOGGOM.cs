using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IBNLLLOGGOM
{
	[CompilerGenerated]
	private bool OENGAPOGCOM__BackingField;

	[CompilerGenerated]
	private readonly List<CCLIEPEBJPB> MHPCLNADFLL__BackingField;

	[CompilerGenerated]
	private int PILCJOGPMMD__BackingField;

	public bool HLKBFNKBIAO
	{
		[CompilerGenerated]
		get
		{
			return OENGAPOGCOM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OENGAPOGCOM__BackingField = value;
		}
	}

	protected List<CCLIEPEBJPB> HEGOMCNBIKL
	{
		[CompilerGenerated]
		get
		{
			return MHPCLNADFLL__BackingField;
		}
	}

	public int MINCOOPPMND
	{
		[CompilerGenerated]
		get
		{
			return PILCJOGPMMD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PILCJOGPMMD__BackingField = value;
		}
	}

	protected virtual CCLIEPEBJPB CEKFNEOMFLF(bool GNNMPHMIFFF)
	{
		if (HEGOMCNBIKL == null || HEGOMCNBIKL.Count == 0)
		{
			return null;
		}
		int num = MINCOOPPMND;
		num = (MINCOOPPMND = ((!GNNMPHMIFFF) ? ((num - 1 + HEGOMCNBIKL.Count) % HEGOMCNBIKL.Count) : ((num + 1) % HEGOMCNBIKL.Count)));
		return HEGOMCNBIKL.get_Item(num);
	}

	public virtual CCLIEPEBJPB MGOPHNFALDN(bool GNNMPHMIFFF)
	{
		/*Error: Read out of bounds.*/;
	}

	public IBNLLLOGGOM(List<CCLIEPEBJPB> IIDLDNBIBJA)
	{
		MHPCLNADFLL__BackingField = IIDLDNBIBJA;
	}
}
