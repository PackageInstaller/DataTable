using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceCollectContext
{
	public int ActorId;

	public BattleResourceCollectContext(int p1)
	{
		ActorId = p1;
	}

	public void AddDramaBehavior(BattleResourcePlan p1, ConfigDataDramaBehavior p2, string p3)
	{
		if (p1 != null && p2 != null)
		{
			p1.Add<GameObject>(p2.Path, BattleResourcePriority.Blocking, p3 + ".Path");
			for (int i = 0; i < p2.CastEffect.Count; i++)
			{
				AddCharacterEffect(p1, p2.CastEffect.get_Item(i), BattleResourcePriority.Optional, p3 + ".CastEffect");
			}
			for (int j = 0; j < p2.OnHitEffect.Count; j++)
			{
				AddCharacterEffect(p1, p2.OnHitEffect.get_Item(j), BattleResourcePriority.Optional, p3 + ".OnHitEffect");
			}
			for (int k = 0; k < p2.FlyObjetId.Count; k++)
			{
				AddProjectile(p1, p2.FlyObjetId.get_Item(k), BattleResourcePriority.Blocking, p3 + ".FlyObject");
			}
		}
	}

	public void AddCharacterEffectPath(BattleResourcePlan p1, string p2, BattleResourcePriority p3, string p4)
	{
		if (p1 != null && !string.IsNullOrEmpty(p2))
		{
			string battleEffectSkinPath = CommonUtility.GetBattleEffectSkinPath((BattleSceneActorManager.Instance == null) ? null : BattleSceneActorManager.Instance.GetSceneActor(ActorId), p2);
			p1.Add<GameObject>(battleEffectSkinPath, p3, p4);
		}
	}

	public void AddCharacterEffect(BattleResourcePlan p1, int p2, BattleResourcePriority p3, string p4)
	{
		if (p1 != null && p2 > 0)
		{
			ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p2);
			if (configDataCharacterEffectInfo != null)
			{
				AddCharacterEffectPath(p1, configDataCharacterEffectInfo.ResPath, p3, p4 + ":" + p2);
			}
		}
	}

	public void AddAttachBuf(BattleResourcePlan p1, ActionProcessAttachBuf p2, string p3)
	{
		if (p1 == null || p2 == null || p2.m_bufId <= 0)
		{
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2.m_bufId);
		if (configDataActorBufInfo != null)
		{
			AddCharacterEffect(p1, configDataActorBufInfo.AddEffect, BattleResourcePriority.Blocking, p3 + ".AddEffect");
			if (configDataActorBufInfo.LoopEffect > 0)
			{
				AddCharacterEffect(p1, configDataActorBufInfo.LoopEffect, BattleResourcePriority.Blocking, p3 + ".LoopEffect");
			}
			else if (configDataActorBufInfo.LevelLoopEffectList.Count > 0 && p2.m_bufLevel > 0)
			{
				int p4 = p2.m_bufLevel - 1;
				int valueSafelyByLast = configDataActorBufInfo.LevelLoopEffectList.GetValueSafelyByLast(p4, 0);
				AddCharacterEffect(p1, valueSafelyByLast, BattleResourcePriority.Blocking, p3 + ".LevelLoopEffect");
			}
		}
	}

	public void AddTimeline(BattleResourcePlan p1, int p2, string p3)
	{
		if (p1 != null && p2 > 0)
		{
			ConfigDataTimeLineInfo configDataTimeLineInfo = ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(p2);
			if (configDataTimeLineInfo != null)
			{
				p1.Add<GameObject>(configDataTimeLineInfo.ResPath, BattleResourcePriority.Blocking, p3 + ":" + p2);
			}
		}
	}

	public void AddProjectile(BattleResourcePlan p1, int p2, BattleResourcePriority p3, string p4)
	{
		AddProjectileInternal(p1, p2, p3, p4, p5: true);
	}

	private void AddProjectileInternal(BattleResourcePlan p1, int p2, BattleResourcePriority p3, string p4, bool p5)
	{
		if (p1 == null || p2 <= 0)
		{
			return;
		}
		ConfigDataFlyObjetInfo configDataFlyObjetInfo = ConfigDataLoader.Instance.GetConfigDataFlyObjetInfo(p2);
		if (configDataFlyObjetInfo != null)
		{
			AddCharacterEffect(p1, configDataFlyObjetInfo.FlyObjetEffect, p3, p4 + ":" + p2);
			if (p5 && configDataFlyObjetInfo.ReplaceFlyId > 0 && configDataFlyObjetInfo.ReplaceFlyId != p2)
			{
				AddProjectileInternal(p1, configDataFlyObjetInfo.ReplaceFlyId, p3, p4 + ".Replacement", p5: false);
			}
		}
	}
}
