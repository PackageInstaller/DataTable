using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDeployUIController : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private List<StaticActor> m_actors;

	private readonly HashSet<int> m_assigned = new HashSet<int>();

	private readonly GameObjectPool<MajorBattleFieldDeployTeamUIController> m_pool = new GameObjectPool<MajorBattleFieldDeployTeamUIController>();

	private readonly List<MajorBattleFieldDeployTeamUIController> m_teams = new List<MajorBattleFieldDeployTeamUIController>();

	private readonly List<MajorBattleFieldDeployCharacterUIController> m_items = new List<MajorBattleFieldDeployCharacterUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_back;

	[AutoBind("./Root/TitleGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_help;

	[AutoBind("./Root/AppearancePanel/ButtonGroup/MasterEffectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_effect;

	[AutoBind("./Root/AppearancePanel/TeamList/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamTemplate;

	[AutoBind("./Root/AppearancePanel/TeamList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamRoot;

	[AutoBind("./Root/HeroListPanel/HeroListScrollView/Viewport/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_characterTemplate;

	[AutoBind("./Root/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scroll;

	[AutoBind("./Root/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_loopPool;

	public event Action<int> EventOnDetail;

	public event Action EventOnBackground;

	public event Action<int> EventOnCharacter;

	public event Action<int, int> EventOnSlot;

	public event Action<int> EventOnGo;

	public event Action<int> EventOnBack;

	public UIProcess CreateShowPanelState(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_state, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void Refresh(MajorBattleFieldRunInfo p1, Dictionary<int, List<int>> p2, List<StaticActor> p3, int p4, int p5)
	{
		m_actors = p3;
		m_assigned.Clear();
		foreach (List<int> value in p2.Values)
		{
			foreach (int item in value)
			{
				m_assigned.Add(item);
			}
		}
		for (int i = 0; i < p1.CommanderCharIds.Count; i++)
		{
			int num = p1.CommanderCharIds.get_Item(i);
			MajorBattleFieldDeployTeamUIController majorBattleFieldDeployTeamUIController = m_pool.Refresh(i, out var p6);
			if (p6)
			{
				majorBattleFieldDeployTeamUIController.EventOnSlot += OnSlot;
				majorBattleFieldDeployTeamUIController.EventOnGo += OnGo;
				majorBattleFieldDeployTeamUIController.EventOnBack += OnBack;
				majorBattleFieldDeployTeamUIController.EventOnEquip += OnDetail;
				m_teams.Add(majorBattleFieldDeployTeamUIController);
			}
			majorBattleFieldDeployTeamUIController.Refresh(p1.Teams.get_Item(num), p1.Day, p2.get_Item(num), p5, num == p4);
		}
		m_pool.DeactiveFrom(p1.CommanderCharIds.Count);
		int p7 = Mathf.Clamp(m_scroll.StartItemIndex, 0, Mathf.Max(0, p3.Count - 1));
		m_scroll.totalCount = p3.Count;
		m_scroll.RefillCells(p7, p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_teamTemplate, m_teamRoot);
		m_teamTemplate.SetActiveSafely(p2: false);
		m_characterTemplate.SetActiveSafely(p2: false);
		m_loopPool.EventOnPoolObjectCreated += OnCreateItem;
		m_loopPool.CreatePools();
	}

	private void OnCreateItem(string p1, GameObject p2)
	{
		MajorBattleFieldDeployCharacterUIController majorBattleFieldDeployCharacterUIController = GameObjectUtility.AddControllerToGameObject<MajorBattleFieldDeployCharacterUIController>(p2);
		majorBattleFieldDeployCharacterUIController.Init(majorBattleFieldDeployCharacterUIController, p2: false);
		majorBattleFieldDeployCharacterUIController.RegisterItemNeedFillEvent(OnFill);
		majorBattleFieldDeployCharacterUIController.EventOnSelect += OnCharacter;
		majorBattleFieldDeployCharacterUIController.EventOnEquip += OnDetail;
		m_items.Add(majorBattleFieldDeployCharacterUIController);
	}

	private void OnFill(UIControllerBase p1)
	{
		MajorBattleFieldDeployCharacterUIController majorBattleFieldDeployCharacterUIController = (MajorBattleFieldDeployCharacterUIController)p1;
		if (m_actors != null && majorBattleFieldDeployCharacterUIController.ItemIndex >= 0 && majorBattleFieldDeployCharacterUIController.ItemIndex < m_actors.Count)
		{
			StaticActor staticActor = m_actors.get_Item(majorBattleFieldDeployCharacterUIController.ItemIndex);
			majorBattleFieldDeployCharacterUIController.Refresh(staticActor, m_assigned.Contains(staticActor._0024IJC()) ? 2 : 0);
		}
	}

	private void OnCharacter(int p1)
	{
		if (EventOnCharacter != null)
		{
			EventOnCharacter(p1);
		}
	}

	private void OnDetail(int p1)
	{
		if (EventOnDetail != null)
		{
			EventOnDetail(p1);
		}
	}

	private void OnSlot(int p1, int p2)
	{
		if (EventOnSlot != null)
		{
			EventOnSlot(p1, p2);
		}
	}

	private void OnGo(int p1)
	{
		if (EventOnGo != null)
		{
			EventOnGo(p1);
		}
	}

	private void OnBack(int p1)
	{
		if (EventOnBack != null)
		{
			EventOnBack(p1);
		}
	}

	public override void Clear()
	{
		m_loopPool.EventOnPoolObjectCreated -= OnCreateItem;
		foreach (MajorBattleFieldDeployCharacterUIController item in m_items)
		{
			item.Clear();
		}
		foreach (MajorBattleFieldDeployTeamUIController team in m_teams)
		{
			team.Clear();
		}
		m_items.Clear();
		m_teams.Clear();
		m_actors = null;
		EventOnDetail = null;
		EventOnBackground = null;
		EventOnCharacter = null;
		EventOnSlot = null;
		EventOnGo = null;
		EventOnBack = null;
		base.Clear();
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (EventOnBackground != null)
		{
			EventOnBackground();
		}
	}
}
