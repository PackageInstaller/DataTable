using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class GBHPMKIHNEG
{
	public const int KIIDLNMHGGI = 2;

	private const string MPFAEGFGBLF = "WindowsPacketInputHookApi";

	private Type NMJIHEMBMDN;

	private MethodInfo DCJGLGDCBLL;

	private MethodInfo HPAMIFDJBKP;

	private MethodInfo LHIMLMHMFIF;

	private MethodInfo LDNOIOCLJLH;

	private MethodInfo JDANNMKDICG;

	private MethodInfo DCHOPOLEHCB;

	private MethodInfo DODNPAIJDNF;

	private MethodInfo FHEBHEDKDDP;

	private MethodInfo IKDIAPIKOFA;

	private MethodInfo JPDDGPHBKAP;

	private MethodInfo ELIADGOBDMP;

	private MethodInfo DCGDHLFFNNF;

	private MethodInfo JKHGKPLMDDK;

	private MethodInfo MAPKINAKEEI;

	private readonly object[] DAHBEEGJPGK = new object[1];

	private bool HBEMINHNHFF;

	private bool AHHJBKKHFJA;

	[CompilerGenerated]
	private int DAPEGBIHCCJ__BackingField;

	public bool GPLALFMHHMK => AHHJBKKHFJA;

	public int LJKNKOFGMEP
	{
		[CompilerGenerated]
		get
		{
			return DAPEGBIHCCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DAPEGBIHCCJ__BackingField = value;
		}
	}

	public int MPOJPAOJBHC()
	{
		if (!AHHJBKKHFJA || JPDDGPHBKAP == null)
		{
			return 0;
		}
		try
		{
			return Convert.ToInt32(JPDDGPHBKAP.Invoke(null, null));
		}
		catch
		{
			return 0;
		}
	}

	public bool APGGMPKOCFG()
	{
		if (!AHHJBKKHFJA)
		{
			return true;
		}
		try
		{
			return Convert.ToBoolean(IKDIAPIKOFA.Invoke(null, null));
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
			return false;
		}
	}

	public void AJOGMEBKAMK()
	{
		if (!AHHJBKKHFJA || DCHOPOLEHCB == null)
		{
			return;
		}
		try
		{
			DCHOPOLEHCB.Invoke(null, null);
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
		}
	}

	public void OHGNDKDHBLP(bool DOPNDNCHIAB)
	{
		if (!AHHJBKKHFJA || MAPKINAKEEI == null)
		{
			return;
		}
		try
		{
			DAHBEEGJPGK[0] = DOPNDNCHIAB;
			MAPKINAKEEI.Invoke(null, DAHBEEGJPGK);
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
		}
		finally
		{
			DAHBEEGJPGK[0] = null;
		}
	}

	public bool CKNLCCKOLNM()
	{
		if (!AHHJBKKHFJA)
		{
			return false;
		}
		try
		{
			return Convert.ToBoolean(LHIMLMHMFIF.Invoke(null, null));
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
			return false;
		}
	}

	public bool NPDMGKJOMDO(string JGPHBOGGGCJ = "WindowsPacketInputHookApi")
	{
		if (HBEMINHNHFF)
		{
			return AHHJBKKHFJA;
		}
		HBEMINHNHFF = true;
		NMJIHEMBMDN = BFPCOEHIMLC(JGPHBOGGGCJ);
		if (NMJIHEMBMDN == null)
		{
			AHHJBKKHFJA = false;
			return false;
		}
		DCJGLGDCBLL = NMJIHEMBMDN.GetMethod("GetApiVersion", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		HPAMIFDJBKP = NMJIHEMBMDN.GetMethod("IsSupported", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		LHIMLMHMFIF = NMJIHEMBMDN.GetMethod("Install", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		LDNOIOCLJLH = NMJIHEMBMDN.GetMethod("BeginSession", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(int) }, null);
		JDANNMKDICG = NMJIHEMBMDN.GetMethod("EndSession", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(int) }, null);
		DCHOPOLEHCB = NMJIHEMBMDN.GetMethod("EndCurrentSession", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		DODNPAIJDNF = NMJIHEMBMDN.GetMethod("DrainEvents", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(long[]) }, null);
		FHEBHEDKDDP = NMJIHEMBMDN.GetMethod("ClearEvents", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		IKDIAPIKOFA = NMJIHEMBMDN.GetMethod("Uninstall", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		JPDDGPHBKAP = NMJIHEMBMDN.GetMethod("GetLastError", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		ELIADGOBDMP = NMJIHEMBMDN.GetMethod("GetHookDiagString", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		DCGDHLFFNNF = NMJIHEMBMDN.GetMethod("SwitchLayout", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(string) }, null);
		JKHGKPLMDDK = NMJIHEMBMDN.GetMethod("RestoreLayout", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		MAPKINAKEEI = NMJIHEMBMDN.GetMethod("SetLogEnabled", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(bool) }, null);
		AHHJBKKHFJA = DCJGLGDCBLL != null && HPAMIFDJBKP != null && LHIMLMHMFIF != null && LDNOIOCLJLH != null && JDANNMKDICG != null && DODNPAIJDNF != null && IKDIAPIKOFA != null;
		if (!AHHJBKKHFJA)
		{
			return false;
		}
		try
		{
			LJKNKOFGMEP = Convert.ToInt32(DCJGLGDCBLL.Invoke(null, null));
			AHHJBKKHFJA = LJKNKOFGMEP >= 2 && Convert.ToBoolean(HPAMIFDJBKP.Invoke(null, null));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			AHHJBKKHFJA = false;
		}
		return AHHJBKKHFJA;
	}

	public void OPOPPKCJGOG(int LPOHIHMLBPO)
	{
		if (!AHHJBKKHFJA || LPOHIHMLBPO == 0)
		{
			return;
		}
		try
		{
			DAHBEEGJPGK[0] = LPOHIHMLBPO;
			JDANNMKDICG.Invoke(null, DAHBEEGJPGK);
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
		}
		finally
		{
			DAHBEEGJPGK[0] = null;
		}
	}

	public string ADKOEGPEFCK()
	{
		if (!AHHJBKKHFJA || ELIADGOBDMP == null)
		{
			return string.Empty;
		}
		try
		{
			return (ELIADGOBDMP.Invoke(null, null) as string) ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public void OAOHIFPNEOM()
	{
		if (!AHHJBKKHFJA || FHEBHEDKDDP == null)
		{
			return;
		}
		try
		{
			FHEBHEDKDDP.Invoke(null, null);
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
		}
	}

	private static Type BFPCOEHIMLC(string JGPHBOGGGCJ)
	{
		try
		{
			Type type = Type.GetType("WindowsPacketInputHookApi, GameAOTMain");
			if (type == null)
			{
				return null;
			}
			return type;
		}
		catch
		{
		}
		return null;
	}

	public int AONDCAEIOMA(long[] EJAPKFKLGAL)
	{
		if (!AHHJBKKHFJA || EJAPKFKLGAL == null || EJAPKFKLGAL.Length == 0)
		{
			return 0;
		}
		try
		{
			DAHBEEGJPGK[0] = EJAPKFKLGAL;
			return Convert.ToInt32(DODNPAIJDNF.Invoke(null, DAHBEEGJPGK));
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
			return 0;
		}
		finally
		{
			DAHBEEGJPGK[0] = null;
		}
	}

	public static ushort MMOJOPFEFKC(long NOOJNKCNAOM)
	{
		return (ushort)(NOOJNKCNAOM & 0xFFFF);
	}

	public void AMCBMNHGEEB()
	{
		if (!AHHJBKKHFJA || JKHGKPLMDDK == null)
		{
			return;
		}
		try
		{
			JKHGKPLMDDK.Invoke(null, null);
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
		}
	}

	public long KIDIIOJEGPB(string LNPFBMIOJKP)
	{
		if (!AHHJBKKHFJA || DCGDHLFFNNF == null)
		{
			return 0L;
		}
		try
		{
			DAHBEEGJPGK[0] = LNPFBMIOJKP;
			return Convert.ToInt64(DCGDHLFFNNF.Invoke(null, DAHBEEGJPGK));
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
			return 0L;
		}
		finally
		{
			DAHBEEGJPGK[0] = null;
		}
	}

	public static int EIALMGMPFDD(long NOOJNKCNAOM)
	{
		return (int)(NOOJNKCNAOM >> 32);
	}

	private static Exception MFOCJBIMCHL(Exception ACBCOICCOFJ)
	{
		if (!(ACBCOICCOFJ is TargetInvocationException { InnerException: not null } ex))
		{
			return ACBCOICCOFJ;
		}
		return ex.InnerException;
	}

	public bool CCHHKCDBJJC(int LPOHIHMLBPO)
	{
		if (!AHHJBKKHFJA || LPOHIHMLBPO == 0)
		{
			return false;
		}
		try
		{
			DAHBEEGJPGK[0] = LPOHIHMLBPO;
			return Convert.ToBoolean(LDNOIOCLJLH.Invoke(null, DAHBEEGJPGK));
		}
		catch (Exception aCBCOICCOFJ)
		{
			Debug.LogException(MFOCJBIMCHL(aCBCOICCOFJ));
			return false;
		}
		finally
		{
			DAHBEEGJPGK[0] = null;
		}
	}
}
