using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorParticleContainer : MonoBehaviour
{
	private float m_speed = 1f;

	private bool m_useUnscaledTime;

	private ActorBase m_sceneActor;

	public List<ParticleActor> mParticleActors = new List<ParticleActor>();

	private SceneActorMaterialHandle.ActorMaterialType m_actorMaterialState;

	public void Init(ActorBase p1)
	{
		m_sceneActor = p1;
		m_sceneActor.SceneActorMaterialHandle.EventOnValueChange += EventOnChangeMaterial;
	}

	public void UnInit()
	{
		if (m_sceneActor != null && m_sceneActor.SceneActorMaterialHandle != null)
		{
			m_sceneActor.SceneActorMaterialHandle.EventOnValueChange -= EventOnChangeMaterial;
		}
		mParticleActors.Clear();
		m_sceneActor = null;
		m_actorMaterialState = SceneActorMaterialHandle.ActorMaterialType.Normal;
	}

	public void OnDestroy()
	{
		UnInit();
	}

	public void AddParticle(ParticleActor p1)
	{
		if (!mParticleActors.Contains(p1))
		{
			mParticleActors.Add(p1);
			SetParticle();
			if (m_actorMaterialState == SceneActorMaterialHandle.ActorMaterialType.Transparent)
			{
				p1._0024cpb();
			}
		}
	}

	public void RemoveParticle(ParticleActor p1)
	{
		mParticleActors.Remove(p1);
	}

	public void SetParticlePlayback(float p1, bool p2)
	{
		m_speed = p1;
		m_useUnscaledTime = !p2;
		SetParticle();
	}

	private void SetParticle()
	{
		foreach (ParticleActor mParticleActor in mParticleActors)
		{
			if (mParticleActor == null)
			{
				continue;
			}
			foreach (ParticleSystem mEfx in mParticleActor.mEfxs)
			{
				if (!(mEfx == null))
				{
					ParticleSystem.MainModule main = mEfx.main;
					main.useUnscaledTime = m_useUnscaledTime;
					main.simulationSpeed = m_speed;
				}
			}
		}
	}

	public void EventOnChangeMaterial(SceneActorMaterialHandle.ActorMaterialType p1, float p2, params object[] p3)
	{
		m_actorMaterialState = p1;
		switch (p1)
		{
		case SceneActorMaterialHandle.ActorMaterialType.Normal:
		case SceneActorMaterialHandle.ActorMaterialType.ActionEndGray:
			ExitTransparent();
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Transparent:
			ToTransparent();
			break;
		}
	}

	private void ToTransparent()
	{
		foreach (ParticleActor mParticleActor in mParticleActors)
		{
			if (!(mParticleActor == null))
			{
				mParticleActor._0024cpb();
			}
		}
	}

	private void ExitTransparent()
	{
		foreach (ParticleActor mParticleActor in mParticleActors)
		{
			if (!(mParticleActor == null))
			{
				mParticleActor._0024Cpb();
			}
		}
	}
}
