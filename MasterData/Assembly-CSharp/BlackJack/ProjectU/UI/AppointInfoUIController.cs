using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointInfoUIController : UIControllerBase
{
	private Color colBrown = new Color(74f / 255f, 40f / 255f, 16f / 255f, 1f);

	private List<int> m_selCharIds = new List<int>();

	public Action<AppointUnitInfo> EventGoToAction;

	public Action<AppointUnitInfo> EventGoChgAction;

	public int m_round = 1;

	public int m_selLevel;

	private List<StaticActor> m_actors = new List<StaticActor>();

	public AppointUnitInfo m_curAppointInfo;

	private List<AppointUnitInfo> m_infos = new List<AppointUnitInfo>();

	private GameObjectPool<AppointInfoItemHeroCtrl> m_itemCtrls = new GameObjectPool<AppointInfoItemHeroCtrl>();

	private GameObjectPool<AppointInfoHeroSelItemCtrl> m_selHeroCtrls = new GameObjectPool<AppointInfoHeroSelItemCtrl>();

	public List<StaticActor> m_selActors = new List<StaticActor>(3);

	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	private List<ToggleStateBtnUIController> m_toggleCtrls = new List<ToggleStateBtnUIController>();

	private GameObjectPool<AppointInfoRewardItemCtrl> m_rewardIconCtrls = new GameObjectPool<AppointInfoRewardItemCtrl>();

	public AppointTitleUIController m_currencyUICtrl;

	public StateToggleGroup m_proToggleGroup = new StateToggleGroup();

	public List<ToggleStateBtnUIController> m_proToggleCtrls = new List<ToggleStateBtnUIController>();

	public StateToggleGroup m_signToggleGroup = new StateToggleGroup();

	public List<ToggleStateBtnUIController> m_signToggleCtrls = new List<ToggleStateBtnUIController>();

	public StateToggleGroup m_innerToggleGroup = new StateToggleGroup();

	public List<ToggleStateBtnUIController> m_innerToggleCtrls = new List<ToggleStateBtnUIController>();

	public StateToggleGroup m_genderToggleGroup = new StateToggleGroup();

	public List<ToggleStateBtnUIController> m_genderToggleCtrls = new List<ToggleStateBtnUIController>();

	private ActorSign m_sortActorSign;

	private CareerType m_sortCareerType;

	private bool m_sort;

	private InnerPowerType m_sortPowerType;

	private ActorGender m_sortGenderType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./ContentGroup/SiftGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_heroScrollRect;

	[AutoBind("./ContentGroup/SiftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./ContentGroup/SiftGroup/ScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./ContentGroup/RankGroup/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleGroupObj;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/ItemLittle/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardContent;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/ItemLittle/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/ItemBattle/Hero", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_SelHero;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/ItemBattle/Hero/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selHeroItem;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/ItemBattle/TitleGroup/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_heroNumText;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pasteButton;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/Group/Deplete/Time/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/Group/Deplete/Time2/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costEnergyText;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/Group/Number/Digit/BJ/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minusTen;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/Group/Number/Digit/BJ/Number (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minusOne;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/Group/Number/Digit/BJ (1)/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addTen;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/Group/Number/Digit/BJ (1)/Number (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addOne;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/Group/Number/Digit/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

	[AutoBind("./ContentGroup/MiddleGroup/RewardGroup/ItemLittle/TitleGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unLockTxt;

	[AutoBind("./ContentGroup/SiftGroup/BJ/ButtomImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttomImage;

	[AutoBind("./ContentGroup/SiftGroup/BJ/SubscribeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_subscribeButton;

	[AutoBind("./ContentGroup/SiftGroup/BJ/SubscribeButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_subscribeText;

	[AutoBind("./ContentGroup/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topGroup;

	[AutoBind("./ContentGroup/MiddleGroup/BJGroup/TopicGroup/NoPassTag", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_noPassTag;

	[AutoBind("./ContentGroup/MiddleGroup/BJGroup/TopicGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./ContentGroup/MiddleGroup/BJGroup/TopicGroup/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text01;

	[AutoBind("./ContentGroup/MiddleGroup/BJGroup/TopicGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_openTxt;

	[AutoBind("./ContentGroup/MiddleGroup/BJGroup/TopicGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_goButton;

	[AutoBind("./ContentGroup/MiddleGroup/BJGroup/TopicGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./ContentGroup/SortGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortGroup1;

	[AutoBind("./ContentGroup/SortGroup/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortContent1;

	[AutoBind("./ContentGroup/SortGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortGroup2;

	[AutoBind("./ContentGroup/SortGroup2/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortContent2;

	[AutoBind("./ContentGroup/SortGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortGroup3;

	[AutoBind("./ContentGroup/SortGroup3/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortContent3;

	[AutoBind("./ContentGroup/SortGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortGroup4;

	[AutoBind("./ContentGroup/SortGroup4/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortContent4;

	[AutoBind("./ContentGroup/SortGroup/BGClick", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGClick1;

	[AutoBind("./ContentGroup/SortGroup2/BGClick", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGClick2;

	[AutoBind("./ContentGroup/SortGroup3/BGClick", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGClic3;

	[AutoBind("./ContentGroup/SortGroup4/BGClick", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGClick4;

	private bool NotSupportGD => m_curAppointInfo.m_config.AppointType == AppointType.AppointType_Weapon;

	public AppointActorPropertyType SortType => m_curAppointInfo.m_config.PropertyType;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(AppointUnitInfo p1, List<AppointUnitInfo> p2, List<int> p3)
	{
		m_curAppointInfo = p1;
		m_infos = p2;
		AddSelActors(p3);
		UpdateHeroList();
		ResetScrollViewToTop();
		UpdateSelHero();
		ShowDropReward();
		ShowCost();
		UpdateToggle();
		ShowTitle();
		m_currencyUICtrl.ShowTitle();
		UpdateSortGroup();
	}

	private void AddSelActors(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (int item2 in p1)
		{
			if (GameStaticVar.gamePlayer._0024snD(item2) is StaticActor item)
			{
				m_selActors.Add(item);
			}
		}
	}

	public void CleanCache()
	{
		m_round = 1;
		m_actors.Clear();
		m_selActors.Clear();
		m_sort = false;
		m_sortActorSign = ActorSign.ActorSign_Unknow;
		m_sortCareerType = CareerType.CareerType_Swordsman;
		m_sortPowerType = InnerPowerType.InnerPowerType_Unknow;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleGroup.actionOnSelectionChanged = ActionOnModeChanged;
		m_addTen.onClick.AddListener(() =>
		{
			OnNumChg(10);
		});
		m_addOne.onClick.AddListener(() =>
		{
			OnNumChg(1);
		});
		m_minusTen.onClick.AddListener(() =>
		{
			OnNumChg(-10);
		});
		m_minusOne.onClick.AddListener(() =>
		{
			OnNumChg(-1);
		});
		for (int num = 0; num < m_toggleGroupObj.transform.childCount; num++)
		{
			ToggleStateBtnUIController orAddComponent = m_toggleGroupObj.transform.GetChild(num).gameObject.GetOrAddComponent<ToggleStateBtnUIController>();
			m_toggleGroup._0024cTb(orAddComponent);
			m_toggleCtrls.Add(orAddComponent);
		}
		m_itemCtrls.Setup(m_itemGroup, m_content);
		m_itemGroup.SetActiveSafely(p2: false);
		m_selHeroCtrls.Setup(m_selHeroItem, m_SelHero);
		m_selHeroItem.SetActiveSafely(p2: false);
		m_rewardIconCtrls.Setup(m_item, m_rewardContent);
		m_item.SetActiveSafely(p2: false);
		m_currencyUICtrl = GameObjectUtility.AddControllerToGameObject<AppointTitleUIController>(m_topGroup);
		m_goButton.onClick.AddListener(OnGoToCb);
		AddToggleCtrls(m_sortContent1, m_proToggleCtrls, m_proToggleGroup);
		AddToggleCtrls(m_sortContent2, m_signToggleCtrls, m_signToggleGroup);
		AddToggleCtrls(m_sortContent3, m_innerToggleCtrls, m_innerToggleGroup);
		AddToggleCtrls(m_sortContent4, m_genderToggleCtrls, m_genderToggleGroup);
		m_proToggleGroup.actionOnSelectionChanged = OnProSelectionChanged;
		m_signToggleGroup.actionOnSelectionChanged = OnActSignSelectionChanged;
		m_innerToggleGroup.actionOnSelectionChanged = OnInnerSelectionChanged;
		m_genderToggleGroup.actionOnSelectionChanged = OnGenderSelectionChanged;
		m_subscribeButton.onClick.AddListener(OnShowSortGroup);
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AppointHero);
		});
		m_bGClick1.onClick.AddListener(HideSortPanel);
		m_bGClick2.onClick.AddListener(HideSortPanel);
		m_bGClic3.onClick.AddListener(HideSortPanel);
		m_bGClick4.onClick.AddListener(HideSortPanel);
	}

	private void OnNumChg(int p1)
	{
		m_round += p1;
		m_round = Mathf.Max(1, m_round);
		m_round = Mathf.Min(m_round, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_AppointMaxRound));
		ShowCost();
	}

	private void ShowTitle()
	{
		m_text.text = m_curAppointInfo.m_config.Name;
		m_text01.text = m_curAppointInfo.m_config.GoTOStr;
		m_noPassTag.SetActiveSafely(!m_curAppointInfo.m_isComplete && m_curAppointInfo.m_isOpen);
		m_unLockTxt.text = m_curAppointInfo.m_config.RewardTipStr;
		if (m_sort)
		{
			if (SortType == AppointActorPropertyType.AppointActorPropertyType_Career)
			{
				ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)m_sortCareerType);
				m_subscribeText.text = configDataCareerInfo.Name;
			}
			else if (SortType == AppointActorPropertyType.AppointActorPropertyType_Sign)
			{
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_sortActorSign);
				m_subscribeText.text = configDataActorSignInfo.Name;
			}
			else if (SortType == AppointActorPropertyType.AppointActorPropertyType_InnerPowerType)
			{
				string text = ((m_sortPowerType != InnerPowerType.InnerPowerType_Unknow) ? CharacterInnerUIUtil.TypeStrs[(int)(m_sortPowerType - 1)] : string.Empty);
				m_subscribeText.text = text;
			}
			else if (SortType == AppointActorPropertyType.AppointActorPropertyType_Gender)
			{
				ConfigDataActorGenderInfo configDataActorGenderInfo = ConfigDataLoader.Instance.GetConfigDataActorGenderInfo((int)m_sortGenderType);
				string text2 = ((m_sortGenderType != ActorGender.ActorGender_unknow) ? configDataActorGenderInfo.Name : string.Empty);
				m_subscribeText.text = text2;
			}
		}
		else
		{
			m_subscribeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_AppointTip1);
		}
	}

	private void ShowHeroList()
	{
		m_itemCtrls.Deactive();
		foreach (StaticActor actor in m_actors)
		{
			bool p = false;
			AppointInfoItemHeroCtrl appointInfoItemHeroCtrl = m_itemCtrls.Allocate(out p);
			if (p)
			{
				appointInfoItemHeroCtrl.Init();
				appointInfoItemHeroCtrl.EventOnHeroItemClick = (Action<AppointInfoItemHeroCtrl>)Delegate.Combine(appointInfoItemHeroCtrl.EventOnHeroItemClick, new Action<AppointInfoItemHeroCtrl>(EventOnHeroItemClick));
			}
			appointInfoItemHeroCtrl.UpdatePanel(actor, IsNotSupportActor(actor));
		}
	}

	private void EventOnHeroItemClick(AppointInfoItemHeroCtrl p1)
	{
		if (p1.StaticActor == null || (m_selActors.Count >= m_curAppointInfo.m_config.CharCount && !m_selActors.Contains(p1.StaticActor)))
		{
			return;
		}
		if (IsNotSupportActor(p1.StaticActor))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WeiPaiGodDemonTip);
			return;
		}
		StaticActor staticActor = p1.StaticActor;
		if (m_selActors.Contains(staticActor))
		{
			m_selActors.Remove(staticActor);
		}
		else
		{
			m_selActors.Add(staticActor);
		}
		UpdateSelHero();
		ShowDropReward();
	}

	private void UpdateSelHero()
	{
		foreach (AppointInfoItemHeroCtrl item in m_itemCtrls.GetList())
		{
			item.SetSelect(m_selActors.Contains(item.StaticActor));
		}
		m_selHeroCtrls.Deactive();
		for (int i = 0; i < m_curAppointInfo.m_config.CharCount; i++)
		{
			StaticActor valueSafely = m_selActors.GetValueSafely(i);
			bool p = false;
			AppointInfoHeroSelItemCtrl appointInfoHeroSelItemCtrl = m_selHeroCtrls.Allocate(out p);
			if (p)
			{
				appointInfoHeroSelItemCtrl.EventOnHeroItemClick = (Action<AppointInfoHeroSelItemCtrl>)Delegate.Combine(appointInfoHeroSelItemCtrl.EventOnHeroItemClick, new Action<AppointInfoHeroSelItemCtrl>(EventOnHeroSelItemClick));
			}
			appointInfoHeroSelItemCtrl.ShowItem(valueSafely);
		}
		string format = "<color=#FF002c>{0}</color>/{1}";
		format = ((m_selActors.Count >= m_curAppointInfo.m_config.CharCount) ? (m_curAppointInfo.m_config.CharCount + "/" + m_curAppointInfo.m_config.CharCount) : string.Format(format, m_selActors.Count, m_curAppointInfo.m_config.CharCount));
		m_heroNumText.text = format;
		ShowCost();
	}

	private void EventOnHeroSelItemClick(AppointInfoHeroSelItemCtrl p1)
	{
		if (p1.StaticActor != null)
		{
			StaticActor staticActor = p1.StaticActor;
			if (m_selActors.Contains(staticActor))
			{
				m_selActors.Remove(staticActor);
			}
			UpdateSelHero();
			ShowDropReward();
		}
	}

	private void ShowDropReward()
	{
		m_rewardIconCtrls.Deactive();
		List<BagItem> p = new List<BagItem>();
		GetDropReward(ref p);
		for (int i = 0; i < p.Count; i++)
		{
			m_rewardIconCtrls.Allocate().SetItemInfo(p.get_Item(i), p2: false);
		}
	}

	private void GetDropReward(ref List<BagItem> p1)
	{
		p1.Clear();
		int normalDropId = m_curAppointInfo.m_config.NormalDropId;
		if (normalDropId != 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(normalDropId, out p1);
			return;
		}
		RepeatedField<int> specialDropIdList = m_curAppointInfo.m_config.SpecialDropIdList;
		if (specialDropIdList.Count == 0)
		{
			return;
		}
		ConfigDataAppointDropInfo configDataAppointDropInfo = ConfigDataLoader.Instance.GetConfigDataAppointDropInfo(specialDropIdList.get_Item(0));
		if (m_selActors.Count != 0)
		{
			int num = 0;
			bool flag = false;
			List<int> list = new List<int>();
			foreach (StaticActor selActor in m_selActors)
			{
				List<BagItem> p2 = new List<BagItem>();
				int spDropId = AppointUtils.GetSpDropId(selActor, configDataAppointDropInfo.PropertyType, configDataAppointDropInfo.DropInfoList);
				CommonLogicUtil.ConvertDropIdToBagItemBase(spDropId, out p2);
				if (num != 0 && num != spDropId && !flag)
				{
					flag = true;
					foreach (BagItem item in p2)
					{
						BagItem bagItem = p1.Find((BagItem bagItem2) => bagItem2.m_itemId == item.m_itemId);
						if (bagItem != null)
						{
							list.Add(bagItem.m_itemId);
						}
					}
				}
				num = spDropId;
				p1.AddRange(p2);
			}
			p1 = BagItemHelper._0024vmB(p1);
			if (flag)
			{
				foreach (BagItem item2 in p1)
				{
					if (!list.Contains(item2.m_itemId))
					{
						item2.m_count = -1;
					}
				}
			}
		}
		else
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataAppointDropInfo.DropIdShow, out p1);
		}
		foreach (BagItem item3 in p1)
		{
			item3.m_count = ((item3.m_count <= -1) ? (-1) : item3.m_count);
		}
		p1.Sort(BagUtilty.BagItemRareCompare2);
	}

	private void ShowCost()
	{
		m_roundText.text = m_round.ToString();
		string text = UIUtility.TimeSpanToStringHMS(TimeSpan.FromSeconds(GameStaticVar.gamePlayer._0024yhD(m_curAppointInfo.m_config.ID) * m_round));
		m_timeText.text = text;
		int num = m_curAppointInfo.m_energyCost * m_round;
		m_costEnergyText.text = (m_curAppointInfo.m_energyCost * m_round).ToString();
		CommonUIStateController component = m_pasteButton.GetComponent<CommonUIStateController>();
		m_selCharIds.Clear();
		foreach (StaticActor selActor in m_selActors)
		{
			m_selCharIds.Add(selActor._0024IJC());
		}
		int p = 0;
		bool flag = GameStaticVar.gamePlayer._0024ThD(m_curAppointInfo.m_config.ID, m_round, m_selCharIds, out p);
		if (component != null)
		{
			component.SetToUIStateExtra(flag ? "Normal" : "Grey");
		}
		int p2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_EngeryFishItemId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		int num2 = GameStaticVar.gamePlayer._0024dud() * configDataItemInfo.FunParams.get_Item(0);
		bool flag2 = GameStaticVar.gamePlayer._0024AJD() + num2 >= num;
		m_costEnergyText.color = (flag2 ? colBrown : Color.red);
	}

	private void UpdateToggle()
	{
		for (int i = 0; i < m_toggleCtrls.Count; i++)
		{
			ToggleStateBtnUIController toggleStateBtnUIController = m_toggleCtrls.get_Item(i);
			if (i < m_infos.Count)
			{
				toggleStateBtnUIController.SetActiveSafely(p2: true);
				toggleStateBtnUIController._0024ETb(m_infos.get_Item(i));
				SetToggleText(toggleStateBtnUIController.gameObject, m_infos.get_Item(i).m_config.Level);
				if (m_infos.get_Item(i).m_isOpen || m_infos.get_Item(i).Equals(m_curAppointInfo))
				{
					toggleStateBtnUIController._0024DTb(m_curAppointInfo.m_config.ID == m_infos.get_Item(i).m_config.ID);
				}
				else
				{
					SetToggleGreyState(toggleStateBtnUIController);
				}
			}
			else
			{
				toggleStateBtnUIController.SetActiveSafely(p2: false);
				toggleStateBtnUIController._0024ETb(0);
			}
		}
	}

	private void SetToggleGreyState(ToggleStateBtnUIController p1)
	{
		CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Unselected");
		}
	}

	private void SetToggleText(GameObject p1, int p2)
	{
		string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), p2);
		Text text2 = UIUtility.FindChildComponent<Text>(p1, "Select/Text");
		if ((bool)text2)
		{
			text2.text = text;
		}
		Text text3 = UIUtility.FindChildComponent<Text>(p1, "Grey/TextGrey");
		if ((bool)text3)
		{
			text3.text = text;
		}
		Text text4 = UIUtility.FindChildComponent<Text>(p1, "Unselect/TextGrey");
		if ((bool)text4)
		{
			text4.text = text;
		}
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController p1)
	{
		AppointUnitInfo appointUnitInfo = p1._0024fTb() as AppointUnitInfo;
		if (!appointUnitInfo.m_isOpen)
		{
			UpdateToggle();
			TipWindowUITask.ShowTipWindow(appointUnitInfo.m_config.UnlockStr);
			return;
		}
		m_curAppointInfo = appointUnitInfo;
		if (EventGoChgAction != null)
		{
			EventGoChgAction(m_curAppointInfo);
		}
		m_selActors.Clear();
		List<int> appointIds = AppointUtils.GetAppointIds(m_curAppointInfo.m_config.ID);
		AddSelActors(appointIds);
		UpdateHeroList();
		ResetScrollViewToTop();
		UpdateSelHero();
		ShowDropReward();
		ShowCost();
		UpdateToggle();
		ShowTitle();
	}

	private void OnGoToCb()
	{
		if (!m_curAppointInfo.m_isOpen)
		{
			TipWindowUITask.ShowTipWindow(m_curAppointInfo.m_config.UnlockStr);
		}
		else if (EventGoToAction != null)
		{
			EventGoToAction(m_curAppointInfo);
		}
	}

	public void ResetScrollViewToTop()
	{
		m_heroScrollRect.normalizedPosition = Vector2.one;
	}

	private void OnProSelectionChanged(ToggleStateBtnUIController p1)
	{
		m_sortCareerType = (CareerType)p1._0024fTb();
		m_sort = true;
		UpdateToggleSort();
	}

	private void OnActSignSelectionChanged(ToggleStateBtnUIController p1)
	{
		m_sortActorSign = (ActorSign)p1._0024fTb();
		m_sort = true;
		UpdateToggleSort();
	}

	private void OnInnerSelectionChanged(ToggleStateBtnUIController p1)
	{
		m_sortPowerType = (InnerPowerType)p1._0024fTb();
		m_sort = true;
		UpdateToggleSort();
	}

	private void OnGenderSelectionChanged(ToggleStateBtnUIController p1)
	{
		m_sortGenderType = (ActorGender)p1._0024fTb();
		m_sort = true;
		UpdateToggleSort();
	}

	private void UpdateToggleSort()
	{
		UpdateHeroList();
		UpdateSortGroup();
		ShowTitle();
		UpdateSelHero();
	}

	private void UpdateHeroList()
	{
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024SnD();
		m_actors.Clear();
		foreach (IStaticActor item in enumerable)
		{
			if (m_curAppointInfo.m_config.HeroRarity.Contains((int)item._0024aGC()))
			{
				m_actors.Add(item as StaticActor);
			}
		}
		if (m_sort)
		{
			if (SortType == AppointActorPropertyType.AppointActorPropertyType_Career)
			{
				AppointUtils.HeroProfSort(m_actors, m_sortCareerType, NotSupportGD);
			}
			else if (SortType == AppointActorPropertyType.AppointActorPropertyType_Sign)
			{
				AppointUtils.HeroSignfSort(m_actors, m_sortActorSign, NotSupportGD);
			}
			else if (SortType == AppointActorPropertyType.AppointActorPropertyType_InnerPowerType)
			{
				AppointUtils.HeroInnerSort(m_actors, m_sortPowerType, NotSupportGD);
			}
			else if (SortType == AppointActorPropertyType.AppointActorPropertyType_Gender)
			{
				AppointUtils.HeroGenderSort(m_actors, m_sortGenderType, NotSupportGD);
			}
		}
		else
		{
			AppointUtils.HeroSignNor(m_actors, NotSupportGD);
		}
		ShowHeroList();
	}

	private void UpdateSortGroup()
	{
		HideSortPanel();
		m_subscribeButton.SetActiveSafely(p2: true);
	}

	private void OnShowSortGroup()
	{
		if (IsSortPanelShow())
		{
			HideSortPanel();
		}
		else
		{
			ShowSortPanel();
		}
	}

	private void ShowSortPanel()
	{
		if (SortType == AppointActorPropertyType.AppointActorPropertyType_Career)
		{
			m_sortGroup1.SetActiveSafely(p2: true);
			CareerType[] array = new CareerType[8]
			{
				CareerType.CareerType_Guard,
				CareerType.CareerType_Swordsman,
				CareerType.CareerType_Warlock,
				CareerType.CareerType_Assassin,
				CareerType.CareerType_Rogue,
				CareerType.CareerType_Physician,
				CareerType.CareerType_Melee,
				CareerType.CareerType_Rider
			};
			for (int i = 0; i < m_proToggleCtrls.Count; i++)
			{
				ToggleStateBtnUIController toggleStateBtnUIController = m_proToggleCtrls.get_Item(i);
				toggleStateBtnUIController.SetActiveSafely(p2: true);
				toggleStateBtnUIController._0024ETb(array[i]);
				toggleStateBtnUIController._0024DTb(array[i] == m_sortCareerType && m_sort);
			}
		}
		else if (SortType == AppointActorPropertyType.AppointActorPropertyType_Sign)
		{
			m_sortGroup2.SetActiveSafely(p2: true);
			ActorSign[] array2 = new ActorSign[6]
			{
				ActorSign.ActorSign_Fire,
				ActorSign.ActorSign_Ice,
				ActorSign.ActorSign_Electricity,
				ActorSign.ActorSign_Light,
				ActorSign.ActorSign_Shadow,
				ActorSign.ActorSign_Dusk
			};
			for (int j = 0; j < m_signToggleCtrls.Count; j++)
			{
				ToggleStateBtnUIController toggleStateBtnUIController2 = m_signToggleCtrls.get_Item(j);
				toggleStateBtnUIController2.SetActiveSafely(p2: true);
				toggleStateBtnUIController2._0024ETb(array2[j]);
				toggleStateBtnUIController2._0024DTb(array2[j] == m_sortActorSign);
			}
		}
		else if (SortType == AppointActorPropertyType.AppointActorPropertyType_InnerPowerType)
		{
			m_sortGroup3.SetActiveSafely(p2: true);
			InnerPowerType[] array3 = new InnerPowerType[5]
			{
				InnerPowerType.InnerPowerType_Shen,
				InnerPowerType.InnerPowerType_Mo,
				InnerPowerType.InnerPowerType_Xun,
				InnerPowerType.InnerPowerType_Lie,
				InnerPowerType.InnerPowerType_Hun
			};
			for (int k = 0; k < m_innerToggleCtrls.Count; k++)
			{
				ToggleStateBtnUIController toggleStateBtnUIController3 = m_innerToggleCtrls.get_Item(k);
				toggleStateBtnUIController3.SetActiveSafely(p2: true);
				toggleStateBtnUIController3._0024ETb(array3[k]);
				toggleStateBtnUIController3._0024DTb(array3[k] == m_sortPowerType);
			}
		}
		else if (SortType == AppointActorPropertyType.AppointActorPropertyType_Gender)
		{
			m_sortGroup4.SetActiveSafely(p2: true);
			ActorGender[] array4 = new ActorGender[2]
			{
				ActorGender.ActorGender_female,
				ActorGender.ActorGender_male
			};
			for (int l = 0; l < m_genderToggleCtrls.Count; l++)
			{
				ToggleStateBtnUIController toggleStateBtnUIController4 = m_genderToggleCtrls.get_Item(l);
				toggleStateBtnUIController4.SetActiveSafely(p2: true);
				toggleStateBtnUIController4._0024ETb(array4[l]);
				toggleStateBtnUIController4._0024DTb(array4[l] == m_sortGenderType);
			}
		}
	}

	private bool IsSortPanelShow()
	{
		if (!m_sortGroup1.activeSelf && !m_sortGroup1.activeSelf)
		{
			return m_sortGroup3.activeSelf;
		}
		return true;
	}

	private void HideSortPanel()
	{
		m_sortGroup1.SetActiveSafely(p2: false);
		m_sortGroup2.SetActiveSafely(p2: false);
		m_sortGroup3.SetActiveSafely(p2: false);
		m_sortGroup4.SetActiveSafely(p2: false);
	}

	private void AddToggleCtrls(GameObject p1, List<ToggleStateBtnUIController> p2, StateToggleGroup p3)
	{
		for (int i = 0; i < p1.transform.childCount; i++)
		{
			ToggleStateBtnUIController orAddComponent = p1.transform.GetChild(i).gameObject.GetOrAddComponent<ToggleStateBtnUIController>();
			p3._0024cTb(orAddComponent);
			p2.Add(orAddComponent);
		}
	}

	private bool IsNotSupportActor(StaticActor p1)
	{
		if (m_curAppointInfo.m_config.AppointType == AppointType.AppointType_Weapon)
		{
			return GodDemonUIUtil.IsGodDemon(p1._0024XgC());
		}
		return false;
	}
}
