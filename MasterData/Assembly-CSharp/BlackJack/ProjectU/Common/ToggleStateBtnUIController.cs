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

	public void _0024vSb()
	{
		base.Initlize(typeof(ToggleStateBtnUIController).Name, _1: true);
	}

	public void _0024VSb(StateToggleGroup _1)
	{
		m_toggleGroup = _1;
	}

	public void _0024wSb(bool _1)
	{
		m_isOn = _1;
		if (_1 && m_toggleGroup != null)
		{
			m_toggleGroup._0024TSb(this);
		}
		_0024Xsd();
	}

	protected virtual void _0024Xsd()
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
				m_toggleGroup._0024sSb(this);
			}
			else
			{
				_0024wSb(!m_isOn);
				if (actionOnToggleChanged != null)
				{
					actionOnToggleChanged(m_isOn);
				}
			}
		});
	}

	protected void _0024WSb()
	{
		if (m_toggleGroup != null)
		{
			m_toggleGroup._0024sSb(this);
			return;
		}
		_0024wSb(!m_isOn);
		if (actionOnToggleChanged != null)
		{
			actionOnToggleChanged(m_isOn);
		}
	}

	public void _0024xSb(object _1)
	{
		Data = _1;
	}

	public object _0024XSb()
	{
		return Data;
	}
}
