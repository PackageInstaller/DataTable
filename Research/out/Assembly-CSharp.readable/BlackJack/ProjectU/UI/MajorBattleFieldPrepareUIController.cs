using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldPrepareUIController : UIControllerBase
{
	private List<StaticActor> m_actors;

	private List<int> m_commanders;

	private List<int> m_deputies;

	private readonly GameObjectPool<MajorBattleFieldRosterSlotUIController> m_commanderPool = new GameObjectPool<MajorBattleFieldRosterSlotUIController>();

	private readonly GameObjectPool<MajorBattleFieldRosterSlotUIController> m_deputyPool = new GameObjectPool<MajorBattleFieldRosterSlotUIController>();

	private readonly List<MajorBattleFieldRosterItemUIController> m_items = new List<MajorBattleFieldRosterItemUIController>();

	private readonly List<MajorBattleFieldRosterSlotUIController> m_slots = new List<MajorBattleFieldRosterSlotUIController>();

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/MasterGroup/TitleGroup/SatisfyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_commanderSatisfiedCount;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/DeputyGroup/TitleGroup/SatisfyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_deputySatisfiedCount;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/MasterGroup/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commanderCountState;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/DeputyGroup/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_deputyCountState;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/DeputyGroup/HeroList/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deputySlotTemplate;

	[AutoBind("./Root/HeroListPanel/HeroListScrollView/Viewport/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_characterTemplate;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/HeroListPanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PrepareBattlePanel/ButtonGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startButton;

	[AutoBind("./Root/HeroListPanel/TitleGroup/FiltertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterButton;

	[AutoBind("./Root/HeroListPanel/TitleGroup/FiltertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterState;

	[AutoBind("./Root/PrepareBattlePanel/ButtonGroup/EquipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipButton;

	[AutoBind("./Root/PrepareBattlePanel/ButtonGroup/MasterEffectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_commanderEffectButton;

	[AutoBind("./Root/PrepareBattlePanel/ButtonGroup/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_featuredButton;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/MasterGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_commanderCount;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/DeputyGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_deputyCount;

	[AutoBind("./Root/PrepareBattlePanel/CurrencyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_supply;

	[AutoBind("./Root/PrepareBattlePanel/ButtonGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_startState;

	[AutoBind("./Root/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scroll;

	[AutoBind("./Root/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_loopPool;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/MasterGroup/HeroList/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotTemplate;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/MasterGroup/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commanderRoot;

	[AutoBind("./Root/PrepareBattlePanel/SelectHeroList/DeputyGroup/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deputyRoot;

	public event Action<int> EventOnSelectCharacter;

	public event Action<int> EventOnEquipCharacter;

	public event Action<bool, int> EventOnSelectSlot;

	public event Action<bool, int> EventOnRemoveSlot;

	public UIProcess CreateShowPanelState(bool p1)
	{
		if (m_panelState == null)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial);
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Refresh(ConfigDataMajorBattleFieldEntryInfo p1, List<StaticActor> p2, Dictionary<int, StaticActor> p3, MajorBattleFieldPrepareRoster p4, List<int> p5, List<int> p6, long p7, bool p8, bool p9, bool p10)
	{
		m_filterState.SetToUIStateExtra(p10 ? "Orange" : "Blue");
		m_actors = p2;
		m_commanders = p5;
		m_deputies = p6;
		string p11 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldPrepareCommanderCount), p1.CommanderCount, p5.Count);
		string p12 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldPrepareDeputyCount), p1.MinDeputyCount, p6.Count, p1.MaxDeputyCount);
		m_commanderCount.SetTextSafely(p11);
		m_commanderSatisfiedCount.SetTextSafely(p11);
		m_deputyCount.SetTextSafely(p12);
		m_deputySatisfiedCount.SetTextSafely(p12);
		m_commanderCountState.SetToUIStateExtra((p5.Count == p1.CommanderCount) ? "Satisfy" : "Normal");
		m_deputyCountState.SetToUIStateExtra((p6.Count >= p1.MinDeputyCount) ? "Satisfy" : "Normal");
		m_supply.SetTextSafely(-p7 + "/" + ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day));
		if (m_startState != null)
		{
			m_startState.SetToUIStateExtra(p8 ? "Normal" : "Gray");
		}
		if (m_scroll != null)
		{
			int p13 = ((!p9) ? Mathf.Clamp(m_scroll.StartItemIndex, 0, Mathf.Max(0, p2.Count - 1)) : 0);
			m_scroll.totalCount = p2.Count;
			m_scroll.RefillCells(p13, p9);
		}
		RefreshSlots(m_commanderPool, p2: true, p1.CommanderCount, p3, p4);
		RefreshSlots(m_deputyPool, p2: false, p1.MaxDeputyCount, p3, p4);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_commanderPool.Setup(m_slotTemplate, m_commanderRoot);
		m_deputyPool.Setup(m_deputySlotTemplate, m_deputyRoot);
		m_slotTemplate.SetActiveSafely(p2: false);
		m_deputySlotTemplate.SetActiveSafely(p2: false);
		m_characterTemplate.SetActiveSafely(p2: false);
		if (m_loopPool != null)
		{
			m_loopPool.EventOnPoolObjectCreated += OnCreateItem;
			m_loopPool.CreatePools();
		}
	}

	private void RefreshSlots(GameObjectPool<MajorBattleFieldRosterSlotUIController> p1, bool p2, int p3, Dictionary<int, StaticActor> p4, MajorBattleFieldPrepareRoster p5)
	{
		for (int i = 0; i < p3; i++)
		{
			MajorBattleFieldRosterSlotUIController majorBattleFieldRosterSlotUIController = p1.Refresh(i, out var p6);
			if (!(majorBattleFieldRosterSlotUIController == null))
			{
				if (p6)
				{
					m_slots.Add(majorBattleFieldRosterSlotUIController);
					majorBattleFieldRosterSlotUIController.EventOnSelect += OnSelectSlot;
					majorBattleFieldRosterSlotUIController.EventOnRemove += OnRemoveSlot;
				}
				p4.TryGetValue(p5.GetCharacter(p2, i), out var value);
				majorBattleFieldRosterSlotUIController.Refresh(p2, i, value, p5.SelectedCommander == p2 && p5.SelectedIndex == i);
			}
		}
		p1.DeactiveFrom(p3);
	}

	private void OnCreateItem(string p1, GameObject p2)
	{
		if (!(m_scroll == null) && !(p1 != m_scroll.prefabPoolName))
		{
			MajorBattleFieldRosterItemUIController majorBattleFieldRosterItemUIController = GameObjectUtility.AddControllerToGameObject<MajorBattleFieldRosterItemUIController>(p2);
			majorBattleFieldRosterItemUIController.Init(majorBattleFieldRosterItemUIController, p2: false);
			majorBattleFieldRosterItemUIController.RegisterItemNeedFillEvent(OnFillItem);
			majorBattleFieldRosterItemUIController.EventOnSelect += OnSelectCharacter;
			majorBattleFieldRosterItemUIController.EventOnEquip += OnEquipCharacter;
			m_items.Add(majorBattleFieldRosterItemUIController);
		}
	}

	private void OnFillItem(UIControllerBase p1)
	{
		MajorBattleFieldRosterItemUIController majorBattleFieldRosterItemUIController = (MajorBattleFieldRosterItemUIController)p1;
		if (m_actors != null && majorBattleFieldRosterItemUIController.ItemIndex >= 0 && majorBattleFieldRosterItemUIController.ItemIndex < m_actors.Count)
		{
			StaticActor staticActor = m_actors.get_Item(majorBattleFieldRosterItemUIController.ItemIndex);
			majorBattleFieldRosterItemUIController.Refresh(staticActor, m_commanders.Contains(staticActor._0024IJC()) ? 1 : (m_deputies.Contains(staticActor._0024IJC()) ? 2 : 0));
		}
	}

	private void OnSelectCharacter(int p1)
	{
		if (EventOnSelectCharacter != null)
		{
			EventOnSelectCharacter(p1);
		}
	}

	private void OnEquipCharacter(int p1)
	{
		if (EventOnEquipCharacter != null)
		{
			EventOnEquipCharacter(p1);
		}
	}

	private void OnSelectSlot(bool p1, int p2)
	{
		if (EventOnSelectSlot != null)
		{
			EventOnSelectSlot(p1, p2);
		}
	}

	private void OnRemoveSlot(bool p1, int p2)
	{
		if (EventOnRemoveSlot != null)
		{
			EventOnRemoveSlot(p1, p2);
		}
	}

	public override void Clear()
	{
		if (m_loopPool != null)
		{
			m_loopPool.EventOnPoolObjectCreated -= OnCreateItem;
		}
		foreach (MajorBattleFieldRosterItemUIController item in m_items)
		{
			if (item != null)
			{
				item.Clear();
			}
		}
		foreach (MajorBattleFieldRosterSlotUIController slot in m_slots)
		{
			if (slot != null)
			{
				slot.Clear();
			}
		}
		m_items.Clear();
		m_slots.Clear();
		m_actors = null;
		m_commanders = null;
		m_deputies = null;
		EventOnSelectCharacter = null;
		EventOnEquipCharacter = null;
		EventOnSelectSlot = null;
		EventOnRemoveSlot = null;
		base.Clear();
	}
}
