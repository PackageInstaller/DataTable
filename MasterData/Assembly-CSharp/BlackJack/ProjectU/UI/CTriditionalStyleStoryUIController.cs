using System;
using System.Collections;
using System.Collections.Generic;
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
		m_titleObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelItemUIController>(m_levelItemObj);
		m_levelItemPool.Setup(m_levelItemObj, m_levelItemRoot);
		m_levelItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryCharacterItemUIController>(m_characterIconObj);
		m_characterSignItemPool.Setup(m_characterIconObj, m_titleRoot);
		m_characterIconObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelHudItemUIController>(m_eventTipObj);
		m_eventItemPool.Setup(m_eventTipObj, m_titleRoot);
		m_eventTipObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1, int _1, int _1, ILBOperationalActivityBase _1, Camera _1, Dictionary<int, GameObject> _1, GameObject _1)
	{
		m_sceneCamera = _1;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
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
			if (!_1.ContainsKey(value.ID))
			{
				continue;
			}
			GameObject gameObject = _1.get_Item(value.ID);
			if (!(gameObject != null))
			{
				continue;
			}
			bool _2 = false;
			CTriditionalStyleStoryLevelHudItemUIController cTriditionalStyleStoryLevelHudItemUIController = GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelHudItemUIController>(m_titlePool.Allocate(out _2));
			cTriditionalStyleStoryLevelHudItemUIController.UpdateItem(value.ID, gameObject.gameObject, _1);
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
			bool _3 = false;
			CTriditionalStyleStoryLevelGroupHudItemUIController cTriditionalStyleStoryLevelGroupHudItemUIController = GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelGroupHudItemUIController>(m_titlePool.Allocate(out _3));
			cTriditionalStyleStoryLevelGroupHudItemUIController.UpdateItem(key, dictionary.get_Item(key), _1);
			m_titleItemList.Add(cTriditionalStyleStoryLevelGroupHudItemUIController);
		}
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleStoryLevelHudItemUIController>(m_activityButton.gameObject).UpdateItem(0, _1, _1);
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
				bool _4 = false;
				CTriditionalStyleStoryLevelItemUIController cTriditionalStyleStoryLevelItemUIController = m_levelItemPool.Allocate(out _4);
				if (_4)
				{
					cTriditionalStyleStoryLevelItemUIController.Init(OnLevelItemClick);
					cTriditionalStyleStoryLevelItemUIController.ShowOrHideLevelDetail(false, true);
				}
				cTriditionalStyleStoryLevelItemUIController.UpdateItem(configDataUnrealSeaCTriditionalStyleLevelUIComplement.MapPointId, configDataUnrealSeaLevelInfo.ID, _1);
				m_levelItemList.Add(cTriditionalStyleStoryLevelItemUIController);
				configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
			}
		}
		ResetLevelRootPos(_1);
		m_storyDescStateCtrl.SetToUIStateExtra("Close", true);
		m_storeButton.SetActiveSafely(_1?._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()) ?? false);
	}

	public void UpdateEventTip(int _1, Dictionary<string, GameObject> _1)
	{
		m_eventItemPool.Deactive();
		List<string> list = new List<string>();
		foreach (ConfigDataUnrealSeaCTriditionalStyleMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaCTriditionalStyleMapFxInfo().Values)
		{
			if (value.SettingId == _1 && value.Type == 1 && _1.ContainsKey(value.Name))
			{
				int _2 = 0;
				if (GameStaticVar.gamePlayer._0024kkD(value.ShowCond, out _2) && (value.HideCond == null || value.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024kkD(value.HideCond, out _2)))
				{
					list.Add(value.Name);
				}
			}
		}
		foreach (string item in list)
		{
			CTriditionalStyleStoryLevelHudItemUIController cTriditionalStyleStoryLevelHudItemUIController = m_eventItemPool.Allocate();
			cTriditionalStyleStoryLevelHudItemUIController.UpdateItem(0, _1.get_Item(item), m_sceneCamera);
			CommonUIStateController component = cTriditionalStyleStoryLevelHudItemUIController.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra("Show");
			}
		}
	}

	public void UpdatePanel(ILBOperationalActivityBase _1, int _1, int _1, GameObject _1)
	{
		m_currencyCtrl.Refresh();
		bool flag = _1?._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()) ?? false;
		UpdateTitle(_1);
		UpdateLevelInfo(_1, flag);
		UpdateCharacterSign(_1, _1, _1);
		UpdateStoryDesc(_1);
		m_storeRedMark.SetActiveSafely(flag && StrangeMazeUtil.HasExchangeNewGood(_1._0024dCe()));
		m_challengeEntryRedMark.SetActiveSafely(Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle) > 0);
	}

	private void ResetLevelRootPos(int _1)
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
		if (_1 == 0)
		{
			return;
		}
		int num = 0;
		CTriditionalStyleStoryLevelItemUIController cTriditionalStyleStoryLevelItemUIController = null;
		foreach (CTriditionalStyleStoryLevelItemUIController levelItem in m_levelItemList)
		{
			if (levelItem.LevelId == _1)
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

	private void UpdateTitle(int _1)
	{
		foreach (CTriditionalStyleStoryLevelHudItemUIController titleItem in m_titleItemList)
		{
			titleItem.ShowOrHideItem(_1);
		}
	}

	private void UpdateLevelInfo(int _1, bool _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024WTD(_1);
			List<ItemInfo> list = new List<ItemInfo>();
			int num = 0;
			UIUtility.AddItemInfoToListByDropGroup(_1 ? configDataUnrealSeaLevelInfo.FirstRewardDropId : configDataUnrealSeaLevelInfo.CommonFirstRewardDropId, list);
			num = (flag ? configDataUnrealSeaLevelInfo.EnergySuccess : configDataUnrealSeaLevelInfo.FirstEnergySuccess);
			m_fightButtonStateCtrl.SetToUIStateExtra("Normal");
			m_energyText.SetTextSafely(num);
			m_energyRoot.SetActiveSafely(num != 0);
		}
		else
		{
			m_fightButtonStateCtrl.SetToUIStateExtra("Gray");
		}
		CTriditionalStyleStoryLevelItemUIController cTriditionalStyleStoryLevelItemUIController = null;
		foreach (CTriditionalStyleStoryLevelItemUIController levelItem in m_levelItemList)
		{
			levelItem.ShowOrHideLevelDetail(levelItem.LevelId == _1, _1: false);
			if (levelItem.LevelId == _1)
			{
				cTriditionalStyleStoryLevelItemUIController = levelItem;
			}
		}
		AdjustSelectLevelItemPos(cTriditionalStyleStoryLevelItemUIController);
	}

	private void UpdateCharacterSign(int _1, int _1, GameObject _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo != null)
		{
			ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement configDataUnrealSeaCTriditionalStyleLevelUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(configDataUnrealSeaLevelInfo.ID);
			CTriditionalStyleStoryCharacterItemUIController cTriditionalStyleStoryCharacterItemUIController = null;
			foreach (CTriditionalStyleStoryCharacterItemUIController item in m_characterSignItemPool.GetList())
			{
				if (item.gameObject.activeSelf && item.MapPointId == _1)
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
				bool _2 = false;
				cTriditionalStyleStoryCharacterItemUIController = m_characterSignItemPool.Allocate(out _2);
				if (_2)
				{
					cTriditionalStyleStoryCharacterItemUIController.Init(m_characterSignItemPool, m_sceneCamera);
				}
				cTriditionalStyleStoryCharacterItemUIController.ShowItem(_1, configDataUnrealSeaCTriditionalStyleLevelUIComplement.CharacterIdList, _1);
			}
			else
			{
				cTriditionalStyleStoryCharacterItemUIController.ShowItem(_1, configDataUnrealSeaCTriditionalStyleLevelUIComplement.CharacterIdList, _1);
			}
			return;
		}
		foreach (CTriditionalStyleStoryCharacterItemUIController item2 in m_characterSignItemPool.GetList())
		{
			item2.HideItem();
		}
	}

	private void UpdateStoryDesc(int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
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

	private void OnLevelItemClick(int _1, int _1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(_1, _1);
		}
	}

	private void AdjustSelectLevelItemPos(CTriditionalStyleStoryLevelItemUIController _1)
	{
		StopAllCoroutines();
		if (_1 == null)
		{
			return;
		}
		HorizontalLayoutGroup component = m_levelItemRoot.GetComponent<HorizontalLayoutGroup>();
		RectTransform component2 = m_levelItemRoot.GetComponent<RectTransform>();
		float num = 0f;
		num += (float)component.padding.left;
		foreach (CTriditionalStyleStoryLevelItemUIController levelItem in m_levelItemList)
		{
			if (levelItem != _1)
			{
				num += levelItem.ItemWidth + component.spacing;
				continue;
			}
			break;
		}
		float num2 = num + _1.ItemExpendWidth;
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

	private IEnumerator SetLevelItemCenter(float _1, float _1)
	{
		float totalTime = 0.5f;
		float time = 0f;
		RectTransform levelRootRect = m_levelItemRoot.GetComponent<RectTransform>();
		while (time < totalTime)
		{
			time += Time.deltaTime;
			float value = time / totalTime;
			Vector2 anchoredPosition = levelRootRect.anchoredPosition;
			anchoredPosition.x = Mathf.Clamp(value, _1, _1);
			levelRootRect.anchoredPosition = anchoredPosition;
			m_levelItemScroll.StopMovement();
			yield return null;
		}
	}
}
