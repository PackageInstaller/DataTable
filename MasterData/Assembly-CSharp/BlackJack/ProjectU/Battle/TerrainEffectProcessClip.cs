using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class TerrainEffectProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessTerrainEffect actionProcessTerrainEffect))
		{
			End();
			return;
		}
		if (actionProcessTerrainEffect.m_effectInstance == 0)
		{
			Debug.LogError("[Error] TerrainEffectType Is Not Configue InstanceId，Init Fail! EffectId: " + actionProcessTerrainEffect.m_effectId);
			End();
			return;
		}
		if (actionProcessTerrainEffect.m_effectId == 0)
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(actionProcessTerrainEffect.m_effectInstance);
		}
		else if (actionProcessTerrainEffect.m_effectId > 0)
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(actionProcessTerrainEffect.m_effectInstance);
			PlayTerrainEffects(actionProcessTerrainEffect, actionProcessTerrainEffect.m_locations, actionProcessTerrainEffect.m_directLocations);
		}
		else
		{
			Debug.LogError("TerrainEffectBehavior need EffectId!");
		}
		if (actionProcessTerrainEffect.m_delayEndTime > float.Epsilon)
		{
			DelayEnd(actionProcessTerrainEffect.m_delayEndTime);
		}
		else
		{
			End();
		}
	}

	private void PlayTerrainEffects(ActionProcessTerrainEffect _1, List<GridPosition> _1, List<GridPosition> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		Transform transform = Singleton<BattleSceneManager>.Instance.SceneEffectRoot.transform;
		int num = 0;
		foreach (GridPosition item in _1)
		{
			GridPosition valueSafely = _1.GetValueSafely(num, GridPosition.Zero);
			Grid2D grid2D = item._0024yH();
			Vector3 physicsPosition = SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(grid2D));
			bool flag = valueSafely.X != 0 || valueSafely.Y != 0;
			long num2 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxId = _1.m_effectId,
				Offset = physicsPosition,
				MapType = MapType.E_MAIN,
				Parent = transform,
				EffectInstanceId = _1.m_effectInstance,
				OnlyLoop = isInstant,
				IsLockRotation = flag
			});
			if (flag)
			{
				LocalRotation(num2, valueSafely);
			}
			num++;
		}
	}

	private void LocalRotation(long _1, GridPosition _1)
	{
		Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(_1);
		if (!(effect == null))
		{
			LockRotation component = effect.GetComponent<LockRotation>();
			if (!(component == null))
			{
				component.rotation = Quaternion.LookRotation((SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1._0024yH())) - effect.localPosition).normalized);
			}
		}
	}
}
