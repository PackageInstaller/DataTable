using System.Collections.Generic;
using Framework.Model;
using LogEngine;
using UnityEngine;

public sealed class KKKOHFJJMHL : PHGABEONBPO
{
	private Dictionary<PIMILFHPNJI, Transform> MPMGABAJPGN;

	public bool NKILJLHMNNJ(PIMILFHPNJI KGMKPMJLHDC, out Transform DBJOIDADKOE)
	{
		if (MPMGABAJPGN == null)
		{
			DBJOIDADKOE = NMMOCLDOLIG.LLJMDMEOLKJ.transform;
			return false;
		}
		bool flag = MPMGABAJPGN.TryGetValue(KGMKPMJLHDC, out DBJOIDADKOE);
		if (!flag)
		{
			LoggerHelper.Error($"TryGetModelLgp ObjectName = {NMMOCLDOLIG.MOLMKCBPIAH} 无法找到节点 point =  {KGMKPMJLHDC} ");
			DBJOIDADKOE = NMMOCLDOLIG.LLJMDMEOLKJ.transform;
		}
		if (!DBJOIDADKOE)
		{
			ICGIBJMKKJL.HCACLDKOOCC("TryGetModelLgp ObjectName = {0}  point =  {1} transform == null ", NMMOCLDOLIG.MOLMKCBPIAH, KGMKPMJLHDC);
			DBJOIDADKOE = NMMOCLDOLIG.LLJMDMEOLKJ.transform;
			return false;
		}
		return flag;
	}

	public Transform CNDPIFFCNLD(PIMILFHPNJI KGMKPMJLHDC)
	{
		Transform DBJOIDADKOE = null;
		NKILJLHMNNJ(KGMKPMJLHDC, out DBJOIDADKOE);
		return DBJOIDADKOE;
	}

	public unsafe KKKOHFJJMHL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xFE37*/;
	}

	protected override void FHCEJPHMDIK()
	{
		MPMGABAJPGN?.Clear();
	}

	protected override bool ENJOHBDDLGM()
	{
		ModelLgpBehaviour modelLgpBehaviour = NMMOCLDOLIG.HFDJAMHIMAA<ModelLgpBehaviour>(GFAMPEJGMOO: true);
		if (modelLgpBehaviour == null)
		{
			return false;
		}
		if (MPMGABAJPGN == null)
		{
			MPMGABAJPGN = new Dictionary<PIMILFHPNJI, Transform>(5);
		}
		MPMGABAJPGN.Clear();
		for (int i = 0; i < modelLgpBehaviour.Lgps.Length; i++)
		{
			Lgp lgp = modelLgpBehaviour.Lgps[i];
			if (!MPMGABAJPGN.ContainsKey(lgp.LgpType))
			{
				if (lgp.LgpObject == null)
				{
					Debug.LogError($"model:{NMMOCLDOLIG.MOLMKCBPIAH}的逻辑节点为空，type：{lgp.LgpType}");
				}
				else
				{
					MPMGABAJPGN.Add(lgp.LgpType, lgp.LgpObject.transform);
				}
			}
		}
		return true;
	}
}
