using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ENHANIIMJNA : IComparable<ENHANIIMJNA>, MHENBDMLMAE
{
	[CompilerGenerated]
	private OIJFLKHENML LKOIANPKHIP__BackingField;

	[CompilerGenerated]
	private uint KLGABDGINCO__BackingField;

	[CompilerGenerated]
	private int HIEJENOPKBE__BackingField;

	[CompilerGenerated]
	private uint FEHKOKJGJHB__BackingField;

	[CompilerGenerated]
	private PACDLCIAFCK FDLJBPPNFGK__BackingField;

	[CompilerGenerated]
	private ulong DMNPEIBJLKB__BackingField;

	[CompilerGenerated]
	private bool FHKECHLKFNI__BackingField;

	[CompilerGenerated]
	private uint MDDGLBLMPKP__BackingField;

	[CompilerGenerated]
	private NIBDDEKOMCL HEKPKAIOIIG__BackingField;

	public OIJFLKHENML DMDHNFMPFJG
	{
		[CompilerGenerated]
		get
		{
			return LKOIANPKHIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LKOIANPKHIP__BackingField = value;
		}
	}

	public uint DOIGOCDGIPI
	{
		[CompilerGenerated]
		get
		{
			return KLGABDGINCO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLGABDGINCO__BackingField = value;
		}
	}

	public int INBEPFFJIJG
	{
		[CompilerGenerated]
		get
		{
			return HIEJENOPKBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HIEJENOPKBE__BackingField = value;
		}
	}

	public uint BFKGBIIFNCE
	{
		[CompilerGenerated]
		get
		{
			return FEHKOKJGJHB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FEHKOKJGJHB__BackingField = value;
		}
	}

	public PACDLCIAFCK DONPEJMPFFA
	{
		[CompilerGenerated]
		get
		{
			return FDLJBPPNFGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDLJBPPNFGK__BackingField = value;
		}
	}

	public ulong NJPMDAPHGNJ
	{
		[CompilerGenerated]
		get
		{
			return DMNPEIBJLKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMNPEIBJLKB__BackingField = value;
		}
	}

	public bool AJDEIELLOLG => NJPMDAPHGNJ != 0;

	public bool OPFOHFOCANE
	{
		[CompilerGenerated]
		get
		{
			return FHKECHLKFNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHKECHLKFNI__BackingField = value;
		}
	}

	public uint IILPPJKCLIO
	{
		[CompilerGenerated]
		get
		{
			return MDDGLBLMPKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDDGLBLMPKP__BackingField = value;
		}
	}

	public NIBDDEKOMCL EHJMKLHNAGP
	{
		[CompilerGenerated]
		get
		{
			return HEKPKAIOIIG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEKPKAIOIIG__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, int INBEPFFJIJG, PACDLCIAFCK DONPEJMPFFA = null, uint IFNKFALOCLI = 0u, uint LLHOLOLDGHL = 0u)
	{
		DOIGOCDGIPI = IHCHOJFOAAJ;
		DMDHNFMPFJG = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IHCHOJFOAAJ);
		this.INBEPFFJIJG = INBEPFFJIJG;
		this.DONPEJMPFFA = DONPEJMPFFA;
		BFKGBIIFNCE = IFNKFALOCLI;
		NJPMDAPHGNJ = DONPEJMPFFA?.IHCHOJFOAAJ ?? 0;
		IILPPJKCLIO = LLHOLOLDGHL;
		if (DEGBPPOGGFE.IJGAOEKLJHK())
		{
			EHJMKLHNAGP = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(DOIGOCDGIPI, ignoreEmpty: true);
			OPFOHFOCANE = EHJMKLHNAGP != null;
		}
		else
		{
			EHJMKLHNAGP = null;
			OPFOHFOCANE = false;
		}
	}

	public static void KGHIFMCOBLC(AAOGAKBJMDP PKLKEAKBAFM, uint IFNKFALOCLI, ref List<ENHANIIMJNA> DLBNFELJEBD)
	{
		if (PKLKEAKBAFM == null)
		{
			return;
		}
		DLBNFELJEBD.Clear();
		if (PKLKEAKBAFM.ILPHFBAEMLG != null)
		{
			foreach (CCPFEBAFIBB value2 in PKLKEAKBAFM.ILPHFBAEMLG.Values)
			{
				if (value2.MGELNDAFOJK != null)
				{
					Debug.LogError("预期之外的装备数据，不该存在的 !!");
				}
				if (value2.ODCFGINCCNG != null)
				{
					ENHANIIMJNA eNHANIIMJNA = new ENHANIIMJNA();
					KJJMGKGAOAK kJJMGKGAOAK = value2.ODCFGINCCNG;
					eNHANIIMJNA.PKBKGFGNFBL(kJJMGKGAOAK.MCGAGLHLLPG, 1, new PACDLCIAFCK(kJJMGKGAOAK), IFNKFALOCLI);
					DLBNFELJEBD.Add(eNHANIIMJNA);
				}
			}
		}
		if (PKLKEAKBAFM.AINLKIFCIBG != null)
		{
			foreach (KeyValuePair<uint, uint> item in PKLKEAKBAFM.AINLKIFCIBG)
			{
				uint key = item.Key;
				uint value = item.Value;
				uint num = PEMIHLINHFG(key, value);
				if (num == 0)
				{
					ENHANIIMJNA eNHANIIMJNA2 = new ENHANIIMJNA();
					eNHANIIMJNA2.PKBKGFGNFBL(key, (int)value, null, IFNKFALOCLI);
					DLBNFELJEBD.Add(eNHANIIMJNA2);
					continue;
				}
				uint num2 = num - 1;
				uint num3 = FOBLDKDDFDH.LAEHANKJHCB(key);
				for (int i = 0; i < num; i++)
				{
					ENHANIIMJNA eNHANIIMJNA3 = new ENHANIIMJNA();
					uint num4 = 0u;
					num4 = (uint)((i != num2) ? num3 : (value - num3 * i));
					eNHANIIMJNA3.PKBKGFGNFBL(key, (int)num4, null, IFNKFALOCLI);
					DLBNFELJEBD.Add(eNHANIIMJNA3);
				}
			}
		}
		DLBNFELJEBD.Sort();
	}

	public ENHANIIMJNA()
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

	private void PCGBBBAFGMC()
	{
		DMDHNFMPFJG = null;
		DOIGOCDGIPI = 0u;
		INBEPFFJIJG = 0;
		BFKGBIIFNCE = 0u;
		DONPEJMPFFA = null;
		NJPMDAPHGNJ = 0uL;
	}

	void MHENBDMLMAE.Clear()
	{
		//ILSpy generated this explicit interface implementation from .override directive in PCGBBBAFGMC
		this.PCGBBBAFGMC();
	}

	public bool NKDEDEJLLGJ()
	{
		IEHDDBHDLBK dataById = LKPKEOCIFAI.AFBKJJKJIGM.GetDataById(DOIGOCDGIPI, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		return dataById.LMBMJNJBODE != 2;
	}

	public static uint PEMIHLINHFG(uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.PAPJDGEPNMB).POKPCLFGBKM)
		{
			uint num = FOBLDKDDFDH.LAEHANKJHCB(dataById);
			return (uint)Mathf.CeilToInt((float)KKNJLNOCKJM / (float)num);
		}
		return 0u;
	}

	public int MLHNGINNNPC()
	{
		return DMDHNFMPFJG.PAPJDGEPNMB;
	}

	int IComparable<ENHANIIMJNA>.CompareTo(ENHANIIMJNA FAGMGGJEEDO)
	{
		int num = MLHNGINNNPC();
		int num2 = FAGMGGJEEDO.MLHNGINNNPC();
		if (DMDHNFMPFJG.LLHOLOLDGHL > FAGMGGJEEDO.DMDHNFMPFJG.LLHOLOLDGHL)
		{
			return -1;
		}
		if (DMDHNFMPFJG.LLHOLOLDGHL < FAGMGGJEEDO.DMDHNFMPFJG.LLHOLOLDGHL)
		{
			return 1;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		if (DOIGOCDGIPI > FAGMGGJEEDO.DOIGOCDGIPI)
		{
			return -1;
		}
		return 1;
	}
}
