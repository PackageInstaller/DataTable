using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using EZ_Pooling;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Battle;

public class BattleModeHandler : Singleton<BattleModeHandler>
{
	private sealed class MirrorSkillPreviewPart
	{
		public BattleActorChar Caster { get; private set; }

		public ActorSkillBase Skill { get; private set; }

		public BattleGrid SelectGrid1 { get; private set; }

		public BattleGrid SelectGrid2 { get; private set; }

		public List<BattleGridInfo4Attack> AttackGrids { get; private set; }

		public MirrorSkillPreviewPart(BattleActorChar p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, List<BattleGridInfo4Attack> p5)
		{
			Caster = p1;
			Skill = p2;
			SelectGrid1 = p3;
			SelectGrid2 = p4;
			AttackGrids = p5;
		}
	}

	private readonly HashSet<int> m_needShowBloodPercentActors = new HashSet<int>();

	private ModeBase m_modeBase;

	private ModeOfDeafult m_modeOfDeafult;

	private ModeOfClickNormalActor m_modeOfClickNormalActor;

	private ModeOfClickMoveActor m_modeOfClickMoveActor;

	private ModeOfSelectSkillTarget m_modeOfSelectSkillTarget;

	private ModeOfSkillConfirm m_modeOfSkillConfirm;

	private ModeOfSelectTeleportGrid m_modeOfSelectTeleportGrid;

	private ModeOfWithdraw m_modeOfWithdraw;

	private ModeOfBattleReplay m_modeOfBattleReplay;

	private ModeOfSelectSummonBeastGrid m_modeOfSelectSummonBeastGrid;

	private ModeOfSummonBeastConfirm m_modeOfSummonBeastConfirm;

	private ModeOfSelectRefinerSkillTarget m_modeOfSelectRefinerSkillTarget;

	private ModeOfRefinerSkillTargetConfirm m_modeOfRefinerSkillTargetConfirm;

	private ModeOfSouShenSelectCardTargetGrid m_modeOfSouShenSelectCardTargetGrid;

	private ModeOfSouShenCardTargetConfirm m_modeOfSouShenCardTargetConfirm;

	private ModeOfSelectSkillSecondTarget m_modeOfSelectSkillSecondTarget;

	public List<BattleLineData> m_battleLines = new List<BattleLineData>();

	private float m_lastClickTime;

	private Grid2D m_preClickGrid;

	public Grid2D m_preClickGridForDebugGUI = Grid2D.Null;

	public bool IsLastClick;

	private readonly Dictionary<int, GameObject> m_passengerLandingPreviewModels = new Dictionary<int, GameObject>();

	private readonly List<BattleLineRender> m_passengerLandingPreviewLines = new List<BattleLineRender>();

	private readonly List<RuntimeAnimatorController> m_passengerLandingPreviewControllers = new List<RuntimeAnimatorController>();

	private int? m_temporarySkillId;

	private ControllerId m_temporarySkillControllerId;

	private BattleUITask BattleUITask => BattleUITask.GetUITask();

	private BattleModeType BattleModeType { get; set; }

	public BattleActorInfo ActionActor { get; set; }

	public bool IsForceActorAction => IsForceActorActive(BattleActorInfoManager.Instance.GetAllActor());

	public ActorSkillBase CastSkillInfo { get; private set; }

	public int ParentSkillId { get; private set; }

	public Grid2D SkillTarget { get; private set; }

	public Grid2D TargetGrid { get; private set; }

	public Grid2D PreClickGrid => m_preClickGrid;

	public bool IsCanClickGridToMove { get; set; }

	public ControllerId ActiveControllerId { get; private set; }

	public int ActiveHuanShouId { get; private set; }

	public IEnumerable<BattleGrid> ValidSummonGrids { get; private set; }

	public SouShenCardTargetData SouShenCardTargetData { get; private set; }

	public Grid2D? SecondTargetGrid
	{
		get
		{
			if (SouShenCardTargetData == null)
			{
				return null;
			}
			if (Grid2D._0024hFb(SouShenCardTargetData.SecondTarget, Grid2D.Null))
			{
				return null;
			}
			return SouShenCardTargetData.SecondTarget;
		}
	}

	public static bool EnableSkillLandingPreview { get; set; } = true;

	public static bool EnableSkillLandingPreviewLine { get; set; } = true;

	protected override void Init()
	{
		BattleModeType = BattleModeType.Default;
		m_modeOfDeafult = new ModeOfDeafult();
		m_modeOfClickNormalActor = new ModeOfClickNormalActor();
		m_modeOfClickMoveActor = new ModeOfClickMoveActor();
		m_modeOfSelectSkillTarget = new ModeOfSelectSkillTarget();
		m_modeOfSkillConfirm = new ModeOfSkillConfirm();
		m_modeOfSelectTeleportGrid = new ModeOfSelectTeleportGrid();
		m_modeOfWithdraw = new ModeOfWithdraw();
		m_modeOfBattleReplay = new ModeOfBattleReplay();
		m_modeOfSelectSummonBeastGrid = new ModeOfSelectSummonBeastGrid();
		m_modeOfSummonBeastConfirm = new ModeOfSummonBeastConfirm();
		m_modeOfSelectRefinerSkillTarget = new ModeOfSelectRefinerSkillTarget();
		m_modeOfRefinerSkillTargetConfirm = new ModeOfRefinerSkillTargetConfirm();
		m_modeOfSouShenSelectCardTargetGrid = new ModeOfSouShenSelectCardTargetGrid();
		m_modeOfSouShenCardTargetConfirm = new ModeOfSouShenCardTargetConfirm();
		m_modeOfSelectSkillSecondTarget = new ModeOfSelectSkillSecondTarget();
		IsCanClickGridToMove = true;
	}

	protected override void UnInit()
	{
		m_modeOfDeafult = null;
		m_modeOfClickNormalActor = null;
		m_modeOfClickMoveActor = null;
		m_modeOfSelectSkillTarget = null;
		m_modeOfSkillConfirm = null;
		m_modeOfSelectTeleportGrid = null;
		m_modeOfWithdraw = null;
		m_modeOfBattleReplay = null;
		ClearPassengerLandingPreview();
		Reset();
	}

	public void Reset()
	{
		HidePassengerLandingPreview();
		if (ActionActor != null)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
		}
		ActionActor = null;
		CastSkillInfo = null;
		SkillTarget = Grid2D.Null;
		TargetGrid = Grid2D.Null;
		m_preClickGrid = Grid2D.Null;
		m_lastClickTime = 0f;
		IsCanClickGridToMove = true;
		ParentSkillId = 0;
		ActiveControllerId = ControllerId.ControllerId_None;
		ActiveHuanShouId = 0;
		ValidSummonGrids = null;
		ResetForSouShen();
	}

	public void OnFingerClick(Vector2 p1)
	{
		if (IsCanClickGridToMove)
		{
			if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(p1, out var p2))
			{
				TryRedirectModeUIState(BattleModeType, null);
			}
			else
			{
				OnGridClick(p2);
			}
		}
	}

	public void OnGridClick(Grid2D p1)
	{
		if (Grid2D._0024hFb(m_preClickGrid, p1) && Time.realtimeSinceStartup - m_lastClickTime <= 0.4f)
		{
			return;
		}
		m_lastClickTime = Time.realtimeSinceStartup;
		m_preClickGrid = p1;
		m_preClickGridForDebugGUI = p1;
		Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.BattleMenu);
		if (BattleStaticVar.activeTeam != null && !BattleStaticVar.isHostTeamTrusteeship && (!Singleton<BattleManager>.HasInstance || !Singleton<BattleManager>.Instance.isBusy))
		{
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(p1: true, p1);
			switch (BattleModeType)
			{
			case BattleModeType.Default:
				m_modeBase = m_modeOfDeafult;
				break;
			case BattleModeType.Withdrew:
				m_modeBase = m_modeOfWithdraw;
				break;
			case BattleModeType.SelectNormalActor:
				m_modeBase = m_modeOfClickNormalActor;
				break;
			case BattleModeType.SelectMoveActor:
				m_modeBase = m_modeOfClickMoveActor;
				break;
			case BattleModeType.SelectSkillTarget:
				m_modeBase = m_modeOfSelectSkillTarget;
				break;
			case BattleModeType.SelectTeleportGrid:
				m_modeBase = m_modeOfSelectTeleportGrid;
				break;
			case BattleModeType.SkillConfirm:
				m_modeBase = m_modeOfSkillConfirm;
				break;
			case BattleModeType.BattleReplay:
				m_modeBase = m_modeOfBattleReplay;
				break;
			case BattleModeType.SelectSummonBeastGrid:
				m_modeBase = m_modeOfSelectSummonBeastGrid;
				break;
			case BattleModeType.SummonBeastConfirm:
				m_modeBase = m_modeOfSummonBeastConfirm;
				break;
			case BattleModeType.SelectRefinerSkillTarget:
				m_modeBase = m_modeOfSelectRefinerSkillTarget;
				break;
			case BattleModeType.RefinerSkillTargetConfirm:
				m_modeBase = m_modeOfRefinerSkillTargetConfirm;
				break;
			case BattleModeType.SelectSouShenCardTarget:
				m_modeBase = m_modeOfSouShenSelectCardTargetGrid;
				break;
			case BattleModeType.SouShenCardTargetConfirm:
				m_modeBase = m_modeOfSouShenCardTargetConfirm;
				break;
			case BattleModeType.SelectSkillSecondTarget:
				m_modeBase = m_modeOfSelectSkillSecondTarget;
				break;
			default:
				m_modeBase = m_modeOfDeafult;
				break;
			}
			m_modeBase.Process(this, p1);
		}
	}

	public void OnPreCancelButtonClick()
	{
		Debug.Log("OnPreCancelButtonClick");
		HidePassengerLandingPreview();
		if (BattleModeType == BattleModeType.SelectSouShenCardTarget)
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (BattleModeType == BattleModeType.SelectRefinerSkillTarget)
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (BattleModeType == BattleModeType.SelectSummonBeastGrid)
		{
			SetUIState2Default();
		}
		else
		{
			if (ActionActor == null || CastSkillInfo == null)
			{
				return;
			}
			if (ActionActor._0024gub(SceneActorType.FaBaoActor))
			{
				SetUIState2Default();
				if (BattleUITask != null)
				{
					BattleUITask.ShowOrHideFaBaoSkillFunctionUI(p1: true);
					BattleUITask.ExpandOrShrinkFaBaoSkillFunctionUI(p1: true);
				}
			}
			else if (BattleModeType == BattleModeType.SelectSkillSecondTarget)
			{
				Set2DefaultMaterialOfActorOnGrid(SkillTarget);
				SkillTarget = Grid2D.Null;
				SetUIState2SelectSkillTarget(CastSkillInfo);
			}
			else if (BattleModeType == BattleModeType.SelectTeleportGrid)
			{
				if (CastSkillInfo._0024tCA())
				{
					SetUIState2MoveActor(ActionActor, p2: false, p3: true, 2);
				}
				else
				{
					SetUIState2SelectSkillTarget(CastSkillInfo);
				}
			}
			else
			{
				SetUIState2MoveActor(ActionActor, p2: false, p3: true, 2);
			}
		}
	}

	public void OnCancelButtonClick()
	{
		Debug.Log("OnCancelButtonClick");
		HidePassengerLandingPreview();
		if (BattleModeType == BattleModeType.SouShenCardTargetConfirm)
		{
			if (BattleStaticVar.mainBattle._0024yZC(BattleStaticVar.ActiveTeamControllerId, SouShenCardTargetData.CardInstanceId) <= 1)
			{
				if (CastSkillInfo != null)
				{
					List<BattleGridInfo4Attack> skillFinalRangeRegion = GetSkillFinalRangeRegion(CastSkillInfo);
					CancelPreviewSceneActorBloodChange(skillFinalRangeRegion);
				}
				SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			}
			else
			{
				SetUIState2SelectSouShenCardTarget(BattleStaticVar.ActiveTeamControllerId, SouShenCardTargetData.CardInstanceId, SouShenCardTargetData.FirstTarget);
			}
			return;
		}
		if (BattleModeType == BattleModeType.RefinerSkillTargetConfirm)
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		if (BattleModeType == BattleModeType.SummonBeastConfirm)
		{
			SetUIState2SelectSummonBeastGrid(ActiveControllerId, ActiveHuanShouId, ValidSummonGrids);
		}
		else if (BattleModeType == BattleModeType.SelectSkillSecondTarget)
		{
			Set2DefaultMaterialOfActorOnGrid(SkillTarget);
			SkillTarget = Grid2D.Null;
			SetUIState2SelectSkillTarget(CastSkillInfo);
		}
		else if (ActionActor != null && CastSkillInfo != null)
		{
			if (ActionActor._0024gub(SceneActorType.FaBaoActor))
			{
				List<BattleGridInfo4Attack> skillFinalRangeRegion2 = GetSkillFinalRangeRegion(CastSkillInfo);
				Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion2);
				CancelPreviewSceneActorBloodChange(skillFinalRangeRegion2);
				SetUIState2SelectSkillTarget(CastSkillInfo);
			}
			else if (BattleHelper._0024iVb(CastSkillInfo))
			{
				List<BattleGridInfo4Attack> skillFinalRangeRegion3 = GetSkillFinalRangeRegion(CastSkillInfo);
				CancelPreviewSceneActorBloodChange(skillFinalRangeRegion3);
				Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion3);
				SetUIState2SelectSkillSecondTarget(SouShenCardTargetData.FirstTarget);
			}
			else if (CastSkillInfo is ActorSkillTeleport)
			{
				SetUIState2TeleportPosition(SkillTarget);
			}
			else if (CastSkillInfo._0024tCA() || CastSkillInfo is ActorSkillExchangePosition)
			{
				List<BattleGridInfo4Attack> skillFinalRangeRegion4 = GetSkillFinalRangeRegion(CastSkillInfo);
				Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion4);
				CancelPreviewSceneActorBloodChange(skillFinalRangeRegion4);
				SetUIState2MoveActor(ActionActor, p2: true, p3: true, 2);
			}
			else
			{
				List<BattleGridInfo4Attack> skillFinalRangeRegion5 = GetSkillFinalRangeRegion(CastSkillInfo);
				Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion5);
				CancelPreviewSceneActorBloodChange(skillFinalRangeRegion5);
				SetUIState2SelectSkillTarget(CastSkillInfo);
			}
		}
	}

	public void SetCommonButtonState(BattleUILayoutEnum p1)
	{
		if (BattleUITask != null)
		{
			BattleUITask.SetCommonButtonState(p1, ActionActor);
		}
	}

	public void StartCastSkill(List<int> p1 = null)
	{
		ClearPassengerLandingPreview();
		if (BattleModeType == BattleModeType.SouShenCardTargetConfirm)
		{
			StartPlaySouShenCard();
		}
		else if (BattleModeType == BattleModeType.RefinerSkillTargetConfirm)
		{
			StartCastRefinerSkill();
		}
		else if (BattleModeType == BattleModeType.SummonBeastConfirm)
		{
			StartSummonBeast();
		}
		else if (ActionActor != null && CastSkillInfo != null)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
			if (ActionActor._0024gub(SceneActorType.FaBaoActor) && BattleUITask != null)
			{
				BattleUITask.ExpandOrShrinkFaBaoSkillFunctionUI(p1: false);
				BattleUITask.ShowOrHideFaBaoSkillFunctionUI(p1: false);
			}
			List<BattleGridInfo4Attack> skillFinalRangeRegion = GetSkillFinalRangeRegion(CastSkillInfo);
			Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion);
			CancelPreviewSceneActorBloodChange(skillFinalRangeRegion);
			BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId).SaveActorCurrentDir();
			if (ActionActor._0024Rub(CastSkillInfo._0024wtC(), SkillTarget, TargetGrid, out var p2, p1))
			{
				Debug.Log(string.Format("[BattleAction] {0} ({4}_{5}) start cast skill({6}), RawLocation {1}, SkillTarget: {2}  TargetGrid: {3}", ActionActor.Name, ActionActor.RawLocation, SkillTarget, TargetGrid, ActionActor.CharacterId, ActionActor.ActorId, CastSkillInfo._0024wtC()));
				ActionActor._0024vTb(ActionActor.RawLocation);
				SetCommonButtonState(BattleUILayoutEnum.CastSkill);
				ActionEnd(p1: false);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
		}
	}

	public void ShowOrHideDangerRange(bool p1 = true)
	{
		if (p1)
		{
			UpdateDangerRange();
		}
		else
		{
			Singleton<BattleSceneGridManager>.Instance.ShowDangerRange(null);
		}
	}

	public void SwitchShowDangerRange()
	{
		LocalUserConfig.Instance.IsShowBattleDangerRange = !LocalUserConfig.Instance.IsShowBattleDangerRange;
		UpdateDangerRange();
	}

	public void UpdateDangerRange()
	{
		if (Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn)
		{
			return;
		}
		if (LocalUserConfig.Instance.IsShowBattleDangerRange)
		{
			List<BattleActorInfo> allActor = BattleActorInfoManager.Instance.GetAllActor();
			List<BattleGrid> list = Singleton<BattleObjectPool>.Instance.Fetch<List<BattleGrid>>();
			list.Clear();
			foreach (BattleActorInfo item in allActor)
			{
				if (item.BattleActor._0024iGC() || item.BattleActor._0024kkC() || TeamUtility.IsFriendTeamType(item.TeamType) || !item.IsVisible)
				{
					continue;
				}
				if (item._0024Vub())
				{
					foreach (BattleGrid item2 in item.BattleActor._0024Xi())
					{
						list.Add(item2);
					}
					continue;
				}
				foreach (BattleGridInfo4Select item3 in item._0024AUb())
				{
					list.Add(item3.m_battleGrid);
				}
			}
			Singleton<BattleSceneGridManager>.Instance.ShowDangerRange(list);
			Singleton<BattleObjectPool>.Instance.Recycle(list);
		}
		else
		{
			Singleton<BattleSceneGridManager>.Instance.ShowDangerRange(null);
		}
	}

	public void MoveEndShowPreBattleActorInfo(BattleActorInfo p1, BattleActorInfo p2, Action p3, Action p4, Grid2D p5)
	{
		IsCanClickGridToMove = false;
		TargetGrid = p5;
		if (BattleUITask == null)
		{
			return;
		}
		BattleUITask.EventOnMoveEnd += () =>
		{
			if (p1.NormalSkill != null && p1.NormalSkill._0024bTC(out var _) && p1.NormalSkill._0024juC(p1._0024Wub()).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && p2.BattleActor._0024CI(battleGridInfo4Select.m_battleGrid)))
			{
				ImmediateShowPreBattleActorInfo(p1, p2, p3, p4, p1.NormalSkillId);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CastSkillFail);
				if (p4 != null)
				{
					p4();
				}
			}
		};
	}

	public void ImmediateShowPreBattleActorInfo(BattleActorInfo p1, BattleActorInfo p2, Action p3, Action p4, int p5, bool p6 = true)
	{
		TurnBattleSceneActorDir(p1, p2.RawLocation);
		TurnBattleSceneActorDir(p2, p1.RawLocation);
		HandleTargetLocationAfterOtherCastSkillAttackerState(p1, p2, p3: true);
		SetCommonButtonState(BattleUILayoutEnum.None);
		MonoSingleton<BattleSceneCameraManager>.Instance.SetFollowActor(null);
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p2.Location, p2: false);
		if (BattleUITask != null)
		{
			BattleUITask.ShowPreBattleActorInfo(p1, p2, p3, p4, p5, p6);
		}
	}

	public void TryToClosePreBattleActorInfo(Action p1 = null)
	{
		if (BattleUITask != null)
		{
			BattleUITask.ClosePreBattleActorInfo(p1);
		}
		else
		{
			p1?.Invoke();
		}
	}

	public void SetCastSkillInfo(ActorSkillBase p1)
	{
		CastSkillInfo = p1;
	}

	public void SmartFocusButtonClick(List<BattleActorInfo> p1)
	{
		BattleActorInfo focusActor = null;
		if ((ActionActor != null && (ActionActor.IsNeedExtraAction || ActionActor.IsNeedExtraMove)) || BattleModeType == BattleModeType.SelectTeleportGrid || BattleModeType == BattleModeType.SelectSkillTarget || BattleModeType == BattleModeType.SelectSkillSecondTarget || BattleModeType == BattleModeType.SkillConfirm)
		{
			focusActor = ActionActor;
		}
		else if (p1.Count > 0)
		{
			focusActor = p1.get_Item(0);
			if (p1.Count > 1)
			{
				p1.Remove(focusActor);
				p1.Add(focusActor);
			}
			if (IsForceActorActive(p1))
			{
				while (!focusActor.BattleActor._0024IkC())
				{
					focusActor = p1.get_Item(0);
					p1.Remove(focusActor);
					p1.Add(focusActor);
				}
			}
		}
		if (focusActor == null)
		{
			Debug.LogError("SmartFocusActor Error: Dont hava a valid actor to select.");
		}
		else if (ActionActor != null)
		{
			if (ActionActor != focusActor)
			{
				ResetActionActor();
				Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(focusActor.Location);
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(posFollowGrid2D, p2: false, () =>
				{
					SetUIState2MoveActor(focusActor, p2: true, p3: true, 4);
				});
			}
			else
			{
				Vector3 posFollowGrid2D2 = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(focusActor.RawLocation);
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(posFollowGrid2D2);
			}
		}
		else if (ActionActor == null)
		{
			Vector3 posFollowGrid2D3 = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(focusActor.Location);
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(posFollowGrid2D3, p2: false, () =>
			{
				SetUIState2MoveActor(focusActor, p2: true, p3: true, 4);
			});
		}
	}

	public void ResumeActorMaterial2Default()
	{
		if (BattleActorInfoManager.Instance == null)
		{
			return;
		}
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(item.ActorId);
			if (sceneActor != null)
			{
				sceneActor.SceneActorMaterialHandle.SkillSelectInfo = SceneActorMaterialHandle.SkillSelectType.None;
			}
		}
	}

	public void ActionEnd(bool p1 = true)
	{
		ClearPassengerLandingPreview();
		if (ActionActor != null)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId) as BattleSceneActor;
			if (battleSceneActor != null && battleSceneActor.IsMoving)
			{
				battleSceneActor.IsCancelMoveAction = true;
			}
			ActionActor = null;
			ParentSkillId = 0;
		}
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		Reset();
		if (p1)
		{
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
		if (BattleModeType != BattleModeType.Withdrew)
		{
			BattleModeType = BattleModeType.Default;
		}
		PreviewSceneActorBloodPercent(null);
	}

	public void ShowFacilityInfo(Grid2D p1)
	{
		if (BattleUITask != null)
		{
			BattleUITask.ShowFacilityInfo(p1);
		}
	}

	public BattleActorInfo GetHighestPriorityForceMoveActorInfo()
	{
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (ControllerUtility.HasControllerPermission(item) && item.ControllerId == BattleStaticVar.activeTeam._0024CiA() && item.BattleActor._0024IkC())
			{
				BattleActorChar battleActorChar = item.BattleActor._0024cGC()._0024zHA();
				if (battleActorChar == null || battleActorChar == item.BattleActor)
				{
					return item;
				}
			}
		}
		return null;
	}

	public void SwitchToShowOrHideActorDetailInfo()
	{
		if (BattleUITask != null)
		{
			BattleUITask.SwitchToShowOrHideActorDetailInfo();
		}
	}

	public void SetParentSkillId(int p1)
	{
		ParentSkillId = p1;
	}

	public void ClearParentSkillId()
	{
		ParentSkillId = 0;
	}

	public void StartSummonBeast()
	{
		HideAllGridAndGridEffect();
		SetCommonButtonState(BattleUILayoutEnum.CastSkill);
		Singleton<BattleManager>.Instance.mainBattle._0024LxA(ActiveControllerId, ActiveHuanShouId, TargetGrid, out var p);
		Reset();
		if (p != 0)
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			SetUIState2Default();
		}
	}

	private bool TryRedirectModeUIState(BattleModeType p1, BattleActorInfo p2)
	{
		bool result = false;
		switch (p1)
		{
		case BattleModeType.SelectNormalActor:
		case BattleModeType.SelectMoveActor:
			SetUIState2Default();
			break;
		case BattleModeType.Withdrew:
			SetUIState2Withdraw(p2);
			result = true;
			break;
		case BattleModeType.BattleReplay:
			SetUIState2BattleReplay(p2);
			result = true;
			break;
		}
		return result;
	}

	public void SetUIState2Default(BattleUILayoutEnum p1 = BattleUILayoutEnum.BasicCommonButton)
	{
		ResetActionActor();
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		UpdateActorActionStateEfx2Scene();
		SetCommonButtonState(p1);
		TryToClosePreBattleActorInfo();
		Reset();
		PreviewSceneActorBloodPercent(null);
		BattleModeType = BattleModeType.Default;
		Singleton<EventManager>.Instance._0024BOb(EventID.Battle_BattleModeTypeChange, BattleModeType);
	}

	public void Set2ShowFacilityRange(Grid2D p1, BattleActorInfo p2)
	{
		Singleton<BattleSceneGridManager>.Instance.HideInteractionGrid();
		if (p2 != null && p2.BattleActor is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie && battleActorFacilitie.CurrentState.Config != null && battleActorFacilitie.CurrentState.Config.EffectScope)
		{
			List<BattleGrid> fluenceGrids = ((BattleActorFacilitie)p2.BattleActor).FluenceGrids;
			Singleton<BattleSceneGridManager>.Instance.ShowInteractionGrid(p1, fluenceGrids);
		}
	}

	public void SetUIState2SelectNormalActor(BattleActorInfo p1)
	{
		Reset();
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		ShowMoveRangeRegion(p1, p2: true);
		UpdateActorActionStateEfx2Scene();
		ActionActor = p1;
		SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		ActionActor = null;
		BattleModeType = BattleModeType.SelectNormalActor;
		Singleton<EventManager>.Instance._0024BOb(EventID.Battle_BattleModeTypeChange, BattleModeType);
	}

	public void SetUIState2MoveActor(BattleActorInfo p1, bool p2 = true, bool p3 = true, int p4 = -1)
	{
		HidePassengerLandingPreview();
		if (p1 == null || TryRedirectModeUIState(BattleModeType, p1))
		{
			return;
		}
		if (p1 != ActionActor)
		{
			Reset();
		}
		if (!ControllerUtility.HasControllerPermission(p1))
		{
			return;
		}
		ActionActor = p1;
		Debug.Log($"[BattleAction] {ActionActor.Name} ({ActionActor.CharacterId}_{ActionActor.ActorId}) ClickCanMoveActor, Location {ActionActor.Location}, OperatorFlag {p4}");
		if (!ActionActor._0024Dub())
		{
			SetUIState2SelectNormalActor(p1);
			return;
		}
		if (p2)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId);
			ActorSelectAnnounce(sceneActor, p3);
		}
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		UpdateActorActionStateEfx2Scene();
		ShowMovePathRegion();
		SkillTarget = Grid2D.Null;
		TargetGrid = Grid2D.Null;
		CastSkillInfo = null;
		BattleModeType = BattleModeType.SelectMoveActor;
		Singleton<EventManager>.Instance._0024BOb(EventID.Battle_BattleModeTypeChange, BattleModeType);
		if (ActionActor.IsNeedExtraMove)
		{
			List<int> list = ActionActor.BattleActor._0024EGC();
			if (list != null && list.Count > 0)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(list.get_Item(0));
				if (Enumerable.Count(list) == 1 && configDataSkillInfo != null && configDataSkillInfo.ImmediatelyCast)
				{
					ActorSkillBase actorSkillBase = ActionActor.BattleActor._0024SIC(list.get_Item(0));
					if (configDataSkillInfo.GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf && actorSkillBase is ActorSkillTeleport)
					{
						CastSkillInfo = actorSkillBase;
						SetUIState2TeleportPosition(p1.RawLocation, BattleUILayoutEnum.Actor_OnlyStandby);
					}
					else
					{
						SetUIState2SelectSkillTarget(actorSkillBase, BattleUILayoutEnum.Actor_OnlyStandby);
					}
				}
				else
				{
					ShowMoveRangeRegion(ActionActor, p2: true);
					SetCommonButtonState(BattleUILayoutEnum.Actor_CastExtraSkill);
				}
			}
			else
			{
				ShowMoveRangeRegion(ActionActor, p2: true);
				SetCommonButtonState(BattleUILayoutEnum.Actor_OnlyStandby);
			}
		}
		else if (ActionActor._0024Lub())
		{
			ShowMoveRangeRegion(ActionActor, p2: true);
			SetCommonButtonState(BattleUILayoutEnum.Actor_Skill);
		}
		else
		{
			ShowMoveAndAttackRangeRegion(ActionActor, p2: true);
			SetCommonButtonState(BattleUILayoutEnum.Actor_Skill);
		}
	}

	public void SetUIState2SelectSummonBeastGrid(ControllerId p1, int p2, IEnumerable<BattleGrid> p3, BattleUILayoutEnum p4 = BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
	{
		HideAllGridAndGridEffect();
		SetCommonButtonState(p4);
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionBornGrid(p3);
		foreach (BattleGrid item in p3)
		{
			Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(new Grid2D(item._0024PfC(), item._0024qfC()), GridEffectType.SkillCureRange);
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		TargetGrid = Grid2D.Null;
		ActiveControllerId = p1;
		ActiveHuanShouId = p2;
		ValidSummonGrids = p3;
		BattleModeType = BattleModeType.SelectSummonBeastGrid;
	}

	public void SetUIState2SummonBeastConfirm(Grid2D p1)
	{
		TargetGrid = p1;
		if (ActiveHuanShouId == 0)
		{
			Debug.LogError("未选择要召唤的幻兽id");
			return;
		}
		HideAllGridAndGridEffect();
		BattleGrid p2 = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p1);
		Singleton<BattleSceneGridManager>.Instance.ShowSummonBeastTargetGrid(p2);
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p1, p2: false);
		BattleModeType = BattleModeType.SummonBeastConfirm;
	}

	public void SetUIState2SelectSkillTarget(ActorSkillBase p1, BattleUILayoutEnum p2 = BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
	{
		CastSkillInfo = p1;
		if (ActionActor != null && CastSkillInfo != null)
		{
			HideAllGridAndGridEffect();
			ShowSkillRangeRegion(ActionActor, CastSkillInfo);
			SetCommonButtonState(p2);
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
			if (configDataSkillInfo != null && configDataSkillInfo.ShowAllHpPercentInSkillSelectTarget != 0)
			{
				PreviewAllSceneActorBloodPercent(configDataSkillInfo.ShowAllHpPercentInSkillSelectTarget);
			}
			SkillTarget = Grid2D.Null;
			TargetGrid = Grid2D.Null;
			if (SouShenCardTargetData != null)
			{
				SouShenCardTargetData.Reset();
			}
			BattleModeType = BattleModeType.SelectSkillTarget;
		}
	}

	public void SetUIState2SelectSkillSecondTarget(Grid2D p1)
	{
		if (ActionActor != null && CastSkillInfo != null)
		{
			SkillTarget = p1;
			if (SouShenCardTargetData == null)
			{
				SouShenCardTargetData = new SouShenCardTargetData
				{
					FirstTarget = p1
				};
			}
			SouShenCardTargetData.FirstTarget = p1;
			SouShenCardTargetData souShenCardTargetData = SouShenCardTargetData;
			Grid2D secondTarget = (TargetGrid = Grid2D.Null);
			souShenCardTargetData.SecondTarget = secondTarget;
			HideAllGridAndGridEffect();
			ShowSkillRangeRegion(ActionActor, CastSkillInfo, p1, p4: true);
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024wtC());
			if (configDataSkillInfo.SkillFuncType != SkillFuncType.SkillFuncType_TeleportAndCastDirSkill && configDataSkillInfo.SkillFuncType != SkillFuncType.SkillFuncType_TeleportAndSummonRush && configDataSkillInfo.SkillFuncType != SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter)
			{
				SetMaterialOfActorOnGrid(configDataSkillInfo.SkillEffectType);
			}
			BattleUILayoutEnum commonButtonState = BattleUILayoutEnum.Actor_CastSkillConfirmBtn;
			if (NeedSelectSecondTargetBeforeConfirm(CastSkillInfo._0024lCA()))
			{
				commonButtonState = BattleUILayoutEnum.Actor_SelectSkillTargetBtn;
			}
			SetCommonButtonState(commonButtonState);
			BattleModeType = BattleModeType.SelectSkillSecondTarget;
		}
	}

	private bool NeedSelectSecondTargetBeforeConfirm(SkillFuncType p1)
	{
		if (p1 != SkillFuncType.SkillFuncType_SummonOnTwoPos && p1 != SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos && p1 != SkillFuncType.SkillFuncType_SelectTargetAndDir && p1 != SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter && p1 != SkillFuncType.SkillFuncType_DivertBufBetweenTwoSelect && p1 != SkillFuncType.SkillFuncType_NorNormalLine && p1 != SkillFuncType.SkillFuncType_TeleportAndCastDirSkill && p1 != SkillFuncType.SkillFuncType_TeleportAndSummonRush)
		{
			return p1 == SkillFuncType.SkillFuncType_DisplaceToFacilitie;
		}
		return true;
	}

	public void SetUIState2TeleportPosition(Grid2D p1, BattleUILayoutEnum p2 = BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
	{
		SkillTarget = p1;
		if (ActionActor != null && CastSkillInfo != null)
		{
			TurnBattleSceneActorDir(ActionActor, SkillTarget);
			if (CastSkillInfo is ActorSkillTeleport p3)
			{
				HideAllGridAndGridEffect();
				ShowTeleportSkillRangeRegion(p3);
				List<BattleGridInfo4Attack> p4 = CastSkillInfo._0024gTC(CastSkillInfo._0024wdA()._0024vFd(p1));
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024wtC());
				Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillAttackGrid(p4, TargetGrid, configDataSkillInfo.SkillEffectType);
				SetMaterialOfActorOnGrid(configDataSkillInfo.SkillEffectType);
				SetCommonButtonState(p2);
				BattleModeType = BattleModeType.SelectTeleportGrid;
			}
		}
	}

	public void SetUIState2TeleportConfirm(Grid2D p1)
	{
		if (ActionActor != null && CastSkillInfo != null)
		{
			TargetGrid = p1;
			BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(SkillTarget, p2: true);
			TurnBattleSceneActorDir(actorWithRawLocation, TargetGrid, 0);
			HideAllGridAndGridEffect();
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(TargetGrid, p2: false);
			SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
			List<BattleGridInfo4Attack> p2 = CastSkillInfo._0024gTC(CastSkillInfo._0024wdA()._0024vFd(p1));
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024wtC());
			Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillAttackGrid(p2, TargetGrid, configDataSkillInfo.SkillEffectType);
			BattleModeType = BattleModeType.SkillConfirm;
		}
	}

	public void SetUIState2ConfirmSkill(Grid2D p1)
	{
		SkillTarget = p1;
		if (ActionActor == null || CastSkillInfo == null)
		{
			return;
		}
		Grid2D? p2 = SkillTarget;
		bool flag = false;
		if (BattleHelper._0024iVb(CastSkillInfo) && SouShenCardTargetData != null)
		{
			SouShenCardTargetData souShenCardTargetData = SouShenCardTargetData;
			Grid2D secondTarget = (TargetGrid = p1);
			souShenCardTargetData.SecondTarget = secondTarget;
			SkillTarget = SouShenCardTargetData.FirstTarget;
			p2 = TargetGrid;
			flag = true;
		}
		HideAllGridAndGridEffect();
		ShowSkillFinalRangeRegion(CastSkillInfo);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024wtC());
		SkillEffectType skillEffectType = configDataSkillInfo.SkillEffectType;
		if (flag)
		{
			if (configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndCastDirSkill || configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndSummonRush || skillEffectType == SkillEffectType.SkillEffectType_None)
			{
				p2 = null;
			}
			skillEffectType = configDataSkillInfo.SkillEffectType2;
		}
		SetMaterialOfActorOnGrid(skillEffectType, p2);
		PreviewSceneActorBloodChange(skillEffectType, ActionActor, SkillTarget);
		RefreshPassengerLandingPreview();
		TurnBattleSceneActorDir(ActionActor, SkillTarget, 0);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId);
		if (sceneActor != null)
		{
			sceneActor.LookAtGrid2D(SkillTarget, 0, p3: true);
		}
		BattleActorInfo skillPreBattleTarget = GetSkillPreBattleTarget(configDataSkillInfo);
		if (skillPreBattleTarget == null)
		{
			Grid2D p3 = SkillTarget;
			if (CastSkillInfo._0024Cvb())
			{
				p3 = ActionActor.RawLocation;
			}
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p3, p2: false);
			SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		}
		else
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(SkillTarget, p2: false);
			ImmediateShowPreBattleActorInfo(ActionActor, skillPreBattleTarget, () =>
			{
				StartCastSkill();
			}, () =>
			{
				SetUIState2MoveActor(ActionActor, p2: true, p3: true, 3);
			}, CastSkillInfo._0024wtC());
		}
		BattleModeType = BattleModeType.SkillConfirm;
	}

	private BattleActorInfo GetSkillPreBattleTarget(ConfigDataSkillInfo p1)
	{
		if (p1.IsFadeCamera <= 0 || p1.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndSummonRush)
		{
			return null;
		}
		BattleGrid battleGrid = CastSkillInfo._0024wdA()._0024vFd(SkillTarget);
		if (battleGrid != null && battleGrid._0024tH(p1.CanSelectFacilitie ? 2 : 0) is BattleActorFacilitie)
		{
			return null;
		}
		return BattleActorInfoManager.Instance.GetActor(SkillTarget, p2: true);
	}

	public void SetUIState2Withdraw(BattleActorInfo p1)
	{
		if (p1 != null && p1.IsVisible && !p1.BattleActor._0024gJC())
		{
			ActionActor = p1;
			HideAllGridAndGridEffect();
			ResumeActorMaterial2Default();
			ShowMoveRangeRegion(ActionActor, p2: false);
			UpdateActorActionStateEfx2Scene();
			CastSkillInfo = null;
		}
		else
		{
			ResetActionActor();
			HideAllGridAndGridEffect();
			ResumeActorMaterial2Default();
			UpdateActorActionStateEfx2Scene();
			SetCommonButtonState(BattleUILayoutEnum.Withdrew);
			PreviewSceneActorBloodPercent(null);
		}
		BattleModeType = BattleModeType.Withdrew;
	}

	public void SetUIState2BattleReplay(BattleActorInfo p1)
	{
		ActionActor = p1;
		if (ActionActor != null)
		{
			CastSkillInfo = null;
			HideAllGridAndGridEffect();
			ShowMoveRangeRegion(ActionActor, p2: false);
		}
		else
		{
			ResetActionActor();
			HideAllGridAndGridEffect();
			Reset();
		}
		SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		BattleModeType = BattleModeType.BattleReplay;
	}

	public void ChangeSkillTarget(Grid2D p1, BattleActorInfo p2, ActorSkillBase p3, List<BattleGridInfo4Attack> p4, int p5 = 200)
	{
		SkillTarget = p1;
		if (p2 != null)
		{
			ActionActor = p2;
		}
		if (p3 != null)
		{
			CastSkillInfo = p3;
		}
		if (ActionActor == null || CastSkillInfo == null)
		{
			return;
		}
		HideAllGridAndGridEffect();
		ShowSkillFinalRangeRegion(CastSkillInfo, p4);
		ConfigDataSkillInfo skillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024wtC());
		SetMaterialOfActorOnGrid(skillInfo.SkillEffectType);
		PreviewSceneActorBloodChange(skillInfo.SkillEffectType, ActionActor, SkillTarget);
		RefreshPassengerLandingPreview();
		TurnBattleSceneActorDir(ActionActor, SkillTarget, p5);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId);
		if (sceneActor != null && sceneActor.canRotate)
		{
			sceneActor.LookAtGrid2D(SkillTarget, p5, p3: true);
		}
		Action action = () =>
		{
			BattleActorInfo skillPreBattleTarget = GetSkillPreBattleTarget(skillInfo);
			if (skillPreBattleTarget == null)
			{
				Grid2D p6 = SkillTarget;
				if (CastSkillInfo._0024Cvb())
				{
					p6 = ActionActor.RawLocation;
				}
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p6, p2: false);
			}
			else
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(SkillTarget, p2: false);
				ImmediateShowPreBattleActorInfo(ActionActor, skillPreBattleTarget, null, null, CastSkillInfo._0024wtC(), p6: false);
			}
		};
		if (p5 > 0)
		{
			Singleton<TimerManager>.Instance.Start((float)p5 / 1000f, action);
		}
		else
		{
			action();
		}
	}

	public void ResetActionActor()
	{
		if (ActionActor != null)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
			if (ControllerUtility.HasControllerPermission(ActionActor) && Singleton<BattleManager>.Instance.mainBattle._0024BxA(ActionActor.ControllerId, ActionActor.ActorId))
			{
				BattleHelper._0024nvb(ActionActor.ActorId, ActionActor.Location);
			}
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId) as BattleSceneActor;
			if (battleSceneActor != null && battleSceneActor.IsMoving)
			{
				battleSceneActor.IsCancelMoveAction = true;
			}
			ActionActor = null;
			ParentSkillId = 0;
		}
	}

	private void UpdateActorActionStateEfx2Scene()
	{
		if (BattleStaticVar.activeTeam == null)
		{
			return;
		}
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActorByTeam(BattleStaticVar.activeTeam))
		{
			if (item != null && item.BattleActor != null && item._0024dub() && ControllerUtility.HasControllerPermission(item) && item._0024gub(SceneActorType.Character) && (!IsForceActorAction || item.BattleActor._0024IkC()) && !Grid2D._0024HFb(item.RawLocation, item.Location) && !item.BattleActor._0024xhC(FightLogicFlag.FightLogicFlag_OutOfControl))
			{
				if (item == ActionActor)
				{
					Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item.RawLocation, GridEffectType.Active);
				}
				else if (!IsForceActorAction || (IsForceActorAction && item.BattleActor._0024IkC()))
				{
					Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item.RawLocation, GridEffectType.Activable);
				}
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	private void ActorSelectAnnounce(SceneActorBase p1, bool p2 = true)
	{
		if (Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn || p1 == null)
		{
			return;
		}
		p1.ResetAnimatorTrigger("SelectAnnounce");
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = p1.DramaContainer._0024VUb(ConstDefine.m_selectAnnounceClipName);
		DramaTimeline dramaTimeline = ((dramaSequenceAnimationWrap != null) ? dramaSequenceAnimationWrap.Register(p1) : MonoSingleton<DramaManager>.Instance.CreateDramaTimeline());
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation == null)
		{
			DramaSequence dramaSequence = new DramaSequence();
			dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
			DramaPlayAnimation dramaPlayAnimation2 = dramaPlayAnimation;
			dramaPlayAnimation2.actionOnStart = (Action)Delegate.Combine(dramaPlayAnimation2.actionOnStart, (Action)(() =>
			{
				p1.SetAnimatorTrigger("SelectAnnounce");
			}));
			dramaTimeline.AddDramaSequence(dramaSequence);
		}
		dramaPlayAnimation.actor = p1;
		dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
		dramaPlayAnimation.replaceName = ConstDefine.m_selectAnnounceClipName;
		dramaPlayAnimation.blendIdleTrigger = true;
		if (p2)
		{
			string text = string.Empty;
			if (p1.BattleActorInfo != null && p1.BattleActorInfo.CharacterShowInfo != null)
			{
				text = p1.BattleActorInfo.CharacterShowInfo.SelectAnnounceVoice;
			}
			if (!string.IsNullOrEmpty(text))
			{
				DramaPlaySound dramaPlaySound = dramaTimeline.FindDrama<DramaPlaySound>();
				if (dramaPlaySound == null)
				{
					DramaSequence dramaSequence2 = new DramaSequence();
					dramaPlaySound = new DramaPlaySound();
					dramaSequence2.AppendDrama(dramaPlaySound);
					dramaTimeline.AddDramaSequence(dramaSequence2);
				}
				dramaPlaySound.actorId = p1.ActorId;
				dramaPlaySound.Set("path", text);
				dramaPlaySound.ParseData();
			}
		}
		foreach (DramaPlayEfx item in dramaTimeline.FindDramas<DramaPlayEfx>())
		{
			item.AddActorId(p1.ActorId);
		}
		dramaTimeline.Start();
	}

	private void TurnBattleSceneActorDir(BattleActorInfo p1, Grid2D p2, int p3 = 200)
	{
		if (p1 != null)
		{
			Vector3 p4 = new Vector3(p2.m_x - p1.RawLocation.m_x, 0f, p2.m_y - p1.RawLocation.m_y);
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.ActorId);
			if (Grid2D._0024HFb(sceneActor.BattleActorInfo.RawLocation, p2) && sceneActor.canRotate)
			{
				sceneActor.UpdateActorPhysicalDir(p4, p3);
			}
		}
	}

	private void HandleTargetLocationAfterOtherCastSkillAttackerState(BattleActorInfo p1, BattleActorInfo p2, bool p3)
	{
		if (p1 != null && p2 != null)
		{
			BattleActorChar battleActorChar = p1.BattleActor._0024MI(p2.BattleActor);
			if (battleActorChar != null)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(battleActorChar._0024wgC());
				Vector3 p4 = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2.Location) - sceneActor.transform.position;
				sceneActor.UpdateActorPhysicalDir(p4, 0, p3: true);
			}
		}
	}

	private void SetMaterialOfActorOnGrid(SkillEffectType p1, Grid2D? p2 = null)
	{
		foreach (BattleGridInfo4Attack item in GetSkillFinalRangeRegion(CastSkillInfo, p2))
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(item.m_battleGrid._0024DH(), ActorType.Actor);
			if (!(sceneActor == null) && item.m_attackable)
			{
				switch (p1)
				{
				case SkillEffectType.SkillEffectType_Damage:
				case SkillEffectType.SkillEffectType_DirDamage:
				case SkillEffectType.SkillEffectType_ExtraMoveDamage:
				case SkillEffectType.SkillEffectType_BounceDamage:
					sceneActor.SceneActorMaterialHandle.SkillSelectInfo = SceneActorMaterialHandle.SkillSelectType.Damage;
					break;
				case SkillEffectType.SkillEffectType_Heal:
				case SkillEffectType.SkillEffectType_ExtraMoveHeal:
				case SkillEffectType.SkillEffectType_BounceHeal:
					sceneActor.SceneActorMaterialHandle.SkillSelectInfo = SceneActorMaterialHandle.SkillSelectType.Heal;
					break;
				case SkillEffectType.SkillEffectType_ExtraMove:
					sceneActor.SceneActorMaterialHandle.SkillSelectInfo = SceneActorMaterialHandle.SkillSelectType.Common;
					break;
				default:
					sceneActor.SceneActorMaterialHandle.SkillSelectInfo = SceneActorMaterialHandle.SkillSelectType.None;
					break;
				}
			}
		}
	}

	private void Set2DefaultMaterialOfActorOnGrid(List<BattleGridInfo4Attack> p1)
	{
		foreach (BattleGridInfo4Attack item in p1)
		{
			if (item.m_attackable)
			{
				Set2DefaultMaterialOfActorOnGrid(item.m_battleGrid._0024DH());
			}
		}
	}

	private void Set2DefaultMaterialOfActorOnGrid(Grid2D p1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1, ActorType.Actor);
		if (sceneActor != null)
		{
			sceneActor.SceneActorMaterialHandle.SkillSelectInfo = SceneActorMaterialHandle.SkillSelectType.None;
		}
	}

	private void PreviewSceneActorBloodChange(SkillEffectType p1, BattleActorInfo p2, Grid2D p3)
	{
		if (!LocalUserConfig.IsNeedShowCombatDamagePreview() || p1 == SkillEffectType.SkillEffectType_BounceDamage || p1 == SkillEffectType.SkillEffectType_BounceHeal)
		{
			return;
		}
		List<MirrorSkillPreviewPart> mirrorSkillPreviewParts = GetMirrorSkillPreviewParts(CastSkillInfo, SkillTarget);
		if (mirrorSkillPreviewParts.Count > 0)
		{
			PreviewMirrorSkillSceneActorBloodChange(p1, p2, p3, mirrorSkillPreviewParts);
			return;
		}
		List<BattleGridInfo4Attack> skillFinalRangeRegion = GetSkillFinalRangeRegion(CastSkillInfo);
		ActorSkillNonNormalWithTridentDamageShare actorSkillNonNormalWithTridentDamageShare = CastSkillInfo as ActorSkillNonNormalWithTridentDamageShare;
		int num = 0;
		List<BattleGrid> list = new List<BattleGrid>();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleGridInfo4Attack item in skillFinalRangeRegion)
		{
			list.Add(item.m_battleGrid);
			if (item.m_attackable)
			{
				BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), p2: true);
				if (actorWithRawLocation != null)
				{
					num++;
					list2.Add(actorWithRawLocation.BattleActor);
				}
			}
		}
		if (CastSkillInfo._0024lCA() == SkillFuncType.SkillFuncType_NonNormalWithLineDampedDamage)
		{
			BattleGrid p4 = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p3);
			(CastSkillInfo as ActorSkillNonNormalWithLineDampedDamage)._0024vFA(p2.BattleActor, p4, list, list2);
		}
		HashSet<int> hashSet = ((actorSkillNonNormalWithTridentDamageShare != null || CastSkillInfo is ActorSkillNonNormalWithFirstTargetPerLine) ? new HashSet<int>() : null);
		foreach (BattleGridInfo4Attack item2 in skillFinalRangeRegion)
		{
			BattleActorInfo actorWithRawLocation2 = BattleActorInfoManager.Instance.GetActorWithRawLocation(item2.m_battleGrid._0024DH(), p2: true);
			if (actorWithRawLocation2 == null || !item2.m_attackable || (hashSet != null && !hashSet.Add(actorWithRawLocation2.ActorId)) || !(CastSkillInfo is ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase))
			{
				continue;
			}
			int p5;
			int p6;
			if (actorSkillNonNormalWithTridentDamageShare != null)
			{
				actorSkillNonNormalWithTridentDamageShare._0024fgA(actorWithRawLocation2.BattleActor, Singleton<BattleManager>.Instance.mainBattle._0024SWA(p3), list, list2, out p5, out p6);
			}
			else
			{
				actorSkillNonNormalAttackBase._0024oFA(actorWithRawLocation2.BattleActor, out p5, out p6);
			}
			SkillDamageType skillDamageType = actorSkillNonNormalAttackBase._0024mvC();
			switch (p1)
			{
			case SkillEffectType.SkillEffectType_Damage:
			case SkillEffectType.SkillEffectType_DirDamage:
			case SkillEffectType.SkillEffectType_ExtraMoveDamage:
				if (actorSkillNonNormalWithTridentDamageShare == null && CastSkillInfo._0024YdA())
				{
					p5 /= num;
				}
				if (skillDamageType != SkillDamageType.SkillDamageType_None)
				{
					Singleton<EventManager>.Instance._0024cOb(EventID.PreviewSceneActorBlood, actorWithRawLocation2.ActorId, -p5);
				}
				break;
			case SkillEffectType.SkillEffectType_Heal:
			case SkillEffectType.SkillEffectType_ExtraMoveHeal:
				Singleton<EventManager>.Instance._0024cOb(EventID.PreviewSceneActorBlood, actorWithRawLocation2.ActorId, p6);
				break;
			}
		}
	}

	private void PreviewMirrorSkillSceneActorBloodChange(SkillEffectType p1, BattleActorInfo p2, Grid2D p3, List<MirrorSkillPreviewPart> p4)
	{
		BattleGrid battleGrid = (CastSkillInfo._0024Cvb() ? p2._0024Wub() : Singleton<BattleManager>.Instance.mainBattle._0024SWA(p3));
		BattleGrid p5 = (SecondTargetGrid.HasValue ? Singleton<BattleManager>.Instance.mainBattle._0024SWA(SecondTargetGrid.Value) : null);
		List<BattleGridInfo4Attack> p6 = CastSkillInfo._0024gTC(battleGrid, p2: false, p3: false, p5);
		List<MirrorSkillPreviewPart> list = new List<MirrorSkillPreviewPart>();
		list.Add(new MirrorSkillPreviewPart(p2.BattleActor, CastSkillInfo, battleGrid, p5, p6));
		list.AddRange(p4);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (MirrorSkillPreviewPart item in list)
		{
			if (!(item.Skill is ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase))
			{
				continue;
			}
			List<BattleActorChar> list2 = item.Skill._0024muC(item.Caster._0024oGC(), item.SelectGrid1, item.SelectGrid2);
			list2.RemoveAll((BattleActorChar battleActorChar) => battleActorChar == null);
			if (list2.Count == 0)
			{
				continue;
			}
			ActorSkillNonNormalWithTridentDamageShare actorSkillNonNormalWithTridentDamageShare = item.Skill as ActorSkillNonNormalWithTridentDamageShare;
			ActorSkillNonNormalWithLineDampedDamage actorSkillNonNormalWithLineDampedDamage = item.Skill as ActorSkillNonNormalWithLineDampedDamage;
			List<BattleGrid> list3 = null;
			List<BattleActorBase> list4 = null;
			if (actorSkillNonNormalWithLineDampedDamage != null || actorSkillNonNormalWithTridentDamageShare != null)
			{
				list3 = new List<BattleGrid>();
				foreach (BattleGridInfo4Attack attackGrid in item.AttackGrids)
				{
					list3.Add(attackGrid.m_battleGrid);
				}
				list4 = new List<BattleActorBase>();
				foreach (BattleActorChar item2 in list2)
				{
					list4.Add(item2);
				}
				actorSkillNonNormalWithLineDampedDamage?._0024vFA(item.Caster, item.SelectGrid1, list3, list4);
			}
			foreach (BattleActorChar item3 in list2)
			{
				int p7;
				int p8;
				if (actorSkillNonNormalWithTridentDamageShare != null)
				{
					actorSkillNonNormalWithTridentDamageShare._0024fgA(item3, item.SelectGrid1, list3, list4, out p7, out p8);
				}
				else
				{
					actorSkillNonNormalAttackBase._0024oFA(item3, out p7, out p8);
				}
				int num = 0;
				switch (p1)
				{
				case SkillEffectType.SkillEffectType_Damage:
				case SkillEffectType.SkillEffectType_DirDamage:
				case SkillEffectType.SkillEffectType_ExtraMoveDamage:
					if (actorSkillNonNormalWithTridentDamageShare == null && item.Skill._0024YdA())
					{
						p7 /= list2.Count;
					}
					if (actorSkillNonNormalAttackBase._0024mvC() != SkillDamageType.SkillDamageType_None)
					{
						num = -p7;
					}
					break;
				case SkillEffectType.SkillEffectType_Heal:
				case SkillEffectType.SkillEffectType_ExtraMoveHeal:
					num = p8;
					break;
				}
				if (num != 0)
				{
					dictionary.TryGetValue(item3._0024wgC(), out var value);
					dictionary.set_Item(item3._0024wgC(), value + num);
				}
			}
		}
		foreach (KeyValuePair<int, int> item4 in dictionary)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.PreviewSceneActorBlood, item4.Key, item4.Value);
		}
	}

	private void CancelPreviewSceneActorBloodChange(List<BattleGridInfo4Attack> p1)
	{
		if (!LocalUserConfig.IsNeedShowCombatDamagePreview())
		{
			return;
		}
		foreach (BattleGridInfo4Attack item in p1)
		{
			BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), p2: true);
			if (actorWithRawLocation != null)
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.CancelPreviewSceneActorBlood, actorWithRawLocation.ActorId);
			}
		}
	}

	private void PreviewSceneActorBloodPercent4SelectGrid(List<BattleGridInfo4Select> p1)
	{
		m_needShowBloodPercentActors.Clear();
		if (ActionActor != null)
		{
			m_needShowBloodPercentActors.Add(ActionActor.ActorId);
		}
		if (p1 != null)
		{
			foreach (BattleGridInfo4Select item in p1)
			{
				if (item.m_selectable)
				{
					BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), p2: true);
					if (actorWithRawLocation != null)
					{
						m_needShowBloodPercentActors.Add(actorWithRawLocation.ActorId);
					}
				}
			}
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, ActionActor);
	}

	private void PreviewAllSceneActorBloodPercent(int p1)
	{
		if (p1 == 0)
		{
			return;
		}
		bool flag = p1 == 2;
		m_needShowBloodPercentActors.Clear();
		if (ActionActor != null)
		{
			m_needShowBloodPercentActors.Add(ActionActor.ActorId);
		}
		if (p1 == 0)
		{
			return;
		}
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (ActionActor._0024ZTb(item) == flag)
			{
				m_needShowBloodPercentActors.Add(item.ActorId);
			}
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, ActionActor);
	}

	private void PreviewSceneActorBloodPercent4AttackGrid(List<BattleGridInfo4Attack> p1)
	{
		m_needShowBloodPercentActors.Clear();
		if (ActionActor != null)
		{
			m_needShowBloodPercentActors.Add(ActionActor.ActorId);
		}
		if (p1 != null)
		{
			foreach (BattleGridInfo4Attack item in p1)
			{
				if (item.m_attackable)
				{
					BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), p2: true);
					if (actorWithRawLocation != null)
					{
						m_needShowBloodPercentActors.Add(actorWithRawLocation.ActorId);
					}
				}
			}
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, ActionActor);
	}

	private void PreviewSceneActorBloodPercent4ActionActor(BattleActorInfo p1)
	{
		m_needShowBloodPercentActors.Clear();
		if (p1 != null)
		{
			m_needShowBloodPercentActors.Add(p1.ActorId);
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, p1);
	}

	private void PreviewSceneActorBloodPercent(HashSet<int> p1, BattleActorInfo p2 = null)
	{
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (item != null)
			{
				int actorId = item.ActorId;
				bool p3 = p1?.Contains(actorId) ?? false;
				int p4 = p2?.ActorId ?? 0;
				Singleton<EventManager>.Instance._0024COb(EventID.PreviewSceneActorBloodPercentValue, p3, actorId, p4);
			}
		}
	}

	public void HideAllGridAndGridEffect()
	{
		HidePassengerLandingPreview();
		if (BattlePerformUITask.HasInstance)
		{
			BattlePerformUITask.Instance.ShowOrHideActorSignState(p1: false);
		}
		if (Singleton<BattleSceneGridManager>.HasInstance)
		{
			Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
			Singleton<BattleSceneGridManager>.Instance.HideInteractionGrid();
			Singleton<BattleSceneGridManager>.Instance.ShowGuidePath(null);
			Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		}
		if (Singleton<BattlePredictManager>.HasInstance)
		{
			Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		}
		if (Singleton<BattleLineHandler>.HasInstance)
		{
			Singleton<BattleLineHandler>.Instance.HideAllBattleLine();
		}
	}

	private void ShowMoveAndAttackRangeRegion(BattleActorInfo p1, bool p2)
	{
		int num;
		List<BattleGridInfo4Move> list;
		if (!p1.IsNeedExtraMove)
		{
			num = (p1.IsNeedExtraAction ? 1 : 0);
			if (num == 0)
			{
				list = p1._0024Zub();
				goto IL_0022;
			}
		}
		else
		{
			num = 1;
		}
		list = p1._0024bUb();
		goto IL_0022;
		IL_0022:
		List<BattleGridInfo4Move> p3 = list;
		p3 = AdjustMoveAble(p3, p1);
		List<BattleGridInfo4Select> list2 = ((num != 0) ? p1._0024cUb() : p1._0024AUb());
		BattlePerformUITask.Instance.ShowOrHideActorSignState(p1: true, p1, list2, p1.NormalSkillId);
		OtherGridSet otherGridSet = new OtherGridSet();
		if (p1.BattleActor._0024dKC())
		{
			List<BattleGrid> list3 = p1.BattleActor._0024cKC();
			if (list3.Count > 0)
			{
				otherGridSet.m_countlessTiesGrids.AddRange(list3);
			}
		}
		otherGridSet.m_cooperateGrids = GetCooperateRangeRegion(p1, p3);
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionGrid(p1._0024dUb(), p3, list2, otherGridSet, p2);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: true);
		ShowBattleAttackHelpLine(list2, ActionActor.BattleActor._0024MJC());
		PreviewSceneActorBloodPercent4SelectGrid(list2);
	}

	private void ShowMoveRangeRegion(BattleActorInfo p1, bool p2)
	{
		bool flag = p1.IsNeedExtraMove || p1.IsNeedExtraAction;
		List<BattleGridInfo4Move> p3 = (flag ? p1._0024bUb() : p1._0024Zub());
		p3 = AdjustMoveAble(p3, p1);
		List<BattleGridInfo4Select> list = null;
		if (!p1.IsNeedExtraMove && !p1._0024Lub())
		{
			if (p1._0024Vub())
			{
				list = new List<BattleGridInfo4Select>();
				foreach (BattleGrid item in p1.BattleActor._0024Xi())
				{
					list.Add(new BattleGridInfo4Select
					{
						m_battleGrid = item,
						m_selectable = true
					});
				}
			}
			else
			{
				list = (flag ? p1._0024cUb() : p1._0024AUb());
			}
		}
		OtherGridSet otherGridSet = new OtherGridSet();
		if (p1.BattleActor._0024dKC())
		{
			List<BattleGrid> list2 = p1.BattleActor._0024cKC();
			if (list2.Count > 0)
			{
				otherGridSet.m_countlessTiesGrids.AddRange(list2);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionGrid(p1._0024dUb(), p3, list, otherGridSet);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: true);
		if (p2)
		{
			PreviewSceneActorBloodPercent4ActionActor(p1);
		}
	}

	private void ShowSkillRangeRegion(BattleActorInfo p1, ActorSkillBase p2, Grid2D? p3 = null, bool p4 = false)
	{
		Grid2D p5 = p1.RawLocation;
		List<BattleGridInfo4Select> list;
		if (p4 && p3.HasValue)
		{
			BattleGrid p6 = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p3.Value);
			list = p2._0024aEA(p6);
			p5 = p3.Value;
		}
		else
		{
			list = p2._0024juC(p1._0024Wub());
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2._0024wtC());
		bool p7 = p1._0024gub(SceneActorType.FaBaoActor);
		SkillEffectType p8 = (p4 ? configDataSkillInfo.SkillEffectType2 : configDataSkillInfo.SkillEffectType);
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillGrid(p5, list, p8, p7, p3);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		ShowBattleAttackHelpLineByTarget(list, p2);
		PreviewSceneActorBloodPercent4SelectGrid(list);
	}

	private void ShowTeleportSkillRangeRegion(ActorSkillTeleport p1)
	{
		List<BattleGridInfo4Select> list = p1._0024dGA(SkillTarget).ToList();
		BattleGridInfo4Select item = list.Find((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), SkillTarget));
		if (item.m_battleGrid != null)
		{
			item.m_selectable = false;
			list.Remove(item);
			list.Insert(0, item);
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillGrid(SkillTarget, list, configDataSkillInfo.SkillEffectType);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		PreviewSceneActorBloodPercent4SelectGrid(list);
	}

	private void ShowSkillFinalRangeRegion(ActorSkillBase p1, List<BattleGridInfo4Attack> p2 = null)
	{
		if (p2.IsNullOrEmpty())
		{
			p2 = GetSkillFinalRangeRegion(p1);
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
		GetSpecialGridType(p1, p2);
		GetSecondTargetGridInfo(p2);
		SkillEffectType p3 = configDataSkillInfo.SkillEffectType;
		if (SecondTargetGrid.HasValue)
		{
			p3 = configDataSkillInfo.SkillEffectType2;
		}
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillAttackGrid(p2, SkillTarget, p3, SecondTargetGrid);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
		if (configDataSkillInfo2 != null && configDataSkillInfo2.ShowAllHpPercentInSkillSelectTarget != 0)
		{
			PreviewAllSceneActorBloodPercent(configDataSkillInfo2.ShowAllHpPercentInSkillSelectTarget);
		}
		else
		{
			PreviewSceneActorBloodPercent4AttackGrid(p2);
		}
	}

	private void GetSecondTargetGridInfo(List<BattleGridInfo4Attack> p1)
	{
		if (!SecondTargetGrid.HasValue)
		{
			return;
		}
		foreach (BattleGridInfo4Attack item in p1)
		{
			if (item._0024SFd() != null && Grid2D._0024hFb(item._0024SFd()._0024DH(), SecondTargetGrid.Value))
			{
				return;
			}
		}
		p1.Add(new BattleGridInfo4Attack
		{
			m_battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024SWA(SecondTargetGrid.Value),
			m_attackable = false
		});
	}

	private void GetSpecialGridType(ActorSkillBase p1, List<BattleGridInfo4Attack> p2)
	{
		if (p1._0024LCA() == PassiveMoveType.PassiveMoveType_DrawByVerticalDirection)
		{
			GetSpecialGridType4DrawByVerticalDirection(p1, p2);
		}
		else if (p1._0024LCA() == PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2)
		{
			GetSpecialGridType4PushByVerticalDirectionVersion2(p1, p2);
		}
	}

	private void GetSpecialGridType4DrawByVerticalDirection(ActorSkillBase p1, List<BattleGridInfo4Attack> p2)
	{
		BattleGrid battleGrid = (p1._0024Cvb() ? ActionActor._0024Wub() : Singleton<BattleManager>.Instance.mainBattle._0024SWA(SkillTarget));
		Grid2D p3 = p1._0024WtC()._0024GGC();
		Grid2D? grid2D = p1._0024seA();
		if (!grid2D.HasValue)
		{
			grid2D = new Grid2D(Grid2D._0024KFb(battleGrid._0024DH(), p3));
		}
		int count = p2.Count;
		for (int i = 0; i < count; i++)
		{
			BattleGridInfo4Attack value = p2.get_Item(i);
			Grid2D grid2D2 = value.m_battleGrid._0024DH();
			if (grid2D.Value.Y == 0)
			{
				if (grid2D2.Y == battleGrid._0024qfC())
				{
					continue;
				}
				if (grid2D.Value.X > 0)
				{
					if ((Math.Abs(grid2D2.X - battleGrid._0024PfC()) % 2 == 0 && grid2D2.Y < p3.Y) || (Math.Abs(grid2D2.X - battleGrid._0024PfC()) % 2 == 1 && grid2D2.Y > p3.Y))
					{
						continue;
					}
				}
				else if ((Math.Abs(grid2D2.X - battleGrid._0024PfC()) % 2 == 1 && grid2D2.Y < p3.Y) || (Math.Abs(grid2D2.X - battleGrid._0024PfC()) % 2 == 0 && grid2D2.Y > p3.Y))
				{
					continue;
				}
				value.m_dir = ((grid2D2.Y >= p3.Y) ? 2 : 0);
				value.m_gridInfoType = GridInfoType.Arrow;
			}
			if (grid2D.Value.X == 0)
			{
				if (grid2D2.X == battleGrid._0024PfC())
				{
					continue;
				}
				if (grid2D.Value.Y > 0)
				{
					if ((Math.Abs(grid2D2.Y - battleGrid._0024qfC()) % 2 == 1 && grid2D2.X < p3.X) || (Math.Abs(grid2D2.Y - battleGrid._0024qfC()) % 2 == 0 && grid2D2.X > p3.X))
					{
						continue;
					}
				}
				else if ((Math.Abs(grid2D2.Y - battleGrid._0024qfC()) % 2 == 0 && grid2D2.X < p3.X) || (Math.Abs(grid2D2.Y - battleGrid._0024qfC()) % 2 == 1 && grid2D2.X > p3.X))
				{
					continue;
				}
				value.m_dir = ((grid2D2.X < p3.X) ? 1 : 3);
				value.m_gridInfoType = GridInfoType.Arrow;
			}
			p2.set_Item(i, value);
		}
	}

	private void GetSpecialGridType4PushByVerticalDirectionVersion2(ActorSkillBase p1, List<BattleGridInfo4Attack> p2)
	{
		BattleGrid battleGrid = (p1._0024Cvb() ? ActionActor._0024Wub() : Singleton<BattleManager>.Instance.mainBattle._0024SWA(SkillTarget));
		Grid2D p3 = p1._0024WtC()._0024GGC();
		Grid2D? grid2D = p1._0024seA();
		if (!grid2D.HasValue)
		{
			grid2D = new Grid2D(Grid2D._0024KFb(battleGrid._0024DH(), p3));
		}
		int count = p2.Count;
		for (int i = 0; i < count; i++)
		{
			BattleGridInfo4Attack value = p2.get_Item(i);
			Grid2D grid2D2 = value.m_battleGrid._0024DH();
			if (grid2D2.X != p3.X && grid2D2.Y != p3.Y)
			{
				continue;
			}
			if (grid2D.Value.Y == 0)
			{
				int num = p3.X - grid2D2.X;
				if (num > 0)
				{
					value.m_dir = ((num % 2 == 0) ? 2 : 0);
				}
				else
				{
					value.m_dir = ((num % 2 != 0) ? 2 : 0);
				}
				value.m_gridInfoType = GridInfoType.Arrow;
			}
			else if (grid2D.Value.X == 0)
			{
				int num2 = p3.Y - grid2D2.Y;
				if (num2 > 0)
				{
					value.m_dir = ((num2 % 2 == 0) ? 1 : 3);
				}
				else
				{
					value.m_dir = ((num2 % 2 != 0) ? 1 : 3);
				}
				value.m_gridInfoType = GridInfoType.Arrow;
			}
			p2.set_Item(i, value);
		}
	}

	private void ShowBattleAttackHelpLine(List<BattleGridInfo4Select> p1, ActorSkillBase p2)
	{
		if (p1.Count == 0 || !p2._0024rDA())
		{
			return;
		}
		m_battleLines.Clear();
		foreach (BattleGridInfo4Select item in p1)
		{
			if (item.m_selectable)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item.m_battleGrid._0024DH(), p2: true);
				if (actor != null)
				{
					BattleActorChar p3 = ActionActor.BattleActor._0024SJC(actor.BattleActor, p2: true);
					GetCooperateAttackGrid(p3, item.m_battleGrid._0024DH(), ref m_battleLines, p4: false);
					BattleActorChar p4 = ActionActor.BattleActor._0024SJC(actor.BattleActor, p2: false);
					GetCooperateAttackGrid(p4, item.m_battleGrid._0024DH(), ref m_battleLines);
					BattleActorChar p5 = ActionActor.BattleActor._0024MI(actor.BattleActor);
					GetDamageAfterOtherCastSkillAttackGrid(p5, item.m_battleGrid._0024DH(), ref m_battleLines);
				}
			}
		}
		Singleton<BattleLineHandler>.Instance.ShowBattleLine(m_battleLines);
		m_battleLines.Clear();
	}

	private void ShowBattleAttackHelpLineByTarget(List<BattleGridInfo4Select> p1, ActorSkillBase p2)
	{
		if (p1.Count == 0 || !p2._0024rDA())
		{
			return;
		}
		m_battleLines.Clear();
		foreach (BattleGridInfo4Select item in p1)
		{
			if (item.m_selectable)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item.m_battleGrid._0024DH(), p2: true);
				if (actor != null)
				{
					BattleActorChar p3 = ActionActor.BattleActor._0024sJC(actor.BattleActor);
					GetCooperateAttackGrid(p3, item.m_battleGrid._0024DH(), ref m_battleLines);
				}
			}
		}
		Singleton<BattleLineHandler>.Instance.ShowBattleLine(m_battleLines);
		m_battleLines.Clear();
	}

	private void GetCooperateAttackGrid(BattleActorChar p1, Grid2D p2, ref List<BattleLineData> p3, bool p4 = true)
	{
		if (p1 == null)
		{
			return;
		}
		CooperateAttackInfo cooperateAttackInfo = p1._0024tJC();
		if (cooperateAttackInfo == null)
		{
			return;
		}
		Singleton<EventManager>.Instance._0024cOb(EventID.PreviewSceneActorCooperateSign, p1._0024wgC(), p3: true);
		if (p4 && cooperateAttackInfo._0024UYA())
		{
			BattleSceneActor helper = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(p1._0024wgC());
			BattleSceneActor hitter = BattleSceneActorManager.Instance.GetSceneActor(p2, ActorType.Actor) as BattleSceneActor;
			if (helper != null && hitter != null && p3.FindIndex((BattleLineData battleLineData) => battleLineData.m_fromId == helper.ActorId && battleLineData.m_toId == hitter.ActorId) == -1)
			{
				BattleLineData item = new BattleLineData
				{
					m_fromId = helper.ActorId,
					m_from = helper.BoneBinder._0024rUb(CharacterSocketType.CharacterSocketType_Head).position,
					m_toId = hitter.ActorId,
					m_to = hitter.BoneBinder._0024rUb(CharacterSocketType.CharacterSocketType_Head).position
				};
				p3.Add(item);
			}
		}
	}

	private void GetDamageAfterOtherCastSkillAttackGrid(BattleActorChar p1, Grid2D p2, ref List<BattleLineData> p3)
	{
		if (p1 != null)
		{
			BattleSceneActor helper = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(p1._0024wgC());
			BattleSceneActor hitter = BattleSceneActorManager.Instance.GetSceneActor(p2, ActorType.Actor) as BattleSceneActor;
			if (helper != null && hitter != null && p3.FindIndex((BattleLineData battleLineData) => battleLineData.m_fromId == helper.ActorId && battleLineData.m_toId == hitter.ActorId) == -1)
			{
				BattleLineData item = new BattleLineData
				{
					m_fromId = helper.ActorId,
					m_from = helper.BoneBinder._0024rUb(CharacterSocketType.CharacterSocketType_Head).position,
					m_toId = hitter.ActorId,
					m_to = hitter.BoneBinder._0024rUb(CharacterSocketType.CharacterSocketType_Head).position
				};
				p3.Add(item);
			}
		}
	}

	private List<BattleGridInfo4Attack> GetSkillFinalRangeRegion(ActorSkillBase p1, Grid2D? p2 = null)
	{
		if (!p2.HasValue)
		{
			p2 = SkillTarget;
		}
		BattleGrid p3 = (p1._0024Cvb() ? ActionActor._0024Wub() : Singleton<BattleManager>.Instance.mainBattle._0024SWA(p2.Value));
		BattleGrid p4 = (SecondTargetGrid.HasValue ? Singleton<BattleManager>.Instance.mainBattle._0024SWA(SecondTargetGrid.Value) : null);
		List<BattleGridInfo4Attack> list = p1._0024gTC(p3, p2: false, p3: false, p4);
		foreach (MirrorSkillPreviewPart mirrorSkillPreviewPart in GetMirrorSkillPreviewParts(p1, p2.Value))
		{
			foreach (BattleGridInfo4Attack mirrorGrid in mirrorSkillPreviewPart.AttackGrids)
			{
				int num = list.FindIndex((BattleGridInfo4Attack battleGridInfo4Attack) => Grid2D._0024hFb(battleGridInfo4Attack.m_battleGrid._0024DH(), mirrorGrid.m_battleGrid._0024DH()));
				if (num < 0)
				{
					list.Add(mirrorGrid);
					continue;
				}
				BattleGridInfo4Attack value = list.get_Item(num);
				value.m_gridInfoType = GridInfoType.DoubleDamage;
				value.m_attackable = value.m_attackable || mirrorGrid.m_attackable;
				value.m_extraLogic = value.m_extraLogic || mirrorGrid.m_extraLogic;
				list.set_Item(num, value);
			}
		}
		return list;
	}

	private List<MirrorSkillPreviewPart> GetMirrorSkillPreviewParts(ActorSkillBase p1, Grid2D p2)
	{
		List<MirrorSkillPreviewPart> list = new List<MirrorSkillPreviewPart>();
		if (ActionActor == null || ActionActor.BattleActor == null || p1 == null)
		{
			return list;
		}
		Grid2D p3 = (p1._0024Cvb() ? ActionActor.RawLocation : p2);
		MirrorSkillCastContext mirrorSkillCastContext = ActorBufMirrorSkill._0024CP(ActionActor.BattleActor, p1._0024wtC(), p3, TargetGrid, null);
		if (mirrorSkillCastContext == null)
		{
			return list;
		}
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)ActionActor.BattleActor)._0024OtC();
		foreach (int relationActorId in mirrorSkillCastContext.RelationActorIds)
		{
			BattleActorChar p4 = battleActorEnv._0024Ved(relationActorId) as BattleActorChar;
			if (ActorBufMirrorSkill._0024dP(p4, mirrorSkillCastContext, out var p5, out var p6, out var p7, out var _))
			{
				List<BattleGridInfo4Attack> p9 = p5._0024gTC(p6, p2: false, p3: false, p7);
				list.Add(new MirrorSkillPreviewPart(p4, p5, p6, p7, p9));
			}
		}
		return list;
	}

	private List<BattleGrid> GetCooperateRangeRegion(BattleActorInfo p1, List<BattleGridInfo4Move> p2)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (p1.ActorId == item.ActorId || !p1._0024ZTb(item))
			{
				continue;
			}
			CooperateAttackInfo cooperateAttackInfo = item._0024sub();
			if (cooperateAttackInfo == null || !cooperateAttackInfo._0024uYA())
			{
				continue;
			}
			List<BattleGrid> list2 = cooperateAttackInfo._0024SYA().ToList();
			bool flag = false;
			foreach (BattleGridInfo4Move item2 in p2)
			{
				if (flag)
				{
					break;
				}
				foreach (BattleGrid item3 in list2)
				{
					if (item2.m_stayable && Grid2D._0024hFb(item2.m_battleGrid._0024DH(), item3._0024DH()))
					{
						Singleton<EventManager>.Instance._0024cOb(EventID.PreviewSceneActorCooperateSign, item.ActorId, p3: true);
						flag = true;
						break;
					}
				}
			}
			list.AddRange(list2);
		}
		return list;
	}

	private List<BattleGridInfo4Move> AdjustMoveAble(List<BattleGridInfo4Move> p1, BattleActorInfo p2)
	{
		List<BattleGridInfo4Move> list = new List<BattleGridInfo4Move>();
		for (int i = 0; i < p1.Count; i++)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1.get_Item(i).m_battleGrid._0024DH(), p2: true);
			if (p2._0024aub(p1.get_Item(i).m_battleGrid) && (actor == null || (p2._0024ZTb(actor) && !actor._0024Hub()) || (actor._0024Hub() && p2 == actor)))
			{
				list.Add(new BattleGridInfo4Move
				{
					m_battleGrid = p1.get_Item(i).m_battleGrid,
					m_stayable = true
				});
			}
			else
			{
				list.Add(new BattleGridInfo4Move
				{
					m_battleGrid = p1.get_Item(i).m_battleGrid,
					m_stayable = false
				});
			}
		}
		return list;
	}

	private void ShowMovePathRegion()
	{
		List<BattleGrid> p = ActionActor._0024tub(ActionActor.RawLocation);
		Singleton<BattleSceneGridManager>.Instance.ShowGuidePath(p);
	}

	public bool IsForceActorActive(List<BattleActorInfo> p1)
	{
		bool result = false;
		int num = BattleStaticVar.activeTeam._0024vHA();
		foreach (BattleActorInfo item in p1)
		{
			if (num == item.TeamId && item.BattleActor._0024IkC())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void RefreshPassengerLandingPreview()
	{
		HidePassengerLandingPreview();
		if (!EnableSkillLandingPreview)
		{
			return;
		}
		ActorSkillBase castSkillInfo = CastSkillInfo;
		if (castSkillInfo == null || ActionActor == null || !Singleton<BattleSceneManager>.HasInstance || Grid2D._0024hFb(SkillTarget, Grid2D.Null))
		{
			return;
		}
		BattleGrid p = castSkillInfo._0024wdA()._0024vFd(SkillTarget);
		BattleGrid p2 = (SecondTargetGrid.HasValue ? castSkillInfo._0024wdA()._0024vFd(SecondTargetGrid.Value) : null);
		foreach (KeyValuePair<BattleActorChar, BattleGrid> item in from keyValuePair in castSkillInfo._0024lTC(p, p2)
			orderby keyValuePair.Key._0024wgC()
			select keyValuePair)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(item.Key._0024wgC());
			if (sceneActor == null || !sceneActor.gameObject.activeInHierarchy || !sceneActor.BattleActorInfo.IsVisible)
			{
				continue;
			}
			if (!m_passengerLandingPreviewModels.TryGetValue(sceneActor.ActorId, out var value) || value == null)
			{
				value = CreatePassengerLandingPreview(sceneActor);
				if (value == null)
				{
					continue;
				}
				m_passengerLandingPreviewModels.set_Item(sceneActor.ActorId, value);
			}
			ConfigDataBattleMapInfo battleMapInfo = Singleton<BattleSceneManager>.Instance.BattleMapInfo;
			value.transform.position = sceneActor.transform.position + battleMapInfo.GetPosFollowGrid2D(item.Value._0024DH()) - battleMapInfo.GetPosFollowGrid2D(item.Key._0024GGC());
			value.transform.rotation = sceneActor.transform.rotation;
			if (sceneActor.ActorId == ActionActor.ActorId && sceneActor.canRotate && Grid2D._0024HFb(sceneActor.BattleActorInfo.RawLocation, SkillTarget))
			{
				Vector3 vector = battleMapInfo.GetPosFollowGrid2D(SkillTarget) - sceneActor.transform.position;
				vector.y = 0f;
				if (vector != Vector3.zero)
				{
					value.transform.rotation = Quaternion.LookRotation(vector);
				}
			}
			value.SetActive(value: true);
			Animator[] componentsInChildren = value.GetComponentsInChildren<Animator>();
			foreach (Animator obj in componentsInChildren)
			{
				obj.Play("Idle.NormalIdle", 0, 0f);
				obj.Update(0f);
			}
			ShowPassengerLandingPreviewLine(sceneActor, value);
		}
	}

	private GameObject CreatePassengerLandingPreview(SceneActorBase p1)
	{
		GameObject gameObject = new GameObject("PassengerLandingPreview_" + p1.ActorId);
		gameObject.SetActive(value: false);
		int count = m_passengerLandingPreviewControllers.Count;
		try
		{
			gameObject.layer = p1.gameObject.layer;
			gameObject.transform.SetParent(p1.transform.parent, worldPositionStays: false);
			gameObject.transform.position = p1.transform.position;
			gameObject.transform.rotation = p1.transform.rotation;
			gameObject.transform.localScale = p1.transform.localScale;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(p1.gameObject, gameObject.transform, worldPositionStays: false);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			PreparePassengerLandingPreviewModel(gameObject2);
			return gameObject;
		}
		catch (Exception exception)
		{
			UnityEngine.Object.Destroy(gameObject);
			for (int num = m_passengerLandingPreviewControllers.Count - 1; num >= count; num--)
			{
				UnityEngine.Object.Destroy(m_passengerLandingPreviewControllers.get_Item(num));
				m_passengerLandingPreviewControllers.RemoveAt(num);
			}
			UnityEngine.Debug.LogException(exception, p1);
			return null;
		}
	}

	private void PreparePassengerLandingPreviewModel(GameObject p1)
	{
		Component[] componentsInChildren = p1.GetComponentsInChildren<Component>(includeInactive: true);
		for (int num = componentsInChildren.Length - 1; num >= 0; num--)
		{
			Component component = componentsInChildren[num];
			if (component != null && !(component is Transform) && !(component is Animator) && !(component is MeshRenderer) && !(component is SkinnedMeshRenderer) && !(component is MeshFilter))
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
		}
		Material resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Preview.mat");
		Renderer[] componentsInChildren2 = p1.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren2)
		{
			if (resource != null)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					sharedMaterials[j] = resource;
				}
				renderer.sharedMaterials = sharedMaterials;
			}
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
		}
		Animator[] componentsInChildren3 = p1.GetComponentsInChildren<Animator>(includeInactive: true);
		foreach (Animator animator in componentsInChildren3)
		{
			if (animator.runtimeAnimatorController != null)
			{
				RuntimeAnimatorController runtimeAnimatorController = UnityEngine.Object.Instantiate(animator.runtimeAnimatorController);
				m_passengerLandingPreviewControllers.Add(runtimeAnimatorController);
				animator.runtimeAnimatorController = runtimeAnimatorController;
			}
			animator.enabled = true;
			animator.speed = 1f;
			animator.applyRootMotion = false;
			animator.fireEvents = false;
			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
	}

	private void ShowPassengerLandingPreviewLine(SceneActorBase p1, GameObject p2)
	{
		if (EnableSkillLandingPreviewLine && !(p1.BoneBinder == null) && !(p2.transform.position == p1.transform.position))
		{
			Transform transform = p1.BoneBinder._0024rUb(CharacterSocketType.CharacterSocketType_Head);
			GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX_ABS/BattleLineRenderFX/Prefab/BattleLinePreview.prefab");
			if (!(transform == null) && !(resource == null))
			{
				BattleLineData battleLineData = new BattleLineData
				{
					m_from = transform.position,
					m_to = transform.position + p2.transform.position - p1.transform.position
				};
				BattleLineRender orAddComponent = EZ_PoolManager.Spawn(resource.transform).gameObject.GetOrAddComponent<BattleLineRender>();
				orAddComponent.m_fromId = 0;
				orAddComponent.m_toId = 0;
				orAddComponent.SetLinePosition(battleLineData.m_from, battleLineData.m_to, battleLineData.LineHeight);
				orAddComponent.SetLineRenderer();
				m_passengerLandingPreviewLines.Add(orAddComponent);
			}
		}
	}

	private void HidePassengerLandingPreview()
	{
		foreach (BattleLineRender passengerLandingPreviewLine in m_passengerLandingPreviewLines)
		{
			if (passengerLandingPreviewLine != null)
			{
				EZ_PoolManager.Despawn(passengerLandingPreviewLine.transform);
			}
		}
		m_passengerLandingPreviewLines.Clear();
		foreach (GameObject value in m_passengerLandingPreviewModels.Values)
		{
			if (value != null)
			{
				value.SetActive(value: false);
			}
		}
	}

	private void ClearPassengerLandingPreview()
	{
		HidePassengerLandingPreview();
		foreach (GameObject value in m_passengerLandingPreviewModels.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		m_passengerLandingPreviewModels.Clear();
		foreach (RuntimeAnimatorController passengerLandingPreviewController in m_passengerLandingPreviewControllers)
		{
			UnityEngine.Object.Destroy(passengerLandingPreviewController);
		}
		m_passengerLandingPreviewControllers.Clear();
	}

	private void ResetForSouShen()
	{
		if (!BattleCardGameHelper.IsCardGame())
		{
			if (SouShenCardTargetData != null)
			{
				SouShenCardTargetData.Reset();
			}
			return;
		}
		SouShenCardTargetData = null;
		if (m_temporarySkillId.HasValue)
		{
			BattleStaticVar.mainBattle._0024EVC(BattleStaticVar.ActiveTeamControllerId)._0024yiC(m_temporarySkillId.Value);
			m_temporarySkillId = null;
		}
	}

	public void StartCastRefinerSkill()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = BattleCardGameHelper.GetPlayerRefiner();
		if (playerRefiner == null || !playerRefiner._0024sHA())
		{
			InternalStartCastRefinerSkill();
			return;
		}
		SetCommonButtonState(BattleUILayoutEnum.CastSkill);
		List<int> p = playerRefiner._0024tHA();
		BattleFirstHandUITask.StartTask(InternalStartCastRefinerSkill, BattleFirstHandUITask.SelectType.CardSelect, p);
	}

	private void InternalStartCastRefinerSkill(int p1 = 0)
	{
		int p2;
		if (p1 == -1)
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (!GameStaticVar.playerContext.ManualActionCtxMakeCastMonsterRefinerSpell(BattleStaticVar.hostTeamControllerId, TargetGrid, Grid2D.Null, p1, out p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			BattleCardGameHelper.SetSkipNextActorActiveProcess(p1: true);
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
	}

	public void StartPlaySouShenCard()
	{
		if (SouShenCardTargetData == null)
		{
			Debug.LogError("SouShenCardTargetData==null");
			return;
		}
		SouShenCardTargetData souShenCardTargetData = SouShenCardTargetData;
		SetUIState2Default();
		Singleton<EventManager>.Instance._0024BOb(EventID.SouShenBattlePlayerStartPlayCard, souShenCardTargetData);
	}

	public void SwitchUIStateBetweenShouShenHandCardAndActorDetail(BattleActorInfo p1)
	{
		if (!BattleCardGameHelper.IsCardGame())
		{
			Debug.LogError("当前不是搜神卡牌模式");
			return;
		}
		if (BattleUITask.CurrentLayoutState() == BattleUILayoutEnum.SouShenBasicBasicCommon)
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			return;
		}
		Reset();
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		ShowMoveRangeRegion(p1, p2: true);
		UpdateActorActionStateEfx2Scene();
		ActionActor = p1;
		SetCommonButtonState(BattleUILayoutEnum.SouShenBasicBasicCommon);
		ActionActor = null;
		BattleModeType = BattleModeType.SelectNormalActor;
		Singleton<EventManager>.Instance._0024BOb(EventID.Battle_BattleModeTypeChange, BattleModeType);
	}

	public void SetUIState2SelectRefinerSkillTarget()
	{
		HideAllGridAndGridEffect();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		SkillTarget = Grid2D.Null;
		TargetGrid = Grid2D.Null;
		if (!BattleStaticVar.mainBattle._0024wZC(BattleStaticVar.hostTeamControllerId, out var _, out var p2))
		{
			SetUiState2RefinerSkillTargetConfirm(Grid2D.Null, p2: false);
			return;
		}
		BattleModeType = BattleModeType.SelectRefinerSkillTarget;
		SetCommonButtonState(BattleUILayoutEnum.Actor_SelectSkillTargetBtn);
		List<GridDecalData> list = new List<GridDecalData>();
		foreach (Grid2D item in p2)
		{
			list.Add(new GridDecalData
			{
				m_grid2D = item,
				m_gridDecalType = BattleGridDecalType.Skill
			});
		}
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(list);
	}

	public void SetUiState2RefinerSkillTargetConfirm(Grid2D p1, bool p2)
	{
		TargetGrid = p1;
		HideAllGridAndGridEffect();
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		BattleModeType = BattleModeType.RefinerSkillTargetConfirm;
		if (p2 && Grid2D._0024hFb(p1, Grid2D.Null))
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			return;
		}
		ActorSkillBase actorSkillBase = BattleStaticVar.mainBattle._0024EVC(BattleStaticVar.ActiveTeamControllerId)._0024RHA();
		if (actorSkillBase != null)
		{
			HandleRefinerConfirmForNormalSkill(BattleStaticVar.ActiveTeamControllerId, actorSkillBase);
		}
		else
		{
			HandleRefinerSkillForNotNormalSkill();
		}
	}

	private void HandleRefinerConfirmForNormalSkill(ControllerId p1, ActorSkillBase p2)
	{
		HandleCardConfirmForNormalSkill(p1, p2, TargetGrid);
	}

	private void HandleRefinerSkillForNotNormalSkill()
	{
		List<GridDecalData> souShenCardSkillTargetDecal = BattleCardGameHelper.GetSouShenCardSkillTargetDecal(BattleStaticVar.ActiveTeamControllerId, TargetGrid, Grid2D.Null);
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(souShenCardSkillTargetDecal);
	}

	public void SetUIState2SelectSouShenCardTarget(ControllerId p1, int p2, Grid2D p3)
	{
		HideAllGridAndGridEffect();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		if (BattleCardGameHelper.IsSingleTargetCard(p1, p2))
		{
			SetUIState2SouShenCardTargetConfirm(p1, p3, p2, p4: true);
			return;
		}
		SouShenCardTargetData = new SouShenCardTargetData
		{
			CardInstanceId = p2,
			FirstTarget = p3
		};
		List<GridDecalData> dragCardGridDecal = BattleCardGameHelper.GetDragCardGridDecal(p1, p2, SouShenCardTargetData.FirstTarget, Grid2D.Null);
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal);
		BattleCardGameHelper.ShowSpellCardTargetGridEffectForSecondTarget(p1, p2, p3);
		SetCommonButtonState(BattleUILayoutEnum.Actor_SelectSkillTargetBtn);
		BattleModeType = BattleModeType.SelectSouShenCardTarget;
	}

	public void SetUIState2SouShenCardTargetConfirm(ControllerId p1, Grid2D p2, int p3, bool p4)
	{
		HideAllGridAndGridEffect();
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		BattleModeType = BattleModeType.SouShenCardTargetConfirm;
		if (Grid2D._0024hFb(p2, Grid2D.Null))
		{
			Debug.LogError("clickGrid== Grid2D.Null");
			return;
		}
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024BWC(p1, p3);
		if (SouShenCardTargetData == null)
		{
			SouShenCardTargetData = new SouShenCardTargetData
			{
				CardInstanceId = p3
			};
		}
		if (p4)
		{
			SouShenCardTargetData.FirstTarget = p2;
		}
		else
		{
			SouShenCardTargetData.SecondTarget = p2;
		}
		if (BattleCardGameHelper.TryGetSpellCardNormalSkillObj(p1, battleSouShenCard._0024hmA(), out var p5))
		{
			HandleCardConfirmForNormalSkill(p1, p5, SouShenCardTargetData.FirstTarget);
		}
		else
		{
			HandleCardConfirmForNotNormalSkill(p1);
		}
	}

	public void SetUI2NoneTargetNormalSkillSpellCardConfirm(ControllerId p1, int p2)
	{
		HideAllGridAndGridEffect();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(p1: false);
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		BattleModeType = BattleModeType.SouShenCardTargetConfirm;
		if (SouShenCardTargetData == null)
		{
			SouShenCardTargetData = new SouShenCardTargetData();
		}
		SouShenCardTargetData.CardInstanceId = p2;
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024BWC(p1, p2);
		if (BattleCardGameHelper.TryGetSpellCardNormalSkillObj(p1, battleSouShenCard._0024hmA(), out var p3))
		{
			HandleCardConfirmForNormalSkill(p1, p3, Grid2D.Null);
		}
		else
		{
			Debug.LogError($"无法获取法术卡战棋技能对象 controllerId:{p2} cardInstanceId:{p2}");
		}
	}

	private void HandleCardConfirmForNormalSkill(ControllerId p1, ActorSkillBase p2, Grid2D p3)
	{
		SkillTarget = p3;
		CastSkillInfo = p2;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024EVC(p1);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(battleActorSouShenMonsterRefiner._0024wgC());
		ActionActor = actor;
		ShowSkillFinalRangeRegion(CastSkillInfo);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024wtC());
		SetMaterialOfActorOnGrid(configDataSkillInfo.SkillEffectType);
		PreviewSceneActorBloodChange(configDataSkillInfo.SkillEffectType, ActionActor, SkillTarget);
		if (Grid2D._0024HFb(SkillTarget, Grid2D.Null))
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(SkillTarget, p2: false);
		}
	}

	private void HandleCardConfirmForNotNormalSkill(ControllerId p1)
	{
		List<GridDecalData> souShenCardSkillTargetDecal = BattleCardGameHelper.GetSouShenCardSkillTargetDecal(p1, SouShenCardTargetData.FirstTarget, SouShenCardTargetData.SecondTarget);
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(souShenCardSkillTargetDecal);
	}

	private void PreviewCardEffectDamage(ControllerId p1, int p2)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p2);
		if (configDataSouShenSpellCardInfo == null)
		{
			return;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return;
		}
		foreach (int cardEffect in configDataSouShenSpellCardInfo.CardEffects)
		{
			int num = SouShenHelper._0024EMb(cardEffect);
			if (num > 0)
			{
				battleActorSouShenMonsterRefiner._0024XiC(num);
				battleActorSouShenMonsterRefiner._0024yiC(num);
			}
		}
		battleActorSouShenMonsterRefiner._0024RHA();
	}

	private void PreviewSouShenSpellCardDamage(ControllerId p1, int p2)
	{
	}

	private void PreviewSouShenRefinerSkillDamage(ControllerId p1)
	{
	}
}
