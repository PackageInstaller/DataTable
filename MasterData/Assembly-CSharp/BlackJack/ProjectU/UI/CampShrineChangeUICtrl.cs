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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "show" : "close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		int num = GameStaticVar.gamePlayer._0024YtD();
		bool flag = false;
		if (m_itemCtrls.IsNullOrEmpty())
		{
			flag = true;
			m_itemCtrls = new List<CampShrineChangeItemUICtrl>(m_configs.Count);
		}
		int num2 = 0;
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
				campShrineChangeItemUICtrl = m_itemCtrls.get_Item(num2++);
			}
			if (!(campShrineChangeItemUICtrl == null))
			{
				campShrineChangeItemUICtrl.UpdateInfo(config, num);
			}
		}
	}

	private void OnItemClick(int _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
		foreach (CampShrineChangeItemUICtrl itemCtrl in m_itemCtrls)
		{
			itemCtrl.UpdateSelectState(_1);
		}
	}

	private int SortConfig(ConfigDataShrineShowInfo _1, ConfigDataShrineShowInfo _1)
	{
		bool flag = GameStaticVar.gamePlayer._0024XtD(_1.ID, out var _2);
		bool flag2 = GameStaticVar.gamePlayer._0024XtD(_1.ID, out _2);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		bool flag3 = !_1.UnlockCondition.IsNullOrEmpty() && _1.UnlockCondition.get_Item(0).CondType == ConditionType.ConditionType_URLBoxVersionUnlock;
		bool flag4 = !_1.UnlockCondition.IsNullOrEmpty() && _1.UnlockCondition.get_Item(0).CondType == ConditionType.ConditionType_URLBoxVersionUnlock;
		if (flag3 != flag4)
		{
			return flag4.CompareTo(flag3);
		}
		return _1.ID.CompareTo(_1.ID);
	}
}
