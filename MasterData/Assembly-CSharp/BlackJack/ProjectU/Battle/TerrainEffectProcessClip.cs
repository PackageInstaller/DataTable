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

	private void PlayTerrainEffects(ActionProcessTerrainEffect p1, List<GridPosition> p2, List<GridPosition> p3)
	{
		if (p2 == null || p2.Count == 0)
		{
			return;
		}
		Transform transform = Singleton<BattleSceneManager>.Instance.SceneEffectRoot.transform;
		int num = 0;
		foreach (GridPosition item in p2)
		{
			GridPosition valueSafely = p3.GetValueSafely(num, GridPosition.Zero);
			Grid2D p4 = item._0024YH();
			Vector3 physicsPosition = SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p4));
			bool flag = valueSafely.X != 0 || valueSafely.Y != 0;
			long p5 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxId = p1.m_effectId,
				Offset = physicsPosition,
				MapType = MapType.E_MAIN,
				Parent = transform,
				EffectInstanceId = p1.m_effectInstance,
				OnlyLoop = isInstant,
				IsLockRotation = flag
			});
			if (flag)
			{
				LocalRotation(p5, valueSafely);
			}
			num++;
		}
	}

	private void LocalRotation(long p1, GridPosition p2)
	{
		Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(p1);
		if (!(effect == null))
		{
			LockRotation component = effect.GetComponent<LockRotation>();
			if (!(component == null))
			{
				component.rotation = Quaternion.LookRotation((SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2._0024YH())) - effect.localPosition).normalized);
			}
		}
	}
}
