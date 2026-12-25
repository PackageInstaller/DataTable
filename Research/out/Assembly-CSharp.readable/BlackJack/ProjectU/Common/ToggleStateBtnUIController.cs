using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Common;

public class ToggleStateBtnUIController : UIControllerBase
{
	private CommonUIStateController m_stateCtrl;

	private Button m_btn;

	public StateToggleGroup m_toggleGroup;

	private bool m_isOn;

	private object Data;

	public Action<bool> actionOnToggleChanged;

	[SerializeField]
	private string m_onName;

	[SerializeField]
	private string m_offName;

	public void _0024CTb()
	{
		base.Initlize(typeof(ToggleStateBtnUIController).Name, p2: true);
	}

	public void _0024dTb(StateToggleGroup p1)
	{
		m_toggleGroup = p1;
	}

	public void _0024DTb(bool p1)
	{
		m_isOn = p1;
		if (p1 && m_toggleGroup != null)
		{
			m_toggleGroup._0024bTb(this);
		}
		_0024Ztd();
	}

	protected virtual void _0024Ztd()
	{
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(m_isOn ? m_onName : m_offName, p2: true);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_btn = GetComponent<Button>();
		m_btn.onClick.AddListener(() =>
		{
			if (m_toggleGroup != null)
			{
				m_toggleGroup._0024Ztb(this);
			}
			else
			{
				_0024DTb(!m_isOn);
				if (actionOnToggleChanged != null)
				{
					actionOnToggleChanged(m_isOn);
				}
			}
		});
	}

	protected void _0024eTb()
	{
		if (m_toggleGroup != null)
		{
			m_toggleGroup._0024Ztb(this);
			return;
		}
		_0024DTb(!m_isOn);
		if (actionOnToggleChanged != null)
		{
			actionOnToggleChanged(m_isOn);
		}
	}

	public void _0024ETb(object p1)
	{
		Data = p1;
	}

	public object _0024fTb()
	{
		return Data;
	}
}
