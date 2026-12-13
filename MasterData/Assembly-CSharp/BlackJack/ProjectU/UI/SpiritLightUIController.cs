using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpiritLightUIController : UnchartedDailyUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Margin/ToggleGroup/BloodToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleObj1;

	[AutoBind("./Margin/ToggleGroup/StonGraveToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleObj2;

	[AutoBind("./Margin/ToggleGroup/KnifeTunnelToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleObj3;

	[AutoBind("./Margin/ToggleGroup/LightToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleObj4;

	[AutoBind("./Margin/ToggleGroup/DemonCaveToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleObj5;

	[AutoBind("./Margin/ToggleGroup/YouToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleObj6;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private CommonResourceGroupUIController m_resourceGroupCtrl;

	[AutoBind("./StageListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./StageListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scroll;

	[AutoBind("./CreateTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_teamBtn;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainButton;

	[AutoBind("./SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sweepButton;

	private UIToggleGroup m_toggleGroup = new UIToggleGroup();

	private List<SpiritLightTabItemUIController> m_tabTimeList = new List<SpiritLightTabItemUIController>();

	private List<UnchartedGroupInfo> m_groupInfoList = new List<UnchartedGroupInfo>();

	private SpiritLightGroupInfo m_selectedGroupInfo;

	protected override GameObjectPool itemPool => m_itemPool;

	protected override ScrollRect scroll => m_scroll;

	protected override Button returnBtn => m_returnBtn;

	protected override Button explainBtn => m_explainBtn;

	protected override Button teamBtn => m_teamBtn;

	protected override Button quickBtn => m_mainButton;

	protected override CommonResourceGroupUIController resourceGroupCtrl => m_resourceGroupCtrl;

	public SpiritLightGroupInfo selectedGroupInfo => m_selectedGroupInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitTabCtrl(m_toggleObj1, 1);
		InitTabCtrl(m_toggleObj2, 2);
		InitTabCtrl(m_toggleObj3, 3);
		InitTabCtrl(m_toggleObj4, 4);
		InitTabCtrl(m_toggleObj5, 5);
		InitTabCtrl(m_toggleObj6, 6);
		m_toggleGroup.actionOnSelectionChanged = OnToggleSelectionChanged;
	}

	private void InitTabCtrl(GameObject _1, int _1)
	{
		SpiritLightTabItemUIController spiritLightTabItemUIController = GameObjectUtility.AddControllerToGameObject<SpiritLightTabItemUIController>(_1);
		spiritLightTabItemUIController.UpdateView(Singleton<UnchartedManager>.Instance.GetGroupInfo(GameFunctionType.GameFunctionType_SpiritLight, _1) as SpiritLightGroupInfo);
		m_tabTimeList.Add(spiritLightTabItemUIController);
		m_toggleGroup.AddToggle(spiritLightTabItemUIController);
	}

	public void UpdateView()
	{
		Singleton<UnchartedManager>.Instance.UpdateState(GameFunctionType.GameFunctionType_SpiritLight);
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		m_groupInfoList.Clear();
		m_groupInfoList.AddRange(Singleton<UnchartedManager>.Instance.GetGroupList(GameFunctionType.GameFunctionType_SpiritLight));
		for (int i = 0; i < m_tabTimeList.Count; i++)
		{
			m_tabTimeList.get_Item(i).RefreshLockState();
		}
		RefreshResourceGroup();
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	protected override UnchartedDailyTrainItemUIController AddItemComponent(GameObject _1)
	{
		return GameObjectUtility.AddControllerToGameObject<SpiritLightTrainItemUIController>(_1);
	}

	private void OnToggleSelectionChanged(int _1)
	{
		m_selectedGroupInfo = null;
		SpiritLightTabItemUIController valueSafelyByLast = m_tabTimeList.GetValueSafelyByLast(_1);
		if (valueSafelyByLast != null)
		{
			m_selectedGroupInfo = valueSafelyByLast.groupInfo;
		}
		RefreshItemList(m_selectedGroupInfo, _1: true);
	}

	public void Select(int _1)
	{
		List<int> list = GameStaticVar.gamePlayer._0024ESD(SecretsCopyType.SecretsCopyType_SpiritLight);
		bool flag = false;
		UnchartedGroupInfo unchartedGroupInfo = m_groupInfoList.Find((UnchartedGroupInfo unchartedGroupInfo2) => unchartedGroupInfo2.id == _1);
		if (unchartedGroupInfo != null)
		{
			unchartedGroupInfo.UpdateState(list);
			flag = unchartedGroupInfo.isOpened;
		}
		if (!flag)
		{
			foreach (UnchartedGroupInfo groupInfo in m_groupInfoList)
			{
				groupInfo.UpdateState(list);
				if (groupInfo.isOpened)
				{
					unchartedGroupInfo = groupInfo;
					break;
				}
			}
		}
		int num = -1;
		if (unchartedGroupInfo != null)
		{
			num = m_groupInfoList.IndexOf(unchartedGroupInfo);
		}
		m_toggleGroup.Select(num, _1: true);
	}

	public void UpdateRedMark()
	{
		foreach (SpiritLightTabItemUIController tabTime in m_tabTimeList)
		{
			tabTime.UpdateRedMark();
		}
	}
}
