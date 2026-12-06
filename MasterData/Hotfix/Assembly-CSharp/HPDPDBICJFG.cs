using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class HPDPDBICJFG<T> where T : NMLFELCLBME, KKJBIFHOBME
{
	[CompilerGenerated]
	private int BNOAACMCJLJ__BackingField = -1;

	private readonly List<T> GBLGNOBFEOG = new List<T>();

	private Action<int, int> BMGLJBILAFC;

	public int PLOJGEPEHHL => GBLGNOBFEOG.Count;

	public T HKHDIBEKMFH => CLFKLDPMKCE(NELHGEPAEHC);

	public int NELHGEPAEHC
	{
		[CompilerGenerated]
		get
		{
			return BNOAACMCJLJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNOAACMCJLJ__BackingField = value;
		}
	}

	public IReadOnlyList<T> COAHHEFIFAA => GBLGNOBFEOG;

	public void MLOGMAKDOEA(int JFDBEBMJNEE)
	{
		T iEILGMKCPBD = GBLGNOBFEOG.PIDHLKAKPIE(JFDBEBMJNEE);
		BMFCNNGCNIO(iEILGMKCPBD);
	}

	public void EFODBKIKGHK(T PKLEOMAJGNO)
	{
		PKLEOMAJGNO.KFEHMMKEJLO(BMFCNNGCNIO);
		PKLEOMAJGNO.PFCMEJCNCJO(GBLGNOBFEOG.Count);
		GBLGNOBFEOG.Add(PKLEOMAJGNO);
	}

	public void FGMLKOAKNFA()
	{
		if (NELHGEPAEHC > 0)
		{
			int jFDBEBMJNEE = NELHGEPAEHC - 1;
			BMFCNNGCNIO(GBLGNOBFEOG.PIDHLKAKPIE(jFDBEBMJNEE, HKHDIBEKMFH));
		}
	}

	public void AHPFMHFMMJD()
	{
		if (NELHGEPAEHC < GBLGNOBFEOG.Count)
		{
			int jFDBEBMJNEE = NELHGEPAEHC + 1;
			BMFCNNGCNIO(GBLGNOBFEOG.PIDHLKAKPIE(jFDBEBMJNEE, HKHDIBEKMFH));
		}
	}

	public void CPJBEGADIPP()
	{
		foreach (T item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
	}

	public void LFGFNNMLBCC(Action<int, int> JJKNCOLEFOO)
	{
		BMGLJBILAFC = JJKNCOLEFOO;
	}

	public bool IEJAJAJNHJO(T PKLEOMAJGNO)
	{
		return GBLGNOBFEOG.Remove(PKLEOMAJGNO);
	}

	private void BMFCNNGCNIO(NMLFELCLBME IEILGMKCPBD)
	{
		int num = IEILGMKCPBD?.JGHOMMNALCB ?? (-1);
		if (NELHGEPAEHC != num)
		{
			T val = HKHDIBEKMFH;
			val?.NKKEJDKGIKJ(GFDABLKFBKG: false);
			IEILGMKCPBD?.NKKEJDKGIKJ(GFDABLKFBKG: true);
			NELHGEPAEHC = num;
			BMGLJBILAFC?.Invoke(val?.JGHOMMNALCB ?? (-1), num);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (T item in GBLGNOBFEOG)
		{
			item.GCOIBHGFMOC();
		}
		GBLGNOBFEOG.Clear();
		NELHGEPAEHC = -1;
		BMGLJBILAFC = null;
	}

	public T CLFKLDPMKCE(int JFDBEBMJNEE)
	{
		return GBLGNOBFEOG.PIDHLKAKPIE(JFDBEBMJNEE);
	}
}
