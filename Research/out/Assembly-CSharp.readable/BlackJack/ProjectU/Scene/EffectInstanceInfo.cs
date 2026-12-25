using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class EffectInstanceInfo : ClassPoolObj
{
	private bool m_isLoop;

	private float m_duration;

	private float m_curTime;

	private bool m_isShow;

	private BattleActorInfo m_ownerActorInfo;

	private bool IsVisible
	{
		get
		{
			if (m_ownerActorInfo != null)
			{
				return m_ownerActorInfo.IsVisible;
			}
			return true;
		}
	}

	public long Id { get; private set; }

	public Transform Effect { get; private set; }

	public MapType OwnerMap { get; private set; }

	public int OwnerActorId { get; private set; }

	public bool IsDistortion { get; private set; }

	public BattleLineData? BattleLineData { get; private set; }

	public void Initialize(long p1, Transform p2, int p3, MapType p4 = MapType.E_MAIN, bool p5 = false, BattleLineData? p6 = null)
	{
		Id = p1;
		Effect = p2;
		OwnerActorId = p3;
		m_ownerActorInfo = BattleActorInfoManager.Instance.GetActor(p3);
		OwnerMap = p4;
		m_duration = 0f;
		m_isLoop = Effect.CheckParticleLoop();
		m_duration = Effect.GetParticleDuration();
		m_curTime = 0f;
		m_isShow = true;
		IsDistortion = p5;
		BattleLineData = p6;
	}

	public override void OnRelease()
	{
		base.OnRelease();
		m_ownerActorInfo = null;
		m_isShow = false;
		if (Effect != null)
		{
			Singleton<ParticleManager>.Instance._0024Ipb(Effect);
			Effect = null;
		}
	}

	public void Tick()
	{
		m_curTime += Time.deltaTime;
	}

	public bool IsSurvival()
	{
		if (m_isLoop)
		{
			return true;
		}
		return m_curTime <= m_duration;
	}

	public void ShowOrHideEffectWithMapType(MapType p1)
	{
		bool flag = p1 == OwnerMap;
		if (OwnerMap == MapType.E_MAX || !(flag ^ m_isShow))
		{
			return;
		}
		m_isShow = flag;
		if (Effect != null)
		{
			Effect.SetActiveSafely(m_isShow && IsVisible);
			if (!m_isShow && !m_isLoop)
			{
				m_curTime = m_duration;
			}
		}
	}

	public void ShowOrHideEffect(bool p1, MapType p2)
	{
		if (OwnerMap != p2)
		{
			return;
		}
		m_isShow = p1;
		if (Effect != null)
		{
			Effect.SetActiveSafely(m_isShow && IsVisible);
			if (!m_isShow && !m_isLoop)
			{
				m_curTime = m_duration;
			}
		}
	}
}
