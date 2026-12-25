using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerUIController : UIControllerBase
{
	private List<XuanYuanSwordTowerStepUIController> m_waypointCtrls = new List<XuanYuanSwordTowerStepUIController>();

	private XuanYuanSwordTowerWangzuoUIController m_wangzuoCtrl;

	private PlayerCurrencyUIController m_energyCtrl;

	private List<ClimbTowerWayPointInitInfo> m_tmpWaypointIds = new List<ClimbTowerWayPointInitInfo>();

	private int m_towerId;

	private const string m_wangzuoPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/Wangzuo.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./AdvanceState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_advanceCtrl;

	[AutoBind("./ColorStateBack", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stoneColorCtrl;

	[AutoBind("./FloorsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_floorCtrl;

	[AutoBind("./Throne", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wangzuo;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./ResurrectionButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviveBtn;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgCtrl;

	[AutoBind("./BG/BGImagesScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bgScroll;

	[AutoBind("./ButtonGroup/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailBtn;

	[AutoBind("./CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./StoneGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_towerStepParent;

	[AutoBind("./StoneGroup/ItemGroup/ItemCopy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_towerStepItem;

	[AutoBind("./StoneGroup/LittlePeople", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_littlePeople;

	[AutoBind("./StoneGroup/ImageUp/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_areaText;

	[AutoBind("./StoneGroup/ImageUp/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stepText;

	[AutoBind("./StoneGroup/ImageUp/LayerText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_diffcultText;

	[AutoBind("./StoneGroup/DescBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_diffcultBtn;

	[AutoBind("./StoneGroup/DescDetail/clickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_diffcultCloseBtn;

	[AutoBind("./StoneGroup/DescDetail/DetailScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_difficultContentRect;

	[AutoBind("./BigStoneGroup/ItemDummy/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_middleWaypoint;

	[AutoBind("./BigStoneGroup/LittleItemDummy1/Item (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftWaypoint;

	[AutoBind("./BigStoneGroup/LittleItemDummy2/Item (2)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightWaypoint;

	[AutoBind("./ButtonGroup/EnergyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currencyReduceCtrl;

	[AutoBind("./ButtonGroup/EnergyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currencyBtn;

	[AutoBind("./ButtonGroup/EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currency15Value;

	[AutoBind("./GoldenGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energy;

	[AutoBind("./GoldenGroup/Golden1/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currency14Icon;

	[AutoBind("./GoldenGroup/Golden1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currency14Value;

	[AutoBind("./GoldenGroup/Golden1/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currency14BtnTip;

	private XuanYuanSwordTowerWangzuoUIController wangzuoCtrl
	{
		get
		{
			if (null != m_wangzuoCtrl)
			{
				return m_wangzuoCtrl;
			}
			if (!XuanYuanSwordTowerEvents.IsInLastWaypoint(m_towerId))
			{
				return null;
			}
			GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/Wangzuo.prefab"), m_wangzuo.transform);
			m_wangzuoCtrl = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTowerWangzuoUIController>(p);
			m_wangzuoCtrl.SetButtonClickListener("m_clickBtn", OnWaypointClickEvent);
			return m_wangzuoCtrl;
		}
	}

	public event Action<ClimbTowerWayPointInitInfo, Vector3, Vector2> eventOnWaypointClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (null != m_middleWaypoint)
		{
			m_waypointCtrls.Add(GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTowerStepUIController>(m_middleWaypoint));
		}
		if (null != m_leftWaypoint)
		{
			m_waypointCtrls.Add(GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTowerStepUIController>(m_leftWaypoint));
		}
		if (null != m_rightWaypoint)
		{
			m_waypointCtrls.Add(GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTowerStepUIController>(m_rightWaypoint));
		}
		for (int i = 0; i < m_waypointCtrls.Count; i++)
		{
			m_waypointCtrls.get_Item(i).SetButtonClickListener("m_clickBtn", OnWaypointClickEvent);
		}
		m_energyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_energy);
		m_energyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		UIUtility.SetItemIcon(m_currency14Icon, 14, ItemType.ItemType_Currency);
		m_currencyBtn.OnClick.AddListener(OnCurrency15TipBtnClick);
		m_currency14BtnTip.OnClick.AddListener(OnCurrency14TipBtnClick);
		SetButtonClickListener("m_diffcultBtn", OnDifficultyBtnClick);
		SetButtonClickListener("m_diffcultCloseBtn", OnDifficultyCloseBtnClick);
		m_difficultContentRect.GetChild(0).gameObject.AddComponent<XuanYuanSelectDifficultyItemUIController>();
	}

	public void UpdateWaypointInfo(int p1)
	{
		m_towerId = p1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IClimbTowerGame climbTowerGame = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (climbTowerGame == null)
		{
			return;
		}
		UpdateCurrency();
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		m_tmpWaypointIds.Clear();
		ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo = null;
		if (currEventInfo != null && !currEventInfo.IsCompleted)
		{
			climbTowerWayPointInitInfo = new ClimbTowerWayPointInitInfo();
			climbTowerWayPointInitInfo.WayPointId = climbTowerGame.GetCurrWayPointId();
			climbTowerWayPointInitInfo.InitEventId = currEventInfo.EventId;
			m_tmpWaypointIds.Add(climbTowerWayPointInitInfo);
		}
		else
		{
			IEnumerable<ClimbTowerWayPointInitInfo> nextFloorWayPointInitInfos = climbTowerGame.GetNextFloorWayPointInitInfos();
			int p2 = 0;
			foreach (ClimbTowerWayPointInitInfo item in nextFloorWayPointInitInfos)
			{
				bool flag = projectUPlayerContext.GamePlayer._0024kpD(p1, item.WayPointId, out p2);
				ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(item.InitEventId);
				if (flag || !configDataClimbTowerEventInfo.IsHideWayPoint)
				{
					m_tmpWaypointIds.Add(item);
				}
			}
		}
		climbTowerWayPointInitInfo = ((m_tmpWaypointIds.Count > 0) ? m_tmpWaypointIds.get_Item(0) : null);
		if (XuanYuanSwordTowerEvents.IsInLastWaypoint(m_towerId) && null != wangzuoCtrl)
		{
			int p3 = 0;
			foreach (ClimbTowerWayPointInitInfo tmpWaypointId in m_tmpWaypointIds)
			{
				if (projectUPlayerContext.GamePlayer._0024kpD(p1, tmpWaypointId.WayPointId, out p3))
				{
					climbTowerWayPointInitInfo = tmpWaypointId;
					break;
				}
			}
			wangzuoCtrl.UpdateWaypointInfo(climbTowerWayPointInitInfo);
		}
		else
		{
			for (int i = 0; i < m_waypointCtrls.Count; i++)
			{
				ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo2 = ((m_tmpWaypointIds.Count > i) ? m_tmpWaypointIds.get_Item(i) : null);
				m_waypointCtrls.get_Item(i).transform.parent.SetActiveSafely(climbTowerWayPointInitInfo2 != null);
				if (climbTowerWayPointInitInfo2 != null)
				{
					m_waypointCtrls.get_Item(i).UpdateWaypointInfo(climbTowerWayPointInitInfo2);
				}
			}
		}
		int num = ((climbTowerWayPointInitInfo != null) ? ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(climbTowerWayPointInitInfo.WayPointId) : null)?.Level ?? 1;
		m_bgCtrl.SetToUIStateExtra(num switch
		{
			3 => "Hard", 
			2 => "Normal", 
			_ => "Easy", 
		}, p2: false, p3: false);
		m_reviveBtn.SetActiveSafely(XuanYuanSwordTowerEvents.CanReviveChar(m_towerId));
		m_diffcultText.text = climbTowerGame.GetDifficulty().ToString();
	}

	public CommonUIStateEffectProcess PlayEnterWayPointDisappearState(int p1)
	{
		if (XuanYuanSwordTowerEvents.IsInLastWaypoint(m_towerId))
		{
			return null;
		}
		XuanYuanSwordTowerStepUIController xuanYuanSwordTowerStepUIController = null;
		XuanYuanSwordTowerStepUIController xuanYuanSwordTowerStepUIController2 = null;
		for (int i = 0; i < m_waypointCtrls.Count; i++)
		{
			if (m_waypointCtrls.get_Item(i).gameObject.activeInHierarchy && m_waypointCtrls.get_Item(i).m_waypointInfo.WayPointId != p1)
			{
				if (null == xuanYuanSwordTowerStepUIController)
				{
					xuanYuanSwordTowerStepUIController = m_waypointCtrls.get_Item(i);
				}
				else if (null == xuanYuanSwordTowerStepUIController2)
				{
					xuanYuanSwordTowerStepUIController2 = m_waypointCtrls.get_Item(i);
				}
			}
		}
		CommonUIStateEffectProcess result = null;
		if (null != xuanYuanSwordTowerStepUIController && null != xuanYuanSwordTowerStepUIController2)
		{
			result = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(xuanYuanSwordTowerStepUIController.m_stateCtrl, "Disappear"), new UIPlayingEffectInfo(xuanYuanSwordTowerStepUIController2.m_stateCtrl, "Disappear"));
		}
		else if (null != xuanYuanSwordTowerStepUIController)
		{
			result = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(xuanYuanSwordTowerStepUIController.m_stateCtrl, "Disappear"));
		}
		return result;
	}

	public void UpdateAreaStep(int p1, int p2, int p3)
	{
		m_stepText.text = $"{p2}/{p3}";
		m_areaText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanTowerArea), UIUtility.GetChineseNumbers(p1));
	}

	public void UpdateBgStoneColor(int p1, int p2)
	{
		float bgScrollNormalPos = XuanYuanSwordTowerEvents.GetBgScrollNormalPos(p1, p2);
		m_stoneColorCtrl.SetToUIStateExtra((bgScrollNormalPos > 0.85f) ? "Dark" : "Normal");
		for (int i = 0; i < m_waypointCtrls.Count; i++)
		{
			m_waypointCtrls.get_Item(i).m_colorStateCtrl.SetToUIStateExtra((bgScrollNormalPos > 0.95f) ? "Dark" : "Normal");
		}
	}

	public void ShowAreaUIState(int p1)
	{
		Transform transform = ((null != m_floorCtrl) ? m_floorCtrl.transform.Find("Text") : null);
		Text text = ((null != transform) ? transform.GetComponent<Text>() : null);
		if (null != text)
		{
			text.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanEnterAreaTip), UIUtility.GetChineseNumbers(p1));
		}
		m_floorCtrl.SetToUIStateExtra("ShowWithoutItem");
	}

	public void ShowEnterTowerResource(int p1)
	{
		m_floorCtrl.SetToUIStateExtra("Show");
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (climbTowerGame == null)
		{
			return;
		}
		Transform transform = ((null != m_floorCtrl) ? m_floorCtrl.transform.Find("Text") : null);
		Text text = ((null != transform) ? transform.GetComponent<Text>() : null);
		if (null != text)
		{
			text.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanSwordDifficulty), UIUtility.GetChineseNumbers(climbTowerGame.GetDifficulty()));
		}
		Transform transform2 = m_floorCtrl.transform.Find("ItemGroup/Item1/Text");
		Transform transform3 = m_floorCtrl.transform.Find("ItemGroup/Item2");
		if (null != transform2)
		{
			CurrencyType p2 = CurrencyType.CurrencyType_ClimbTowerCoin2;
			int gameCurrencyCount = climbTowerGame.GetGameCurrencyCount(p2);
			transform2.parent.SetActiveSafely(gameCurrencyCount > 0);
			if (gameCurrencyCount > 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)p2);
				transform2.GetComponent<Text>().text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey) + "+" + gameCurrencyCount;
			}
		}
		if (!(null != transform3))
		{
			return;
		}
		IEnumerable<KeyValuePair<int, int>> gameTreasureCards = climbTowerGame.GetGameTreasureCards();
		transform3.SetActiveSafely(gameTreasureCards.Count() > 0);
		if (gameTreasureCards.Count() > 0)
		{
			ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(gameTreasureCards.ElementAt(0).Key);
			Transform transform4 = transform3.Find("Text");
			Transform transform5 = transform3.Find("ImageIcon");
			if (null != transform4 && configDataClimbTowerTreasureCardInfo != null)
			{
				transform4.GetComponent<Text>().text = ConfigDataUtils._0024Shb(configDataClimbTowerTreasureCardInfo.NameStrKey);
			}
			if (null != transform5 && configDataClimbTowerTreasureCardInfo != null)
			{
				transform5.GetComponent<Image>().sprite = AssetUtility.GetSprite(configDataClimbTowerTreasureCardInfo.Icon);
			}
		}
	}

	public void UpdateCurrency(bool p1 = false)
	{
		m_energyCtrl.UpdatePlayerResource();
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(m_towerId) : null);
		if (climbTowerGame != null)
		{
			if (p1)
			{
				m_currencyReduceCtrl.SetToUIStateExtra("MinusOne");
			}
			m_currency14Value.text = climbTowerGame.GetGameCurrencyCount(CurrencyType.CurrencyType_ClimbTowerCoin).ToString();
			m_currency15Value.text = climbTowerGame.GetGameCurrencyCount(CurrencyType.CurrencyType_ClimbTowerCoin2).ToString();
		}
	}

	public CommonUIStateEffectProcess PlayEnterWayPointBeforeState()
	{
		CommonUIStateEffectProcess result = null;
		if (XuanYuanSwordTowerEvents.IsInLastWaypoint(m_towerId))
		{
			if (null != wangzuoCtrl && wangzuoCtrl.m_waypointInfo != null && !XuanYuanSwordTowerEvents.IsEventType(wangzuoCtrl.m_waypointInfo.InitEventId, ClimbTowerEventType.ClimbTowerEventType_Dialog))
			{
				result = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(wangzuoCtrl.m_stateCtrl, "Entry", p3: false, p4: true));
			}
		}
		else
		{
			result = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_advanceCtrl, "Before", p3: false, p4: true));
		}
		return result;
	}

	public void PlayEnterWayPointAfterState(bool p1)
	{
		string text = ((m_advanceCtrl.GetCurrentUIState() != null) ? m_advanceCtrl.GetCurrentUIState().StateName : string.Empty);
		if (XuanYuanSwordTowerEvents.IsInLastWaypoint(m_towerId))
		{
			if (text == "Before")
			{
				m_advanceCtrl.SetToUIStateExtra("After", p2: true, p3: false);
			}
			if (null != wangzuoCtrl)
			{
				wangzuoCtrl.SetActiveSafely(p2: true);
				wangzuoCtrl.m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
			}
		}
		else
		{
			if (null != wangzuoCtrl)
			{
				wangzuoCtrl.Hide();
			}
			if ((text == "Before") | p1)
			{
				m_advanceCtrl.SetToUIStateExtra("After", p2: false, p1);
			}
		}
	}

	public void CheckAndTurnBlack()
	{
		if (XuanYuanSwordTowerEvents.IsInLastWaypoint(m_towerId) && null != wangzuoCtrl)
		{
			wangzuoCtrl.Hide();
			m_advanceCtrl.SetToUIStateExtra("Before", p2: true, p3: false);
		}
	}

	public void GetCenterWaypointInfo(out Vector3 p1, out Vector2 p2)
	{
		p2 = new Vector2(575f, 0f);
		p1 = m_waypointCtrls.get_Item(0).transform.position;
	}

	private void OnWaypointClickEvent(UIControllerBase p1)
	{
		ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo = null;
		XuanYuanSwordTowerStepUIController xuanYuanSwordTowerStepUIController = p1 as XuanYuanSwordTowerStepUIController;
		XuanYuanSwordTowerWangzuoUIController xuanYuanSwordTowerWangzuoUIController = p1 as XuanYuanSwordTowerWangzuoUIController;
		if (null != xuanYuanSwordTowerStepUIController)
		{
			climbTowerWayPointInitInfo = xuanYuanSwordTowerStepUIController.m_waypointInfo;
		}
		else
		{
			climbTowerWayPointInitInfo = ((null != xuanYuanSwordTowerWangzuoUIController) ? xuanYuanSwordTowerWangzuoUIController.m_waypointInfo : null);
		}
		if (eventOnWaypointClick != null)
		{
			bool flag = ((null == xuanYuanSwordTowerStepUIController) ? p1.transform.position : p1.transform.parent.parent.worldToLocalMatrix.MultiplyPoint3x4(p1.transform.position)).x >= 20f;
			float num = Mathf.Min(b: p1.GetComponent<RectTransform>().localScale.x, a: p1.transform.parent.GetComponent<RectTransform>().localScale.x);
			Vector2 arg = (flag ? new Vector2(0f - (220f * num + 355f), 0f) : new Vector2(220f * num + 355f, 0f));
			eventOnWaypointClick(climbTowerWayPointInitInfo, p1.transform.position, arg);
		}
		if (null == xuanYuanSwordTowerStepUIController)
		{
			return;
		}
		for (int i = 0; i < m_waypointCtrls.Count; i++)
		{
			if (m_waypointCtrls.get_Item(i) != p1 && m_waypointCtrls.get_Item(i).gameObject.activeInHierarchy)
			{
				m_waypointCtrls.get_Item(i).SetSelectState(p1: false);
			}
			else if (m_waypointCtrls.get_Item(i) == p1 && m_waypointCtrls.get_Item(i).gameObject.activeInHierarchy)
			{
				m_waypointCtrls.get_Item(i).SetSelectState(p1: true);
			}
		}
	}

	private void OnCurrency15TipBtnClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType.ItemType_Currency, 15, m_currencyBtn.gameObject);
	}

	private void OnCurrency14TipBtnClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType.ItemType_Currency, 14, m_currency14BtnTip.gameObject);
	}

	private void OnDifficultyBtnClick(UIControllerBase p1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(m_towerId) : null);
		if (climbTowerGame == null)
		{
			return;
		}
		CommonUIStateController component = m_diffcultBtn.GetComponent<CommonUIStateController>();
		string text = (component.CheckCurrentUIState("Show") ? "Close" : "Show");
		component.SetToUIStateExtra(text);
		if (!(text == "Show"))
		{
			return;
		}
		int num = climbTowerGame.GetDifficulty() + 1;
		if (m_difficultContentRect.childCount > num)
		{
			for (int i = num; i < m_difficultContentRect.childCount; i++)
			{
				m_difficultContentRect.GetChild(i).SetActiveSafely(p2: false);
			}
		}
		for (int j = 0; j < m_difficultContentRect.childCount && j < num; j++)
		{
			m_difficultContentRect.GetChild(j).SetActiveSafely(p2: true);
		}
		Transform child = m_difficultContentRect.GetChild(0);
		int num2 = num - m_difficultContentRect.childCount;
		for (int k = 0; k < num2; k++)
		{
			GameObjectUtility.CreateObject(child.gameObject, m_difficultContentRect);
		}
		for (int l = 0; l < m_difficultContentRect.childCount; l++)
		{
			m_difficultContentRect.GetChild(l).GetComponent<XuanYuanSelectDifficultyItemUIController>().UpdateText("\u3000\u3000\u3000{0}");
		}
	}

	private void OnDifficultyCloseBtnClick(UIControllerBase p1)
	{
		m_diffcultBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("Close");
	}
}
