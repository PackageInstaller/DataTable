using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public static class MultipleHpInfoHandlerUtility
{
	public static void SetMultipleHpInfo(this AliveData aliveData, AttrInfo attrInfo, List<int> hpIndex)
	{
		if (aliveData is IMultipleHpInfoHandlerOwner multipleHpInfoHandlerOwner)
		{
			multipleHpInfoHandlerOwner.MultipleHpInfoHandler.SetMultipleHpInfo(attrInfo, hpIndex);
		}
	}

	public static AttrInfo GetMultipleHpByHpIndex(this AliveData aliveData, int hpIndex)
	{
		if (aliveData is IMultipleHpInfoHandlerOwner multipleHpInfoHandlerOwner)
		{
			return multipleHpInfoHandlerOwner.MultipleHpInfoHandler.GetMultipleHpByHpIndex(hpIndex);
		}
		return default;
	}

	public static float GetRemainingPhaseTotalHp(this AliveData aliveData, int hpIndex)
	{
		if (aliveData is IMultipleHpInfoHandlerOwner multipleHpInfoHandlerOwner)
		{
			return multipleHpInfoHandlerOwner.MultipleHpInfoHandler.GetRemainingPhaseTotalHp(hpIndex);
		}
		return 0f;
	}

	public static void OnHpIndexChange(this AliveData aliveData, int hpIndex)
	{
		if (aliveData is IMultipleHpInfoHandlerOwner multipleHpInfoHandlerOwner)
		{
			multipleHpInfoHandlerOwner.MultipleHpInfoHandler.OnHpIndexChange(aliveData.aliveProperty, hpIndex, aliveData.entityId);
		}
	}

	public static void CheckMultipleHpByServerData(this AliveData aliveData, ObjBattlePhaseInfo _battlePhaseInfo)
	{
		if (aliveData is IMultipleHpInfoHandlerOwner multipleHpInfoHandlerOwner)
		{
			multipleHpInfoHandlerOwner.MultipleHpInfoHandler.OnHpIndexChange(aliveData.aliveProperty, (int)_battlePhaseInfo.phase, aliveData.entityId, _battlePhaseInfo);
		}
	}

	public static float GetTotalHp(this AliveData aliveData)
	{
		return aliveData.GetRemainingPhaseTotalHp(aliveData.aliveProperty.hpIndex) + aliveData.aliveProperty.LocalHp;
	}

	public static float GetTotalMaxHp(this AliveData aliveData)
	{
		if (aliveData is IMultipleHpInfoHandlerOwner multipleHpInfoHandlerOwner)
		{
			return multipleHpInfoHandlerOwner.MultipleHpInfoHandler.GetOtherPhaseTotalHp(aliveData.aliveProperty.hpIndex) + aliveData.aliveProperty.maxHp;
		}
		return aliveData.aliveProperty.maxHp;
	}
}
