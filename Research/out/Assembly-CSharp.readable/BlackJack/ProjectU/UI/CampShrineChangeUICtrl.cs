using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CampShrineChangeUICtrl : UIControllerBase
{
	private List<ConfigDataShrineShowInfo> m_configs;

	private List<CampShrineChangeItemUICtrl> m_itemCtrls;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./MainRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBtn;

	[AutoBind("./MainRoot/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_replaceBtn;

	[AutoBind("./MainRoot/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_content;

	[AutoBind("./MainRoot/Prefab/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	public event Action<int> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Dictionary<int, ConfigDataShrineShowInfo> allConfigDataShrineShowInfo = ConfigDataLoader.Instance.GetAllConfigDataShrineShowInfo();
		m_configs = new List<ConfigDataShrineShowInfo>(allConfigDataShrineShowInfo.Count);
		foreach (KeyValuePair<int, ConfigDataShrineShowInfo> item in allConfigDataShrineShowInfo)
		{
			m_configs.Add(item.Value);
		}
		m_configs.Sort(SortConfig);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "show" : "close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		int p = GameStaticVar.gamePlayer._0024sZD();
		bool flag = false;
		if (m_itemCtrls.IsNullOrEmpty())
		{
			flag = true;
			m_itemCtrls = new List<CampShrineChangeItemUICtrl>(m_configs.Count);
		}
		int num = 0;
		foreach (ConfigDataShrineShowInfo config in m_configs)
		{
			CampShrineChangeItemUICtrl campShrineChangeItemUICtrl = null;
			if (flag)
			{
				campShrineChangeItemUICtrl = GameObjectUtility.CloneGameObject(m_itemPrefab, m_content).AddPrefabController<CampShrineChangeItemUICtrl>();
				campShrineChangeItemUICtrl.EventOnClick += OnItemClick;
				m_itemCtrls.Add(campShrineChangeItemUICtrl);
			}
			else
			{
				campShrineChangeItemUICtrl = m_itemCtrls.get_Item(num++);
			}
			if (!(campShrineChangeItemUICtrl == null))
			{
				campShrineChangeItemUICtrl.UpdateInfo(config, p);
			}
		}
	}

	private void OnItemClick(int p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
		foreach (CampShrineChangeItemUICtrl itemCtrl in m_itemCtrls)
		{
			itemCtrl.UpdateSelectState(p1);
		}
	}

	private int SortConfig(ConfigDataShrineShowInfo p1, ConfigDataShrineShowInfo p2)
	{
		bool flag = GameStaticVar.gamePlayer._0024rZD(p1.ID, out var p3);
		bool flag2 = GameStaticVar.gamePlayer._0024rZD(p2.ID, out p3);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		bool flag3 = !p1.UnlockCondition.IsNullOrEmpty() && p1.UnlockCondition.get_Item(0).CondType == ConditionType.ConditionType_URLBoxVersionUnlock;
		bool flag4 = !p1.UnlockCondition.IsNullOrEmpty() && p1.UnlockCondition.get_Item(0).CondType == ConditionType.ConditionType_URLBoxVersionUnlock;
		if (flag3 != flag4)
		{
			return flag4.CompareTo(flag3);
		}
		return p1.ID.CompareTo(p2.ID);
	}
}
