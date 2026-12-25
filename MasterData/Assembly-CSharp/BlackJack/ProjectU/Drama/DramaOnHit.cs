using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaOnHit : DramaBase
{
	private Action m_eventOnFinish;

	private Action m_eventOnStart;

	public DramaOnHitType m_dramaOnHitType = DramaOnHitType.NormalDamage;

	public bool m_disableEffect;

	public bool m_disableDamage;

	public bool m_disableAnim;

	public bool m_disableDamageZero;

	public bool m_disableDamageZeroFriend;

	public bool m_disableAllPerformance;

	public List<OnHitBaseHandler> m_onHitInstances = new List<OnHitBaseHandler>();

	public bool isDamage => (m_dramaOnHitType & DramaOnHitType.NormalDamage) != 0;

	public bool isDodge => (m_dramaOnHitType & DramaOnHitType.Dodge) != 0;

	public bool isHeal => (m_dramaOnHitType & DramaOnHitType.Heal) != 0;

	public bool isOther => (m_dramaOnHitType & DramaOnHitType.Other) != 0;

	public override bool TryGet(string p1, ref bool p2)
	{
		switch (p1)
		{
		case "DisableAnim":
			p2 = m_disableAnim;
			return true;
		case "DisableDamage":
			p2 = m_disableDamage;
			return true;
		case "DisableEffect":
			p2 = m_disableEffect;
			return true;
		case "DisableDamageZero":
			p2 = m_disableDamageZero;
			return true;
		case "DisableDamageZeroFriend":
			p2 = m_disableDamageZeroFriend;
			return true;
		case "DisableAllPerformance":
			p2 = m_disableAllPerformance;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "OnHitType")
		{
			p2 = (int)m_dramaOnHitType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public bool TryGet(string p1, ref DramaOnHitType p2)
	{
		if (p1 != null && p1 == "OnHitType")
		{
			p2 = m_dramaOnHitType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		switch (p1)
		{
		case "DisableAnim":
			m_disableAnim = p2;
			break;
		case "DisableDamage":
			m_disableDamage = p2;
			break;
		case "DisableEffect":
			m_disableEffect = p2;
			break;
		case "DisableDamageZero":
			m_disableDamageZero = p2;
			break;
		case "DisableDamageZeroFriend":
			m_disableDamageZeroFriend = p2;
			break;
		case "DisableAllPerformance":
			m_disableAllPerformance = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "OnHitType")
		{
			m_dramaOnHitType = (DramaOnHitType)p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		TryGet("OnHitType", ref m_dramaOnHitType);
		base.ParseData();
		_ = m_onHitInstances;
		return true;
	}

	protected override void OnStart()
	{
		if (m_onHitInstances != null)
		{
			m_onHitInstances.ForEach((OnHitBaseHandler p1) =>
			{
				p1.OnStart();
			});
		}
		InvokeStartEvent();
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		bool flag = true;
		if (m_onHitInstances != null && m_onHitInstances.Count > 0)
		{
			for (int i = 0; i < m_onHitInstances.Count; i++)
			{
				if (!m_onHitInstances.get_Item(i).IsEnd)
				{
					m_onHitInstances.get_Item(i).Tick();
					flag = false;
				}
			}
		}
		mbCheckEnd = flag;
	}

	protected override void OnEnd()
	{
		if (m_eventOnFinish != null)
		{
			m_eventOnFinish();
		}
		base.OnEnd();
	}

	public OnHitBaseHandler CreateInstance(DramaOnHitType p1)
	{
		OnHitBaseHandler onHitBaseHandler = null;
		switch (p1)
		{
		case DramaOnHitType.NormalDamage:
			onHitBaseHandler = new OnHitDamageHandler(this);
			break;
		case DramaOnHitType.Dodge:
			onHitBaseHandler = new OnHitDodgeHandler(this);
			break;
		case DramaOnHitType.Heal:
			onHitBaseHandler = new OnHitHealHandler(this);
			break;
		case DramaOnHitType.Other:
			onHitBaseHandler = new OnHitOtherHandler(this);
			break;
		}
		if (onHitBaseHandler != null)
		{
			m_onHitInstances.Add(onHitBaseHandler);
		}
		return onHitBaseHandler;
	}

	public void SetStartCallBack(Action p1)
	{
		m_eventOnStart = (Action)Delegate.Combine(m_eventOnStart, p1);
	}

	public void InvokeStartEvent()
	{
		if (m_eventOnStart != null)
		{
			Action eventOnStart = m_eventOnStart;
			m_eventOnStart = null;
			eventOnStart();
		}
	}

	public void SetFinishCallBack(Action p1)
	{
		m_eventOnFinish = (Action)Delegate.Combine(m_eventOnFinish, p1);
	}
}
