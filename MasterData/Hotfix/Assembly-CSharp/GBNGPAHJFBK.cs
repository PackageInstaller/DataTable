using Framework.Model;
using LogEngine;
using UnityEngine;

public sealed class GBNGPAHJFBK : KAPHADNMBFM
{
	private ModelLgpBehaviour OIMDPOLPCFK;

	public bool NKILJLHMNNJ(PIMILFHPNJI KGMKPMJLHDC, out Transform DBJOIDADKOE)
	{
		if (null == OIMDPOLPCFK || OIMDPOLPCFK.Lgps == null)
		{
			DBJOIDADKOE = NMMOCLDOLIG.LLJMDMEOLKJ.transform;
			return false;
		}
		Lgp[] lgps = OIMDPOLPCFK.Lgps;
		foreach (Lgp lgp in lgps)
		{
			if (lgp != null && lgp.LgpType == KGMKPMJLHDC)
			{
				if (lgp.LgpObject == null)
				{
					ICGIBJMKKJL.HCACLDKOOCC("TryGetModelLgp ObjectName = {0}  point =  {1} transform == null ", NMMOCLDOLIG.MOLMKCBPIAH, KGMKPMJLHDC);
					DBJOIDADKOE = NMMOCLDOLIG.LLJMDMEOLKJ.transform;
					return false;
				}
				DBJOIDADKOE = lgp.LgpObject.transform;
				return true;
			}
		}
		LoggerHelper.Error($"TryGetModelLgp ObjectName = {NMMOCLDOLIG.MOLMKCBPIAH} 无法找到节点 point =  {KGMKPMJLHDC} ");
		DBJOIDADKOE = NMMOCLDOLIG.LLJMDMEOLKJ.transform;
		return false;
	}

	protected override void FHCEJPHMDIK()
	{
		OIMDPOLPCFK = null;
	}

	public GBNGPAHJFBK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public Transform CNDPIFFCNLD(PIMILFHPNJI KGMKPMJLHDC)
	{
		Transform DBJOIDADKOE = null;
		NKILJLHMNNJ(KGMKPMJLHDC, out DBJOIDADKOE);
		return DBJOIDADKOE;
	}

	protected override bool ENJOHBDDLGM()
	{
		ModelLgpBehaviour modelLgpBehaviour = NMMOCLDOLIG.HFDJAMHIMAA<ModelLgpBehaviour>(GFAMPEJGMOO: true);
		if (modelLgpBehaviour == null)
		{
			return false;
		}
		OIMDPOLPCFK = modelLgpBehaviour;
		return true;
	}
}
