using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateShopPreviewUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn2;

	[AutoBind("./Detail/ButtonGroupScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_tabPool;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_levelScrollRect;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_levelPool;

	public Action actionOnCloseBtnClicked;

	private UIToggleGroup m_toggleGroup = new UIToggleGroup();

	private List<DelegateShopPreviewTabUIController> m_tabCtrlList = new List<DelegateShopPreviewTabUIController>();

	private List<DelegateDistrictInfo> m_districtInfoList = new List<DelegateDistrictInfo>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_closeBtn2.onClick.AddListener(OnCloseBtnClicked);
		m_levelPool.Init(OnLevelItemInit);
		m_tabPool.Init(OnTabItemInit);
		m_toggleGroup.actionOnSelectionChanged = OnTabSelectionChanged;
	}

	public void UpdateView(Dictionary<int, DelegateDistrictInfo> _1)
	{
		m_tabPool.ReleaseAll();
		m_districtInfoList.Clear();
		m_tabCtrlList.Clear();
		foreach (KeyValuePair<int, DelegateDistrictInfo> item in _1)
		{
			if (!item.Value.isLocked && item.Value.hasPrestige && item.Value.previewMap.Count != 0)
			{
				m_districtInfoList.Add(item.Value);
				DelegateShopPreviewTabUIController delegateShopPreviewTabUIController = m_tabPool.FetchComponent<DelegateShopPreviewTabUIController>();
				delegateShopPreviewTabUIController.UpdateView(item.Value);
				m_tabCtrlList.Add(delegateShopPreviewTabUIController);
			}
		}
		m_toggleGroup.UpdateToggleList(m_tabCtrlList);
		m_toggleGroup.Select(0, _1: true);
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnLevelItemInit(GameObjectPool.PoolObjHolder _1)
	{
		DelegateShopPreviewLevelItemUIController delegateShopPreviewLevelItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateShopPreviewLevelItemUIController>(_1.obj);
		_1.AddComponent(delegateShopPreviewLevelItemUIController);
	}

	private void OnTabItemInit(GameObjectPool.PoolObjHolder _1)
	{
		DelegateShopPreviewTabUIController delegateShopPreviewTabUIController = GameObjectUtility.AddControllerToGameObject<DelegateShopPreviewTabUIController>(_1.obj);
		_1.AddComponent(delegateShopPreviewTabUIController);
	}

	private void OnTabSelectionChanged(int _1)
	{
		m_levelPool.ReleaseAll();
		DelegateDistrictInfo delegateDistrictInfo = m_districtInfoList.get_Item(_1);
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			if (delegateDistrictInfo.previewMap.TryGetValue((int)item.Value.PrestigeLevel, out var value))
			{
				m_levelPool.FetchComponent<DelegateShopPreviewLevelItemUIController>().UpdateView((PrestigeLevel)item.Key, value);
			}
		}
		m_levelScrollRect.verticalNormalizedPosition = 1f;
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}
}
