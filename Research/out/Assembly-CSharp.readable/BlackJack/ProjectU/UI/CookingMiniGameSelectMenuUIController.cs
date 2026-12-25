using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingMiniGameSelectMenuUIController : UIControllerBase
{
	private CookingGameFastTrackUIController m_autoCookPanelCtrl;

	private CookingGameSecretDishPanel m_secretDishPanelCtrl;

	private CookingGameMenuItemUIController m_curSelectedItem;

	private CookingHomeBuilding m_cookingInterface;

	private GameObjectPool<CookingGameMenuItemUIController> m_foodOptionPool = new GameObjectPool<CookingGameMenuItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Component/FasttrackPanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_autoCookPanelState;

	[AutoBind("./FasttrackButton/RemindGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bubbleState;

	[AutoBind("./FasttrackButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_autoCookButtonState;

	[AutoBind("./Detail/ScrollView/Viewport/Content/MissionItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_foodOption;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_foodOptionParent;

	[AutoBind("./Detail/LimitTag/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_secretValue;

	[AutoBind("./Detail/LimitTag/LimitText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_secretLimitValue;

	[AutoBind("./PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startCookingButton;

	[AutoBind("./FasttrackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_autoCookingButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./AchievementsButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_achievementButton;

	[AutoBind("./StoreageButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_storageButton;

	[AutoBind("./AchievementsButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_redPoint;

	[AutoBind("./FasttrackButton/RemindGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_remindGroup;

	[AutoBind("./FasttrackButton/RemindGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remindText;

	[AutoBind("./Component/FasttrackPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fasttrackPanel;

	[AutoBind("./Component/KeyTipsPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_keyTipsPanel;

	public event Action<int, int> EventOnAutoCookStart;

	public event Action<UIControllerBase> EventOnItemIconClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_foodOption.SetActiveSafely(p2: false);
		m_foodOptionPool.Setup(m_foodOption.gameObject, m_foodOptionParent);
		m_foodOption.SetActiveSafely(p2: false);
		m_autoCookPanelCtrl = GameObjectUtility.AddControllerToGameObject<CookingGameFastTrackUIController>(m_fasttrackPanel);
		m_autoCookPanelCtrl.EventOnConfirmAutoCookFood += OnAutoCookPanelConfirmClicked;
		m_autoCookPanelCtrl.SetActiveSafely(p2: false);
		m_secretDishPanelCtrl = GameObjectUtility.AddControllerToGameObject<CookingGameSecretDishPanel>(m_keyTipsPanel);
	}

	public UIProcess CreateMainUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateAutoCookUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_autoCookPanelState, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<ConfigDataFoodInfo> p1, CookingHomeBuilding p2)
	{
		m_cookingInterface = p2;
		m_foodOptionPool.Deactive();
		foreach (ConfigDataFoodInfo item in p1)
		{
			CookingGameMenuItemUIController cookingGameMenuItemUIController = m_foodOptionPool.Allocate(out var p3);
			if (p3)
			{
				cookingGameMenuItemUIController.InitItemIconController(OnIngredientItemIconClicked);
				cookingGameMenuItemUIController.EventOnItemClicked += OnFoodOptionClicked;
				cookingGameMenuItemUIController.EventOnSecretRecipeIconClicked += OnSecretBtnClicked;
			}
			cookingGameMenuItemUIController.UpdateView(item, p2);
		}
		m_secretValue.text = p2.GetDailyCookingDeliciousCount().ToString();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeCookingDelicousDailyLimit);
		m_secretLimitValue.text = $"/{configDataConfigableConstInt}";
		if (m_foodOptionPool.GetList().Count == 0)
		{
			Debug.LogError("CookingMiniGameSelectMenuUIController :: UpdateView : No food recipe has been unlocked");
			return;
		}
		if (m_curSelectedItem == null)
		{
			CookingGameMenuItemUIController p4 = m_foodOptionPool.GetList().get_Item(0);
			Select(p4);
		}
		else
		{
			Select(m_curSelectedItem);
		}
		UpdateAchievementRedPoint();
	}

	public void UpdateStorageButton(bool p1)
	{
		m_storageButton.SetActiveSafely(p1);
	}

	public void UpdateAchievementRedPoint()
	{
		m_redPoint.SetActiveSafely(MiniGameUtility.IsAnyCookingGameAchievementReceivable());
	}

	public bool IsAnyFoodCookable()
	{
		return m_curSelectedItem != null;
	}

	public bool IsCurSelectedItemCanAutoCook()
	{
		if (m_curSelectedItem == null)
		{
			return false;
		}
		return m_cookingInterface.CanAutoCookFood(m_curSelectedItem.m_foodCfg.ID);
	}

	public ConfigDataFoodInfo GetCurSelectedFoodCfg()
	{
		return m_curSelectedItem.m_foodCfg;
	}

	public int GetCurSelectedFoodId()
	{
		return m_curSelectedItem.m_foodCfg.ID;
	}

	private void OnAutoCookPanelConfirmClicked(int p1, int p2)
	{
		if (EventOnAutoCookStart != null)
		{
			EventOnAutoCookStart(p1, p2);
		}
	}

	private void OnIngredientItemIconClicked(UIControllerBase p1)
	{
		if (EventOnItemIconClicked != null)
		{
			EventOnItemIconClicked(p1);
		}
	}

	private void OnSecretBtnClicked(CookingGameMenuItemUIController p1)
	{
		ConfigDataFoodInfo foodCfg = p1.m_foodCfg;
		m_secretDishPanelCtrl.UpdateView(foodCfg, m_cookingInterface);
	}

	private void OnFoodOptionClicked(CookingGameMenuItemUIController p1)
	{
		Select(p1);
	}

	private void Select(CookingGameMenuItemUIController p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_curSelectedItem = p1;
		foreach (CookingGameMenuItemUIController item in m_foodOptionPool.GetList())
		{
			item.SetNormalState();
		}
		p1.SetSelectState();
		UpdateAutoCookStatus(m_cookingInterface, p1.m_foodCfg);
		UpdateAutoCookPanel(m_cookingInterface, p1.m_foodCfg);
	}

	private void UpdateAutoCookStatus(CookingHomeBuilding p1, ConfigDataFoodInfo p2)
	{
		bool flag = p1.CanAutoCookFood(p2.ID);
		m_remindGroup.SetActiveSafely(flag);
		m_autoCookButtonState.SetToUIStateExtra(flag ? "Normal" : "Grey");
		bool flag2 = HomeUpgradeUtility.IsNeedMaterialSufficient(p2.Materials, out var _);
		if (!flag)
		{
			m_bubbleState.SetActiveSafely(p2: false);
		}
		else
		{
			m_bubbleState.SetToUIStateExtra(flag2 ? "Normal" : "Lack");
		}
		m_remindText.text = MiniGameUtility.CalcMaxAutoCookableDish(p2, p1).ToString();
	}

	public void UpdateAutoCookPanel()
	{
		UpdateAutoCookPanel(m_cookingInterface, m_curSelectedItem.m_foodCfg);
	}

	private void UpdateAutoCookPanel(CookingHomeBuilding p1, ConfigDataFoodInfo p2)
	{
		m_autoCookPanelCtrl.UpdateView(p2, p1);
	}
}
