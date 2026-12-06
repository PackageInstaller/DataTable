using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GNNNBGGGBKA : IPGGHNDFEAO
{
	public uint BJHIGAPDGBP;

	public string BJPHPFFLPPA;

	public float BMEOCDDOOPL;

	public float PMEJMLBFOKH;

	public int JJJKMMGKAJB;

	public float JENMMJFKBCO;

	public float PKCIBOMEANH;

	public uint[] PJOFGPJCPND;

	public uint NGAJACOOIKO;

	public Vector3 OGCNGGFPIIO;

	public Vector3 NOKABCIEPAB;

	public bool BLMCINKEPGP;

	public NOIBENINIII FOGGPDJOKBP;

	public NOIBENINIII HCAOLABECPA;

	public uint? PMNKNAAFMAO;

	public List<BKLKBBMDOEK> BNNBFGFAFLE;

	[CompilerGenerated]
	private uint KFKEFDHDNNB__BackingField;

	[CompilerGenerated]
	private uint GHNABMBPCGI__BackingField;

	public uint DECAHODEMEC
	{
		[CompilerGenerated]
		get
		{
			return KFKEFDHDNNB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KFKEFDHDNNB__BackingField = value;
		}
	}

	public uint EJNJEKKMDMC
	{
		[CompilerGenerated]
		get
		{
			return GHNABMBPCGI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GHNABMBPCGI__BackingField = value;
		}
	}

	public void IBOGOEPLMKC(uint IHCHOJFOAAJ)
	{
		NCGHANHNNMI dataById = LKPKEOCIFAI.APCMKDJMNMA.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return;
		}
		if (dataById.PAPJDGEPNMB != 1)
		{
			Debug.LogError($"Summon config id {IHCHOJFOAAJ} type is not projectile");
			return;
		}
		BJHIGAPDGBP = dataById.IHCHOJFOAAJ;
		PMEJMLBFOKH = NOPECNBKLGJ.IMEHFOJFKKB.IKPKONPILKN;
		if (dataById.OHONBAIHFMB.Count > 0)
		{
			BMEOCDDOOPL = (float)dataById.OHONBAIHFMB[0] / 1000f;
		}
		if (dataById.OHONBAIHFMB.Count > 1)
		{
			PKCIBOMEANH = (float)dataById.OHONBAIHFMB[1] / 1000f;
		}
		BLMCINKEPGP = dataById.OHONBAIHFMB.Count > 2 && dataById.OHONBAIHFMB[2] != 0;
		PJOFGPJCPND = dataById.AAJKFPIHOLH.ToArray();
		NGAJACOOIKO = 0u;
		BJPHPFFLPPA = dataById.JOKHGFMKLHL;
	}

	public GNNNBGGGBKA()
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

	public void CIKIAKMMOFP(uint IHCHOJFOAAJ)
	{
		HNOFFIFIPPD dataById = LKPKEOCIFAI.EDOIMEFIFAG.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			BJHIGAPDGBP = dataById.IHCHOJFOAAJ;
			BMEOCDDOOPL = NOPECNBKLGJ.IMEHFOJFKKB.PEBDIKPOPJN;
			JENMMJFKBCO = NOPECNBKLGJ.IMEHFOJFKKB.IIGHKNLJPPJ;
			PMEJMLBFOKH = NOPECNBKLGJ.IMEHFOJFKKB.IKPKONPILKN;
			PKCIBOMEANH = (float)dataById.GMKPBCPJMOO / 1000f;
			PJOFGPJCPND = new uint[1] { dataById.PAICNDDONKG };
			NGAJACOOIKO = dataById.DOMBHOFCJJN;
			BJPHPFFLPPA = dataById.JOKHGFMKLHL;
		}
	}
}
