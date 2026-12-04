using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class DynLevelRegion
{
	public BetterList<int, DynLevelHeroEntity> dynHeroEntitys { get; protected set; } = new BetterList<int, DynLevelHeroEntity>();

	public BetterList<int, DynLevelEntity> dynLevelEntitys { get; protected set; } = new BetterList<int, DynLevelEntity>();

	public int cid { get; private set; }

	public int customBgmCid { get; private set; }

	public LevelRegionPackConfig packConfig { get; protected set; }

	public Dictionary<int, int> customWeathers { get; private set; }

	public List<int> effectCids { get; private set; }

	public CfgScene customCfgScene { get; private set; }

	protected DynLevelRegion(LevelRegionPOD pod, LevelRegionPackConfig packConfig)
	{
		cid = packConfig.cfgRegionInstance.Id;
		this.packConfig = packConfig;
		customBgmCid = pod.customBgmCid;
		customWeathers = pod.customWeathers;
		effectCids = pod.effectCids;
		customCfgScene = ((pod.customSceneId == 0) ? null : TableCenter.scene.Get(pod.customSceneId));
	}

	protected virtual void CreateDynEntitysByPOD(List<LevelEntityPOD> Entities)
	{
		dynHeroEntitys.Clear();
		dynLevelEntitys.Clear();
		LevelPlayUtil.GetRegionPackConfig();
		foreach (LevelEntityPOD Entity in Entities)
		{
			if (Entity.IsHero())
			{
				DynLevelHeroEntity value = DynLevelHeroEntity.CreateByPOD(Entity);
				dynHeroEntitys.Add(Entity.id, value);
			}
			else if (!Entity.IsRemoved)
			{
				DynLevelEntity value2 = DynLevelEntity.CreateByPOD(Entity);
				dynLevelEntitys.Add(Entity.id, value2);
			}
		}
	}

	public bool RemoveDynEntity(int id, out DynLevelEntity dynLevelEntity)
	{
		if (!dynLevelEntitys.TryGetValue(id, out dynLevelEntity))
		{
			return false;
		}
		return dynLevelEntitys.Remove(id);
	}

	public bool RemoveDynEntity(int id)
	{
		return dynLevelEntitys.Remove(id);
	}

	public DynLevelHeroEntity UpdateDynHeroEntity(LevelEntityPOD pod)
	{
		if (dynHeroEntitys.TryGetValue(pod.id, out var value))
		{
			value.UpdateByPOD(pod);
			return value;
		}
		DynLevelHeroEntity dynLevelHeroEntity = DynLevelHeroEntity.CreateByPOD(pod);
		dynHeroEntitys.Add(pod.id, dynLevelHeroEntity);
		return dynLevelHeroEntity;
	}

	public DynLevelEntity UpdateDynEntity(LevelEntityPOD pod, out bool isPos2DChanged, out bool isPosYChanged)
	{
		isPos2DChanged = false;
		isPosYChanged = false;
		if (dynLevelEntitys.TryGetValue(pod.id, out var value))
		{
			float x = value.x;
			float z = value.z;
			float y = value.y;
			value.UpdateByPOD(pod);
			isPos2DChanged = Math.Abs(x - value.x) > 0.001f || Math.Abs(z - value.z) > 0.001f;
			isPosYChanged = Math.Abs(y - value.y) > 0.001f;
			return value;
		}
		LevelPlayUtil.GetRegionPackConfig();
		DynLevelEntity dynLevelEntity = DynLevelEntity.CreateByPOD(pod);
		dynLevelEntitys.Add(pod.id, dynLevelEntity);
		return dynLevelEntity;
	}

	public bool ChangeCustomBgm(int customBgmCid)
	{
		if (this.customBgmCid == customBgmCid)
		{
			return false;
		}
		this.customBgmCid = customBgmCid;
		return true;
	}

	public bool ChangeCustomScene(int sceneCid)
	{
		if (customCfgScene == null && sceneCid == 0)
		{
			return false;
		}
		if (customCfgScene != null && customCfgScene.Id == sceneCid)
		{
			return false;
		}
		customCfgScene = ((sceneCid == 0) ? null : TableCenter.scene.Get(sceneCid));
		return true;
	}

	public bool ChangeWeather(int id, int type)
	{
		if (!customWeathers.TryGetValue(id, out var value))
		{
			customWeathers.Add(id, type);
			return true;
		}
		if (value == type)
		{
			return false;
		}
		customWeathers.set_Item(id, type);
		return true;
	}

	public static DynLevelRegion CreateByPOD(LevelRegionPOD pod, LevelRegionPackConfig packConfig)
	{
		DynLevelRegion dynLevelRegion = new DynLevelRegion(pod, packConfig);
		dynLevelRegion.CreateDynEntitysByPOD(pod.entities);
		foreach (LevelEntityPOD entity in pod.entities)
		{
			PODPool<LevelEntityPOD>.Put(entity);
		}
		return dynLevelRegion;
	}
}
