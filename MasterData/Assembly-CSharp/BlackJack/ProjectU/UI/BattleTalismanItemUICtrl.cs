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

	public void UpdateView(ConfigDataSixXuanXuTalismanInfo p1, int p2, bool p3)
	{
		gameObject.SetActiveSafely(p1 != null);
		if (p1 != null)
		{
			m_config = p1;
			m_IconCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(p1.Rarity));
			ResetTaskState();
			UpdateTaskCount(p2);
			if (p3)
			{
				ShowDerivedTalisman();
			}
		}
	}

	public void UpdateTaskCount(int p1)
	{
		bool flag = m_config != null && m_config.ShowCount && p1 > 0;
		m_countText.transform.parent.SetActiveSafely(flag);
		if (flag)
		{
			m_countText.SetTextSafely(p1.ToString());
		}
	}

	public void ShowDerivedTalisman()
	{
		if (m_config != null)
		{
			UpdateTaskCount(0);
			m_taskIsComplete = true;
			m_addBackStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(m_config.Rarity), p2: true);
		}
	}

	public void ResetTaskState()
	{
		m_taskIsComplete = false;
		m_addBackStateCtrl.SetActiveSafely(p2: false);
		m_countText.transform.parent.SetActiveSafely(p2: false);
		m_stateCtrl.SetToUIStateExtra("Normal", p2: true);
	}

	public void ShowPredictHighLight(bool p1)
	{
		if (!p1 || m_config != null)
		{
			m_highLightGo.SetActiveSafely(p1);
		}
	}

	public void ShowNotice(int p1, Action<bool> p2)
	{
		m_endAction = p2;
		if (p1 > 0)
		{
			m_rateTxtState.SetToUIStateExtra("Show");
			m_rateText.SetTextSafely($"+{(float)p1 / 10000f:F1}");
		}
		m_stateCtrl.SetToUIStateExtra("Notice", p2: false, p3: true, ShowEnd);
	}

	private void ShowEnd(bool p1)
	{
		m_rateText.SetActiveSafely(p2: false);
		Action<bool> endAction = m_endAction;
		m_endAction = null;
		endAction?.Invoke(obj: true);
	}

	public bool IsThisTalisman(int p1)
	{
		if (m_config == null)
		{
			return false;
		}
		if (m_config.ID == p1)
		{
			return true;
		}
		if (m_taskIsComplete)
		{
			return m_config.DeriveTalisman == p1;
		}
		return false;
	}
}
