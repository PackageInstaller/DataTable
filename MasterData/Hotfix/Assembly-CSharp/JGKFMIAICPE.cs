using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

public static class JGKFMIAICPE
{
	[CompilerGenerated]
	private static Queue<LPPMGKEPOKF> AIHCMOAABLK__BackingField;

	[CompilerGenerated]
	private static Thread ACANIJLMLLE__BackingField;

	[CompilerGenerated]
	private static object DKEPFNMLAKF__BackingField;

	[CompilerGenerated]
	private static ManualResetEvent NIKFEIIMNDF__BackingField;

	private static bool JDKDFCLNDIM;

	private static Queue<LPPMGKEPOKF> EGBEIKFJMBO
	{
		[CompilerGenerated]
		get
		{
			return AIHCMOAABLK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AIHCMOAABLK__BackingField = value;
		}
	}

	private static Thread LAPFLAGACAC
	{
		[CompilerGenerated]
		get
		{
			return ACANIJLMLLE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ACANIJLMLLE__BackingField = value;
		}
	}

	private static object GMAAODLDPNI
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

	private static ManualResetEvent FKAMHNGNMOF
	{
		[CompilerGenerated]
		get
		{
			return NIKFEIIMNDF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NIKFEIIMNDF__BackingField = value;
		}
	}

	private static bool KJMDLHHJKGJ
	{
		get
		{
			lock (GMAAODLDPNI)
			{
				return JDKDFCLNDIM;
			}
		}
		set
		{
			lock (GMAAODLDPNI)
			{
				JDKDFCLNDIM = value;
			}
		}
	}

	private static void PFCJAJPEJOO(LPPMGKEPOKF CALAGKJPPDG)
	{
		lock (GMAAODLDPNI)
		{
			EGBEIKFJMBO.Enqueue(CALAGKJPPDG);
			FKAMHNGNMOF.Set();
		}
	}

	private static void FKFFIEMHIBP()
	{
		while (!KJMDLHHJKGJ)
		{
			LPPMGKEPOKF lPPMGKEPOKF = GDACMKOLKPN();
			if (lPPMGKEPOKF != null)
			{
				lPPMGKEPOKF.DGFCIHCNDKP();
				continue;
			}
			FKAMHNGNMOF.WaitOne();
			FKAMHNGNMOF.Reset();
		}
	}

	private static LPPMGKEPOKF GDACMKOLKPN()
	{
		lock (GMAAODLDPNI)
		{
			return (EGBEIKFJMBO.Count > 0) ? EGBEIKFJMBO.Dequeue() : null;
		}
	}

	public static void ABJMOLEAPHG()
	{
		if (!(HFDHPLNEEAH.DFOEOKOMMGF != new HFDHPLNEEAH.BPFBGPHIEHJ(PFCJAJPEJOO)))
		{
			HFDHPLNEEAH.DFOEOKOMMGF = null;
			KJMDLHHJKGJ = true;
			if (LAPFLAGACAC != null)
			{
				FKAMHNGNMOF.Set();
				LAPFLAGACAC.Join();
			}
			EGBEIKFJMBO = null;
			LAPFLAGACAC = null;
			GMAAODLDPNI = null;
			FKAMHNGNMOF = null;
		}
	}

	public static void GPIJEPMACPH()
	{
		if (HFDHPLNEEAH.DFOEOKOMMGF == null || !(HFDHPLNEEAH.DFOEOKOMMGF != new HFDHPLNEEAH.BPFBGPHIEHJ(PFCJAJPEJOO)))
		{
			EGBEIKFJMBO = new Queue<LPPMGKEPOKF>();
			LAPFLAGACAC = new Thread(FKFFIEMHIBP);
			GMAAODLDPNI = new object();
			FKAMHNGNMOF = new ManualResetEvent(initialState: false);
			KJMDLHHJKGJ = false;
			HFDHPLNEEAH.DFOEOKOMMGF = PFCJAJPEJOO;
			LAPFLAGACAC.Start();
		}
	}
}
