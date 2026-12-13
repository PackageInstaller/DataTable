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

	public void _0024QSb()
	{
		base.Initlize(typeof(ToggleStateBtnUIController).Name, _1: true);
	}

	public void _0024rSb(StateToggleGroup _1)
	{
		m_toggleGroup = _1;
	}

	public void _0024RSb(bool _1)
	{
		m_isOn = _1;
		if (_1 && m_toggleGroup != null)
		{
			m_toggleGroup._0024pSb(this);
		}
		_0024TNd();
	}

	protected virtual void _0024TNd()
	{
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(m_isOn ? m_onName : m_offName, true);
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
				m_toggleGroup._0024NSb(this);
			}
			else
			{
				_0024RSb(!m_isOn);
				if (actionOnToggleChanged != null)
				{
					actionOnToggleChanged(m_isOn);
				}
			}
		});
	}

	protected void _0024sSb()
	{
		if (m_toggleGroup != null)
		{
			m_toggleGroup._0024NSb(this);
			return;
		}
		_0024RSb(!m_isOn);
		if (actionOnToggleChanged != null)
		{
			actionOnToggleChanged(m_isOn);
		}
	}

	public void _0024SSb(object _1)
	{
		Data = _1;
	}

	public object _0024tSb()
	{
		return Data;
	}
}
