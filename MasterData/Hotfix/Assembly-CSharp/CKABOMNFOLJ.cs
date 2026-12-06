using System;
using System.Threading.Tasks;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using UnityEngine;

public static class CKABOMNFOLJ
{
	public static RuntimeAnimatorController KPAMOJDAOHE(HGDAPNHKOBM CINJEKNFILK, HGMCBKNLAEM EGPCDADEGAM)
	{
		string lJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(CINJEKNFILK, EGPCDADEGAM, HMGCGPEGJNL: false, GKBBIJKAJJF: false);
		return DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public static RuntimeAnimatorController EOABALJCEFF(HGDAPNHKOBM CINJEKNFILK)
	{
		string lJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.NEHMCPEMAEC(CINJEKNFILK.EIGPALCHFJA);
		return DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public static async Task<bool> JANNMPJFNPP(BDMBBEEBBJP MLFENILPFCM, BDMBBEEBBJP CDBMBJCMPNC, BDMBBEEBBJP KONPJAKNJBI, float KFOAFEBBGMM = 10f)
	{
		try
		{
			Task<ACLOOMKNCEL.DCBHCPEOAFA.FBFDFHDMLMN> taskA = MLFENILPFCM.DIMLPEDMIBI.OLAIIDGLFLO(KFOAFEBBGMM);
			Task<ACLOOMKNCEL.DCBHCPEOAFA.FBFDFHDMLMN> taskB = CDBMBJCMPNC.DIMLPEDMIBI.OLAIIDGLFLO(KFOAFEBBGMM);
			Task<ACLOOMKNCEL.DCBHCPEOAFA.FBFDFHDMLMN> taskC = KONPJAKNJBI.DIMLPEDMIBI.OLAIIDGLFLO(KFOAFEBBGMM);
			await Task.WhenAll<ACLOOMKNCEL.DCBHCPEOAFA.FBFDFHDMLMN>(taskA, taskB, taskC);
			return taskA.Result.AFFJPPPMDLD() && taskB.Result.AFFJPPPMDLD() && taskC.Result.AFFJPPPMDLD();
		}
		catch
		{
			return false;
		}
	}

	public static BehaviorSource CDGMOJHBKAB(string LJOKKHADJFE)
	{
		string lJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.OOKJBAKFGOI(LJOKKHADJFE);
		return new BehaviorSource(DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<BehaviorSourceAsset>(lJOKKHADJFE).bytes);
	}

	public static void GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		DMAIBPDOCDD.GJAFHCNKCGF.KOPENHLFFMP<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public static T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		return DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<T>(LJOKKHADJFE);
	}

	public static RuntimeAnimatorController ONOAHMFLHME()
	{
		return DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<RuntimeAnimatorController>("Assets/ConfigPrefab/DarKov/Animator/Controller/BBody/TestPerson/B_CharacterAC2.controller");
	}

	public static bool DEAGFOOGAHP(UnityEngine.Object PDPDNNHGBML)
	{
		if (!PDPDNNHGBML)
		{
			return false;
		}
		return DMAIBPDOCDD.GJAFHCNKCGF?.DEAGFOOGAHP(PDPDNNHGBML) ?? false;
	}

	public static BehaviorSource HOKPJMCNJPG(string LJOKKHADJFE)
	{
		string lJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.PFBGFCKCJFC(LJOKKHADJFE);
		return new BehaviorSource(DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<BehaviorSourceAsset>(lJOKKHADJFE).bytes);
	}

	public static RuntimeAnimatorController MPBGHJOBIGF(HGDAPNHKOBM CINJEKNFILK, HGMCBKNLAEM EGPCDADEGAM)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/DarKov/Animator/Controller/BBody/B_CharacterAC.controller";
		return DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public static async Task<bool> JANNMPJFNPP(BDMBBEEBBJP MLFENILPFCM, BDMBBEEBBJP CDBMBJCMPNC, float KFOAFEBBGMM = 10f)
	{
		try
		{
			if (CDBMBJCMPNC == null || MLFENILPFCM == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"unitA = {MLFENILPFCM} unitB = {CDBMBJCMPNC}");
				return false;
			}
			Task<ACLOOMKNCEL.DCBHCPEOAFA.FBFDFHDMLMN> taskA = MLFENILPFCM.DIMLPEDMIBI.OLAIIDGLFLO(KFOAFEBBGMM);
			Task<ACLOOMKNCEL.DCBHCPEOAFA.FBFDFHDMLMN> taskB = CDBMBJCMPNC.DIMLPEDMIBI.OLAIIDGLFLO(KFOAFEBBGMM);
			await Task.WhenAll<ACLOOMKNCEL.DCBHCPEOAFA.FBFDFHDMLMN>(taskA, taskB);
			return taskA.Result.AFFJPPPMDLD() && taskB.Result.AFFJPPPMDLD();
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			return false;
		}
	}

	public static bool DEAGFOOGAHP(string LJOKKHADJFE)
	{
		return DMAIBPDOCDD.GJAFHCNKCGF?.DEAGFOOGAHP(LJOKKHADJFE) ?? false;
	}

	public static async Task<bool> JANNMPJFNPP(BDMBBEEBBJP MLFENILPFCM, float KFOAFEBBGMM = 10f)
	{
		return (await MLFENILPFCM.DIMLPEDMIBI.OLAIIDGLFLO(KFOAFEBBGMM)).FFLPOHGNOJL();
	}
}
