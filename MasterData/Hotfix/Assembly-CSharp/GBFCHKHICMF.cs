using System.IO;

public class GBFCHKHICMF : OECFFEJMMAK
{
	public enum MPINABGAPPD
	{
		Success,
		Error,
		Running,
		None
	}

	protected string MGFNCHBJGED;

	protected string ECHBENHAIOB;

	protected string LANGJOPLPPE;

	protected FDAEKMLKGOD MOKGDOCAHLF;

	protected MPINABGAPPD AMDENPJBNDF;

	protected long CBGABHNGGDJ;

	protected float ALNOFFAFHID;

	private OECFFEJMMAK GHLLPBMLCDI;

	public ulong ELCLPODPHID()
	{
		return (ulong)((float)CBGABHNGGDJ * ALNOFFAFHID);
	}

	public void FLKHFKCODLD()
	{
		MOKGDOCAHLF?.OFCHJEBIIKP();
		MOKGDOCAHLF = null;
	}

	public ulong PIOODAIFBDN()
	{
		return (ulong)CBGABHNGGDJ;
	}

	public virtual void LPGHBBNLIFA()
	{
		MFJGDPAALHL();
		CHFBHFABIHG();
		AMDENPJBNDF = MPINABGAPPD.None;
	}

	public float ALOPDJDECOA()
	{
		return ALNOFFAFHID;
	}

	public bool BEHJPHMPDJJ()
	{
		return AMDENPJBNDF == MPINABGAPPD.Error;
	}

	private void CHFBHFABIHG()
	{
		FileInfo fileInfo = new FileInfo(ECHBENHAIOB);
		if (fileInfo.Exists)
		{
			CBGABHNGGDJ = fileInfo.Length;
		}
		else
		{
			CBGABHNGGDJ = 0L;
		}
	}

	public GBFCHKHICMF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void JHPOLMNHGHJ()
	{
		ALNOFFAFHID = 1f;
		AMDENPJBNDF = MPINABGAPPD.Success;
		if (File.Exists(ECHBENHAIOB))
		{
			File.Delete(ECHBENHAIOB);
		}
	}

	public void GCOIBHGFMOC()
	{
		AMDENPJBNDF = MPINABGAPPD.None;
		FLKHFKCODLD();
	}

	protected virtual void MFJGDPAALHL()
	{
	}

	public bool EJDNGDNKGOK()
	{
		return AMDENPJBNDF == MPINABGAPPD.Success;
	}

	public void Update()
	{
		if (MOKGDOCAHLF != null)
		{
			if (MOKGDOCAHLF.BFNMHCFDELN == FDAEKMLKGOD.ONHKAFMNPJM.Success)
			{
				JHPOLMNHGHJ();
			}
			else if (MOKGDOCAHLF.BFNMHCFDELN == FDAEKMLKGOD.ONHKAFMNPJM.Error)
			{
				AMDENPJBNDF = MPINABGAPPD.Error;
				MOKGDOCAHLF.OFCHJEBIIKP();
			}
			else
			{
				ALNOFFAFHID = MOKGDOCAHLF.ALOPDJDECOA();
			}
		}
	}

	public virtual void Start()
	{
		//IL_001b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000e: starg 57 (out-of-bounds)*/;
		((sbyte[])/*Error near IL_0011: Stack underflow*/)[/*Error near IL_0011: Stack underflow*/] = (sbyte)/*Error near IL_0011: Stack underflow*/;
		if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001a: Stack underflow*/ >= /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_001b: Stack underflow*/)[/*Error near IL_001b: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
