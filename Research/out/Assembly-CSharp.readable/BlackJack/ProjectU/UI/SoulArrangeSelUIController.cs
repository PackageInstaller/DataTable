using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulArrangeSelUIController : UIControllerBase
{
	public Action OnActionSel;

	public Action OnReset;

	public Action<bool> OnDiscard;

	public Action<bool> OnLock;

	public Action<int> OnLabelCb;

	public bool mbShow;

	private bool m_isLock;

	private bool m_isDiscard;

	private int m_selLabel;

	public GameObjectPool<SoulArrangeIconUIController> m_iconPool = new GameObjectPool<SoulArrangeIconUIController>();

	private SoulFilterPlanFiltersUIController m_filterCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ScrollRect/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_fitlerParentTrans;

	[AutoBind("./Detail/ClearUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clearUpButton;

	[AutoBind("./Detail/SoulStoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_soulStoneGroup;

	[AutoBind("./Detail/SoulStoneGroup/LimitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitGroup;

	[AutoBind("./Detail/SoulStoneGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_refuseState;

	[AutoBind("./Detail/SoulStoneGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lockState;

	[AutoBind("./Detail/SoulMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulMarkDummy;

	[AutoBind("./Detail/SoulMark/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulGroup;

	[AutoBind("./Detail/SoulMark/SoulGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_soulGroupIcon;

	[AutoBind("./Detail/ScrollRect/ViewPort/ToggleGroup/SoulMark/Sun", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sun;

	[AutoBind("./Detail/ScrollRect/ViewPort/ToggleGroup/SoulMark/Water", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_water;

	[AutoBind("./Detail/ScrollRect/ViewPort/ToggleGroup/SoulMark/Fire", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fire;

	[AutoBind("./Detail/ScrollRect/ViewPort/ToggleGroup/SoulMark/Flag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_flag;

	[AutoBind("./Detail/ScrollRect/ViewPort/ToggleGroup/SoulMark/Flower", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_flower;

	[AutoBind("./Detail/ScrollRect/ViewPort/ToggleGroup/SoulMark/SuHun", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suhun;

	public void ShowView(List<SoulItemInfo> p1)
	{
		mbShow = true;
		UpdateBottom(p1);
	}

	public void SetSoulFilterPlanData(SoulFilterPlanUIData p1)
	{
		m_filterCtrl.UpdateView(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_filterCtrl = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanFiltersUIController>(m_fitlerParentTrans.gameObject);
		m_filterCtrl.OnFilterChange = (SoulFilterPlanUIData p1) =>
		{
			OnSortToggleSetChanged(0);
		};
		m_clearUpButton.onClick.AddListener(OnClearUpCb);
		m_refuseState.AddClickListener(OnDiscardCb);
		m_lockState.AddClickListener(OnLockStateCb);
		m_iconPool.Setup(m_soulGroupIcon.gameObject, m_soulGroup);
		m_soulGroupIcon.SetActiveSafely(p2: false);
		UpdateLabelIcon();
	}

	public void OnSortToggleSetChanged(int p1)
	{
		if (OnActionSel != null)
		{
			OnActionSel();
		}
	}

	private void OnClearUpCb()
	{
		if (OnReset != null)
		{
			OnReset();
		}
		m_filterCtrl.UpdateView(m_filterCtrl.FilterPlanData);
	}

	private void UpdateLabelIcon()
	{
		GameObject[] array = new GameObject[6] { m_sun, m_water, m_fire, m_flag, m_flower, m_suhun };
		Dictionary<int, ConfigDataSoulStoneLabelInfo> allConfigDataSoulStoneLabelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulStoneLabelInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSoulStoneLabelInfo> item in allConfigDataSoulStoneLabelInfo)
		{
			Image image = UIUtility.FindChildComponent<Image>(array[num], "Image");
			if ((bool)image)
			{
				image.sprite = AssetUtility.GetSprite(item.Value.GrayImg);
			}
			num++;
		}
	}

	public void UpdateBottom(List<SoulItemInfo> p1)
	{
		UpdateLockState(p1);
		CommonUIStateController component = m_refuseState.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(m_isDiscard ? "Lock" : "Unlock");
		}
		component = m_lockState.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(m_isLock ? "Lock" : "Unlock");
		}
		m_iconPool.Deactive();
		foreach (KeyValuePair<int, ConfigDataSoulStoneLabelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulStoneLabelInfo())
		{
			if (item.Key != 0)
			{
				SoulArrangeIconUIController soulArrangeIconUIController = m_iconPool.Allocate(out var p2);
				soulArrangeIconUIController.ShowIcon(item.Key, m_selLabel == item.Key);
				if (p2)
				{
					soulArrangeIconUIController.OnLabelCb = (Action<int>)Delegate.Combine(soulArrangeIconUIController.OnLabelCb, new Action<int>(OnLabel));
				}
			}
		}
	}

	private void UpdateLockState(List<SoulItemInfo> p1)
	{
		m_isDiscard = false;
		m_isLock = false;
		m_selLabel = 0;
		if (p1 == null || p1.Count <= 0)
		{
			return;
		}
		m_isLock = true;
		m_isDiscard = true;
		m_selLabel = 0;
		foreach (SoulItemInfo item in p1)
		{
			if (!item.IsLocked)
			{
				m_isLock = false;
			}
			if (!item.PreDiscard)
			{
				m_isDiscard = false;
			}
		}
		foreach (SoulItemInfo item2 in p1)
		{
			if (item2.Label == 0)
			{
				m_selLabel = 0;
				break;
			}
			if (item2.Label > 0)
			{
				if (m_selLabel == 0)
				{
					m_selLabel = item2.Label;
				}
				else if (m_selLabel != item2.Label)
				{
					m_selLabel = 0;
					break;
				}
			}
		}
	}

	private void OnDiscardCb()
	{
		if (m_isLock)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulArrangeTip3);
		}
		else if (OnDiscard != null)
		{
			OnDiscard(!m_isDiscard);
		}
	}

	private void OnLockStateCb()
	{
		if (m_isDiscard)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulArrangeTip2);
		}
		else if (OnLock != null)
		{
			OnLock(!m_isLock);
		}
	}

	private void OnLabel(int p1)
	{
		int obj = p1;
		if (m_selLabel == p1)
		{
			obj = 0;
		}
		if (OnLabelCb != null)
		{
			OnLabelCb(obj);
		}
	}
}
