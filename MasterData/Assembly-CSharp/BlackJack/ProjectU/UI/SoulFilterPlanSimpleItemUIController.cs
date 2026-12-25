using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanSimpleItemUIController : ScrollItemBaseUIController
{
	private List<SoulItemInfo> m_tempList;

	private bool m_sendToggleCallback = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_autoDiscardStateCtrl;

	[AutoBind("./LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_autoLockStateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, true)]
	public ToggleEx m_toggle;

	[AutoBind("./Image/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_countTxt;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_selectImg;

	[AutoBind("./GreyGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_grayGroup;

	public SoulFilterPlanInfo PlanInfo { get; private set; }

	public event Action<bool, UIControllerBase> EventOnToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_toggle != null)
		{
			m_toggle.onValueChanged.AddListener(OnToggleClick);
		}
	}

	public void UpdateView(SoulFilterPlanInfo p1)
	{
		PlanInfo = p1;
		m_nameTxt.SetTextSafely(p1.GetNameEx());
		if (p1 == null)
		{
			return;
		}
		if (null != m_countTxt)
		{
			if (m_tempList != null)
			{
				m_tempList.Clear();
			}
			SoulFilterPlanFilterUIUtil.GetSoulFilterItems(ref m_tempList, p1.FilterInfos, p1.NameIds);
			m_countTxt.text = ((m_tempList.Count > 999) ? "999+" : m_tempList.Count.ToString());
		}
		bool flag = p1.FilterInfos.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark);
		bool flag2 = p1.FilterInfos.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark, 1);
		m_autoDiscardStateCtrl.SetActiveSafely(flag & flag2);
		if (m_autoDiscardStateCtrl.gameObject.activeSelf)
		{
			m_autoDiscardStateCtrl.SetToUIStateExtra("Lock");
		}
		m_autoLockStateCtrl.SetActiveSafely(flag && !flag2);
		if (m_autoLockStateCtrl.gameObject.activeSelf)
		{
			m_autoLockStateCtrl.SetToUIStateExtra("Lock");
		}
	}

	public void UpdateMSelectState(bool p1)
	{
		m_selectImg.SetActiveSafely(p1);
	}

	public void UpdateGrayState(bool p1)
	{
		m_grayGroup.SetActiveSafely(p1);
		if (null != m_itemBtn)
		{
			m_itemBtn.interactable = !p1;
		}
	}

	public void UpdateToggleState(bool p1, bool p2)
	{
		if (!(null == m_toggle))
		{
			m_toggle.interactable = p2;
			m_sendToggleCallback = false;
			m_toggle.isOn = p1;
			m_toggle.SetIsOn(p1);
			m_sendToggleCallback = true;
		}
	}

	private void OnToggleClick(bool p1)
	{
		if (m_sendToggleCallback && EventOnToggleClick != null)
		{
			EventOnToggleClick(p1, this);
		}
	}
}
