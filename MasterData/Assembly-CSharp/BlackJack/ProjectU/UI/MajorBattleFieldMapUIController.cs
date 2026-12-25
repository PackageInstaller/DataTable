using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapUIController : UIControllerBase
{
	internal sealed class DeferredPresentationProcess : UIProcess
	{
		private readonly Func<UIProcess> m_factory;

		private UIProcess m_running;

		public DeferredPresentationProcess(Func<UIProcess> p1)
			: base(ProcessExecMode.Serial)
		{
			m_factory = p1;
		}

		protected override void OnStart()
		{
			m_running = m_factory();
			m_running.Start((UIProcess p1, bool p2) =>
			{
				if (m_state != UIProcessState.Canceled)
				{
					OnStop((!p2) ? StopOption.Cancel : StopOption.Complete);
				}
			});
		}

		protected override void OnCancel()
		{
			m_state = UIProcessState.Canceled;
			PresentationGroup.Cancel(m_running);
			OnProcessEnd(p1: false);
		}
	}

	internal sealed class PresentationGroup : CustomUIProcess
	{
		public PresentationGroup()
			: base(null, ProcessExecMode.Serial)
		{
		}

		internal static void Cancel(UIProcess p1)
		{
			if (p1 is PresentationGroup presentationGroup)
			{
				presentationGroup.OnCancel();
			}
			else
			{
				p1?.Stop(StopOption.Cancel);
			}
		}

		protected override void OnCancel()
		{
			if (m_state == UIProcessState.Canceled || m_state == UIProcessState.Completed)
			{
				return;
			}
			m_state = UIProcessState.Canceled;
			if (m_childList != null)
			{
				foreach (UIProcess child in m_childList)
				{
					Cancel(child);
				}
			}
			OnProcessEnd(p1: false);
		}

		protected override void OnChildCancel(UIProcess p1)
		{
			OnCancel();
		}
	}

	private sealed class MapScrollProcess : UIProcess
	{
		private readonly MajorBattleFieldMapUIController m_owner;

		private readonly RectTransform m_target;

		private readonly bool m_center;

		private Tween m_tween;

		public MapScrollProcess(MajorBattleFieldMapUIController p1, RectTransform p2, bool p3)
			: base(ProcessExecMode.Serial)
		{
			m_owner = p1;
			m_target = p2;
			m_center = p3;
		}

		protected override void OnStart()
		{
			if (m_target == null)
			{
				OnStop(StopOption.Complete);
				return;
			}
			m_owner.m_scroll.StopMovement();
			Vector2 scrollPosition = m_owner.GetScrollPosition(m_owner.GetViewportBounds(m_target), m_center, p3: false);
			if ((scrollPosition - m_owner.m_content.anchoredPosition).sqrMagnitude < 0.01f)
			{
				OnStop(StopOption.Complete);
				return;
			}
			m_tween = DOTween.To(() => m_owner.m_content.anchoredPosition, (Vector2 p1) =>
			{
				m_owner.m_content.anchoredPosition = m_owner.ClampScrollPosition(p1);
			}, scrollPosition, 0.25f).SetEase(Ease.OutCubic).SetUpdate(isIndependentUpdate: true)
				.OnComplete(() =>
				{
					m_tween = null;
					OnStop(StopOption.Complete);
				});
			base.OnStart();
		}

		protected override void OnCancel()
		{
			if (m_tween != null)
			{
				m_tween.Kill();
			}
			m_tween = null;
			base.OnCancel();
		}
	}

	private sealed class GridGuideProcess : UIProcess
	{
		private readonly MajorBattleFieldMapUIController m_owner;

		private readonly RectTransform m_target;

		private readonly int m_direction;

		private Sequence m_sequence;

		public GridGuideProcess(MajorBattleFieldMapUIController p1, RectTransform p2, int p3)
			: base(ProcessExecMode.Serial)
		{
			m_owner = p1;
			m_target = p2;
			m_direction = p3;
		}

		protected override void OnStart()
		{
			if (m_target == null)
			{
				OnStop(StopOption.Complete);
				return;
			}
			m_owner.m_gridGuideFinger.position = m_target.TransformPoint(m_target.rect.center);
			for (int i = 0; i < m_owner.m_gridGuideFinger.childCount; i++)
			{
				m_owner.m_gridGuideFinger.GetChild(i).SetActiveSafely(i == ((m_direction != 0) ? (m_direction - 1) : 0));
			}
			m_owner.m_gridGuideFinger.SetActiveSafely(p2: true);
			m_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_sequence.AppendInterval(1.5f);
			m_sequence.OnComplete(() =>
			{
				m_sequence = null;
				RestoreView();
				OnStop(StopOption.Complete);
			});
			base.OnStart();
		}

		protected override void OnCancel()
		{
			if (m_sequence != null)
			{
				m_sequence.Kill();
			}
			m_sequence = null;
			RestoreView();
			base.OnCancel();
		}

		private void RestoreView()
		{
			if (m_state == UIProcessState.Started)
			{
				m_owner.m_gridGuideFinger.SetActiveSafely(p2: false);
			}
		}
	}

	private int m_presentationEntryId;

	private readonly Dictionary<int, MajorBattleFieldMapRoadUIController> m_roadById = new Dictionary<int, MajorBattleFieldMapRoadUIController>();

	private int m_presentationMapId;

	[AutoBind("./Root/HUD/NarrationPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_narrationPanel;

	private PresentationGroup m_panelPresentation;

	private readonly List<CommonUIStateController> m_roadEffects = new List<CommonUIStateController>();

	private readonly List<RectTransform> m_roadEffectFocus = new List<RectTransform>();

	[AutoBind("./Root/MapScrollView/Viewport/Content/MapLayoutRoot/RoadChangeEffectRoot", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_roadEffectRoot;

	[AutoBind("./Root/TemplateLibrary/RoadChangeEffectTemplate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_roadEffectTemplate;

	[AutoBind("./Root/GridGuideFinger", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_gridGuideFinger;

	private readonly Vector3[] m_scrollCorners = new Vector3[4];

	[AutoBind("./Root/MapScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	private readonly Dictionary<int, int> m_representativeByGrid = new Dictionary<int, int>();

	private int m_selectedTeamId;

	private int m_movingTeamId;

	private MajorBattleFieldMapModelUIController m_modelController;

	private const float MapVerticalPadding = 200f;

	private readonly Dictionary<int, MajorBattleFieldMapGridUIController> m_gridById = new Dictionary<int, MajorBattleFieldMapGridUIController>();

	private readonly Dictionary<int, MajorBattleFieldMapMarkerUIController> m_markerByTeam = new Dictionary<int, MajorBattleFieldMapMarkerUIController>();

	private readonly GameObjectPool<MajorBattleFieldMapGridUIController> m_grids = new GameObjectPool<MajorBattleFieldMapGridUIController>();

	private readonly GameObjectPool<MajorBattleFieldMapBackgroundUIController> m_backgrounds = new GameObjectPool<MajorBattleFieldMapBackgroundUIController>();

	private readonly GameObjectPool<MajorBattleFieldMapRoadUIController> m_roads = new GameObjectPool<MajorBattleFieldMapRoadUIController>();

	private readonly GameObjectPool<MajorBattleFieldMapTeamUIController> m_teams = new GameObjectPool<MajorBattleFieldMapTeamUIController>();

	private readonly GameObjectPool<MajorBattleFieldMapMarkerUIController> m_markers = new GameObjectPool<MajorBattleFieldMapMarkerUIController>();

	private readonly GameObjectPool<MajorBattleFieldMapEnemyUIController> m_enemies = new GameObjectPool<MajorBattleFieldMapEnemyUIController>();

	private readonly HashSet<int> m_roadJunctionGrids = new HashSet<int>();

	private readonly List<Image> m_roadJunctions = new List<Image>();

	private readonly Dictionary<int, Image> m_roadJunctionByGrid = new Dictionary<int, Image>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panel;

	[AutoBind("./Root/EffectGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_captureEffectGroup;

	[AutoBind("./Root/MapScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_content;

	[AutoBind("./Root/MapScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_viewport;

	[AutoBind("./Root/MapScrollView/Viewport/Content/MapLayoutRoot/GridRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gridRoot;

	[AutoBind("./Root/MapScrollView/Viewport/Content/MapLayoutRoot/GridBackgroundRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_backgroundRoot;

	[AutoBind("./Root/MapScrollView/Viewport/Content/MapLayoutRoot/RoadRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_roadRoot;

	[AutoBind("./Root/HUD/TeamList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamRoot;

	[AutoBind("./Root/HUD/BottomActions/DeployButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deployRedMark;

	[AutoBind("./Root/HUD/SupplyDayPanel/TitleGroup/DayText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_day;

	[AutoBind("./Root/HUD/SupplyDayPanel/CurrencyGroup/DailyCostText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cost;

	[AutoBind("./Root/HUD/SupplyDayPanel/SupplyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_supply;

	[AutoBind("./Root/HUD/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./Root/HUD/TitleGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleMiddle;

	[AutoBind("./Root/HUD/TitleGroup/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleLast;

	[AutoBind("./Root/HUD/NarrationPanel/BubbleState/ContentText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_narration;

	[AutoBind("./Root/HUD/NarrationPanel/BubbleState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bubble;

	[AutoBind("./Root/HUD/NarrationPanel/PortraitState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_portraitState;

	[AutoBind("./Root/HUD/NarrationPanel/PortraitState/CommanderPortrait", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_commanderPortrait;

	[AutoBind("./Root/TemplateLibrary", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_templateLibrary;

	[AutoBind("./Root/TemplateLibrary/GridItemTemplate", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gridTemplate;

	[AutoBind("./Root/TemplateLibrary/GridBackgroundItemTemplate", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_backgroundTemplate;

	[AutoBind("./Root/TemplateLibrary/RoadItemTemplate", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_roadTemplate;

	[AutoBind("./Root/TemplateLibrary/TeamItemTemplate", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamTemplate;

	[AutoBind("./Root/TemplateLibrary/TeamMarkerTemplate", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_markerTemplate;

	[AutoBind("./Root/TemplateLibrary/EnemyMarkerTemplate", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyTemplate;

	[AutoBind("./Root/HUD/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_back;

	[AutoBind("./Root/HUD/TitleGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_help;

	[AutoBind("./Root/HUD/SupplyDayPanel/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_supplyButton;

	[AutoBind("./Root/HUD/BottomActions/DeployButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_deploy;

	[AutoBind("./Root/HUD/BottomActions/DifficultyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_difficulty;

	[AutoBind("./Root/HUD/EndDayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_endDay;

	[AutoBind("./Root/HUD/EndDayButton/Fx", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_endDayFx;

	public event Action<int> EventOnGrid;

	public event Action<int> EventOnTeam;

	public void PrepareMapPresentation(MajorBattleFieldOperationResultInfo p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		Dictionary<int, MajorBattleFieldInitialOwner> dictionary = new Dictionary<int, MajorBattleFieldInitialOwner>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (MajorBattleFieldGridOwnerChangeInfo gridOwnerChange in p1.GridOwnerChanges)
		{
			if (!dictionary.ContainsKey(gridOwnerChange.GridId))
			{
				dictionary.Add(gridOwnerChange.GridId, gridOwnerChange.OldOwner);
			}
			hashSet.Add(gridOwnerChange.GridId);
		}
		foreach (MajorBattleFieldEnemyChangeInfo enemyChange in p1.EnemyChanges)
		{
			if (!dictionary2.ContainsKey(enemyChange.EnemyId))
			{
				dictionary2.Add(enemyChange.EnemyId, enemyChange.OldGridId);
			}
			if (enemyChange.OldGridId > 0)
			{
				hashSet.Add(enemyChange.OldGridId);
			}
			if (enemyChange.NewGridId > 0)
			{
				hashSet.Add(enemyChange.NewGridId);
			}
		}
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
		foreach (int item in hashSet)
		{
			if (m_gridById.TryGetValue(item, out var value))
			{
				if (!dictionary.ContainsKey(item))
				{
					dictionary.Add(item, value.DisplayOwner);
				}
				dictionary3.set_Item(item, (!dictionary2.ContainsKey(value.DisplayEnemyId)) ? value.DisplayEnemyId : 0);
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary2)
		{
			if (item2.Value > 0)
			{
				dictionary3.set_Item(item2.Value, item2.Key);
			}
		}
		foreach (int item3 in hashSet)
		{
			if (m_gridById.TryGetValue(item3, out var value2))
			{
				value2.ClearEnemyDisplay();
			}
		}
		foreach (KeyValuePair<int, int> item4 in dictionary3)
		{
			if (m_gridById.TryGetValue(item4.Key, out var value3))
			{
				value3.ApplyDisplay(dictionary.get_Item(item4.Key), item4.Value, p2);
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (MajorBattleFieldRouteChangeInfo routeChange in p1.RouteChanges)
		{
			if (hashSet2.Add(routeChange.RouteId))
			{
				SetPresentationRoad(routeChange.RouteId, routeChange.OldDirection);
			}
		}
		if (hashSet2.Count > 0)
		{
			RefreshPresentationRoads();
		}
	}

	public void ApplyCurrentMapDisplay(MajorBattleFieldRunInfo p1)
	{
		foreach (MajorBattleFieldMapGridUIController value3 in m_gridById.Values)
		{
			value3.ClearEnemyDisplay();
		}
		if (p1 == null || p1.EntryId != m_presentationEntryId)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (MajorBattleFieldEnemyInfo value4 in p1.Enemies.Values)
		{
			if (!value4.IsDefeated && value4.GridId > 0)
			{
				dictionary.set_Item(value4.GridId, value4.EnemyId);
			}
		}
		foreach (KeyValuePair<int, MajorBattleFieldMapGridUIController> item in m_gridById)
		{
			if (p1.Grids.TryGetValue(item.Key, out var value))
			{
				dictionary.TryGetValue(item.Key, out var value2);
				item.Value.ApplyDisplay(value.Owner, value2, p1.Difficulty);
			}
		}
		RefreshMapRoads(p1.Routes, m_presentationMapId);
	}

	private void RefreshPresentationRoads()
	{
		Dictionary<int, MajorBattleFieldRouteConnectivityConfig> dictionary = new Dictionary<int, MajorBattleFieldRouteConnectivityConfig>();
		foreach (KeyValuePair<int, MajorBattleFieldMapRoadUIController> item in m_roadById)
		{
			dictionary.Add(item.Key, item.Value.DisplayDirection);
		}
		RefreshMapRoads(dictionary, m_presentationMapId);
	}

	private void SetPresentationRoad(int p1, MajorBattleFieldRouteConnectivityConfig p2)
	{
		if (m_roadById.TryGetValue(p1, out var value))
		{
			value.SetDisplayDirection(p2);
		}
	}

	public UIProcess CreateAutomaticChanges(MajorBattleFieldOperationResultInfo p1, int p2, int p3)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		if (p1 == null)
		{
			return presentationGroup;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (MajorBattleFieldEnemyChangeInfo enemyChange in p1.EnemyChanges)
		{
			if (enemyChange.EventId != p2)
			{
				continue;
			}
			MajorBattleFieldLogUtil.LogRelease("[大战场事件表现][入队] EventId:" + p2 + " EnemyId:" + enemyChange.EnemyId + " OldGrid:" + enemyChange.OldGridId + " NewGrid:" + enemyChange.NewGridId + " Defeated:" + enemyChange.IsDefeated);
			if (enemyChange.IsDefeated)
			{
				presentationGroup.AddChild(CreateEnemyDefeatProcess(enemyChange, p3));
			}
			else if (enemyChange.OldGridId > 0 && enemyChange.NewGridId == 0)
			{
				presentationGroup.AddChild(CreateEnemyWithdrawProcess(enemyChange, p3));
			}
			else if (enemyChange.NewGridId > 0 && enemyChange.OldGridId != enemyChange.NewGridId)
			{
				MajorBattleFieldGridOwnerChangeInfo p4 = TakeEnemyOwnershipChange(p1, enemyChange, hashSet);
				if (enemyChange.OldGridId == 0)
				{
					presentationGroup.AddChild(CreateEnemySpawnProcess(enemyChange, p4, p3));
				}
				else
				{
					presentationGroup.AddChild(CreateEnemyMoveProcess(enemyChange, p4, p3));
				}
			}
		}
		List<MajorBattleFieldRouteChangeInfo> list = new List<MajorBattleFieldRouteChangeInfo>();
		foreach (MajorBattleFieldRouteChangeInfo routeChange in p1.RouteChanges)
		{
			if (routeChange.EventId == p2)
			{
				list.Add(routeChange);
			}
		}
		presentationGroup.AddChild(CreateRoadChangeProcess(list));
		for (int i = 0; i < p1.GridOwnerChanges.Count; i++)
		{
			MajorBattleFieldGridOwnerChangeInfo majorBattleFieldGridOwnerChangeInfo = p1.GridOwnerChanges.get_Item(i);
			if (majorBattleFieldGridOwnerChangeInfo.EventId == p2 && !hashSet.Contains(i))
			{
				presentationGroup.AddChild(CreateCaptureProcess(majorBattleFieldGridOwnerChangeInfo));
			}
		}
		return presentationGroup;
	}

	private static MajorBattleFieldGridOwnerChangeInfo TakeEnemyOwnershipChange(MajorBattleFieldOperationResultInfo p1, MajorBattleFieldEnemyChangeInfo p2, HashSet<int> p3)
	{
		for (int i = 0; i < p1.GridOwnerChanges.Count; i++)
		{
			MajorBattleFieldGridOwnerChangeInfo majorBattleFieldGridOwnerChangeInfo = p1.GridOwnerChanges.get_Item(i);
			if (!p3.Contains(i) && majorBattleFieldGridOwnerChangeInfo.EventId == p2.EventId && majorBattleFieldGridOwnerChangeInfo.GridId == p2.NewGridId && majorBattleFieldGridOwnerChangeInfo.NewOwner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy)
			{
				p3.Add(i);
				return majorBattleFieldGridOwnerChangeInfo;
			}
		}
		return null;
	}

	private UIProcess CreateEnemySpawnProcess(MajorBattleFieldEnemyChangeInfo p1, MajorBattleFieldGridOwnerChangeInfo p2, int p3)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		presentationGroup.AddChild(CreateEnemyArrivalProcess(p1, p2, p3));
		return presentationGroup;
	}

	private UIProcess CreateEnemyMoveProcess(MajorBattleFieldEnemyChangeInfo p1, MajorBattleFieldGridOwnerChangeInfo p2, int p3)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		if (ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEnemyUnitInfo(p1.EnemyId).Kind == MajorBattleFieldEnemyKind.MajorBattleFieldEnemyKind_Boss && m_gridById.TryGetValue(p1.OldGridId, out var value) && m_gridById.TryGetValue(p1.NewGridId, out var value2))
		{
			presentationGroup.AddChild(new MapScrollProcess(this, (RectTransform)value.transform, p3: true));
			presentationGroup.AddChild(value.CreateEnemyMoveProcess(p1.EnemyId, p3, value2, m_content, FollowMovingTeam));
			if (p2 != null)
			{
				presentationGroup.AddChild(value2.CreateOwnershipChangeProcess(p2.OldOwner, p2.NewOwner, m_captureEffectGroup));
			}
			return presentationGroup;
		}
		presentationGroup.AddChild(CreateEnemyDepartureProcess(p1, p3));
		presentationGroup.AddChild(CreateEnemyArrivalProcess(p1, p2, p3));
		return presentationGroup;
	}

	private UIProcess CreateEnemyWithdrawProcess(MajorBattleFieldEnemyChangeInfo p1, int p2)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		presentationGroup.AddChild(CreateEnemyDepartureProcess(p1, p2));
		return presentationGroup;
	}

	private UIProcess CreateEnemyDefeatProcess(MajorBattleFieldEnemyChangeInfo p1, int p2)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		presentationGroup.AddChild(CreateEnemyDepartureProcess(p1, p2));
		return presentationGroup;
	}

	private UIProcess CreateEnemyDepartureProcess(MajorBattleFieldEnemyChangeInfo p1, int p2)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		if (!m_gridById.TryGetValue(p1.OldGridId, out var value))
		{
			return presentationGroup;
		}
		presentationGroup.AddChild(new MapScrollProcess(this, (RectTransform)value.transform, p3: false));
		presentationGroup.AddChild(value.CreateEnemyExitProcess(p1.EnemyId, p2, p1.IsDefeated));
		return presentationGroup;
	}

	private UIProcess CreateEnemyArrivalProcess(MajorBattleFieldEnemyChangeInfo p1, MajorBattleFieldGridOwnerChangeInfo p2, int p3)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		if (!m_gridById.TryGetValue(p1.NewGridId, out var value))
		{
			return presentationGroup;
		}
		presentationGroup.AddChild(new MapScrollProcess(this, (RectTransform)value.transform, p3: false));
		if (p2 != null)
		{
			presentationGroup.AddChild(value.CreateOwnershipChangeProcess(p2.OldOwner, p2.NewOwner, m_captureEffectGroup));
		}
		presentationGroup.AddChild(value.CreateEnemyEnterProcess(p1.EnemyId, p3));
		return presentationGroup;
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void RefreshDebugGrid(MajorBattleFieldMapGridUIController p1, MajorBattleFieldMapBackgroundUIController p2, ConfigDataMajorBattleFieldMapGridInfo p3)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void RefreshDebugRoad(MajorBattleFieldMapRoadUIController p1, ConfigDataMajorBattleFieldRouteInfo p2)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void RefreshDebugMapLabels()
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void ClearDebugMap()
	{
	}

	public void ApplyBubble(ConfigDataMajorBattleFieldPresentationInfo p1, int p2)
	{
		m_narrationPanel.SetActiveSafely(p2: true);
		m_narration.SetTextSafely(ConfigDataUtils._0024Shb(p1.TextStrKey));
		m_bubble.SetToUIStateExtra((p1.P2 == 0) ? "Normal" : "Emphasis");
		m_portraitState.SetToUIStateExtra((p1.P1 == 0) ? "Cat" : "Commander");
		if (p1.P1 == 1)
		{
			m_commanderPortrait.SetSpriteSafely(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2).GetCharacterCircleHeadIconPath());
		}
	}

	public UIProcess CreateMoveProcess(int p1, IList<int> p2, int p3)
	{
		if (p2 == null || p2.Count < 2)
		{
			return new CustomUIProcess((Action<bool> action) =>
			{
				ApplyTeamArrival(p1, p3);
				action(obj: true);
			}, UIProcess.ProcessExecMode.Serial);
		}
		if (!m_markerByTeam.TryGetValue(p1, out var value))
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] CreateMoveProcess 不播放移动：未找到主将头像 TeamId:" + p1, LogType.Error);
			return null;
		}
		List<Vector3> list = new List<Vector3>();
		foreach (int item in p2)
		{
			if (!m_gridById.TryGetValue(item, out var value2))
			{
				MajorBattleFieldLogUtil.LogRelease("[大战场] CreateMoveProcess 整条路径不播放：未找到地格 TeamId:" + p1 + " PathIndex:" + list.Count + " GridId:" + item, LogType.Error);
				return null;
			}
			list.Add(m_content.InverseTransformPoint(value2.m_teamRoot.position));
		}
		return new MajorBattleFieldMapMoveProcess(value.transform, list, m_content, FollowMovingTeam, (bool p4) =>
		{
			SetTeamGroupMoving(p1, p4);
		}, () =>
		{
			ApplyTeamArrival(p1, p3);
		});
	}

	private UIProcess CreateCaptureProcess(MajorBattleFieldGridOwnerChangeInfo p1)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		if (p1.OldOwner == p1.NewOwner || !m_gridById.TryGetValue(p1.GridId, out var value))
		{
			return presentationGroup;
		}
		presentationGroup.AddChild(new MapScrollProcess(this, (RectTransform)value.transform, p3: false));
		presentationGroup.AddChild(value.CreateOwnershipChangeProcess(p1.OldOwner, p1.NewOwner, m_captureEffectGroup));
		return presentationGroup;
	}

	public void ClearMapPresentation()
	{
		ClearRoadEffects();
		m_captureEffectGroup.StopStateChanging(p1: true);
		m_captureEffectGroup.gameObject.SetActiveSafely(p2: false);
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		CancelPanelPresentation();
		m_panelPresentation = new PresentationGroup();
		m_panelPresentation.AddChild(UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, HidePanelModels));
		m_panelPresentation.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_panel, p1 ? "Show" : "Close", p3: false, p4: true)));
		if (p1)
		{
			m_panelPresentation.AddChild(UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, ShowPanelModels));
		}
		return m_panelPresentation;
	}

	public void CancelPanelPresentation()
	{
		PresentationGroup.Cancel(m_panelPresentation);
		m_panelPresentation = null;
		if (m_modelController != null)
		{
			m_modelController.SetPresentationVisible(p1: false);
		}
	}

	private void HidePanelModels(Action<bool> p1)
	{
		if (m_modelController != null)
		{
			m_modelController.SetPresentationVisible(p1: false);
		}
		p1(obj: true);
	}

	private void ShowPanelModels(Action<bool> p1)
	{
		if (m_modelController != null)
		{
			m_modelController.SetPresentationVisible(p1: true);
		}
		p1(obj: true);
	}

	public UIProcess CreateRoadChangeProcess(IList<MajorBattleFieldRouteChangeInfo> p1, int p2 = 0, int p3 = 0)
	{
		PresentationGroup presentationGroup = new PresentationGroup();
		if (p1 == null)
		{
			return presentationGroup;
		}
		List<CommonUIStateController> ownedEffects = new List<CommonUIStateController>();
		List<RectTransform> ownedFocus = new List<RectTransform>();
		List<KeyValuePair<RectTransform, string>> list = new List<KeyValuePair<RectTransform, string>>();
		Dictionary<RectTransform, MajorBattleFieldRouteChangeInfo> dictionary = new Dictionary<RectTransform, MajorBattleFieldRouteChangeInfo>();
		foreach (MajorBattleFieldRouteChangeInfo item in p1)
		{
			if ((p2 != 0 && item.RouteId != p2) || (p3 != 0 && item.EventId != p3) || item.OldDirection == item.NewDirection)
			{
				continue;
			}
			ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(item.RouteId);
			if (configDataMajorBattleFieldRouteInfo != null && m_gridById.TryGetValue(configDataMajorBattleFieldRouteInfo.FromGridId, out var value) && m_gridById.TryGetValue(configDataMajorBattleFieldRouteInfo.ToGridId, out var value2))
			{
				CommonUIStateController commonUIStateController = UnityEngine.Object.Instantiate(m_roadEffectTemplate, m_roadEffectRoot, worldPositionStays: false);
				commonUIStateController.name = "RoadChange_" + configDataMajorBattleFieldRouteInfo.ID;
				commonUIStateController.gameObject.SetActive(value: true);
				commonUIStateController.SetToUIStateExtra("Hidden", p2: true);
				commonUIStateController.transform.position = (value.transform.position + value2.transform.position) * 0.5f;
				Vector3 vector = m_roadEffectRoot.InverseTransformPoint(value2.transform.position) - m_roadEffectRoot.InverseTransformPoint(value.transform.position);
				((RectTransform)commonUIStateController.transform).localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.y, vector.x) * 57.29578f);
				m_roadEffects.Add(commonUIStateController);
				ownedEffects.Add(commonUIStateController);
				dictionary.Add((RectTransform)commonUIStateController.transform, item);
				RectTransform key = (RectTransform)commonUIStateController.transform;
				string value3;
				if (item.NewDirection != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow)
				{
					value3 = ((item.OldDirection == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow) ? "Connect" : "Redirect");
				}
				else
				{
					value3 = "Disconnect";
				}
				list.Add(new KeyValuePair<RectTransform, string>(key, value3));
			}
		}
		while (list.Count > 0)
		{
			RectTransform component = new GameObject("RoadChangeFocus", typeof(RectTransform)).GetComponent<RectTransform>();
			component.SetParent(m_roadEffectRoot, worldPositionStays: false);
			m_roadEffectFocus.Add(component);
			ownedFocus.Add(component);
			Bounds bounds = new Bounds(list.get_Item(0).Key.localPosition, Vector3.zero);
			List<UIPlayingEffectInfo> list2 = new List<UIPlayingEffectInfo>();
			List<MajorBattleFieldRouteChangeInfo> groupChanges = new List<MajorBattleFieldRouteChangeInfo>();
			HashSet<string> hashSet = new HashSet<string>();
			int num = 0;
			while (num < list.Count && !hashSet.Contains(list.get_Item(num).Key.name))
			{
				Bounds bounds2 = bounds;
				bounds2.Encapsulate(list.get_Item(num).Key.localPosition);
				Vector3 vector2 = m_viewport.InverseTransformVector(m_roadEffectRoot.TransformVector(bounds2.size));
				if (list2.Count > 0 && (Mathf.Abs(vector2.x) > m_viewport.rect.width * 0.6f || Mathf.Abs(vector2.y) > m_viewport.rect.height * 0.6f))
				{
					break;
				}
				bounds = bounds2;
				hashSet.Add(list.get_Item(num).Key.name);
				list2.Add(new UIPlayingEffectInfo(list.get_Item(num).Key.GetComponent<CommonUIStateController>(), list.get_Item(num).Value, p3: false, p4: true));
				groupChanges.Add(dictionary.get_Item(list.get_Item(num).Key));
				list.RemoveAt(num);
			}
			component.localPosition = bounds.center;
			component.sizeDelta = (Vector2)bounds.size + new Vector2(140f, 140f);
			presentationGroup.AddChild(new CustomUIProcess((Action<bool> action) =>
			{
				foreach (MajorBattleFieldRouteChangeInfo item2 in groupChanges)
				{
					SetPresentationRoad(item2.RouteId, item2.OldDirection);
				}
				RefreshPresentationRoads();
				action(obj: true);
			}, UIProcess.ProcessExecMode.Serial));
			presentationGroup.AddChild(new MapScrollProcess(this, component, p3: false));
			presentationGroup.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, list2.ToArray()));
			presentationGroup.AddChild(new CustomUIProcess((Action<bool> action) =>
			{
				foreach (MajorBattleFieldRouteChangeInfo item3 in groupChanges)
				{
					SetPresentationRoad(item3.RouteId, item3.NewDirection);
				}
				RefreshPresentationRoads();
				action(obj: true);
			}, UIProcess.ProcessExecMode.Serial));
			foreach (UIPlayingEffectInfo item4 in list2)
			{
				presentationGroup.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(item4.UIStateCtrl, "Hidden", p3: true, p4: true)));
			}
		}
		presentationGroup.AddChild(new CustomUIProcess((Action<bool> action) =>
		{
			foreach (CommonUIStateController item5 in ownedEffects)
			{
				m_roadEffects.Remove(item5);
				if (item5 != null)
				{
					UnityEngine.Object.Destroy(item5.gameObject);
				}
			}
			foreach (RectTransform item6 in ownedFocus)
			{
				m_roadEffectFocus.Remove(item6);
				if (item6 != null)
				{
					UnityEngine.Object.Destroy(item6.gameObject);
				}
			}
			action(obj: true);
		}, UIProcess.ProcessExecMode.Serial));
		return presentationGroup;
	}

	private void ClearRoadEffects()
	{
		foreach (CommonUIStateController roadEffect in m_roadEffects)
		{
			if (roadEffect != null)
			{
				UnityEngine.Object.Destroy(roadEffect.gameObject);
			}
		}
		foreach (RectTransform item in m_roadEffectFocus)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		m_roadEffects.Clear();
		m_roadEffectFocus.Clear();
	}

	public void FocusGridImmediately(int p1)
	{
		if (m_gridById.TryGetValue(p1, out var value))
		{
			m_scroll.StopMovement();
			m_content.anchoredPosition = GetScrollPosition(GetViewportBounds((RectTransform)value.transform), p2: true, p3: false);
		}
	}

	public UIProcess CreateTeamFocusProcess(int p1)
	{
		if (!m_markerByTeam.TryGetValue(p1, out var value))
		{
			return null;
		}
		return new MapScrollProcess(this, (RectTransform)value.transform, p3: true);
	}

	public void FollowMovingTeam(Transform p1, bool p2)
	{
		Bounds p3 = new Bounds(m_viewport.InverseTransformPoint(p1.position), Vector3.zero);
		m_scroll.StopMovement();
		m_content.anchoredPosition = GetScrollPosition(p3, p2, p3: true);
	}

	private Bounds GetViewportBounds(RectTransform p1)
	{
		p1.GetWorldCorners(m_scrollCorners);
		Bounds result = new Bounds(m_viewport.InverseTransformPoint(m_scrollCorners[0]), Vector3.zero);
		for (int i = 1; i < m_scrollCorners.Length; i++)
		{
			result.Encapsulate(m_viewport.InverseTransformPoint(m_scrollCorners[i]));
		}
		return result;
	}

	private Vector2 GetScrollPosition(Bounds p1, bool p2, bool p3)
	{
		Rect rect = m_viewport.rect;
		float num;
		if (p2)
		{
			num = 0f;
		}
		else
		{
			num = (p3 ? 0.2f : 0.15f);
		}
		Vector2 vector = new Vector2(GetAxisOffset(p1.min.x, p1.max.x, rect.xMin + rect.width * num, rect.xMax - rect.width * num, p2), GetAxisOffset(p1.min.y, p1.max.y, rect.yMin + rect.height * num, rect.yMax - rect.height * num, p2));
		Vector3 vector2 = m_content.parent.InverseTransformVector(m_viewport.TransformVector(vector));
		return ClampScrollPosition(m_content.anchoredPosition + (Vector2)vector2);
	}

	private static float GetAxisOffset(float p1, float p2, float p3, float p4, bool p5)
	{
		if (p5 || p2 - p1 > p4 - p3)
		{
			return (p3 + p4 - p1 - p2) * 0.5f;
		}
		if (p1 < p3)
		{
			return p3 - p1;
		}
		if (p2 > p4)
		{
			return p4 - p2;
		}
		return 0f;
	}

	private Vector2 ClampScrollPosition(Vector2 p1)
	{
		Bounds viewportBounds = GetViewportBounds(m_content);
		Rect rect = m_viewport.rect;
		Vector3 vector = m_viewport.InverseTransformVector(m_content.parent.TransformVector(p1 - m_content.anchoredPosition));
		vector.x = ((viewportBounds.size.x <= rect.width) ? (rect.center.x - viewportBounds.center.x) : Mathf.Clamp(vector.x, rect.xMax - viewportBounds.max.x, rect.xMin - viewportBounds.min.x));
		vector.y = ((viewportBounds.size.y <= rect.height) ? (rect.center.y - viewportBounds.center.y) : Mathf.Clamp(vector.y, rect.yMax - viewportBounds.max.y, rect.yMin - viewportBounds.min.y));
		Vector3 vector2 = m_content.parent.InverseTransformVector(m_viewport.TransformVector(vector));
		return m_content.anchoredPosition + (Vector2)vector2;
	}

	public UIProcess CreateGridGuideProcess(int p1, int p2)
	{
		if (!m_gridById.TryGetValue(p1, out var value))
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 手指表现目标不在当前地图 GridId:" + p1, LogType.Error);
			return null;
		}
		PresentationGroup presentationGroup = new PresentationGroup();
		presentationGroup.AddChild(new MapScrollProcess(this, (RectTransform)value.transform, p3: true));
		presentationGroup.AddChild(new GridGuideProcess(this, (RectTransform)value.transform, p2));
		return presentationGroup;
	}

	private void RefreshTeamGroups()
	{
		foreach (KeyValuePair<int, MajorBattleFieldMapGridUIController> item in m_gridById)
		{
			int num = 0;
			int num2 = 0;
			m_representativeByGrid.TryGetValue(item.Key, out var value);
			foreach (KeyValuePair<int, MajorBattleFieldMapMarkerUIController> item2 in m_markerByTeam)
			{
				if (item2.Key != m_movingTeamId && item2.Value.GridId == item.Key)
				{
					num++;
					if (num2 == 0 || item2.Key == value || (num2 != value && item2.Value.DisplayOrder < m_markerByTeam.get_Item(num2).DisplayOrder))
					{
						num2 = item2.Key;
					}
				}
			}
			if (m_selectedTeamId != m_movingTeamId && m_markerByTeam.TryGetValue(m_selectedTeamId, out var value2) && value2.GridId == item.Key)
			{
				num2 = m_selectedTeamId;
			}
			m_representativeByGrid.set_Item(item.Key, num2);
			item.Value.SetTeamCount(num);
			foreach (KeyValuePair<int, MajorBattleFieldMapMarkerUIController> item3 in m_markerByTeam)
			{
				if (item3.Value.GridId == item.Key)
				{
					item3.Value.SetRepresentative(item3.Key == num2 || item3.Key == m_movingTeamId);
				}
			}
		}
	}

	private void SetTeamGroupMoving(int p1, bool p2)
	{
		m_movingTeamId = (p2 ? p1 : 0);
		RefreshTeamGroups();
	}

	private void ApplyTeamArrival(int p1, int p2)
	{
		if (p2 > 0 && m_markerByTeam.TryGetValue(p1, out var value) && value.GridId == p2)
		{
			m_representativeByGrid.set_Item(p2, p1);
			RefreshTeamGroups();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_grids.Setup(m_gridTemplate, m_gridRoot);
		m_backgrounds.Setup(m_backgroundTemplate, m_backgroundRoot);
		m_roads.Setup(m_roadTemplate, m_roadRoot);
		m_teams.Setup(m_teamTemplate, m_teamRoot);
		m_markers.Setup(m_markerTemplate, m_gridRoot);
		m_enemies.Setup(m_enemyTemplate, m_gridRoot);
	}

	private void RefreshBattleTitle(string p1)
	{
		string text = p1 ?? string.Empty;
		m_title.SetTextSafely((text.Length > 0) ? text.Substring(0, 1) : string.Empty);
		m_titleMiddle.SetTextSafely((text.Length > 2) ? text.Substring(1, text.Length - 2) : string.Empty);
		m_titleLast.SetTextSafely((text.Length > 1) ? text.Substring(text.Length - 1) : string.Empty);
	}

	public void SetModelLayer(MajorBattleFieldMapModelUIController p1)
	{
		m_modelController = p1;
		p1.Initialize(m_viewport);
	}

	public void Refresh(MajorBattleFieldRunInfo p1, int p2, HashSet<int> p3, long p4, bool p5, bool p6)
	{
		m_endDayFx.SetActiveSafely(p6);
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId);
		m_day.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TheDayth), "<color=#D34F10>" + p1.Day + "</color>"));
		m_supply.SetTextSafely(p1.Supply.ToString());
		m_cost.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SimulationGamePerDay), -p4));
		RefreshBattleTitle(configDataMajorBattleFieldEntryInfo.BattleName);
		Vector2 cellSize = MajorBattleFieldMapLayout.GetCellSize((RectTransform)m_backgroundTemplate.transform);
		if (cellSize.x <= 0f || cellSize.y <= 0f)
		{
			return;
		}
		Vector2 contentSize = MajorBattleFieldMapLayout.GetContentSize(configDataMajorBattleFieldEntryInfo.MapGridCountX, configDataMajorBattleFieldEntryInfo.MapGridCountY, cellSize);
		contentSize.y += 200f;
		m_content.sizeDelta = Vector2.Max(contentSize, m_viewport.rect.size);
		List<int> list = new List<int>(p1.Grids.Keys);
		list.RemoveAll((int p11) =>
		{
			if (ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p11) != null)
			{
				return false;
			}
			MajorBattleFieldLogUtil.LogRelease("[大战场] 跳过缺失配置地格 EntryId:" + p1.EntryId + " GridId:" + p11, LogType.Error);
			return true;
		});
		list.Sort();
		foreach (MajorBattleFieldMapGridUIController value in m_gridById.Values)
		{
			value.ClearEnemyDisplay();
		}
		m_gridById.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ConfigDataMajorBattleFieldEventInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEventInfo().Values)
		{
			if (value2.EntryId == p1.EntryId && value2.ReminderGridId > 0 && !p1.CompletedEventIds.Contains(value2.ID))
			{
				hashSet.Add(value2.ReminderGridId);
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = list.get_Item(num);
			ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(num2);
			MajorBattleFieldMapGridUIController majorBattleFieldMapGridUIController = m_grids.Refresh(num, out var p7);
			if (p7)
			{
				majorBattleFieldMapGridUIController.EventOnClick += OnGrid;
			}
			majorBattleFieldMapGridUIController.BindGrid(num2, configDataMajorBattleFieldMapGridInfo, p3.Contains(num2), m_enemies, m_modelController);
			majorBattleFieldMapGridUIController.ShowEventReminder(hashSet.Contains(num2));
			Place((RectTransform)majorBattleFieldMapGridUIController.transform, MajorBattleFieldMapLayout.GetCellCenter(configDataMajorBattleFieldMapGridInfo.X, configDataMajorBattleFieldMapGridInfo.Y, cellSize));
			m_gridById.Add(num2, majorBattleFieldMapGridUIController);
			MajorBattleFieldMapBackgroundUIController majorBattleFieldMapBackgroundUIController = m_backgrounds.Refresh(num, out p7);
			Place((RectTransform)majorBattleFieldMapBackgroundUIController.transform, ((RectTransform)majorBattleFieldMapGridUIController.transform).anchoredPosition);
			majorBattleFieldMapBackgroundUIController.Refresh();
		}
		m_grids.DeactiveFrom(list.Count);
		m_backgrounds.DeactiveFrom(list.Count);
		m_presentationEntryId = p1.EntryId;
		m_presentationMapId = configDataMajorBattleFieldEntryInfo.MapId;
		m_markers.DeactiveFrom(0);
		m_markerByTeam.Clear();
		int num3 = 0;
		m_movingTeamId = 0;
		m_selectedTeamId = p2;
		for (int num4 = 0; num4 < p1.CommanderCharIds.Count; num4++)
		{
			MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = p1.Teams.get_Item(p1.CommanderCharIds.get_Item(num4));
			bool flag = majorBattleFieldTeamInfo.IsDeployed && GameStaticVar.gamePlayer._0024lDe(p1.EntryId, majorBattleFieldTeamInfo.TeamId, out var p8, out var _) && p8 > 0;
			MajorBattleFieldMapTeamUIController majorBattleFieldMapTeamUIController = m_teams.Refresh(num4, out var p10);
			if (p10)
			{
				majorBattleFieldMapTeamUIController.EventOnSelect += OnTeam;
			}
			majorBattleFieldMapTeamUIController.Refresh(majorBattleFieldTeamInfo, flag, p2 == majorBattleFieldTeamInfo.TeamId, p1.Day, configDataMajorBattleFieldEntryInfo.MaxTeamDeputyCount);
			if (majorBattleFieldTeamInfo.IsDeployed && m_gridById.ContainsKey(majorBattleFieldTeamInfo.GridId))
			{
				MajorBattleFieldMapMarkerUIController majorBattleFieldMapMarkerUIController = m_markers.Refresh(num3++, out p10);
				majorBattleFieldMapMarkerUIController.transform.SetParent(m_gridById.get_Item(majorBattleFieldTeamInfo.GridId).m_teamRoot, worldPositionStays: false);
				majorBattleFieldMapMarkerUIController.Refresh(majorBattleFieldTeamInfo.TeamId, majorBattleFieldTeamInfo.GridId, num4, flag, p2 == majorBattleFieldTeamInfo.TeamId);
				majorBattleFieldMapMarkerUIController.transform.localPosition = Vector3.zero;
				m_markerByTeam.Add(majorBattleFieldTeamInfo.TeamId, majorBattleFieldMapMarkerUIController);
				if (flag)
				{
					majorBattleFieldMapMarkerUIController.transform.SetAsLastSibling();
				}
			}
		}
		m_teams.DeactiveFrom(p1.CommanderCharIds.Count);
		m_deployRedMark.SetActiveSafely(p5);
		RefreshTeamGroups();
		ApplyCurrentMapDisplay(p1);
		if (m_modelController != null)
		{
			m_modelController.RefreshModels(m_markerByTeam);
		}
	}

	private void RefreshMapRoads(IDictionary<int, MajorBattleFieldRouteConnectivityConfig> p1, int p2)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataMajorBattleFieldRouteInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldRouteInfo())
		{
			if (item.Value.MapId == p2)
			{
				list.Add(item.Key);
			}
		}
		list.Sort();
		RefreshRoadJunctions(p1, list);
		int p3 = 0;
		m_roadById.Clear();
		foreach (int item2 in list)
		{
			ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(item2);
			if (!m_gridById.ContainsKey(configDataMajorBattleFieldRouteInfo.FromGridId) || !m_gridById.ContainsKey(configDataMajorBattleFieldRouteInfo.ToGridId))
			{
				continue;
			}
			bool flag = p1.TryGetValue(item2, out var value) && value != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow;
			if (configDataMajorBattleFieldRouteInfo.Direction == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow)
			{
				MajorBattleFieldLogUtil.LogRelease("[大战场] 道路配置 Direction=0，兼容显示红叉 EntryId:" + m_presentationEntryId + " MapId:" + p2 + " RouteId:" + item2, LogType.Warning);
				flag = false;
			}
			MajorBattleFieldMapRoadUIController majorBattleFieldMapRoadUIController = m_roads.Refresh(p3++, out var _);
			m_roadById.Add(item2, majorBattleFieldMapRoadUIController);
			majorBattleFieldMapRoadUIController.Refresh(((RectTransform)m_gridById.get_Item(configDataMajorBattleFieldRouteInfo.FromGridId).transform).anchoredPosition, ((RectTransform)m_gridById.get_Item(configDataMajorBattleFieldRouteInfo.ToGridId).transform).anchoredPosition, flag, value, m_roadJunctionGrids.Contains(configDataMajorBattleFieldRouteInfo.FromGridId), m_roadJunctionGrids.Contains(configDataMajorBattleFieldRouteInfo.ToGridId));
			if (flag)
			{
				Color color = majorBattleFieldMapRoadUIController.m_line.GetComponent<Image>().color;
				if (m_roadJunctionByGrid.TryGetValue(configDataMajorBattleFieldRouteInfo.FromGridId, out var value2))
				{
					value2.color = color;
				}
				if (m_roadJunctionByGrid.TryGetValue(configDataMajorBattleFieldRouteInfo.ToGridId, out value2))
				{
					value2.color = color;
				}
			}
		}
		m_roads.DeactiveFrom(p3);
	}

	private static void Place(RectTransform p1, Vector2 p2)
	{
		Vector2 anchorMin = (p1.anchorMax = Vector2.zero);
		p1.anchorMin = anchorMin;
		p1.anchoredPosition = p2;
	}

	private void OnGrid(int p1)
	{
		if (EventOnGrid != null)
		{
			EventOnGrid(p1);
		}
	}

	private void OnTeam(int p1)
	{
		if (EventOnTeam != null)
		{
			EventOnTeam(p1);
		}
	}

	private void RefreshRoadJunctions(IDictionary<int, MajorBattleFieldRouteConnectivityConfig> p1, List<int> p2)
	{
		m_roadJunctionGrids.Clear();
		m_roadJunctionByGrid.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in p2)
		{
			ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(item);
			if (configDataMajorBattleFieldRouteInfo.Direction != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow && p1.TryGetValue(item, out var value) && value != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow && m_gridById.ContainsKey(configDataMajorBattleFieldRouteInfo.FromGridId) && m_gridById.ContainsKey(configDataMajorBattleFieldRouteInfo.ToGridId))
			{
				Vector2 anchoredPosition = ((RectTransform)m_gridById.get_Item(configDataMajorBattleFieldRouteInfo.FromGridId).transform).anchoredPosition;
				Vector2 anchoredPosition2 = ((RectTransform)m_gridById.get_Item(configDataMajorBattleFieldRouteInfo.ToGridId).transform).anchoredPosition;
				if ((!Mathf.Approximately(anchoredPosition.x, anchoredPosition2.x) && !Mathf.Approximately(anchoredPosition.y, anchoredPosition2.y)) || anchoredPosition == anchoredPosition2)
				{
					hashSet.Add(configDataMajorBattleFieldRouteInfo.FromGridId);
					hashSet.Add(configDataMajorBattleFieldRouteInfo.ToGridId);
					continue;
				}
				dictionary.TryGetValue(configDataMajorBattleFieldRouteInfo.FromGridId, out var value2);
				dictionary.set_Item(configDataMajorBattleFieldRouteInfo.FromGridId, value2 + 1);
				dictionary.TryGetValue(configDataMajorBattleFieldRouteInfo.ToGridId, out value2);
				dictionary.set_Item(configDataMajorBattleFieldRouteInfo.ToGridId, value2 + 1);
			}
		}
		Image component = m_roadTemplate.transform.Find("Line").GetComponent<Image>();
		float num = component.rectTransform.rect.height * Mathf.Abs(component.transform.localScale.y);
		int num2 = 0;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			if (item2.Value >= 2 && !hashSet.Contains(item2.Key))
			{
				m_roadJunctionGrids.Add(item2.Key);
				if (num2 == m_roadJunctions.Count)
				{
					m_roadJunctions.Add(UnityEngine.Object.Instantiate(component, m_roadRoot.transform, worldPositionStays: false));
				}
				Image image = m_roadJunctions.get_Item(num2++);
				m_roadJunctionByGrid.Add(item2.Key, image);
				image.name = "RoadJunction_" + item2.Key;
				image.color = component.color;
				image.raycastTarget = false;
				RectTransform rectTransform = image.rectTransform;
				Vector2 anchorMin = (image.rectTransform.anchorMax = Vector2.zero);
				rectTransform.anchorMin = anchorMin;
				image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
				image.rectTransform.localScale = Vector3.one;
				image.rectTransform.localRotation = Quaternion.identity;
				image.rectTransform.sizeDelta = new Vector2(num, num);
				image.rectTransform.anchoredPosition = ((RectTransform)m_gridById.get_Item(item2.Key).transform).anchoredPosition;
				image.gameObject.SetActiveSafely(p2: true);
			}
		}
		for (int i = num2; i < m_roadJunctions.Count; i++)
		{
			m_roadJunctions.get_Item(i).gameObject.SetActiveSafely(p2: false);
		}
	}

	public override void Clear()
	{
		CancelPanelPresentation();
		m_modelController = null;
		ClearRoadEffects();
		foreach (MajorBattleFieldMapGridUIController value in m_gridById.Values)
		{
			value.ClearEnemyDisplay();
		}
		m_gridById.Clear();
		m_markerByTeam.Clear();
		m_representativeByGrid.Clear();
		m_movingTeamId = 0;
		m_roadById.Clear();
		foreach (Image roadJunction in m_roadJunctions)
		{
			if (roadJunction != null)
			{
				UnityEngine.Object.Destroy(roadJunction.gameObject);
			}
		}
		m_roadJunctions.Clear();
		m_roadJunctionGrids.Clear();
		m_roadJunctionByGrid.Clear();
		EventOnGrid = null;
		EventOnTeam = null;
		base.Clear();
	}
}
