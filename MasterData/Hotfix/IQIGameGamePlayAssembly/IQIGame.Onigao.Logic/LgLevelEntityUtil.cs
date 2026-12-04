using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public static class LgLevelEntityUtil
{
	private static HashSet<int> _tempEntityTagOrMcids = new HashSet<int>();

	public static bool IsTag(int sign)
	{
		return sign <= 65535;
	}

	public static LevelHeroEntity GetClosestHero(LevelEntity entity)
	{
		float num = 2.1474836E+09f;
		LevelHeroEntity result = null;
		foreach (LevelPlayer player in entity.region.players)
		{
			float sqrMagnitude = (player.entity.position - entity.position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = player.entity;
			}
		}
		return result;
	}

	public static LevelHeroEntity GetHeroInSight(LevelEntity entity, bool excludeOccupied)
	{
		LevelHeroEntity result = null;
		foreach (LevelPlayer player in entity.region.players)
		{
			if (!player.isUndetectable && (!excludeOccupied || !player.entity.isOccupied) && entity.IsEntityInSight(player.entity))
			{
				result = player.entity;
				break;
			}
		}
		return result;
	}

	public static bool XYCenterRectContains(Vector3Logic targetPos, Vector3Logic rectEntityPos, RectInt rect)
	{
		int errorCode;
		return XYCenterRectContains(targetPos, rectEntityPos, rect, out errorCode);
	}

	public static bool XYCenterRectContains(Vector3Logic targetPos, Vector3Logic rectEntityPos, RectInt rect, out int errorCode)
	{
		float num = (int)rectEntityPos.y;
		float y = targetPos.y;
		if (Math.Abs(num - y) > 100f)
		{
			errorCode = 1;
			return false;
		}
		bool flag = CalcWorldStandardRect(rectEntityPos.x, rectEntityPos.z, rect).Contains((int)targetPos.x, (int)targetPos.z);
		errorCode = ((!flag) ? 2 : 0);
		return flag;
	}

	public static Vector3Logic GetNearestPosFromXYCenterRect(Vector3Logic targetPos, Vector3Logic rectEntityPos, RectInt rect)
	{
		Vector3Logic result = targetPos;
		RectInt rectInt = CalcWorldStandardRect(rectEntityPos.x, rectEntityPos.z, rect);
		if (!rectInt.Contains((int)targetPos.x, (int)targetPos.z))
		{
			float x = Math.Max(rectInt.X, Math.Min(targetPos.x, rectInt.X + rectInt.Width));
			float z = Math.Max(rectInt.Y, Math.Min(targetPos.z, rectInt.Y + rectInt.Height));
			result = new Vector3Logic(x, 0f, z);
		}
		result.y = rectEntityPos.y;
		return result;
	}

	private static RectInt CalcWorldStandardRect(float worldXOffset, float worldYOffset, RectInt rect)
	{
		return new RectInt((int)(worldXOffset + (float)rect.X - (float)rect.Width * 0.5f), (int)(worldYOffset + (float)rect.Y - (float)rect.Height * 0.5f), rect.Width, rect.Height);
	}

	public static bool GetEntitiesByDynCfgKeys(LevelRegion region, LevelEntity triggerEntity, IReadOnlyList<DynCfgKey> dynKeys, List<LevelEntity> entities, bool includeHide = false)
	{
		if (dynKeys == null || dynKeys.Count == 0)
		{
			return false;
		}
		if (entities == null)
		{
			LogicLog.LogError("参数entities不能为空.");
			return false;
		}
		foreach (DynCfgKey dynKey in dynKeys)
		{
			if (!dynKey.TryGetValue(triggerEntity, out var actualValue))
			{
				LogicLog.LogError($"通过动态参数获取实时参数失败，可能实体[{triggerEntity?.entityConfig.id}]上找不到对应的key：" + dynKey.dynamicKey);
			}
			else
			{
				_tempEntityTagOrMcids.Add(actualValue);
			}
		}
		foreach (int tempEntityTagOrMcid in _tempEntityTagOrMcids)
		{
			if (tempEntityTagOrMcid == 0)
			{
				if (triggerEntity != null)
				{
					entities.Add(triggerEntity);
				}
				continue;
			}
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			region.GetEntitiesByTagOrMcid(tempEntityTagOrMcid, list, includeHide);
			if (list.Count == 0)
			{
				LogicLog.LogError($"根据动态参数获取到的实体  Level = {region.level?.cfgLevel?.Id}, Region = {region.CfgRegionInstance?.Id}, tagOrMcid：{tempEntityTagOrMcid} 没有找到匹配的实体.");
			}
			else
			{
				foreach (LevelEntity item in list)
				{
					entities.Add(item);
				}
			}
			ListPool<LevelEntity>.Put(list);
		}
		_tempEntityTagOrMcids.Clear();
		return entities.Count > 0;
	}

	public static bool GetTeleportPos(LevelEntity portal, out Vector3Logic position)
	{
		position = portal.position;
		return true;
	}

	public static bool CheckEntityShow(LevelPlayer player, LevelEntity entity)
	{
		if (entity.entityConfig.paramMap == null || !entity.entityConfig.paramMap.TryGetValue(EntityDynamicParamType.ShowCondition, out var value))
		{
			return true;
		}
		foreach (EntityShowConditionData showCondition in ((EntityParamShowCondition)value).showConditions)
		{
			int questCid = showCondition.questCid;
			EntityShowCondQuestState questState = showCondition.questState;
			QuestStatusAll questStatus = player.logicPlayer.GetQuestStatus(questCid);
			if ((questStatus == QuestStatusAll.Accepted && questState == EntityShowCondQuestState.Accepted) || (questStatus == QuestStatusAll.NotYetAccepted && questState == EntityShowCondQuestState.NotAcceptYet) || (questStatus == QuestStatusAll.GivenUp && questState == EntityShowCondQuestState.GivenUp) || (questStatus == QuestStatusAll.Committed && questState == EntityShowCondQuestState.Committed))
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedSaveFollowRelation(LevelEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (entity.isNonpersistent)
		{
			return false;
		}
		return true;
	}
}
