using System;
using System.Runtime.CompilerServices;

public sealed class AMEKGOKDMFO
{
	public const int IGNHJDNHOAG = 0;

	public const int MJCOBIGIALG = -1;

	public const int DCMPFEAJGII = -2;

	public const int BBDNLMAGEMP = -3;

	private readonly BHMBLEANEGN HDLPLPGPBIF;

	private readonly FHMLOLGIBEK PMCINMLJINB;

	private long[] PCIFFJPHABN;

	[CompilerGenerated]
	private readonly string HCKHGAAOBON__BackingField;

	[CompilerGenerated]
	private int DKAEINNBJAL__BackingField;

	[CompilerGenerated]
	private int GFGMCKBEKDB__BackingField;

	[CompilerGenerated]
	private IDCAHBEHAJO KPMBCAOKOMI__BackingField;

	public string FOGGPDJOKBP
	{
		[CompilerGenerated]
		get
		{
			return HCKHGAAOBON__BackingField;
		}
	}

	public int LAEJKAIJIPI
	{
		[CompilerGenerated]
		get
		{
			return DKAEINNBJAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKAEINNBJAL__BackingField = value;
		}
	}

	public int EPKKLBHOFCC
	{
		[CompilerGenerated]
		get
		{
			return GFGMCKBEKDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFGMCKBEKDB__BackingField = value;
		}
	}

	internal IDCAHBEHAJO IDLDGNPPLKG
	{
		[CompilerGenerated]
		get
		{
			return KPMBCAOKOMI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KPMBCAOKOMI__BackingField = value;
		}
	}

	public string FGEFLBCAAHL => IDLDGNPPLKG.ToString();

	public int NNANHFAGKBI(object BPNAMLNEDMJ, out long IMBDBDFDNLH)
	{
		IMBDBDFDNLH = 0L;
		PEACGBDOLKA[] array = HDLPLPGPBIF.FKDGELDHGHP;
		int i = 0;
		try
		{
			long[] array2 = PCIFFJPHABN;
			if (array2 == null || array2.Length < HDLPLPGPBIF.EMHBDFIPBAJ)
			{
				array2 = (PCIFFJPHABN = new long[HDLPLPGPBIF.EMHBDFIPBAJ]);
			}
			int num = 0;
			for (; i < array.Length; i++)
			{
				PEACGBDOLKA pEACGBDOLKA = array[i];
				switch (pEACGBDOLKA.JHOIKBGPPNG)
				{
				case IDCAHBEHAJO.Const:
					array2[num++] = HDLPLPGPBIF.ABKINKLMNCF[pEACGBDOLKA.PHEDDMOBEBD];
					break;
				case IDCAHBEHAJO.Add:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num12 = array2[--num];
					long num13 = array2[--num];
					try
					{
						array2[num++] = checked(num13 + num12);
					}
					catch
					{
						return HKJMBHGKHNA(-6, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					break;
				}
				case IDCAHBEHAJO.Sub:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num16 = array2[--num];
					long num17 = array2[--num];
					try
					{
						array2[num++] = checked(num17 - num16);
					}
					catch
					{
						return HKJMBHGKHNA(-6, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					break;
				}
				case IDCAHBEHAJO.Mul:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num3 = array2[--num];
					long num4 = array2[--num];
					try
					{
						array2[num++] = checked(num4 * num3);
					}
					catch
					{
						return HKJMBHGKHNA(-6, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					break;
				}
				case IDCAHBEHAJO.Div:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num20 = array2[--num];
					long num21 = array2[--num];
					if (num20 == 0L)
					{
						return HKJMBHGKHNA(-5, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					try
					{
						array2[num++] = num21 / num20;
					}
					catch
					{
						return HKJMBHGKHNA(-6, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					break;
				}
				case IDCAHBEHAJO.Call0:
				{
					PAFJLEONFGO lFNIPDEBJCA4 = new PAFJLEONFGO(pEACGBDOLKA.PHEDDMOBEBD);
					long num25 = PMCINMLJINB.OKGLGKGAFGI(lFNIPDEBJCA4, BPNAMLNEDMJ);
					array2[num++] = num25;
					break;
				}
				case IDCAHBEHAJO.Call1:
				{
					if (num < 1)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long jFCLCGEAGBI = array2[--num];
					PAFJLEONFGO lFNIPDEBJCA = new PAFJLEONFGO(pEACGBDOLKA.PHEDDMOBEBD);
					long num2 = PMCINMLJINB.CDMNEJIPLCK(lFNIPDEBJCA, BPNAMLNEDMJ, jFCLCGEAGBI);
					array2[num++] = num2;
					break;
				}
				case IDCAHBEHAJO.Call2:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long cALJLCJCLLJ2 = array2[--num];
					long jFCLCGEAGBI3 = array2[--num];
					PAFJLEONFGO lFNIPDEBJCA3 = new PAFJLEONFGO(pEACGBDOLKA.PHEDDMOBEBD);
					long num22 = PMCINMLJINB.MBOIACGKMKJ(lFNIPDEBJCA3, BPNAMLNEDMJ, jFCLCGEAGBI3, cALJLCJCLLJ2);
					array2[num++] = num22;
					break;
				}
				case IDCAHBEHAJO.Call3:
				{
					if (num < 3)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long fAJEDEMCPIB = array2[--num];
					long cALJLCJCLLJ = array2[--num];
					long jFCLCGEAGBI2 = array2[--num];
					PAFJLEONFGO lFNIPDEBJCA2 = new PAFJLEONFGO(pEACGBDOLKA.PHEDDMOBEBD);
					long num9 = PMCINMLJINB.BLPOGMINFID(lFNIPDEBJCA2, BPNAMLNEDMJ, jFCLCGEAGBI2, cALJLCJCLLJ, fAJEDEMCPIB);
					array2[num++] = num9;
					break;
				}
				case IDCAHBEHAJO.Neg:
					if (num < 1)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					try
					{
						array2[num - 1] = checked(-array2[num - 1]);
					}
					catch
					{
						return HKJMBHGKHNA(-6, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					break;
				case IDCAHBEHAJO.Gt:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num18 = array2[--num];
					long num19 = array2[--num];
					array2[num++] = ((num19 > num18) ? 1 : 0);
					break;
				}
				case IDCAHBEHAJO.Ge:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num7 = array2[--num];
					long num8 = array2[--num];
					array2[num++] = ((num8 >= num7) ? 1 : 0);
					break;
				}
				case IDCAHBEHAJO.Lt:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num23 = array2[--num];
					long num24 = array2[--num];
					array2[num++] = ((num24 < num23) ? 1 : 0);
					break;
				}
				case IDCAHBEHAJO.Le:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num10 = array2[--num];
					long num11 = array2[--num];
					array2[num++] = ((num11 <= num10) ? 1 : 0);
					break;
				}
				case IDCAHBEHAJO.Eq:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num26 = array2[--num];
					long num27 = array2[--num];
					array2[num++] = ((num27 == num26) ? 1 : 0);
					break;
				}
				case IDCAHBEHAJO.And:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num14 = array2[--num];
					long num15 = array2[--num];
					array2[num++] = ((num15 != 0L && num14 != 0L) ? 1 : 0);
					break;
				}
				case IDCAHBEHAJO.Or:
				{
					if (num < 2)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					long num5 = array2[--num];
					long num6 = array2[--num];
					array2[num++] = ((num6 != 0L || num5 != 0L) ? 1 : 0);
					break;
				}
				case IDCAHBEHAJO.Ret:
					if (num <= 0)
					{
						return HKJMBHGKHNA(-4, i, pEACGBDOLKA.JHOIKBGPPNG);
					}
					IMBDBDFDNLH = array2[num - 1];
					return 0;
				default:
					return HKJMBHGKHNA(-9, i, pEACGBDOLKA.JHOIKBGPPNG);
				}
			}
			return HKJMBHGKHNA(-8, i, IDCAHBEHAJO.Ret);
		}
		catch
		{
			IMBDBDFDNLH = 0L;
			IDCAHBEHAJO iDCAHBEHAJO = ((i < array.Length) ? array[i].JHOIKBGPPNG : IDCAHBEHAJO.Ret);
			bool flag = iDCAHBEHAJO == IDCAHBEHAJO.Call0 || iDCAHBEHAJO == IDCAHBEHAJO.Call1 || iDCAHBEHAJO == IDCAHBEHAJO.Call2 || iDCAHBEHAJO == IDCAHBEHAJO.Call3;
			return HKJMBHGKHNA(flag ? (-7) : (-10), i, iDCAHBEHAJO);
		}
	}

	public static int KIEJAKPPPOK(string ECIOFFPAHHJ, FHMLOLGIBEK APLIDBADNJG, out AMEKGOKDMFO BKLOHHFDLFL, out string PGJKIKKCAPJ)
	{
		BKLOHHFDLFL = null;
		PGJKIKKCAPJ = null;
		if (ECIOFFPAHHJ == null)
		{
			PGJKIKKCAPJ = "expression is null";
			return -1;
		}
		if (APLIDBADNJG == null)
		{
			PGJKIKKCAPJ = "resolver is null";
			return -2;
		}
		try
		{
			BHMBLEANEGN oFGNONAHJIK = FHAFJIGIHAC.KIEJAKPPPOK(ECIOFFPAHHJ, APLIDBADNJG);
			BKLOHHFDLFL = new AMEKGOKDMFO(ECIOFFPAHHJ, oFGNONAHJIK, APLIDBADNJG);
			return 0;
		}
		catch (Exception ex)
		{
			BKLOHHFDLFL = null;
			PGJKIKKCAPJ = ex.Message;
			return -3;
		}
	}

	private int HKJMBHGKHNA(int CLPIBAHMDDP, int BCPCDILGAGH, IDCAHBEHAJO MEOJCIHJJNN)
	{
		LAEJKAIJIPI = CLPIBAHMDDP;
		EPKKLBHOFCC = BCPCDILGAGH;
		IDLDGNPPLKG = MEOJCIHJJNN;
		return CLPIBAHMDDP;
	}

	public override string ToString()
	{
		return FOGGPDJOKBP;
	}

	internal AMEKGOKDMFO(string IMJEPJKHLDA, BHMBLEANEGN OFGNONAHJIK, FHMLOLGIBEK APLIDBADNJG)
	{
		HCKHGAAOBON__BackingField = IMJEPJKHLDA;
		HDLPLPGPBIF = OFGNONAHJIK;
		PMCINMLJINB = APLIDBADNJG;
	}

	public static int KIEJAKPPPOK(string ECIOFFPAHHJ, FHMLOLGIBEK APLIDBADNJG, out AMEKGOKDMFO BKLOHHFDLFL)
	{
		string PGJKIKKCAPJ;
		return KIEJAKPPPOK(ECIOFFPAHHJ, APLIDBADNJG, out BKLOHHFDLFL, out PGJKIKKCAPJ);
	}
}
