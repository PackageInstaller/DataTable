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

	public override bool TryGet(string _1, ref bool _1)
	{
		switch (_1)
		{
		case "DisableAnim":
			_1 = m_disableAnim;
			return true;
		case "DisableDamage":
			_1 = m_disableDamage;
			return true;
		case "DisableEffect":
			_1 = m_disableEffect;
			return true;
		case "DisableDamageZero":
			_1 = m_disableDamageZero;
			return true;
		case "DisableDamageZeroFriend":
			_1 = m_disableDamageZeroFriend;
			return true;
		case "DisableAllPerformance":
			_1 = m_disableAllPerformance;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "OnHitType")
		{
			_1 = (int)m_dramaOnHitType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public bool TryGet(string _1, ref DramaOnHitType _1)
	{
		if (_1 != null && _1 == "OnHitType")
		{
			_1 = m_dramaOnHitType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		switch (_1)
		{
		case "DisableAnim":
			m_disableAnim = _1;
			break;
		case "DisableDamage":
			m_disableDamage = _1;
			break;
		case "DisableEffect":
			m_disableEffect = _1;
			break;
		case "DisableDamageZero":
			m_disableDamageZero = _1;
			break;
		case "DisableDamageZeroFriend":
			m_disableDamageZeroFriend = _1;
			break;
		case "DisableAllPerformance":
			m_disableAllPerformance = _1;
			break;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "OnHitType")
		{
			m_dramaOnHitType = (DramaOnHitType)_1;
		}
		base.Set(_1, _1);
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
			m_onHitInstances.ForEach((OnHitBaseHandler onHitBaseHandler) =>
			{
				onHitBaseHandler.OnStart();
			});
		}
		InvokeStartEvent();
		base.OnStart();
	}

	protected override void OnTick(float _1)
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

	public OnHitBaseHandler CreateInstance(DramaOnHitType _1)
	{
		OnHitBaseHandler onHitBaseHandler = null;
		switch (_1)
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

	public void SetStartCallBack(Action _1)
	{
		m_eventOnStart = (Action)Delegate.Combine(m_eventOnStart, _1);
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

	public void SetFinishCallBack(Action _1)
	{
		m_eventOnFinish = (Action)Delegate.Combine(m_eventOnFinish, _1);
	}
}
