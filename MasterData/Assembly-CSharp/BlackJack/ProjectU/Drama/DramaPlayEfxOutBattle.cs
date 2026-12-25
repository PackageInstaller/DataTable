using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayEfxOutBattle : DramaPlayEfx
{
	public int m_layerMask;

	private float m_duration;

	private Transform m_parent;

	public CharacterBoneBinder m_boneBinder;

	private Transform m_efx;

	public DramaAttachType AttachType => m_efxAttachType;

	protected override void OnStart()
	{
		if (m_socketType != CharacterSocketType.CharacterSocketType_None && m_parent != null)
		{
			m_boneBinder = m_parent.GetComponent<CharacterBoneBinder>();
		}
		if (!string.IsNullOrEmpty(m_efxPath))
		{
			PlayActorEfxByPath(m_efxPath);
		}
		else if (m_efxId > 0)
		{
			PlayActorEfxById(m_efxId);
		}
		if (m_efx != null)
		{
			if (m_layerMask > 0)
			{
				m_efx.SetLayerRecursively(m_layerMask);
			}
			m_duration = m_efx.GetParticleDuration();
		}
	}

	public override void Stop()
	{
		if (m_efx != null)
		{
			EZ_PoolManager.Despawn(m_efx);
		}
		m_efx = null;
		base.Stop();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		if (m_efx != null)
		{
			EZ_PoolManager.Despawn(m_efx);
		}
	}

	protected override bool IsEnd()
	{
		if (mbCheckEnd)
		{
			return !mbKeepLoop;
		}
		return false;
	}

	protected override void OnTick(float p1)
	{
		m_duration -= p1;
		if (m_duration <= 0f)
		{
			mbCheckEnd = true;
		}
	}

	private void PlayActorEfxById(int p1)
	{
		m_efx = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
		{
			EfxId = p1,
			Offset = Vector3.zero,
			Parent = GetEfxParent()
		});
	}

	private void PlayActorEfxByPath(string p1)
	{
		m_efx = Singleton<ParticleManager>.Instance._0024ipb(new EfxOptions
		{
			EfxPath = p1,
			Offset = Vector3.zero,
			Parent = GetEfxParent()
		});
	}

	private Transform GetEfxParent()
	{
		if (m_boneBinder == null)
		{
			return m_parent;
		}
		return m_socketType switch
		{
			CharacterSocketType.CharacterSocketType_Foot => m_boneBinder.Foot, 
			CharacterSocketType.CharacterSocketType_Chest => m_boneBinder.Chest, 
			CharacterSocketType.CharacterSocketType_LeftHand => m_boneBinder.LeftHand, 
			_ => m_parent, 
		};
	}

	public void SetParent(Transform p1)
	{
		m_parent = p1;
	}
}
