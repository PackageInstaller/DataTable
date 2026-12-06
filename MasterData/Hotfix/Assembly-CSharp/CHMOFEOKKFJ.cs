using System.Runtime.CompilerServices;
using System.Threading;
using Live2D.Cubism.Core;

internal sealed class CHMOFEOKKFJ : LPPMGKEPOKF
{
	private enum NNJKODHFCDI
	{
		Idle,
		Enqueued,
		Executing,
		Executed
	}

	[CompilerGenerated]
	private JJJEONFDBOC EBJKLJDGANE__BackingField;

	[CompilerGenerated]
	private CubismMoc LEHLIKPGLDE__BackingField;

	private LGCOOONLEED[] CHAKHCAIDAD;

	[CompilerGenerated]
	private bool GMJABCGNCHI__BackingField;

	[CompilerGenerated]
	private object DKEPFNMLAKF__BackingField;

	[CompilerGenerated]
	private NNJKODHFCDI FFOFOBKPMKD__BackingField;

	public JJJEONFDBOC NJEGDDHJMFF
	{
		[CompilerGenerated]
		get
		{
			return EBJKLJDGANE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EBJKLJDGANE__BackingField = value;
		}
	}

	public CubismMoc MAKGJEKONKP
	{
		[CompilerGenerated]
		get
		{
			return LEHLIKPGLDE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEHLIKPGLDE__BackingField = value;
		}
	}

	public LGCOOONLEED[] OFINJOPBLHM
	{
		get
		{
			LGCOOONLEED[] result = null;
			if (Monitor.TryEnter(GMAAODLDPNI))
			{
				result = CHAKHCAIDAD;
				Monitor.Exit(GMAAODLDPNI);
			}
			return result;
		}
		private set
		{
			CHAKHCAIDAD = value;
		}
	}

	public bool LEODJPDDNKK
	{
		get
		{
			bool result = false;
			if (Monitor.TryEnter(GMAAODLDPNI))
			{
				result = BFNMHCFDELN == NNJKODHFCDI.Enqueued || BFNMHCFDELN == NNJKODHFCDI.Executing;
				Monitor.Exit(GMAAODLDPNI);
			}
			return result;
		}
	}

	public bool CIIEEMHHHKF
	{
		get
		{
			bool result = false;
			if (Monitor.TryEnter(GMAAODLDPNI))
			{
				result = BFNMHCFDELN == NNJKODHFCDI.Executed;
				Monitor.Exit(GMAAODLDPNI);
			}
			return result;
		}
	}

	private bool ILAPOKBMLGB
	{
		[CompilerGenerated]
		get
		{
			return GMJABCGNCHI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GMJABCGNCHI__BackingField = value;
		}
	}

	private object GMAAODLDPNI
	{
		[CompilerGenerated]
		get
		{
			return DKEPFNMLAKF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DKEPFNMLAKF__BackingField = value;
		}
	}

	private NNJKODHFCDI BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public CHMOFEOKKFJ(CubismMoc CGLGEMCCIJM)
	{
		MAKGJEKONKP = CGLGEMCCIJM;
		MENGKDOKEJB cGLGEMCCIJM = CGLGEMCCIJM.LPHNFPNPDBC();
		NJEGDDHJMFF = JJJEONFDBOC.HGGFHKBKCML(cGLGEMCCIJM);
		GMAAODLDPNI = new object();
		BFNMHCFDELN = NNJKODHFCDI.Idle;
		OFINJOPBLHM = LGCOOONLEED.MBJEKCKOAJM(NJEGDDHJMFF);
		ILAPOKBMLGB = false;
	}

	public static CHMOFEOKKFJ HMMFDEFOLMJ(CubismMoc CGLGEMCCIJM)
	{
		return new CHMOFEOKKFJ(CGLGEMCCIJM);
	}

	public bool DHKGJHLHBBP()
	{
		lock (GMAAODLDPNI)
		{
			if (BFNMHCFDELN == NNJKODHFCDI.Enqueued || BFNMHCFDELN == NNJKODHFCDI.Executing)
			{
				return false;
			}
			BFNMHCFDELN = NNJKODHFCDI.Enqueued;
		}
		DGFCIHCNDKP();
		return true;
	}

	public bool BKHFKJOLMEB(CubismParameter[] OIPNMIIEPGM)
	{
		bool result = false;
		if (Monitor.TryEnter(GMAAODLDPNI))
		{
			try
			{
				if (BFNMHCFDELN == NNJKODHFCDI.Executed)
				{
					OIPNMIIEPGM.ODCAHLKPNFL(NJEGDDHJMFF);
					result = true;
				}
			}
			finally
			{
				Monitor.Exit(GMAAODLDPNI);
			}
		}
		return result;
	}

	public void Update()
	{
		lock (GMAAODLDPNI)
		{
			if (BFNMHCFDELN == NNJKODHFCDI.Enqueued || BFNMHCFDELN == NNJKODHFCDI.Executing)
			{
				return;
			}
			BFNMHCFDELN = NNJKODHFCDI.Enqueued;
		}
		HFDHPLNEEAH.KGCAKNEOCGF(this);
	}

	public bool EOKIEEBFFHO(CubismParameter[] OIPNMIIEPGM, CubismPart[] EKMJMNDJLJF)
	{
		bool result = false;
		if (Monitor.TryEnter(GMAAODLDPNI))
		{
			try
			{
				if (BFNMHCFDELN != NNJKODHFCDI.Executing)
				{
					OIPNMIIEPGM.EBMGNINDDLD(NJEGDDHJMFF);
					EKMJMNDJLJF.EBMGNINDDLD(NJEGDDHJMFF);
					result = true;
				}
			}
			finally
			{
				Monitor.Exit(GMAAODLDPNI);
			}
		}
		return result;
	}

	private void LOPPDGBBDEM()
	{
		NJEGDDHJMFF.GCOIBHGFMOC();
		MAKGJEKONKP.KGLHCGKGICD();
		NJEGDDHJMFF = null;
	}

	private void DGFCIHCNDKP()
	{
		lock (GMAAODLDPNI)
		{
			BFNMHCFDELN = NNJKODHFCDI.Executing;
		}
		NJEGDDHJMFF.Update();
		OFINJOPBLHM.ODCAHLKPNFL(NJEGDDHJMFF);
		lock (GMAAODLDPNI)
		{
			BFNMHCFDELN = NNJKODHFCDI.Executed;
			if (ILAPOKBMLGB)
			{
				LOPPDGBBDEM();
			}
		}
	}

	public void MPFFCNGBJBH()
	{
		ILAPOKBMLGB = true;
		lock (GMAAODLDPNI)
		{
			if (BFNMHCFDELN == NNJKODHFCDI.Enqueued || BFNMHCFDELN == NNJKODHFCDI.Executing)
			{
				return;
			}
		}
		LOPPDGBBDEM();
		ILAPOKBMLGB = false;
	}

	private void MMDEOGPDFMD()
	{
		DGFCIHCNDKP();
	}

	void LPPMGKEPOKF.DGFCIHCNDKP()
	{
		//ILSpy generated this explicit interface implementation from .override directive in MMDEOGPDFMD
		this.MMDEOGPDFMD();
	}
}
