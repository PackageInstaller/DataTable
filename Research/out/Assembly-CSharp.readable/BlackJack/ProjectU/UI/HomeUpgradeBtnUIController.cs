using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeUpgradeBtnUIController : UIControllerBase
{
	private HomeBuilding m_homeBuilding;

	public Action GoAction;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bt;

	[AutoBind("./Root/CountDown/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Root/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	[AutoBind("./Root/Upgrade/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	public UIIntent Intent { get; private set; }

	public HomeBuildingType HomeBuildingType { get; private set; }

	public static HomeUpgradeBtnUIController CreateItemIcon(Transform p1, UIIntent p2, HomeBuildingType p3, Action p4)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_homeCommonUpgradeBtnUIResPath), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		HomeUpgradeBtnUIController homeUpgradeBtnUIController = GameObjectUtility.AddControllerToGameObject<HomeUpgradeBtnUIController>(gameObject);
		homeUpgradeBtnUIController.Initlize(typeof(HomeUpgradeBtnUIController).Name, p2: true);
		homeUpgradeBtnUIController.SetInfo(p2, p3);
		homeUpgradeBtnUIController.SetGoAction(p4);
		return homeUpgradeBtnUIController;
	}

	public static HomeUpgradeBtnUIController CreateItemIcon(Transform p1, int p2 = 0)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_homeCommonUpgradeBtnUIResPath), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		HomeUpgradeBtnUIController homeUpgradeBtnUIController = GameObjectUtility.AddControllerToGameObject<HomeUpgradeBtnUIController>(gameObject);
		homeUpgradeBtnUIController.Initlize(typeof(HomeUpgradeBtnUIController).Name, p2: true);
		homeUpgradeBtnUIController.ShowLevel(p2);
		return homeUpgradeBtnUIController;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bt.onClick.AddListener(OnClickCb);
		Singleton<EventManager>.Instance._0024Wob<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
		GameStaticVar.playerContext.EventOnHomeBuildingUpgradeCancelAck += PlayerContextOnEventOnHomeBuildingUpgradeCancelAck;
	}

	private void PlayerContextOnEventOnHomeBuildingUpgradeCancelAck(int p1, int p2, List<BagItem> p3)
	{
		UpdateStatus();
	}

	public void ShowLevel(int p1)
	{
		m_uiStateCtrl.SetToUIStateExtra("Normal");
		m_levelText.text = UIUtility.GetComplexChineseNumber(p1);
	}

	private new void OnDestroy()
	{
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnHomeBuildingUpgradeCancelAck -= PlayerContextOnEventOnHomeBuildingUpgradeCancelAck;
		}
		Singleton<EventManager>.Instance._0024zob<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
		GoAction = null;
	}

	public void SetInfo(UIIntent p1, HomeBuildingType p2)
	{
		Intent = p1;
		HomeBuildingType = p2;
		UpdateStatus();
	}

	public void SetGoAction(Action p1)
	{
		GoAction = p1;
	}

	public void UpdateStatus()
	{
		m_homeBuilding = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(HomeBuildingType);
		if (m_homeBuilding == null)
		{
			Debug.LogWarning("HomeUpgradeBtnUIController type: " + HomeBuildingType.ToString() + " is null !!!");
			return;
		}
		ShowInternal();
		UpdateRedPoint();
	}

	private void ShowInternal()
	{
		m_levelText.text = UIUtility.GetComplexChineseNumber(m_homeBuilding.Level);
		string p = "Normal";
		HomeBuildingState state = m_homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime());
		if (m_homeBuilding.Level == m_homeBuilding.GetMaxLevel())
		{
			m_uiStateCtrl.SetToUIStateExtra(p);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		if (state == HomeBuildingState.InLevelUp)
		{
			p = "CountDown";
			SetTimeTxt();
		}
		else
		{
			p = "Normal";
			int p2 = 0;
			if (GameStaticVar.gamePlayer._0024cce(m_homeBuilding.GetId(), out p2))
			{
				p = "Upgrade";
			}
		}
		m_uiStateCtrl.SetToUIStateExtra(p);
	}

	private void SetTimeTxt()
	{
		TimeSpan p = m_homeBuilding.LevelUpEndTime - GameStaticVar.playerContext.GetCurrServerTime();
		m_timeText.text = UIUtility.TimeSpanToStringHMS(p);
	}

	private void UpdateRedPoint()
	{
		int p = 0;
		bool p2 = GameStaticVar.gamePlayer._0024cce(m_homeBuilding.GetId(), out p);
		m_redMark.SetActiveSafely(p2);
	}

	private void OnClickCb()
	{
		if (GoAction != null)
		{
			GoAction();
		}
		if (m_homeBuilding == null)
		{
			Debug.LogError("in upgradeBtn, homeBuilding info is null !!!");
		}
		else if (m_homeBuilding.IsBuildingLevelMax())
		{
			BuildingMaxLevelReminderUITask.StartUITask(Intent, HomeBuildingType);
		}
		else
		{
			BuildingUpgradeDescUITask.StartUITask(Intent, HomeBuildingType);
		}
	}

	private void HomeBuildingUpgrade(HomeBuildingType p1)
	{
		UpdateStatus();
	}

	private void Update()
	{
		if (m_homeBuilding != null && m_homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime()) == HomeBuildingState.InLevelUp)
		{
			SetTimeTxt();
		}
	}
}
