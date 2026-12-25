using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeDecorateUIController : UIControllerBase
{
	public enum TabGroupType
	{
		Character,
		Swim,
		Monster
	}

	public HomeSceneCustsomizeObjectType m_tabGroupType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character;

	private CharacterSortType m_sortType;

	private StateToggleGroup m_selectModel = new StateToggleGroup();

	private StateToggleGroup m_sortToggle = new StateToggleGroup();

	public List<StaticActor> m_staticActors = new List<StaticActor>();

	public List<ConfigDataCharacterSkinInfo> m_swimActors = new List<ConfigDataCharacterSkinInfo>();

	public List<BagItem> m_bagCache = new List<BagItem>();

	public List<BagItem> m_fishCache = new List<BagItem>();

	public List<BagItem> m_decorateCache = new List<BagItem>();

	private Dictionary<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> m_sceneObjDic = new Dictionary<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>();

	private bool m_draging;

	private List<ConfigDataHomeSceneCustsomizePosInfo> m_showPosInfo = new List<ConfigDataHomeSceneCustsomizePosInfo>();

	private int m_posIndex;

	private HomeDecorateHeroItemUIController m_dragHeroItem;

	[AutoBind("./SetupButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_setupButton;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_watchButton;

	[AutoBind("./UnderGroup/HeroScorllView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_loopHorizontalScrollRect;

	[AutoBind("./UnderGroup/HeroScorllView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objectPool;

	[AutoBind("./UnderGroup/HeroScorllView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./UnderGroup/None", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_none;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	[AutoBind("./DragingRoot/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroItem;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./DragingRoot/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bagItem;

	[AutoBind("./DragingRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dragingRoot;

	[AutoBind("./UnderGroup/TabGroup/CharacterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_characterButton;

	[AutoBind("./UnderGroup/TabGroup/CharacterButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_characterValueText;

	[AutoBind("./UnderGroup/TabGroup/ObjectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_objectButton;

	[AutoBind("./UnderGroup/TabGroup/ObjectButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_objectValueText;

	[AutoBind("./UnderGroup/TabGroup/AnimalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_animalButton;

	[AutoBind("./UnderGroup/TabGroup/AnimalButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_animalText;

	[AutoBind("./UnderGroup/TabGroup/FishButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_fishButton;

	[AutoBind("./UnderGroup/TabGroup/DecorationButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_decorationButton;

	[AutoBind("./UnderGroup/TabGroup/FishButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_finishiValueText;

	[AutoBind("./UnderGroup/TabGroup/DecorationButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_decorateValueText;

	[AutoBind("./UnderGroup/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sortButton;

	[AutoBind("./UnderGroup/SortButton/SortText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortText;

	[AutoBind("./UnderGroup/SortList", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortList;

	[AutoBind("./UnderGroup/SortList/Level", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_level;

	[AutoBind("./UnderGroup/SortList/Star", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_star;

	[AutoBind("./UnderGroup/SortList/Rarity", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_rarity;

	[AutoBind("./UnderGroup/SortList/Power", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_power;

	[AutoBind("./UnderGroup/SortList/Job", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_job;

	[AutoBind("./UnderGroup/SortList/All", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_all;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnButton;

	[AutoBind("./VisonGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rightButton;

	[AutoBind("./VisonGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftButton;

	[AutoBind("./VisonGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	public HomeMainUITask BelongTask { get; set; }

	public event Action<long> EventOnClick;

	public event Action<long> EventOnDragBeginInFormation;

	public event Action<Vector2> EventOnDragEndInFormation;

	public event Action<BagItem> EventOnBagItemClick;

	public event Action<HomeSceneCustsomizePosType> EventOnCameraLookAt;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		InitData();
		ShowList();
		UpdateTabGroup();
		UpdateSortInfo();
		m_returnButton.SetActiveSafely(p2: false);
		UpdateSlotSetting();
		UpdateSlotSettingEff();
	}

	public void SetBelongTask(HomeMainUITask p1)
	{
		BelongTask = p1;
	}

	public void CleanCache()
	{
		m_tabGroupType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character;
		m_sortType = CharacterSortType.Lv;
		m_posIndex = 0;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sortButton.onClick.AddListener(OnSortCb);
		m_returnButton.onClick.AddListener(OnReturnCb);
		m_sortToggle.actionOnSelectionChanged = ActionOnSelectionChanged;
		m_sortToggle._0024cTb(m_level);
		m_sortToggle._0024cTb(m_star);
		m_sortToggle._0024cTb(m_rarity);
		m_sortToggle._0024cTb(m_power);
		m_sortToggle._0024cTb(m_job);
		m_sortToggle._0024cTb(m_all);
		m_selectModel.actionOnSelectionChanged = ActionOnModeChanged;
		m_selectModel._0024cTb(m_characterButton);
		m_selectModel._0024cTb(m_objectButton);
		m_selectModel._0024cTb(m_animalButton);
		m_selectModel._0024cTb(m_fishButton);
		m_selectModel._0024cTb(m_decorationButton);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_heroItem.gameObject);
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.CreatePools();
		m_heroItem.SetActiveSafely(p2: false);
		if (m_dragHeroItem == null)
		{
			GameObject p = GameObjectInstanteUtil.Instantiate(m_heroItem.gameObject, m_dragingRoot.transform);
			m_dragHeroItem = GameObjectUtility.AddControllerToGameObject<HomeDecorateHeroItemUIController>(p);
			m_dragHeroItem.DisableUpdate();
			m_dragHeroItem.gameObject.SetActive(value: false);
		}
		m_bagItem.SetActiveSafely(p2: false);
		m_leftButton.onClick.AddListener(OnLeftCb);
		m_rightButton.onClick.AddListener(OnRightCb);
		m_explainButton.onClick.AddListener(OnExplainCb);
	}

	private void UpdateShowPosInfo()
	{
		m_showPosInfo.Clear();
		foreach (KeyValuePair<int, ConfigDataHomeSceneCustsomizePosInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeSceneCustsomizePosInfo())
		{
			if (m_tabGroupType == item.Value.ObjectType)
			{
				m_showPosInfo.Add(item.Value);
			}
		}
		m_showPosInfo.Sort(SortItems);
	}

	private int SortItems(ConfigDataHomeSceneCustsomizePosInfo p1, ConfigDataHomeSceneCustsomizePosInfo p2)
	{
		int num = p1.ObjectShowIndex - p2.ObjectShowIndex;
		int result = p1.ID - p2.ID;
		int num2 = 0;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	private void OnLeftCb()
	{
		if (m_posIndex <= 0)
		{
			m_posIndex = m_showPosInfo.Count - 1;
		}
		else
		{
			m_posIndex--;
		}
		UpdateSlotSetting();
		UpdateCameraSetting();
	}

	private void OnRightCb()
	{
		if (m_posIndex >= m_showPosInfo.Count - 1)
		{
			m_posIndex = 0;
		}
		else
		{
			m_posIndex++;
		}
		UpdateSlotSetting();
		UpdateCameraSetting();
	}

	private void InitData()
	{
		m_staticActors.Clear();
		m_swimActors.Clear();
		m_sceneObjDic.Clear();
		m_bagCache.Clear();
		if (GameStaticVar.gamePlayer._0024fce() != null)
		{
			m_sceneObjDic = GameStaticVar.gamePlayer._0024fce().ToDictionary((KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> p1) => p1.Key, (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> p1) => p1.Value);
		}
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SnD())
		{
			if (!IsCustomObjInScene(item._0024IJC(), HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character) && !IsCharInSwim(item._0024IJC()))
			{
				m_staticActors.Add(item as StaticActor);
			}
		}
		CharacterUtil.HeroSort(m_staticActors, m_sortType);
		foreach (KeyValuePair<int, ConfigDataCharacterSkinInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataCharacterSkinInfo())
		{
			if (item2.Value.IsSwim && !IsCustomObjInScene(item2.Value.ID, HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter))
			{
				m_swimActors.Add(item2.Value);
			}
		}
		List<BagItem> list = GameStaticVar.gamePlayer._0024Tud<BagItem>(ItemType.ItemType_HomeSceneCustomizeObject).ToList();
		m_bagCache.Clear();
		m_fishCache.Clear();
		m_decorateCache.Clear();
		foreach (BagItem item3 in list)
		{
			ConfigDataHomeSceneCustsomizeObjectInfo configDataHomeSceneCustsomizeObjectInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizeObjectInfo(item3.m_itemId);
			if (configDataHomeSceneCustsomizeObjectInfo != null)
			{
				if (configDataHomeSceneCustsomizeObjectInfo.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal && !IsCustomObjInScene(item3.InstanceId, HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal))
				{
					m_bagCache.Add(item3);
				}
				if (configDataHomeSceneCustsomizeObjectInfo.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Fish && !IsCustomObjInScene(item3.InstanceId, HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Fish))
				{
					m_fishCache.Add(item3);
				}
				if (configDataHomeSceneCustsomizeObjectInfo.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Decorate && !IsCustomObjInScene(item3.InstanceId, HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Decorate))
				{
					m_decorateCache.Add(item3);
				}
			}
		}
		m_bagCache.Sort(BagItemRareCompare);
		m_fishCache.Sort(BagItemRareCompare);
		m_decorateCache.Sort(BagItemRareCompare);
		UpdateShowPosInfo();
	}

	public int BagItemRareCompare(BagItem p1, BagItem p2)
	{
		int num = p2.ItemConfig.Rarity - p1.ItemConfig.Rarity;
		int result = p1.m_itemId - p2.m_itemId;
		int num2 = 0;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	private bool IsCustomObjInScene(long p1, HomeSceneCustsomizeObjectType p2)
	{
		if (m_sceneObjDic.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_sceneObjDic)
		{
			if (item.Value.CustomizeObjectType == p2 && item.Value.CustomizeObjectId == p1)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsCharInSwim(int p1)
	{
		if (m_sceneObjDic.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_sceneObjDic)
		{
			if (item.Value.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
			{
				int p2 = (int)item.Value.CustomizeObjectId;
				ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p2);
				if (configDataCharacterSkinInfo != null && configDataCharacterSkinInfo.OwnCharShowInfo.OwnerCharId == p1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsSwim(StaticActor p1)
	{
		int p2 = p1._0024JJC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p2)?.IsSwim ?? false;
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController p1)
	{
		if (p1 == m_characterButton)
		{
			m_tabGroupType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character;
		}
		else if (p1 == m_objectButton)
		{
			m_tabGroupType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter;
		}
		else if (p1 == m_animalButton)
		{
			m_tabGroupType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal;
		}
		else if (p1 == m_fishButton)
		{
			m_tabGroupType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Fish;
		}
		else
		{
			m_tabGroupType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Decorate;
		}
		m_posIndex = 0;
		UpdateShowPosInfo();
		ShowList(p1: true);
		UpdateSortInfo();
		UpdateSlotSetting();
		UpdateCameraSetting();
		UpdateSlotSettingEff();
	}

	private void ActionOnSelectionChanged(ToggleStateBtnUIController p1)
	{
		CharacterSortType p2 = CharacterSortType.Lv;
		if (p1 == m_level)
		{
			p2 = CharacterSortType.Lv;
		}
		else if (p1 == m_star)
		{
			p2 = CharacterSortType.StarLv;
		}
		else if (p1 == m_rarity)
		{
			p2 = CharacterSortType.Rarity;
		}
		else if (p1 == m_power)
		{
			p2 = CharacterSortType.Power;
		}
		else if (p1 == m_job)
		{
			p2 = CharacterSortType.Professsion;
		}
		else if (p1 == m_all)
		{
			p2 = CharacterSortType.Property;
		}
		ActionOnToggleChanged(p2);
	}

	private void ActionOnToggleChanged(CharacterSortType p1)
	{
		m_sortType = p1;
		SetSortListActive(p1: false);
		UpdateSortInfo();
		CharacterUtil.HeroSort(m_staticActors, m_sortType);
		ShowList(p1: true);
	}

	private void ShowList(bool p1 = false)
	{
		bool flag = false;
		int num = ((m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character) ? m_staticActors.Count : m_swimActors.Count);
		if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal)
		{
			num = m_bagCache.Count;
			flag = true;
		}
		else if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Fish)
		{
			num = m_fishCache.Count;
			flag = true;
		}
		else if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Decorate)
		{
			num = m_decorateCache.Count;
			flag = true;
		}
		m_loopHorizontalScrollRect.totalCount = num;
		m_loopHorizontalScrollRect.RefillCells((!p1) ? m_loopHorizontalScrollRect.StartItemIndex : 0, p1);
		m_none.SetActiveSafely(flag && num == 0);
	}

	private void UpdateTabGroup()
	{
		IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> enumerable = GameStaticVar.gamePlayer._0024fce();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in enumerable)
		{
			switch (item.Value.CustomizeObjectType)
			{
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character:
				num++;
				break;
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal:
				num2++;
				break;
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter:
				num3++;
				break;
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Fish:
				num4++;
				break;
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Decorate:
				num5++;
				break;
			}
		}
		int num6 = m_staticActors.Count + num;
		int num7 = m_swimActors.Count + num3;
		int num8 = num2 + m_bagCache.Count;
		int num9 = num4 + m_fishCache.Count;
		int num10 = num5 + m_decorateCache.Count;
		m_characterValueText.text = num + "/" + num6;
		m_objectValueText.text = num3 + "/" + num7;
		m_animalText.text = num2 + "/" + num8;
		m_finishiValueText.text = num4 + "/" + num9;
		m_decorateValueText.text = num5 + "/" + num10;
	}

	private void OnSortCb()
	{
		SetSortListActive(p1: true);
		UpdateSortState();
	}

	private void OnReturnCb()
	{
		SetSortListActive(p1: false);
	}

	private void SetSortListActive(bool p1)
	{
		m_returnButton.SetActiveSafely(p1);
		m_sortList.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	private void UpdateSortInfo()
	{
		m_sortText.text = CharacterUtil.GetCharSortTypeStr(m_sortType);
		m_sortButton.SetActiveSafely(m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character);
	}

	private void UpdateSortState()
	{
		if (m_sortType == CharacterSortType.Lv)
		{
			m_sortToggle._0024ATb(m_level, p2: true, p3: false);
		}
		else if (m_sortType == CharacterSortType.StarLv)
		{
			m_sortToggle._0024ATb(m_star, p2: true, p3: false);
		}
		else if (m_sortType == CharacterSortType.Rarity)
		{
			m_sortToggle._0024ATb(m_rarity, p2: true, p3: false);
		}
		else if (m_sortType == CharacterSortType.Power)
		{
			m_sortToggle._0024ATb(m_power, p2: true, p3: false);
		}
		else if (m_sortType == CharacterSortType.Professsion)
		{
			m_sortToggle._0024ATb(m_job, p2: true, p3: false);
		}
		else if (m_sortType == CharacterSortType.Property)
		{
			m_sortToggle._0024ATb(m_all, p2: true, p3: false);
		}
	}

	private void UpdateSlotSetting()
	{
		m_textNum.text = m_posIndex + 1 + "/" + m_showPosInfo.Count;
	}

	private void UpdateSlotSettingEff()
	{
		BelongTask.HomeSceneController.ShowSettingEffectVisibleByType(m_tabGroupType);
	}

	public void UpdateCameraSetting()
	{
		if (m_posIndex < m_showPosInfo.Count && m_posIndex >= 0)
		{
			ConfigDataHomeSceneCustsomizePosInfo configDataHomeSceneCustsomizePosInfo = m_showPosInfo.get_Item(m_posIndex);
			BelongTask.SetCameraLookAtPos((HomeSceneCustsomizePosType)configDataHomeSceneCustsomizePosInfo.ID);
		}
	}

	private void OnExplainCb()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeSceneCustomizeObject);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		HomeDecorateHeroItemUIController homeDecorateHeroItemUIController = GameObjectUtility.AddControllerToGameObject<HomeDecorateHeroItemUIController>(p2);
		homeDecorateHeroItemUIController.RegisterItemNeedFillEvent(OnHeroItemNeedFill);
		homeDecorateHeroItemUIController.InitDragEvent(OnHeroItemDragBegin, OnHeroItemDraging, OnHeroItemDragEnd, OnHeroItemClick);
		homeDecorateHeroItemUIController.SetLoopRect(m_loopHorizontalScrollRect);
	}

	private void OnHeroItemNeedFill(UIControllerBase p1)
	{
		HomeDecorateHeroItemUIController homeDecorateHeroItemUIController = p1 as HomeDecorateHeroItemUIController;
		if (homeDecorateHeroItemUIController == null)
		{
			return;
		}
		int itemIndex = homeDecorateHeroItemUIController.ScrollItemCtrl.ItemIndex;
		if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character)
		{
			if (itemIndex < m_staticActors.Count)
			{
				homeDecorateHeroItemUIController.ShowItem(m_staticActors.get_Item(itemIndex));
			}
		}
		else if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			if (itemIndex < m_swimActors.Count)
			{
				homeDecorateHeroItemUIController.ShowItem(m_swimActors.get_Item(itemIndex).OwnCharShowInfo.OwnerCharId, m_swimActors.get_Item(itemIndex).ID);
			}
		}
		else if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal)
		{
			if (itemIndex < m_bagCache.Count)
			{
				homeDecorateHeroItemUIController.ShowItem(m_bagCache.get_Item(itemIndex));
			}
		}
		else if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Fish)
		{
			if (itemIndex < m_fishCache.Count)
			{
				homeDecorateHeroItemUIController.ShowItem(m_fishCache.get_Item(itemIndex));
			}
		}
		else if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Decorate && itemIndex < m_decorateCache.Count)
		{
			homeDecorateHeroItemUIController.ShowItem(m_decorateCache.get_Item(itemIndex));
		}
	}

	private void OnHeroItemDragBegin(long p1, Vector2 p2)
	{
		if (!m_draging)
		{
			m_draging = true;
			UpdateDragImageInfo(p1);
			SetDragImagePos(p2);
			if (EventOnDragBeginInFormation != null)
			{
				EventOnDragBeginInFormation(p1);
			}
		}
	}

	private void OnHeroItemDraging(Vector2 p1)
	{
		SetDragImagePos(p1);
	}

	private void OnHeroItemDragEnd(Vector2 p1)
	{
		if (m_draging)
		{
			ReleaseDragImage();
			if (EventOnDragEndInFormation != null)
			{
				EventOnDragEndInFormation(p1);
			}
			m_draging = false;
		}
	}

	private void OnHeroItemClick(long p1)
	{
		if (!m_draging)
		{
			ReleaseDragImage();
			if (EventOnClick != null)
			{
				EventOnClick(p1);
			}
		}
	}

	public void SetDragImagePos(Vector2 p1)
	{
		m_dragHeroItem.SetRectPosition(p1);
	}

	public void ReleaseDragImage()
	{
		m_dragHeroItem.gameObject.SetActive(value: false);
	}

	public void UpdateDragImageInfo(long p1)
	{
		if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			int num = (int)p1;
			ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num);
			if (configDataCharacterSkinInfo == null)
			{
				Debug.LogError("in HomeSceneCustsomizeObjectType, skin conf is null !!! ");
				return;
			}
			int ownerCharId = configDataCharacterSkinInfo.OwnCharShowInfo.OwnerCharId;
			if (GameStaticVar.gamePlayer._0024snD(ownerCharId) is StaticActor)
			{
				m_dragHeroItem.ShowItem(ownerCharId, num);
				m_dragHeroItem.SetActiveSafely(p2: true);
			}
		}
		else if (m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character)
		{
			int p2 = (int)p1;
			if (GameStaticVar.gamePlayer._0024snD(p2) is StaticActor p3)
			{
				m_dragHeroItem.ShowItem(p3);
				m_dragHeroItem.SetActiveSafely(p2: true);
			}
		}
		else
		{
			BagItem bagItem = GameStaticVar.gamePlayer._0024Tud<BagItem>(ItemType.ItemType_HomeSceneCustomizeObject).ToList().Find((BagItem bagItem2) => bagItem2.InstanceId == p1);
			if (bagItem != null)
			{
				m_dragHeroItem.ShowItem(bagItem);
				m_dragHeroItem.SetActiveSafely(p2: true);
			}
		}
	}
}
