using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class TViewEntityExtension
{
	public static void FilterAcceptableQuests(this TViewEntity entity, List<int> results)
	{
		IReadOnlyList<int> offeredQuests = entity.offeredQuests;
		if (offeredQuests == null)
		{
			return;
		}
		foreach (int item in offeredQuests)
		{
			if (Singleton<QuestModule>.Instance.IsAcceptable(item, entity))
			{
				results.Add(item);
			}
		}
	}

	public static bool IsOfferingQuest(this TViewEntity entity)
	{
		List<int> list = ListPool<int>.Get();
		entity.FilterAcceptableQuests(list);
		bool result = list.Count > 0;
		ListPool<int>.Put(list);
		return result;
	}

	public static bool IsEntityInSight(this TViewEntity entity, TViewEntity target, bool defaultIn)
	{
		if (entity == null || target == null)
		{
			LogGame.LogError("参数非法，实体或目标为空。");
			return false;
		}
		if (entity.cfgEntity == null)
		{
			return true;
		}
		if (defaultIn && entity.viewRange == 0 && entity.viewAngle == 0)
		{
			return true;
		}
		if (entity.viewRange == 0 || entity.viewAngle == 0)
		{
			return false;
		}
		float num = GameMathUtil.LogicValue2Float(150f);
		Vector3 unityPosOfData = entity.unityPosOfData;
		Vector3 unityPosOfData2 = target.unityPosOfData;
		if (Math.Abs(unityPosOfData2.y - unityPosOfData.y) > num)
		{
			return false;
		}
		if ((unityPosOfData2 - unityPosOfData).sqrMagnitude < (float)(entity.viewRange * entity.viewRange))
		{
			float num2 = Vector3.Dot((unityPosOfData2 - unityPosOfData).normalized, entity.unityRotationOfData * Vector3.forward);
			if (LgMathUtil.FastCos(entity.viewAngle / 2, out var cosValue))
			{
				if (num2 >= cosValue)
				{
					return true;
				}
			}
			else
			{
				LogicLog.LogFatal($"关卡配置的实体视野范围：viewAngle非法: {entity.viewAngle}");
			}
		}
		return false;
	}
}
