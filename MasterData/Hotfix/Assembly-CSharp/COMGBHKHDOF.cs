using System;
using CommonFrameWork;
using GF2.Message;

public class COMGBHKHDOF : global::MMAJNENNFBA<COMGBHKHDOF>
{
	public override void ClearSysData()
	{
	}

	private void JNGLCJPGHMH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ADMOHHHBPKL aDMOHHHBPKL = (ADMOHHHBPKL)DKMPBDOFJNA.PGLIFEADPLM;
		_ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		switch (aDMOHHHBPKL)
		{
		case ADMOHHHBPKL.Battle:
			Singleton<MessageSystemEx>.Instance.SendMessage(301029u, null);
			break;
		case ADMOHHHBPKL.DarkZone:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000089u, null);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case ADMOHHHBPKL.System:
			break;
		}
	}

	public bool EDBLDCFNGPP(uint GLMHFKJLMDP, uint CMIJCFHPPEM)
	{
		bool flag = false;
		foreach (FHKJJFDJPMJ item in LKPKEOCIFAI.KEIALHEMBFG.GetList())
		{
			if (item.OMPKIALFHKL == GLMHFKJLMDP && item.MFKINCAKFPI.Contains(CMIJCFHPPEM))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		foreach (IPEIBEDHNIB item2 in LKPKEOCIFAI.OJEDEIFAPPA.GetList())
		{
			FHKJJFDJPMJ dataById = LKPKEOCIFAI.KEIALHEMBFG.GetDataById(item2.BOEJKPDMCBH);
			if (dataById != null && dataById.OMPKIALFHKL == GLMHFKJLMDP && dataById.MFKINCAKFPI.Contains(CMIJCFHPPEM) && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB != null)
			{
				if (Singleton<POIKMNKBCAF>.Instance.BGOFDKPNJOC(ADMOHHHBPKL.Battle, item2.IMHEEMOMFHG))
				{
					return true;
				}
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item2.GICFPAGICGE);
				if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void AOLIBMFIGEL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301028u, JNGLCJPGHMH);
	}

	public bool NLFLBMMBIEO(uint BPADJHECBBK)
	{
		AFMDINFMKMC dataById = LKPKEOCIFAI.NLMOJHOFOGB.GetDataById(BPADJHECBBK, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		if (Singleton<PLNBFFABBEE>.Instance.MNKIFCNHMNI((int)dataById.AGHCBEEMCKG, dataById.DPDJMCJOHHP))
		{
			return true;
		}
		if (dataById.JPAKIMLEGHO == 0)
		{
			return true;
		}
		if (Singleton<POIKMNKBCAF>.Instance.BGOFDKPNJOC(ADMOHHHBPKL.DarkZone, dataById.JPAKIMLEGHO))
		{
			return true;
		}
		return false;
	}

	public override void CLOLOIGJNFF()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(301028u, JNGLCJPGHMH);
	}
}
