using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class TaiWuXiShuaiCricketItemUIController : UIControllerBase
{
	public Action<TaiWuXiShuaiCricketInfo, GameObject> ActionOnClick;

	private const string StateNormal = "Normal";

	private const string StateEmpty = "Empty";

	private TaiWuXiShuaiCricketInfo m_cricketInfo;

	private TaiWuXiShuaiCricketSpine m_cricketSpine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_state;

	[AutoBind("./Detail/Quality", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_qualityState;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_spineParent;

	public TaiWuXiShuaiCricketInfo CricketInfo => m_cricketInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button != null)
		{
			m_button.onClick.AddListener(OnClick);
		}
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnClick);
		}
		DeSpawnSpine();
		ActionOnClick = null;
		m_cricketInfo = null;
		base.Clear();
	}

	private void OnDisable()
	{
		DeSpawnSpine();
	}

	public virtual void Refresh(TaiWuXiShuaiCricketInfo _1)
	{
		m_cricketInfo = _1;
		bool flag = _1 != null;
		SetState(flag ? "Normal" : "Empty");
		SetQualityState(flag ? TaiWuXiShuaiUIUtility.GetCricketQualityStateName(_1.Grade) : string.Empty);
		if (!flag)
		{
			DeSpawnSpine();
			SetInteractable(_1: false);
			return;
		}
		EnsureCricketSpine();
		if (m_cricketSpine != null)
		{
			if (m_cricketSpine.SetData(_1))
			{
				m_cricketSpine.PlayIdle();
			}
			else
			{
				DeSpawnSpine();
			}
		}
		SetInteractable(flag);
	}

	public void SetInteractable(bool _1)
	{
		if (m_button != null)
		{
			m_button.interactable = _1 && m_cricketInfo != null;
		}
	}

	public float PlayAnimation(string _1, bool _1 = false)
	{
		if (!(m_cricketSpine != null))
		{
			return 0f;
		}
		return m_cricketSpine.PlayAnimation(_1, _1);
	}

	public void PlayIdle()
	{
		m_cricketSpine?.PlayIdle();
	}

	public void SetAnimationSpeed(float _1)
	{
		m_cricketSpine?.SetAnimationSpeed(_1);
	}

	public void SetSpineColor(Color _1)
	{
		m_cricketSpine?.SetSpineColor(_1);
	}

	public void DeSpawnSpine()
	{
		if (!(m_cricketSpine == null))
		{
			TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(null, m_cricketSpine.transform);
			m_cricketSpine = null;
		}
	}

	private void EnsureCricketSpine()
	{
		if (!(m_cricketSpine != null) && !(m_spineParent == null))
		{
			m_cricketSpine = TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(m_spineParent);
		}
	}

	private bool SetState(string _1)
	{
		if (m_state == null || m_state.GetUIStateDescByName(_1) == null)
		{
			return false;
		}
		m_state.SetToUIStateExtra(_1);
		return true;
	}

	private bool SetQualityState(string _1)
	{
		if (string.IsNullOrEmpty(_1) || m_qualityState == null || m_qualityState.GetUIStateDescByName(_1) == null)
		{
			return false;
		}
		m_qualityState.SetToUIStateExtra(_1);
		return true;
	}

	private void OnClick()
	{
		if ((!(m_button != null) || m_button.interactable) && m_cricketInfo != null)
		{
			ActionOnClick?.Invoke(m_cricketInfo, gameObject);
		}
	}
}
