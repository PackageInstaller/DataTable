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
		_0024Bpb();
	}

	public void _0024apb(ActorBase p1)
	{
		_0024Bpb();
		m_actor = p1;
		m_actor.ActorParticleContainer.AddParticle(this);
	}

	public void _0024Apb()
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

	public void _0024bpb(Vector3 p1)
	{
		foreach (ParticleSystem mEfx in mEfxs)
		{
			if (!(mEfx == null))
			{
				mEfx.transform.localScale = p1;
			}
		}
	}

	private void _0024Bpb()
	{
		mEfxs.Clear();
		mEfxs.AddRange(GetComponentsInChildren<ParticleSystem>());
	}

	public void _0024cpb()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	public void _0024Cpb()
	{
		gameObject.SetActiveSafely(p2: true);
	}

	public void _0024dpb()
	{
		_0024Apb();
		EZ_PoolManager.Despawn(transform);
	}
}
