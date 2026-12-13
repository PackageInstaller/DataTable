using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ActorEffectProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessActorEffect actionProcessActorEffect))
		{
			End();
			return;
		}
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(actionProcessActorEffect.m_effectId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(actionProcessActorEffect.m_effectInstance);
		if (configDataCharacterEffectInfo == null)
		{
			End();
			return;
		}
		if (actionProcessActorEffect.m_battleGrid != null)
		{
			Grid2D grid2D = actionProcessActorEffect.m_battleGrid._0024DH();
			Vector3 physicsPosition = SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(grid2D));
			Transform transform = Singleton<BattleSceneManager>.Instance.SceneEffectRoot.transform;
			long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxId = actionProcessActorEffect.m_effectId,
				Offset = physicsPosition,
				MapType = MapType.E_MAIN,
				Parent = transform,
				EffectInstanceId = actionProcessActorEffect.m_effectInstance,
				OnlyLoop = isInstant
			});
			Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(num);
			Grid2D dir = actionProcessActorEffect.m_dir;
			if (Grid2D._0024bfb(dir, Grid2D.Null) || effect == null)
			{
				End();
				return;
			}
			effect.transform.eulerAngles = Quaternion.LookRotation(new Vector3(dir.X, 0f, dir.Y)).eulerAngles;
		}
		else
		{
			int actorId = m_actionProcess.m_owner._0024AFC();
			Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxId = actionProcessActorEffect.m_effectId,
				ActorId = actorId,
				Offset = Vector3.zero,
				AddActorContainer = true,
				MapType = MapType.E_MAIN,
				EffectInstanceId = actionProcessActorEffect.m_effectInstance,
				OnlyLoop = isInstant
			});
		}
		End();
	}
}
