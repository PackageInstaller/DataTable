using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleTalismanItemUICtrl : UIControllerBase
{
	private ConfigDataSixXuanXuTalismanInfo m_config;

	private bool m_taskIsComplete;

	private Action<bool> m_endAction;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/BGImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_IconCtrl;

	[AutoBind("./Root/BGImageGroup/SelectImage", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_highLightGo;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rateText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rateTxtState;

	[AutoBind("./Root/AddBackImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_addBackStateCtrl;

	[AutoBind("./Root/Countdown/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	public int ConfigId
	{
		get
		{
			if (m_config != null)
			{
				return m_config.ID;
			}
			return 0;
		}
	}

	public void UpdateView(ConfigDataSixXuanXuTalismanInfo _1, int _1, bool _1)
	{
		gameObject.SetActiveSafely(_1 != null);
		if (_1 != null)
		{
			m_config = _1;
			m_IconCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(_1.Rarity));
			ResetTaskState();
			UpdateTaskCount(_1);
			if (_1)
			{
				ShowDerivedTalisman();
			}
		}
	}

	public void UpdateTaskCount(int _1)
	{
		bool flag = m_config != null && m_config.ShowCount && _1 > 0;
		m_countText.transform.parent.SetActiveSafely(flag);
		if (flag)
		{
			m_countText.SetTextSafely(_1.ToString());
		}
	}

	public void ShowDerivedTalisman()
	{
		if (m_config != null)
		{
			UpdateTaskCount(0);
			m_taskIsComplete = true;
			m_addBackStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(m_config.Rarity), true);
		}
	}

	public void ResetTaskState()
	{
		m_taskIsComplete = false;
		m_addBackStateCtrl.SetActiveSafely(_1: false);
		m_countText.transform.parent.SetActiveSafely(_1: false);
		m_stateCtrl.SetToUIStateExtra("Normal", true);
	}

	public void ShowPredictHighLight(bool _1)
	{
		if (!_1 || m_config != null)
		{
			m_highLightGo.SetActiveSafely(_1);
		}
	}

	public void ShowNotice(int _1, Action<bool> _1)
	{
		m_endAction = _1;
		if (_1 > 0)
		{
			m_rateTxtState.SetToUIStateExtra("Show");
			m_rateText.SetTextSafely($"+{(float)_1 / 10000f:F1}");
		}
		m_stateCtrl.SetToUIStateExtra("Notice", _1: false, _1: true, ShowEnd);
	}

	private void ShowEnd(bool _1)
	{
		m_rateText.SetActiveSafely(_1: false);
		Action<bool> endAction = m_endAction;
		m_endAction = null;
		endAction?.Invoke(obj: true);
	}

	public bool IsThisTalisman(int _1)
	{
		if (m_config == null)
		{
			return false;
		}
		if (m_config.ID == _1)
		{
			return true;
		}
		if (m_taskIsComplete)
		{
			return m_config.DeriveTalisman == _1;
		}
		return false;
	}
}
