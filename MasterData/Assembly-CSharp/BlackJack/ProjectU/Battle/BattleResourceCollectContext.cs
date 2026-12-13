using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceCollectContext
{
	public int ActorId;

	public BattleResourceCollectContext(int _1)
	{
		ActorId = _1;
	}

	public void AddDramaBehavior(BattleResourcePlan _1, ConfigDataDramaBehavior _1, string _1)
	{
		if (_1 != null && _1 != null)
		{
			_1.Add<GameObject>(_1.Path, BattleResourcePriority.Blocking, _1 + ".Path");
			for (int i = 0; i < _1.CastEffect.Count; i++)
			{
				AddCharacterEffect(_1, _1.CastEffect.get_Item(i), BattleResourcePriority.Optional, _1 + ".CastEffect");
			}
			for (int j = 0; j < _1.OnHitEffect.Count; j++)
			{
				AddCharacterEffect(_1, _1.OnHitEffect.get_Item(j), BattleResourcePriority.Optional, _1 + ".OnHitEffect");
			}
			for (int k = 0; k < _1.FlyObjetId.Count; k++)
			{
				AddProjectile(_1, _1.FlyObjetId.get_Item(k), BattleResourcePriority.Blocking, _1 + ".FlyObject");
			}
		}
	}

	public void AddCharacterEffectPath(BattleResourcePlan _1, string _1, BattleResourcePriority _1, string _1)
	{
		if (_1 != null && !string.IsNullOrEmpty(_1))
		{
			string battleEffectSkinPath = CommonUtility.GetBattleEffectSkinPath((BattleSceneActorManager.Instance == null) ? null : BattleSceneActorManager.Instance.GetSceneActor(ActorId), _1);
			_1.Add<GameObject>(battleEffectSkinPath, _1, _1);
		}
	}

	public void AddCharacterEffect(BattleResourcePlan _1, int _1, BattleResourcePriority _1, string _1)
	{
		if (_1 != null && _1 > 0)
		{
			ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
			if (configDataCharacterEffectInfo != null)
			{
				AddCharacterEffectPath(_1, configDataCharacterEffectInfo.ResPath, _1, _1 + ":" + _1);
			}
		}
	}

	public void AddAttachBuf(BattleResourcePlan _1, ActionProcessAttachBuf _1, string _1)
	{
		if (_1 == null || _1 == null || _1.m_bufId <= 0)
		{
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.m_bufId);
		if (configDataActorBufInfo != null)
		{
			AddCharacterEffect(_1, configDataActorBufInfo.AddEffect, BattleResourcePriority.Blocking, _1 + ".AddEffect");
			if (configDataActorBufInfo.LoopEffect > 0)
			{
				AddCharacterEffect(_1, configDataActorBufInfo.LoopEffect, BattleResourcePriority.Blocking, _1 + ".LoopEffect");
			}
			else if (configDataActorBufInfo.LevelLoopEffectList.Count > 0 && _1.m_bufLevel > 0)
			{
				int num = _1.m_bufLevel - 1;
				int valueSafelyByLast = configDataActorBufInfo.LevelLoopEffectList.GetValueSafelyByLast(num, 0);
				AddCharacterEffect(_1, valueSafelyByLast, BattleResourcePriority.Blocking, _1 + ".LevelLoopEffect");
			}
		}
	}

	public void AddTimeline(BattleResourcePlan _1, int _1, string _1)
	{
		if (_1 != null && _1 > 0)
		{
			ConfigDataTimeLineInfo configDataTimeLineInfo = ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(_1);
			if (configDataTimeLineInfo != null)
			{
				_1.Add<GameObject>(configDataTimeLineInfo.ResPath, BattleResourcePriority.Blocking, _1 + ":" + _1);
			}
		}
	}

	public void AddProjectile(BattleResourcePlan _1, int _1, BattleResourcePriority _1, string _1)
	{
		AddProjectileInternal(_1, _1, _1, _1, _1: true);
	}

	private void AddProjectileInternal(BattleResourcePlan _1, int _1, BattleResourcePriority _1, string _1, bool _1)
	{
		if (_1 == null || _1 <= 0)
		{
			return;
		}
		ConfigDataFlyObjetInfo configDataFlyObjetInfo = ConfigDataLoader.Instance.GetConfigDataFlyObjetInfo(_1);
		if (configDataFlyObjetInfo != null)
		{
			AddCharacterEffect(_1, configDataFlyObjetInfo.FlyObjetEffect, _1, _1 + ":" + _1);
			if (_1 && configDataFlyObjetInfo.ReplaceFlyId > 0 && configDataFlyObjetInfo.ReplaceFlyId != _1)
			{
				AddProjectileInternal(_1, configDataFlyObjetInfo.ReplaceFlyId, _1, _1 + ".Replacement", _1: false);
			}
		}
	}
}
