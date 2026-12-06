using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MEEIPLDNLGD
{
	[CompilerGenerated]
	private string OKCJANNEIFN__BackingField;

	[CompilerGenerated]
	private readonly List<OCIAIGKMKND> IANJJGGIKLM__BackingField = new List<OCIAIGKMKND>();

	public string OMLJOLDNBOE
	{
		[CompilerGenerated]
		get
		{
			return OKCJANNEIFN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			OKCJANNEIFN__BackingField = value;
		}
	}

	public List<OCIAIGKMKND> FPIPGIGICIA
	{
		[CompilerGenerated]
		get
		{
			return IANJJGGIKLM__BackingField;
		}
	}

	internal void LDLOOKIHCMO(string NFJGKJEPKJG, GPHNGNDLJBD MBGNAOPMGKG, EDNHOMJIEFL EABKAOABJKM)
	{
		FPIPGIGICIA.Add(new OCIAIGKMKND(NFJGKJEPKJG, FPIPGIGICIA.Count, OMLJOLDNBOE, MBGNAOPMGKG, EABKAOABJKM));
	}

	internal void FJMOMJDDCHG(GLLFEBCKJBA IFNGOABFEID)
	{
		foreach (OCIAIGKMKND item in FPIPGIGICIA)
		{
			item.FJMOMJDDCHG(IFNGOABFEID);
		}
	}

	public MEEIPLDNLGD(string JJHIEGJDPCP)
	{
		OMLJOLDNBOE = JJHIEGJDPCP;
	}
}
