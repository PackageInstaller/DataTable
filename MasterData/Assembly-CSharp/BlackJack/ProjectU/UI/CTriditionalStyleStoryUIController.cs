using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryUIController : UIControllerBase
{
	private Camera m_sceneCamera;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	private List<CTriditionalStyleStoryLevelItemUIController> m_levelItemList = new List<CTriditionalStyleStoryLevelItemUIController>();

	private List<CTriditionalStyleStoryLevelHudItemUIController> m_titleItemList = new List<CTriditionalStyleStoryLevelHudItemUIController>();

	private GameObjectPoolIns m_titlePool = new GameObjectPoolIns();

	private GameObjectPool<CTriditionalStyleStoryLevelItemUIController> m_levelItemPool = new GameObjectPool<CTriditionalStyleStoryLevelItemUIController>();

	private GameObjectPool<CTriditionalStyleStoryCharacterItemUIController> m_characterSignItemPool = new GameObjectPool<CTriditionalStyleStoryCharacterItemUIController>();

	private GameObjectPool<CTriditionalStyleStoryLevelHudItemUIController> m_eventItemPool = new GameObjectPool<CTriditionalStyleStoryLevelHudItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_storyDescStateCtrl;

	[AutoBind("./Root/ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fightButtonStateCtrl;

	[AutoBind("./Root/TextGroup/Text1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelDescText1;

	[AutoBind("./Root/TextGroup/Text2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelDescText2;

	[AutoBind("./Root/ButtonR/BattleButton/HungryGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./Root/ButtonR/BattleButton/HungryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyRoot;

	[AutoBind("./Root/ShopButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_storeRedMark;

	[AutoBind("./Root/WayPointGroup/EventDummy/WayPointItem/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_challengeEntryRedMark;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyRoot;

	[AutoBind("./Root/WayPointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleRoot;

	[AutoBind("./Root/WayPointGroup/WayPointDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleObj;

	[AutoBind("./Root/LevelListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_levelItemScroll;

	[AutoBind("./Root/LevelListPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemRoot;

	[AutoBind("./Root/LevelListPanel/Viewport/Content/LevelItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	[AutoBind("./Root/Prefab/Event", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventTipObj;

	[AutoBind("./Root/Prefab/Sign", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_characterIconObj;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./Root/CardButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_cardButton;

	[AutoBind("./Root/CardButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cardButtonText;

	[AutoBind("./Root/WayPointGroup/EventDummy/WayPointItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activityButton;

	[AutoBind("./Root/ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	public event Action<int, int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyRoot);
		m_titlePool.Setup(m_titleObj, m_titleRoot);
		m_titleObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelItemUIController>(m_levelItemObj);
		m_levelItemPool.Setup(m_levelItemObj, m_levelItemRoot);
		m_levelItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryCharacterItemUIController>(m_characterIconObj);
		m_characterSignItemPool.Setup(m_characterIconObj, m_titleRoot);
		m_characterIconObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelHudItemUIController>(m_eventTipObj);
		m_eventItemPool.Setup(m_eventTipObj, m_titleRoot);
		m_eventTipObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(int p1, int p2, int p3, ILBOperationalActivityBase p4, Camera p5, Dictionary<int, GameObject> p6, GameObject p7)
	{
		m_sceneCamera = p5;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (configDataUnrealSeaSetting.SweepItem == 0)
		{
			m_currencyCtrl.Init(1, null);
		}
		else
		{
			m_currencyCtrl.Init(1, new List<int> { configDataUnrealSeaSetting.SweepItem });
		}
		m_titlePool.Deactive();
		m_titleItemList.Clear();
		Dictionary<string, List<GameObject>> dictionary = new Dictionary<string, List<GameObject>>();
		foreach (ConfigDataUnrealSeaCTriditionalStyleMapPointInfo value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaCTriditionalStyleMapPointInfo().Values)
		{
			if (!p6.ContainsKey(value.ID))
			{
				continue;
			}
			GameObject gameObject = p6.get_Item(value.ID);
			if (!(gameObject != null))
			{
				continue;
			}
			bool p8 = false;
			CTriditionalStyleStoryLevelHudItemUIController cTriditionalStyleStoryLevelHudItemUIController = GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelHudItemUIController>(m_titlePool.Allocate(out p8));
			cTriditionalStyleStoryLevelHudItemUIController.UpdateItem(value.ID, gameObject.gameObject, p5);
			m_titleItemList.Add(cTriditionalStyleStoryLevelHudItemUIController);
			if (value.GroupName != string.Empty)
			{
				if (dictionary.ContainsKey(value.GroupName))
				{
					dictionary.get_Item(value.GroupName).Add(gameObject);
					continue;
				}
				dictionary.set_Item(value.GroupName, new List<GameObject>());
				dictionary.get_Item(value.GroupName).Add(gameObject);
			}
		}
		foreach (string key in dictionary.Keys)
		{
			bool p9 = false;
			CTriditionalStyleStoryLevelGroupHudItemUIController cTriditionalStyleStoryLevelGroupHudItemUIController = GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelGroupHudItemUIController>(m_titlePool.Allocate(out p9));
			cTriditionalStyleStoryLevelGroupHudItemUIController.UpdateItem(key, dictionary.get_Item(key), p5);
			m_titleItemList.Add(cTriditionalStyleStoryLevelGroupHudItemUIController);
		}
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelHudItemUIController>(m_activityButton.gameObject).UpdateItem(0, p7, p5);
		m_activityButton.SetActiveSafely(CTriditionalStyleUtil.IsFuncOpen());
		m_levelItemPool.Deactive();
		m_levelItemList.Clear();
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo.BattleSectionId == 0)
			{
				continue;
			}
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			while (configDataUnrealSeaLevelInfo != null)
			{
				ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement configDataUnrealSeaCTriditionalStyleLevelUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(configDataUnrealSeaLevelInfo.ID);
				if (configDataUnrealSeaCTriditionalStyleLevelUIComplement == null)
				{
					configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
					continue;
				}
				bool p10 = false;
				CTriditionalStyleStoryLevelItemUIController cTriditionalStyleStoryLevelItemUIController = m_levelItemPool.Allocate(out p10);
				if (p10)
				{
					cTriditionalStyleStoryLevelItemUIController.Init(OnLevelItemClick);
					cTriditionalStyleStoryLevelItemUIController.ShowOrHideLevelDetail(p1: false, p2: true);
				}
				cTriditionalStyleStoryLevelItemUIController.UpdateItem(configDataUnrealSeaCTriditionalStyleLevelUIComplement.MapPointId, configDataUnrealSeaLevelInfo.ID, p3);
				m_levelItemList.Add(cTriditionalStyleStoryLevelItemUIController);
				configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
			}
		}
		ResetLevelRootPos(p2);
		m_storyDescStateCtrl.SetToUIStateExtra("Close", p2: true);
		m_storeButton.SetActiveSafely(p4?._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ?? false);
	}

	public void UpdateEventTip(int p1, Dictionary<string, GameObject> p2)
	{
		m_eventItemPool.Deactive();
		List<string> list = new List<string>();
		foreach (ConfigDataUnrealSeaCTriditionalStyleMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaCTriditionalStyleMapFxInfo().Values)
		{
			if (value.SettingId == p1 && value.Type == 1 && p2.ContainsKey(value.Name))
			{
				int p3 = 0;
				if (GameStaticVar.gamePlayer._0024cQD(value.ShowCond, out p3) && (value.HideCond == null || value.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024cQD(value.HideCond, out p3)))
				{
					list.Add(value.Name);
				}
			}
		}
		foreach (string item in list)
		{
			CTriditionalStyleStoryLevelHudItemUIController cTriditionalStyleStoryLevelHudItemUIController = m_eventItemPool.Allocate();
			cTriditionalStyleStoryLevelHudItemUIController.UpdateItem(0, p2.get_Item(item), m_sceneCamera);
			CommonUIStateController component = cTriditionalStyleStoryLevelHudItemUIController.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra("Show");
			}
		}
	}

	public void UpdatePanel(ILBOperationalActivityBase p1, int p2, int p3, GameObject p4)
	{
		m_currencyCtrl.Refresh();
		bool flag = p1?._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ?? false;
		UpdateTitle(p2);
		UpdateLevelInfo(p3, flag);
		UpdateCharacterSign(p2, p3, p4);
		UpdateStoryDesc(p3);
		m_storeRedMark.SetActiveSafely(flag && StrangeMazeUtil.HasExchangeNewGood(p1._0024eke()));
		m_challengeEntryRedMark.SetActiveSafely(Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle) > 0);
	}

	public void RefreshCardButton(ILBOperationalActivityBase p1)
	{
		if (!OperateActivityUIUtil.IsActivityOpen(p1))
		{
			m_cardButton.SetActiveSafely(p2: false);
			return;
		}
		int num = p1._0024Fke().OperationalActivityParms.FirstOrDefault()?.P2 ?? 0;
		if (num <= 0)
		{
			m_cardButton.SetActiveSafely(p2: false);
			return;
		}
		bool flag = GameStaticVar.gamePlayer._0024fyD(num, out var _);
		bool flag2 = GameStaticVar.gamePlayer._0024ByD(num) && GameStaticVar.gamePlayer._0024byD(num) > GameStaticVar.playerContext.GetCurrServerTime();
		m_cardButton.SetActiveSafely(flag | flag2);
		m_cardButtonText.SetTextSafely((flag ? StringTableId.StringTableId_CardPoolUnlock : StringTableId.StringTableId_CardPoolEnter).GetString());
	}

	private void ResetLevelRootPos(int p1)
	{
		RectTransform component = m_levelItemRoot.GetComponent<RectTransform>();
		component.anchorMax = new Vector2(0f, 1f);
		component.anchorMin = new Vector2(0f, 1f);
		component.pivot = new Vector2(0f, 1f);
		RectTransform component2 = component.parent.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		Vector3 localPosition = component.localPosition;
		localPosition.x = 0f;
		component.localPosition = localPosition;
		if (p1 == 0)
		{
			return;
		}
		int num = 0;
		CTriditionalStyleStoryLevelItemUIController cTriditionalStyleStoryLevelItemUIController = null;
		foreach (CTriditionalStyleStoryLevelItemUIController levelItem in m_levelItemList)
		{
			if (levelItem.LevelId == p1)
			{
				cTriditionalStyleStoryLevelItemUIController = levelItem;
				break;
			}
			num++;
		}
		if (cTriditionalStyleStoryLevelItemUIController != null)
		{
			component.GetComponent<HorizontalLayoutGroup>();
			float num2 = Mathf.Abs(cTriditionalStyleStoryLevelItemUIController.Rect.anchoredPosition.x);
			float width = component2.rect.width;
			if (num2 > width)
			{
				localPosition.x = -1f * num2;
				component.anchoredPosition = localPosition;
			}
		}
	}

	private void UpdateTitle(int p1)
	{
		foreach (CTriditionalStyleStoryLevelHudItemUIController titleItem in m_titleItemList)
		{
			titleItem.ShowOrHideItem(p1);
		}
	}

	private void UpdateLevelInfo(int p1, bool p2)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
		if (configDataUnrealSeaLevelInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024qae(p1);
			List<ItemInfo> p3 = new List<ItemInfo>();
			int num = 0;
			UIUtility.AddItemInfoToListByDropGroup(p2 ? configDataUnrealSeaLevelInfo.FirstRewardDropId : configDataUnrealSeaLevelInfo.CommonFirstRewardDropId, p3);
			num = (flag ? configDataUnrealSeaLevelInfo.EnergySuccess : configDataUnrealSeaLevelInfo.FirstEnergySuccess);
			m_fightButtonStateCtrl.SetToUIStateExtra("Normal");
			m_energyText.SetTextSafely(num);
			m_energyRoot.SetActiveSafely(num != 0);
		}
		else
		{
			m_fightButtonStateCtrl.SetToUIStateExtra("Gray");
		}
		CTriditionalStyleStoryLevelItemUIController p4 = null;
		foreach (CTriditionalStyleStoryLevelItemUIController levelItem in m_levelItemList)
		{
			levelItem.ShowOrHideLevelDetail(levelItem.LevelId == p1, p2: false);
			if (levelItem.LevelId == p1)
			{
				p4 = levelItem;
			}
		}
		AdjustSelectLevelItemPos(p4);
	}

	private void UpdateCharacterSign(int p1, int p2, GameObject p3)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		if (configDataUnrealSeaLevelInfo != null)
		{
			ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement configDataUnrealSeaCTriditionalStyleLevelUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(configDataUnrealSeaLevelInfo.ID);
			CTriditionalStyleStoryCharacterItemUIController cTriditionalStyleStoryCharacterItemUIController = null;
			foreach (CTriditionalStyleStoryCharacterItemUIController item in m_characterSignItemPool.GetList())
			{
				if (item.gameObject.activeSelf && item.MapPointId == p1)
				{
					cTriditionalStyleStoryCharacterItemUIController = item;
				}
				else
				{
					item.HideItem();
				}
			}
			if (cTriditionalStyleStoryCharacterItemUIController == null)
			{
				bool p4 = false;
				cTriditionalStyleStoryCharacterItemUIController = m_characterSignItemPool.Allocate(out p4);
				if (p4)
				{
					cTriditionalStyleStoryCharacterItemUIController.Init(m_characterSignItemPool, m_sceneCamera);
				}
				cTriditionalStyleStoryCharacterItemUIController.ShowItem(p1, configDataUnrealSeaCTriditionalStyleLevelUIComplement.CharacterIdList, p3);
			}
			else
			{
				cTriditionalStyleStoryCharacterItemUIController.ShowItem(p1, configDataUnrealSeaCTriditionalStyleLevelUIComplement.CharacterIdList, p3);
			}
			return;
		}
		foreach (CTriditionalStyleStoryCharacterItemUIController item2 in m_characterSignItemPool.GetList())
		{
			item2.HideItem();
		}
	}

	private void UpdateStoryDesc(int p1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
		if (configDataUnrealSeaLevelInfo != null)
		{
			ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement configDataUnrealSeaCTriditionalStyleLevelUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(configDataUnrealSeaLevelInfo.ID);
			string[] array = configDataUnrealSeaCTriditionalStyleLevelUIComplement.StroyDesc.Split('/');
			m_levelDescText1.SetActiveSafely(configDataUnrealSeaCTriditionalStyleLevelUIComplement.StroyDesc != string.Empty);
			m_levelDescText1.SetTextSafely(array[0]);
			if (array.Length > 1)
			{
				m_levelDescText2.SetTextSafely(array[1]);
			}
			m_storyDescStateCtrl.SetToUIStateExtra((array.Length > 1) ? "Show" : "Show1");
		}
		else
		{
			UIStateDesc currentUIState = m_storyDescStateCtrl.GetCurrentUIState();
			if (currentUIState.StateName == "Show")
			{
				m_storyDescStateCtrl.SetToUIStateExtra("Close");
			}
			else if (currentUIState.StateName == "Show1")
			{
				m_storyDescStateCtrl.SetToUIStateExtra("Close1");
			}
		}
	}

	private void OnLevelItemClick(int p1, int p2)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(p1, p2);
		}
	}

	private void AdjustSelectLevelItemPos(CTriditionalStyleStoryLevelItemUIController p1)
	{
		StopAllCoroutines();
		if (p1 == null)
		{
			return;
		}
		HorizontalLayoutGroup component = m_levelItemRoot.GetComponent<HorizontalLayoutGroup>();
		RectTransform component2 = m_levelItemRoot.GetComponent<RectTransform>();
		float num = 0f;
		num += (float)component.padding.left;
		foreach (CTriditionalStyleStoryLevelItemUIController levelItem in m_levelItemList)
		{
			if (levelItem != p1)
			{
				num += levelItem.ItemWidth + component.spacing;
				continue;
			}
			break;
		}
		float num2 = num + p1.ItemExpendWidth;
		float num3 = Mathf.Abs(component2.anchoredPosition.x);
		float num4 = num3 + component2.parent.GetComponent<RectTransform>().rect.width;
		if (Mathf.Abs(component2.anchoredPosition.x) > num)
		{
			StartCoroutine(SetLevelItemCenter(-1f * num3, -1f * num));
		}
		else if (num2 > num4)
		{
			StartCoroutine(SetLevelItemCenter(-1f * num3, -1f * (num3 + num2 - num4)));
		}
	}

	private IEnumerator SetLevelItemCenter(float p1, float p2)
	{
		float totalTime = 0.5f;
		float time = 0f;
		RectTransform levelRootRect = m_levelItemRoot.GetComponent<RectTransform>();
		while (time < totalTime)
		{
			time += Time.deltaTime;
			float value = time / totalTime;
			Vector2 anchoredPosition = levelRootRect.anchoredPosition;
			anchoredPosition.x = Mathf.Clamp(value, p1, p2);
			levelRootRect.anchoredPosition = anchoredPosition;
			m_levelItemScroll.StopMovement();
			yield return null;
		}
	}
}
