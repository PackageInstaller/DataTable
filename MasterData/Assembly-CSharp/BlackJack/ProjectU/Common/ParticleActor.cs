using System.Collections.Generic;
using BlackJack.ProjectU.Scene;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class ParticleActor : MonoBehaviour
{
	public List<ParticleSystem> mEfxs = new List<ParticleSystem>();

	public ActorBase m_actor;

	public ActorBase actor => m_actor;

	public void Awake()
	{
		_0024sob();
	}

	public void _0024Qob(ActorBase _1)
	{
		_0024sob();
		m_actor = _1;
		m_actor.ActorParticleContainer.AddParticle(this);
	}

	public void _0024rob()
	{
		if (m_actor != null)
		{
			if (m_actor.ActorParticleContainer != null)
			{
				m_actor.ActorParticleContainer.RemoveParticle(this);
			}
			m_actor = null;
		}
	}

	public void _0024Rob(Vector3 _1)
	{
		foreach (ParticleSystem mEfx in mEfxs)
		{
			if (!(mEfx == null))
			{
				mEfx.transform.localScale = _1;
			}
		}
	}

	private void _0024sob()
	{
		mEfxs.Clear();
		mEfxs.AddRange(GetComponentsInChildren<ParticleSystem>());
	}

	public void _0024Sob()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	public void _0024tob()
	{
		gameObject.SetActiveSafely(_1: true);
	}

	public void _0024Tob()
	{
		_0024rob();
		EZ_PoolManager.Despawn(transform);
	}
}
