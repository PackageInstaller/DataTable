using System.Collections.Generic;
using LogEngine;

public sealed class DDNJKCJGEKB : NNMDFGDHBIO
{
	private readonly Dictionary<PKCCHEMPLAH, BHGOCOHMJGN> CJPHDBDECDB = new Dictionary<PKCCHEMPLAH, BHGOCOHMJGN>();

	private readonly Dictionary<CHIGEONHIOF, HCBMBJIFBFN> CCFIKKHLDBD = new Dictionary<CHIGEONHIOF, HCBMBJIFBFN>();

	private ulong IBCNGGDIPOE;

	private ulong AOBGLLIOBGD()
	{
		do
		{
			IBCNGGDIPOE++;
		}
		while (IBCNGGDIPOE == 0L);
		return IBCNGGDIPOE;
	}

	public void NIJCKENBIHJ(CHIGEONHIOF AOOKDDNLFPK)
	{
		if (CCFIKKHLDBD.TryGetValue(AOOKDDNLFPK, out var value))
		{
			value.NIJCKENBIHJ();
		}
	}

	public bool NNOKNKOKACL(ALBKEPNGEFN CBFDFEGPHDG)
	{
		if (!CBFDFEGPHDG.AFFJPPPMDLD)
		{
			return false;
		}
		foreach (HCBMBJIFBFN value in CCFIKKHLDBD.Values)
		{
			if (value.FLKHFKCODLD(CBFDFEGPHDG))
			{
				return true;
			}
		}
		return false;
	}

	public bool GCKEKIHDCJN(PKCCHEMPLAH PAPJDGEPNMB)
	{
		foreach (HCBMBJIFBFN value in CCFIKKHLDBD.Values)
		{
			if (value.IFJABGMAMOB(PAPJDGEPNMB))
			{
				return true;
			}
		}
		return false;
	}

	private void KGMHJINBNED()
	{
		foreach (HCBMBJIFBFN value in CCFIKKHLDBD.Values)
		{
			value.NIJCKENBIHJ();
		}
	}

	private void OMJCDJKIMCB()
	{
		HBADCEFODGB(new ADCLHHGOPFH());
	}

	public override void HFDIIEGCJFF()
	{
		KGMHJINBNED();
		CJPHDBDECDB.Clear();
		CCFIKKHLDBD.Clear();
		IBCNGGDIPOE = 0uL;
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		foreach (HCBMBJIFBFN value in CCFIKKHLDBD.Values)
		{
			value.Update(PHLIBECGKMO);
		}
	}

	private void HBADCEFODGB(BHGOCOHMJGN MMPPIFAFIOM)
	{
		if (MMPPIFAFIOM != null)
		{
			if (CJPHDBDECDB.ContainsKey(MMPPIFAFIOM.NLCEOGLCJCH))
			{
				LoggerHelper.Error($"[DarKovPerform] 重复注册表演类型, type={MMPPIFAFIOM.NLCEOGLCJCH}");
			}
			else
			{
				CJPHDBDECDB.Add(MMPPIFAFIOM.NLCEOGLCJCH, MMPPIFAFIOM);
			}
		}
	}

	public bool JNKMEMGLAID(PKCCHEMPLAH PAPJDGEPNMB, MGBKGPIMDIC OIPNMIIEPGM, out ALBKEPNGEFN CBFDFEGPHDG, int OFEAMDIDEMG = 0, string MGADGCMGHBL = null)
	{
		CBFDFEGPHDG = default;
		if (OIPNMIIEPGM == null)
		{
			LoggerHelper.Error($"[DarKovPerform] 表演参数为空, type={PAPJDGEPNMB}");
			return false;
		}
		if (!CJPHDBDECDB.TryGetValue(PAPJDGEPNMB, out var value))
		{
			LoggerHelper.Error($"[DarKovPerform] 未注册表演类型, type={PAPJDGEPNMB}");
			return false;
		}
		if (OIPNMIIEPGM.GetType() != value.MHKMKLNCGBB || !value.DPDOMOFBFAB(OIPNMIIEPGM))
		{
			LoggerHelper.Error($"[DarKovPerform] 参数校验失败, type={PAPJDGEPNMB}, " + "actual=" + OIPNMIIEPGM.GetType().Name + ", expected=" + value.MHKMKLNCGBB.Name);
			return false;
		}
		if (!CCFIKKHLDBD.TryGetValue(value.MEEDAPJEEJI, out var value2))
		{
			LoggerHelper.Error($"[DarKovPerform] 未创建表演类别执行器, category={value.MEEDAPJEEJI}");
			return false;
		}
		ulong iCKCKMBDHJO = AOBGLLIOBGD();
		PJAOEEIIFAL fAMFIJKJMEL = new PJAOEEIIFAL(iCKCKMBDHJO, PAPJDGEPNMB, OFEAMDIDEMG, MGADGCMGHBL, OIPNMIIEPGM);
		if (!value2.KGCAKNEOCGF(fAMFIJKJMEL, value))
		{
			return false;
		}
		CBFDFEGPHDG = new ALBKEPNGEFN(iCKCKMBDHJO, PAPJDGEPNMB);
		return true;
	}

	public override void DMACILDKJIL()
	{
	}

	public override void BIAFEHHDHEF()
	{
		KGMHJINBNED();
		CJPHDBDECDB.Clear();
		CCFIKKHLDBD.Clear();
		IBCNGGDIPOE = 0uL;
		CCFIKKHLDBD.Add(CHIGEONHIOF.CharacterAction, new HCBMBJIFBFN(CHIGEONHIOF.CharacterAction));
		CCFIKKHLDBD.Add(CHIGEONHIOF.WorldEffect, new HCBMBJIFBFN(CHIGEONHIOF.WorldEffect));
		OMJCDJKIMCB();
	}
}
