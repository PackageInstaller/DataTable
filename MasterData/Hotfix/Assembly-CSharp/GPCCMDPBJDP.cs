using System;

public class GPCCMDPBJDP
{
	public JICEBKJMKHE.LAJLJKDMCJI JEEJEINCEHB = JICEBKJMKHE.LAJLJKDMCJI.None;

	public JICEBKJMKHE.HMACJDIBOHI HOLDMHHMELJ = JICEBKJMKHE.HMACJDIBOHI.None;

	public int IPIEGKJHOLK = -1;

	public int BKHOKFMMKOG = -1;

	public Action KGECGOCFIML;

	private uint HNKJGJEMMAL;

	public JICEBKJMKHE.NOKKBGIJNJJ KOAOPCINPJK = JICEBKJMKHE.NOKKBGIJNJJ.None;

	public Action PFLJLPIFKHF;

	private int IACEJGONBPJ = -1;

	public Action JHDPODMPLPF;

	private int MCCJNFKAGLF = -1;

	public Action AACEHNCAFJE;

	private int MHIDOLMFCJO = -1;

	public uint GBBLCAPLFEH
	{
		get
		{
			return HNKJGJEMMAL;
		}
		set
		{
			if (HNKJGJEMMAL != value)
			{
				HNKJGJEMMAL = value;
				KGECGOCFIML?.Invoke();
			}
		}
	}

	public int IABOADCOHNL
	{
		get
		{
			return IACEJGONBPJ;
		}
		set
		{
			if (IACEJGONBPJ != value)
			{
				IACEJGONBPJ = value;
				PFLJLPIFKHF?.Invoke();
			}
		}
	}

	public int GMMEEFDMEPH
	{
		get
		{
			return MCCJNFKAGLF;
		}
		set
		{
			if (MCCJNFKAGLF != value)
			{
				MCCJNFKAGLF = value;
				JHDPODMPLPF?.Invoke();
			}
		}
	}

	public int JCCDADAPNBI
	{
		get
		{
			return MHIDOLMFCJO;
		}
		set
		{
			if (MHIDOLMFCJO != value)
			{
				MHIDOLMFCJO = value;
				AACEHNCAFJE?.Invoke();
			}
		}
	}

	public void LPGHBBNLIFA()
	{
	}
}
