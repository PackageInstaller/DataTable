using System;
using System.Runtime.CompilerServices;

public sealed class KKHDADHJDAB
{
	private readonly Action CPICDFMBJFJ;

	private readonly Action<string> FBPOHEIGEMB;

	private AFEKPIAMADN JICGODOHJEM;

	private bool OJECFOHMMHI;

	private int GDOJOJNDGOJ;

	[CompilerGenerated]
	private readonly string OAJPDDBNGMP__BackingField;

	public string NEKAELFGKIA
	{
		[CompilerGenerated]
		get
		{
			return OAJPDDBNGMP__BackingField;
		}
	}

	public bool LILPLCJDLOI => OJECFOHMMHI;

	public int IEJNMNEFKIE => GDOJOJNDGOJ;

	public bool PLBOBPNMIIK
	{
		get
		{
			if (OJECFOHMMHI && JICGODOHJEM != null)
			{
				return JICGODOHJEM.PLBOBPNMIIK;
			}
			return false;
		}
	}

	public KKHDADHJDAB(string MOFINOEMDNB, AFEKPIAMADN FJPEDDJOIPP, Action<string> FGCFIOFCAFG)
	{
		OAJPDDBNGMP__BackingField = MOFINOEMDNB;
		JICGODOHJEM = FJPEDDJOIPP;
		FBPOHEIGEMB = FGCFIOFCAFG;
		CPICDFMBJFJ = MEAKEPAHEHM;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (!OJECFOHMMHI || JICGODOHJEM == null)
		{
			return;
		}
		try
		{
			JICGODOHJEM.OKLKJLAPMGP(MDIJHOFAPFM);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} start watcher tick failed flow={1} err={2}", "[DarKovGuide]", NEKAELFGKIA, arg));
		}
	}

	public void DANNJKEKLGK()
	{
		OJECFOHMMHI = false;
		AFEKPIAMADN jICGODOHJEM = JICGODOHJEM;
		JICGODOHJEM = null;
		if (jICGODOHJEM == null)
		{
			return;
		}
		try
		{
			jICGODOHJEM.DANNJKEKLGK();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} start watcher disarm failed flow={1} err={2}", "[DarKovGuide]", NEKAELFGKIA, arg));
		}
	}

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH)
	{
		if (JICGODOHJEM == null || OJECFOHMMHI)
		{
			return false;
		}
		OJECFOHMMHI = true;
		bool flag;
		try
		{
			flag = JICGODOHJEM.BKKIOOPFPOI(LBAGFFMFJLC, FJOHFBDLKDH, CPICDFMBJFJ);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} start watcher arm failed flow={1} err={2}", "[DarKovGuide]", NEKAELFGKIA, arg));
			flag = false;
		}
		if (!flag)
		{
			OJECFOHMMHI = false;
		}
		return OJECFOHMMHI;
	}

	private void MEAKEPAHEHM()
	{
		if (OJECFOHMMHI)
		{
			GDOJOJNDGOJ++;
			FBPOHEIGEMB?.Invoke(NEKAELFGKIA);
		}
	}
}
