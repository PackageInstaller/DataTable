using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BehaviorDesigner.Runtime;
using GF2.BattleRecorder;
using ProtoCsmsg;
using ProtoObject;

[AKKEFECJKHH]
internal class ILEOJCONMPA
{
	private Queue<MLFDMFHLKCJ> BLPDDCJLJIN = new Queue<MLFDMFHLKCJ>();

	private Queue<MLFDMFHLKCJ> NPAMLNFKPPJ = new Queue<MLFDMFHLKCJ>();

	private Queue<MLFDMFHLKCJ> IBBDOCOKKAJ = new Queue<MLFDMFHLKCJ>();

	private bool GMDHNPCGMBN;

	private KPKECAPHLIE KGFFBEBGIGJ = new KPKECAPHLIE();

	private AutoResetEvent DGFIOGLOHNP = new AutoResetEvent(initialState: true);

	public uint JNLNDLKGKDB;

	public object PGHFDOKFGJO = new object();

	public NBCRecorder HDLLEENHECA;

	public StageOther HANLLKICLBO = new StageOther();

	private Thread LODFAANHDHB;

	private bool LLKPNDGNOBF;

	private List<INGHGKPFNOM> KHBJLJGHKLG = new List<INGHGKPFNOM>();

	private bool MOBLKMDAJAB;

	private StringBuilder HEJGOBIBCFG;

	[CompilerGenerated]
	private int EKCBDPGKLLH__BackingField;

	private LAGDGBCOLJP EJFALPDDMKI;

	private Action LMIBGMDDFKD;

	private Action FJBJPMGMAFI;

	private Action<Exception> DLGDOCBLKLA;

	private LAEBHMIKPNN IBCOJLMIPBO;

	public int HLBKALJMJDD
	{
		[CompilerGenerated]
		get
		{
			return EKCBDPGKLLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKCBDPGKLLH__BackingField = value;
		}
	}

	public event Action GKHPAGAPLHN
	{
		add
		{
			LMIBGMDDFKD = (Action)Delegate.Combine(LMIBGMDDFKD, value);
		}
		remove
		{
			LMIBGMDDFKD = (Action)Delegate.Remove(LMIBGMDDFKD, value);
		}
	}

	public event Action MIHFINLJGOL
	{
		add
		{
			FJBJPMGMAFI = (Action)Delegate.Combine(FJBJPMGMAFI, value);
		}
		remove
		{
			FJBJPMGMAFI = (Action)Delegate.Remove(FJBJPMGMAFI, value);
		}
	}

	public event Action<Exception> FIEOLCNHEMG
	{
		add
		{
			DLGDOCBLKLA = (Action<Exception>)Delegate.Combine(DLGDOCBLKLA, value);
		}
		remove
		{
			DLGDOCBLKLA = (Action<Exception>)Delegate.Remove(DLGDOCBLKLA, value);
		}
	}

	public void BIJEKJJIKCB(StageBattle MPEOIKCPEKP)
	{
		lock (PGHFDOKFGJO)
		{
			HDLLEENHECA.StageStart = MPEOIKCPEKP.Clone();
			IBCOJLMIPBO.MJDAEMLDAOM.JPPIPKGCJIG.BOGPODOHKLE(HDLLEENHECA.StageStart);
		}
	}

	internal ILEOJCONMPA(LAEBHMIKPNN EDLHCDFGJPN, LAGDGBCOLJP IIOHAGGNGLE, NBCRecorder BGJCLEHHLPN)
	{
		EJFALPDDMKI = IIOHAGGNGLE;
		IBCOJLMIPBO = EDLHCDFGJPN;
		MOBLKMDAJAB = IBCOJLMIPBO.EEJDOMEICDN.PHBHGKIKIIE;
		HDLLEENHECA = BGJCLEHHLPN;
		if (!MOBLKMDAJAB)
		{
			LODFAANHDHB = new Thread(NIAONJIKEIG);
			LODFAANHDHB.CurrentCulture = CultureInfo.InvariantCulture;
			LODFAANHDHB.CurrentUICulture = CultureInfo.InvariantCulture;
			HLBKALJMJDD = LODFAANHDHB.ManagedThreadId;
			OHKNLJFJONJ.DNAAGHEEKLI(HLBKALJMJDD, KGFFBEBGIGJ);
			LODFAANHDHB.Start();
			IBCOJLMIPBO.EEJDOMEICDN.MABOLFFBJMD = HLBKALJMJDD;
		}
		IMPKHLNDLBK();
	}

	public void MGFFFFEDOLL(StageOther AKBBDBGCBGD)
	{
		lock (PGHFDOKFGJO)
		{
			HANLLKICLBO = AKBBDBGCBGD;
		}
	}

	private bool EMKIJNCLLGA()
	{
		lock (IBBDOCOKKAJ)
		{
			return IBBDOCOKKAJ.Count == 0 && BLPDDCJLJIN.Count == 0 && IBCOJLMIPBO.EGFLNBEHNBN() && IBCOJLMIPBO.FLMJLCHPKNB();
		}
	}

	public void DLDPJJDHCMN(StageBattle LJCJKHOPPEL)
	{
		lock (PGHFDOKFGJO)
		{
			HDLLEENHECA.StageInto = LJCJKHOPPEL.Clone();
			IBCOJLMIPBO.MJDAEMLDAOM.JPPIPKGCJIG.FKOEPJGEEPL(HDLLEENHECA.StageInto);
		}
	}

	public void EOFFLOAGNEJ(MLFDMFHLKCJ NAMCBNHFBKP)
	{
		lock (IBBDOCOKKAJ)
		{
			IBBDOCOKKAJ.Enqueue(NAMCBNHFBKP);
			DGFIOGLOHNP.Set();
		}
	}

	public void Update()
	{
		lock (IBBDOCOKKAJ)
		{
			while (IBBDOCOKKAJ.Count != 0)
			{
				BLPDDCJLJIN.Enqueue(IBBDOCOKKAJ.Dequeue());
			}
		}
		if (IBCOJLMIPBO.FLMJLCHPKNB() && (NPAMLNFKPPJ.Count != 0 || BLPDDCJLJIN.Count != 0))
		{
			MLFDMFHLKCJ mLFDMFHLKCJ = null;
			if (NPAMLNFKPPJ.Count > 0)
			{
				mLFDMFHLKCJ = NPAMLNFKPPJ.Dequeue();
			}
			else
			{
				if (BLPDDCJLJIN.Count <= 0)
				{
					throw new Exception("m_PendingCommands.Count == 0 && m_WaitCommands.Count==0");
				}
				mLFDMFHLKCJ = BLPDDCJLJIN.Dequeue();
			}
			mLFDMFHLKCJ.DGFCIHCNDKP(IBCOJLMIPBO);
		}
		OHKNLJFJONJ.ODLBBBFCKJO();
		FJBJPMGMAFI?.Invoke();
	}

	internal void NABDBLKPDDI(LAEBHMIKPNN EDLHCDFGJPN)
	{
		IBCOJLMIPBO = EDLHCDFGJPN;
		lock (NPAMLNFKPPJ)
		{
			NPAMLNFKPPJ.Clear();
		}
	}

	public void FNIPIMPLBIK(Action<Exception> DIJDEAKJKGI)
	{
		FIEOLCNHEMG += DIJDEAKJKGI;
	}

	public void FIGBAOFHIAI(NBCRecorder KGIHALJLDJD)
	{
		lock (PGHFDOKFGJO)
		{
			HDLLEENHECA = KGIHALJLDJD;
		}
	}

	public void OIDGFPIENGH(Action<IABCJINPGJE> EKKHGACDHMG)
	{
		lock (IBBDOCOKKAJ)
		{
			EHOEFKDIMGG eHOEFKDIMGG = new EHOEFKDIMGG();
			eHOEFKDIMGG.LPGHBBNLIFA(EKKHGACDHMG);
			IBBDOCOKKAJ.Enqueue(eHOEFKDIMGG);
			DGFIOGLOHNP.Set();
		}
	}

	private void GAPOBKFFBGF()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void IMPKHLNDLBK()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void ECMONBGEHAG(Action<FPKJNKJODNN> EKKHGACDHMG)
	{
		INGHGKPFNOM iNGHGKPFNOM = null;
		lock (IBBDOCOKKAJ)
		{
			iNGHGKPFNOM = new INGHGKPFNOM();
			iNGHGKPFNOM.LPGHBBNLIFA(EKKHGACDHMG);
			IBBDOCOKKAJ.Enqueue(iNGHGKPFNOM);
			DGFIOGLOHNP.Set();
		}
		KHBJLJGHKLG.Add(iNGHGKPFNOM);
		iNGHGKPFNOM.KOKDAPHLDLA();
		KHBJLJGHKLG.Remove(iNGHGKPFNOM);
	}

	public void NMMPIBKFIDE(NBCOP OBAIPGKGPAH)
	{
		lock (IBBDOCOKKAJ)
		{
			CLJFCJAHLHD cLJFCJAHLHD = new CLJFCJAHLHD();
			cLJFCJAHLHD.LPGHBBNLIFA(OBAIPGKGPAH);
			IBBDOCOKKAJ.Enqueue(cLJFCJAHLHD);
			DGFIOGLOHNP.Set();
		}
	}

	private void NIAONJIKEIG()
	{
		try
		{
			while (!GMDHNPCGMBN)
			{
				try
				{
					Update();
				}
				finally
				{
				}
				if (EMKIJNCLLGA() && !GMDHNPCGMBN)
				{
					DGFIOGLOHNP.WaitOne();
				}
			}
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"-----------From {EJFALPDDMKI}Thread-----------{Environment.NewLine}{ex}");
			DLGDOCBLKLA?.Invoke(ex);
			LMIBGMDDFKD?.Invoke();
		}
		finally
		{
			if (KHBJLJGHKLG != null)
			{
				INGHGKPFNOM[] array = KHBJLJGHKLG.ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].DGFCIHCNDKP(IBCOJLMIPBO);
				}
			}
		}
		OHKNLJFJONJ.DNAAGHEEKLI(HLBKALJMJDD, null);
		KGFFBEBGIGJ.GCOIBHGFMOC();
	}

	public void DJGEAPEIENO(NBCOP OBAIPGKGPAH)
	{
		lock (NPAMLNFKPPJ)
		{
			CLJFCJAHLHD cLJFCJAHLHD = new CLJFCJAHLHD();
			cLJFCJAHLHD.LPGHBBNLIFA(OBAIPGKGPAH);
			NPAMLNFKPPJ.Enqueue(cLJFCJAHLHD);
			DGFIOGLOHNP.Set();
		}
	}

	public void GCOIBHGFMOC()
	{
		BDJFGGLBAGJ();
		BLPDDCJLJIN.Clear();
		IBBDOCOKKAJ.Clear();
		HDLLEENHECA = null;
		KHBJLJGHKLG = null;
		DLGDOCBLKLA = null;
		GAPOBKFFBGF();
	}

	public void BDJFGGLBAGJ()
	{
		GMDHNPCGMBN = true;
		DGFIOGLOHNP.Set();
		NKPCJIMOOLG.GNFCOGGNDKE("Wait m_UpdateThread Finish");
		BehaviorTree.behaviorSourceLoader?.BattleCoreThreadStop(block: true);
		if (LODFAANHDHB != null && !MOBLKMDAJAB && LODFAANHDHB.ManagedThreadId != Thread.CurrentThread.ManagedThreadId)
		{
			LODFAANHDHB.Join();
		}
		BehaviorTree.behaviorSourceLoader?.BattleCoreThreadStop(block: false);
		NKPCJIMOOLG.GNFCOGGNDKE("m_UpdateThread Finished");
		LODFAANHDHB = null;
	}
}
