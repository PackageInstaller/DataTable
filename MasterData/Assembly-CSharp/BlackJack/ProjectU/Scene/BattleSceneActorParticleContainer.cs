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

	public void Init(ActorBase _1)
	{
		m_sceneActor = _1;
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

	public void AddParticle(ParticleActor _1)
	{
		if (!mParticleActors.Contains(_1))
		{
			mParticleActors.Add(_1);
			SetParticle();
			if (m_actorMaterialState == SceneActorMaterialHandle.ActorMaterialType.Transparent)
			{
				_1._0024Sob();
			}
		}
	}

	public void RemoveParticle(ParticleActor _1)
	{
		mParticleActors.Remove(_1);
	}

	public void SetParticlePlayback(float _1, bool _1)
	{
		m_speed = _1;
		m_useUnscaledTime = !_1;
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

	public void EventOnChangeMaterial(SceneActorMaterialHandle.ActorMaterialType _1, float _1, params object[] _1)
	{
		m_actorMaterialState = _1;
		switch (_1)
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
				mParticleActor._0024Sob();
			}
		}
	}

	private void ExitTransparent()
	{
		foreach (ParticleActor mParticleActor in mParticleActors)
		{
			if (!(mParticleActor == null))
			{
				mParticleActor._0024tob();
			}
		}
	}
}
