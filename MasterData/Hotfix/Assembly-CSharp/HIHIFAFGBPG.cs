using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public struct HIHIFAFGBPG : IEquatable<HIHIFAFGBPG>
{
	public long FJLPDJOIEAI;

	public uint IMMJDDPMPDO;

	[CompilerGenerated]
	private int HIEJENOPKBE__BackingField;

	public int BKLKONDMCFG;

	public int GOGJIKLCEGG;

	public int FDPOEANBGEB;

	public int? BKBLEEBPCHI;

	public int? BJAIEDGGCDM;

	public int EBIIFENCKDE;

	public int MFEDIPDEJIO;

	public int JJDBINEHHEK;

	[CompilerGenerated]
	private uint FHMFABILAIJ__BackingField;

	public ulong BICJJKIHNMA;

	[CompilerGenerated]
	private int BMFEEMIKODG__BackingField;

	public JCGNEDCDKPI DCNCKLOKFJM;

	public float NGFPEAGCMGB;

	public bool MDGMOALONOI;

	public uint KOKKEMABOMA
	{
		get
		{
			return IMMJDDPMPDO;
		}
		set
		{
			IMMJDDPMPDO = value;
			if (BKLKONDMCFG <= 0 && value != 0)
			{
				BKLKONDMCFG = DADMBFPAKCK(value);
			}
		}
	}

	public int LLHOLOLDGHL => LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IMMJDDPMPDO)?.LLHOLOLDGHL ?? 0;

	public int INBEPFFJIJG
	{
		[CompilerGenerated]
		get
		{
			return HIEJENOPKBE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HIEJENOPKBE__BackingField = value;
		}
	}

	public int HELEKOAGNHP
	{
		get
		{
			if (KOKKEMABOMA == 0)
			{
				return 0;
			}
			return ABHIINOGDJE(KOKKEMABOMA);
		}
	}

	public uint MLMJINPDLGI
	{
		[CompilerGenerated]
		get
		{
			return FHMFABILAIJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FHMFABILAIJ__BackingField = value;
		}
	}

	public int JFDBEBMJNEE
	{
		[CompilerGenerated]
		get
		{
			return BMFEEMIKODG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BMFEEMIKODG__BackingField = value;
		}
	}

	public bool AFFJPPPMDLD
	{
		get
		{
			if (KOKKEMABOMA != 0)
			{
				return INBEPFFJIJG > 0;
			}
			return false;
		}
	}

	public static HIHIFAFGBPG KCACOICILOO => new HIHIFAFGBPG
	{
		FJLPDJOIEAI = 0L,
		IMMJDDPMPDO = 0u,
		INBEPFFJIJG = 0,
		BKLKONDMCFG = 0,
		GOGJIKLCEGG = 0,
		FDPOEANBGEB = 0,
		EBIIFENCKDE = 0,
		MFEDIPDEJIO = 0,
		JJDBINEHHEK = 0,
		MLMJINPDLGI = 0u,
		BICJJKIHNMA = 0uL,
		JFDBEBMJNEE = -1,
		DCNCKLOKFJM = JCGNEDCDKPI.Empty,
		NGFPEAGCMGB = 0f,
		MDGMOALONOI = false
	};

	public bool Equals(HIHIFAFGBPG FAGMGGJEEDO)
	{
		return FJLPDJOIEAI == FAGMGGJEEDO.FJLPDJOIEAI;
	}

	private static int DADMBFPAKCK(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 0)
		{
			return 0;
		}
		int num = FNKNLBNHOAO.DEDDLMHHADE(KOKKEMABOMA);
		if (num <= 0)
		{
			return int.MaxValue;
		}
		return num;
	}

	public static int ABHIINOGDJE(uint KOKKEMABOMA)
	{
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return 0;
		}
		return Mathf.CeilToInt((float)dataById.GFEEDLACBNG * FMKAKHAGAKA.KJAJPNBIDKD);
	}

	public HIHIFAFGBPG(uint KOKKEMABOMA, int INBEPFFJIJG, long FJLPDJOIEAI, int JFDBEBMJNEE = -1, int BKLKONDMCFG = 0, int GOGJIKLCEGG = 0, int FDPOEANBGEB = 0, int EBIIFENCKDE = 0, int MFEDIPDEJIO = 0, int JJDBINEHHEK = 0, bool MDGMOALONOI = false, uint MLMJINPDLGI = 0u, ulong BICJJKIHNMA = 0uL, int? BKBLEEBPCHI = null, int? BJAIEDGGCDM = null)
	{
		this.FJLPDJOIEAI = FJLPDJOIEAI;
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA);
		IMMJDDPMPDO = 0u;
		this.BKLKONDMCFG = (int)(dataById?.GFEMJCHPHMD ?? 0);
		this.INBEPFFJIJG = INBEPFFJIJG;
		this.BKLKONDMCFG = ((BKLKONDMCFG > 0) ? BKLKONDMCFG : DADMBFPAKCK(KOKKEMABOMA));
		this.GOGJIKLCEGG = GOGJIKLCEGG;
		this.FDPOEANBGEB = FDPOEANBGEB;
		this.BKBLEEBPCHI = BKBLEEBPCHI;
		this.BJAIEDGGCDM = BJAIEDGGCDM;
		this.EBIIFENCKDE = EBIIFENCKDE;
		this.MFEDIPDEJIO = MFEDIPDEJIO;
		this.JJDBINEHHEK = JJDBINEHHEK;
		this.MLMJINPDLGI = MLMJINPDLGI;
		this.BICJJKIHNMA = BICJJKIHNMA;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		DCNCKLOKFJM = JCGNEDCDKPI.Revealed;
		NGFPEAGCMGB = 0f;
		this.MDGMOALONOI = MDGMOALONOI;
		this.KOKKEMABOMA = KOKKEMABOMA;
	}

	[SpecialName]
	public static bool IBNIKKECHNI(HIHIFAFGBPG MDANKFBCFDK, HIHIFAFGBPG KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(HIHIFAFGBPG MDANKFBCFDK, HIHIFAFGBPG KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}
}
