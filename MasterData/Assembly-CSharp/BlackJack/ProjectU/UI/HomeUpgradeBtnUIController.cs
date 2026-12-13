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

	public static HomeUpgradeBtnUIController CreateItemIcon(Transform _1, UIIntent _1, HomeBuildingType _1, Action _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_homeCommonUpgradeBtnUIResPath), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		HomeUpgradeBtnUIController homeUpgradeBtnUIController = GameObjectUtility.AddControllerToGameObject<HomeUpgradeBtnUIController>(gameObject);
		homeUpgradeBtnUIController.Initlize(typeof(HomeUpgradeBtnUIController).Name, _1: true);
		homeUpgradeBtnUIController.SetInfo(_1, _1);
		homeUpgradeBtnUIController.SetGoAction(_1);
		return homeUpgradeBtnUIController;
	}

	public static HomeUpgradeBtnUIController CreateItemIcon(Transform _1, int _1 = 0)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_homeCommonUpgradeBtnUIResPath), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		HomeUpgradeBtnUIController homeUpgradeBtnUIController = GameObjectUtility.AddControllerToGameObject<HomeUpgradeBtnUIController>(gameObject);
		homeUpgradeBtnUIController.Initlize(typeof(HomeUpgradeBtnUIController).Name, _1: true);
		homeUpgradeBtnUIController.ShowLevel(_1);
		return homeUpgradeBtnUIController;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bt.onClick.AddListener(OnClickCb);
		Singleton<EventManager>.Instance._0024nNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
		GameStaticVar.playerContext.EventOnHomeBuildingUpgradeCancelAck += PlayerContextOnEventOnHomeBuildingUpgradeCancelAck;
	}

	private void PlayerContextOnEventOnHomeBuildingUpgradeCancelAck(int _1, int _1, List<BagItem> _1)
	{
		UpdateStatus();
	}

	public void ShowLevel(int _1)
	{
		m_uiStateCtrl.SetToUIStateExtra("Normal");
		m_levelText.text = UIUtility.GetComplexChineseNumber(_1);
	}

	private new void OnDestroy()
	{
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnHomeBuildingUpgradeCancelAck -= PlayerContextOnEventOnHomeBuildingUpgradeCancelAck;
		}
		Singleton<EventManager>.Instance._0024PNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
		GoAction = null;
	}

	public void SetInfo(UIIntent _1, HomeBuildingType _1)
	{
		Intent = _1;
		HomeBuildingType = _1;
		UpdateStatus();
	}

	public void SetGoAction(Action _1)
	{
		GoAction = _1;
	}

	public void UpdateStatus()
	{
		m_homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(HomeBuildingType);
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
		string text = "Normal";
		HomeBuildingState state = m_homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime());
		if (m_homeBuilding.Level == m_homeBuilding.GetMaxLevel())
		{
			m_uiStateCtrl.SetToUIStateExtra(text);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		if (state == HomeBuildingState.InLevelUp)
		{
			text = "CountDown";
			SetTimeTxt();
		}
		else
		{
			text = "Normal";
			int  = 0;
			if (GameStaticVar.gamePlayer._0024IVD(m_homeBuilding.GetId(), out ))
			{
				text = "Upgrade";
			}
		}
		m_uiStateCtrl.SetToUIStateExtra(text);
	}

	private void SetTimeTxt()
	{
		TimeSpan timeSpan = m_homeBuilding.LevelUpEndTime - GameStaticVar.playerContext.GetCurrServerTime();
		m_timeText.text = UIUtility.TimeSpanToStringHMS(timeSpan);
	}

	private void UpdateRedPoint()
	{
		int  = 0;
		bool flag = GameStaticVar.gamePlayer._0024IVD(m_homeBuilding.GetId(), out );
		m_redMark.SetActiveSafely(flag);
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

	private void HomeBuildingUpgrade(HomeBuildingType _1)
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
