using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ProjectileProcessClip : ActionProcessClip
{
	private ProjectileBase m_projectile;

	private float m_delayTime;

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessProjectile actionProcessProjectile))
		{
			End();
			return;
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessProjectile.m_sourceActorId);
		SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(actionProcessProjectile.m_targetActorId);
		if (sceneActor == null || sceneActor2 == null)
		{
			End();
			return;
		}
		m_delayTime = actionProcessProjectile.m_delayTime;
		ConfigDataFlyObjetInfo configDataFlyObjetInfo = ConfigDataLoader.Instance.GetConfigDataFlyObjetInfo(actionProcessProjectile.m_flyObjectId);
		m_projectile = ProjectileBase.SpawnProjectile(configDataFlyObjetInfo?.TrajectoryType ?? TrajectoryType.TrajectoryType_Unknow);
		Transform p = ((sceneActor.BoneBinder != null) ? sceneActor.BoneBinder.Head : sceneActor.transform);
		Transform p2 = ((sceneActor2.BoneBinder != null) ? sceneActor2.BoneBinder.Head : sceneActor2.transform);
		m_projectile.Init(configDataFlyObjetInfo, p, p2, Vector3.zero, CharacterSocketType.CharacterSocketType_None, null, p7: false);
		if (!(m_delayTime > float.Epsilon))
		{
			ProjectileStart();
		}
	}

	private void ProjectileStart()
	{
		m_projectile.Start(p1: true);
	}

	protected override void OnUpdate(float p1)
	{
		if (m_projectile == null)
		{
			End();
			return;
		}
		if (m_delayTime >= float.Epsilon)
		{
			m_delayTime -= p1;
			if (m_delayTime < float.Epsilon)
			{
				ProjectileStart();
			}
			return;
		}
		m_projectile.Tick(p1);
		if (m_projectile.IsEnd)
		{
			End();
		}
		base.OnUpdate(p1);
	}

	public override void OnRelease()
	{
		if (m_projectile != null)
		{
			m_projectile.Cancel();
			m_projectile = null;
		}
		m_delayTime = 0f;
		base.OnRelease();
	}
}
