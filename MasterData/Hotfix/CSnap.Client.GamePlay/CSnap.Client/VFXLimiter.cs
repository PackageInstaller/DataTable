using System.Collections.Generic;
using CSnap.Core;
using CSnap.Performance;
using CustomGamePlay;
using Entitas;
using cfg.GamePlay;

namespace CSnap.Client;

public class VFXLimiter
{
	private int _vfxLimitTotalNum;

	private readonly Dictionary<int, int> _queryVfxLimit = new Dictionary<int, int>();

	public void SetVFXLimit(int limit)
	{
		_vfxLimitTotalNum = limit;
	}

	public bool CanSpawnVFX(World world, VFXBaseSpawnParam vfxSpawnParam, int spawnedCountThisFrame, TBVFXBean tbVfxBean)
	{
		Entity entity = world.GetEntity(vfxSpawnParam.SpawnerEntityId);
		bool flag = false;
		if (entity != null)
		{
			flag = entity.IsAutonomousEntity(world);
			if (!flag && !CheckEffectTeamVisible(world, vfxSpawnParam) && !CheckVFXImportant(tbVfxBean))
			{
				return false;
			}
		}
		if (!flag && !tbVfxBean.Important)
		{
			int curVfxSpawnLimitCountInFrame = MonoSingleton<QualityManager>.Instance.CurVfxSpawnLimitCountInFrame;
			if (curVfxSpawnLimitCountInFrame > 0 && spawnedCountThisFrame >= curVfxSpawnLimitCountInFrame)
			{
				return false;
			}
		}
		return true;
	}

	public int GetEffectMaxCount(TBVFXBean tbVfxBean)
	{
		int id = tbVfxBean.Id;
		int value = 0;
		if (_queryVfxLimit.TryGetValue(id, out value))
		{
			return value;
		}
		_ = tbVfxBean.MaxCount.Count;
		_ = 4;
		if (MonoSingleton<QualityManager>.Instance.CurDeviceLevel == DeviceLevel.Garbage)
		{
			value = ((tbVfxBean.MaxCount.Count > 0) ? tbVfxBean.MaxCount.get_Item(0) : 10);
		}
		else if (MonoSingleton<QualityManager>.Instance.CurDeviceLevel == DeviceLevel.Low)
		{
			value = ((tbVfxBean.MaxCount.Count > 1) ? tbVfxBean.MaxCount.get_Item(1) : 10);
		}
		else if (MonoSingleton<QualityManager>.Instance.CurDeviceLevel == DeviceLevel.Medium)
		{
			value = ((tbVfxBean.MaxCount.Count > 2) ? tbVfxBean.MaxCount.get_Item(2) : 10);
		}
		else if (MonoSingleton<QualityManager>.Instance.CurDeviceLevel == DeviceLevel.High || MonoSingleton<QualityManager>.Instance.CurDeviceLevel == DeviceLevel.PC)
		{
			value = ((tbVfxBean.MaxCount.Count > 3) ? tbVfxBean.MaxCount.get_Item(3) : 10);
		}
		_queryVfxLimit.set_Item(id, value);
		return value;
	}

	private bool CheckVFXImportant(TBVFXBean tbVfxBean)
	{
		if (!MonoSingleton<QualityManager>.Instance.OnlySpawnImportantVFX)
		{
			return true;
		}
		return tbVfxBean.Important;
	}

	private bool CheckEffectTeamVisible(World world, VFXBaseSpawnParam spawnParam)
	{
		VFXTeamVisibleFlags curVFXTeamVisibleFlags = MonoSingleton<QualityManager>.Instance.CurVFXTeamVisibleFlags;
		curVFXTeamVisibleFlags |= VFXTeamVisibleFlags.Player;
		switch (curVFXTeamVisibleFlags)
		{
		case VFXTeamVisibleFlags.All:
			return true;
		case VFXTeamVisibleFlags.None:
			return false;
		default:
		{
			bool result = true;
			switch (VFXHelper.GetVFXSpawnerTeamFlag(world, spawnParam))
			{
			case VFXSpawnerTeamFlag.Player:
				if ((curVFXTeamVisibleFlags & VFXTeamVisibleFlags.Player) == 0)
				{
					result = false;
				}
				break;
			case VFXSpawnerTeamFlag.Teammate:
				if ((curVFXTeamVisibleFlags & VFXTeamVisibleFlags.Teammate) == 0)
				{
					result = false;
				}
				break;
			case VFXSpawnerTeamFlag.Enemy:
				if ((curVFXTeamVisibleFlags & VFXTeamVisibleFlags.Enemy) == 0)
				{
					result = false;
				}
				break;
			}
			return result;
		}
		}
	}

	public void Clear()
	{
		_queryVfxLimit.Clear();
	}
}
