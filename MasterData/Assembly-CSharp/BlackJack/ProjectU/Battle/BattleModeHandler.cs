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
using UnityEngine;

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

		public MirrorSkillPreviewPart(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, List<BattleGridInfo4Attack> _1)
		{
			Caster = _1;
			Skill = _1;
			SelectGrid1 = _1;
			SelectGrid2 = _1;
			AttackGrids = _1;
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
			if (Grid2D._0024bfb(SouShenCardTargetData.SecondTarget, Grid2D.Null))
			{
				return null;
			}
			return SouShenCardTargetData.SecondTarget;
		}
	}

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
		Reset();
	}

	public void Reset()
	{
		if (ActionActor != null)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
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

	public void OnFingerClick(Vector2 _1)
	{
		if (IsCanClickGridToMove)
		{
			if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(_1, out var _2))
			{
				TryRedirectModeUIState(BattleModeType, null);
			}
			else
			{
				OnGridClick(_2);
			}
		}
	}

	public void OnGridClick(Grid2D _1)
	{
		if (Grid2D._0024bfb(m_preClickGrid, _1) && Time.realtimeSinceStartup - m_lastClickTime <= 0.4f)
		{
			return;
		}
		m_lastClickTime = Time.realtimeSinceStartup;
		m_preClickGrid = _1;
		m_preClickGridForDebugGUI = _1;
		Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.BattleMenu);
		if (BattleStaticVar.activeTeam != null && !BattleStaticVar.isHostTeamTrusteeship && (!Singleton<BattleManager>.HasInstance || !Singleton<BattleManager>.Instance.isBusy))
		{
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(_1: true, _1);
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
			m_modeBase.Process(this, _1);
		}
	}

	public void OnPreCancelButtonClick()
	{
		Debug.Log("OnPreCancelButtonClick");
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
			if (ActionActor._0024Ytb(SceneActorType.FaBaoActor))
			{
				SetUIState2Default();
				if (BattleUITask != null)
				{
					BattleUITask.ShowOrHideFaBaoSkillFunctionUI(_1: true);
					BattleUITask.ExpandOrShrinkFaBaoSkillFunctionUI(_1: true);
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
				if (CastSkillInfo._0024oCA())
				{
					SetUIState2MoveActor(ActionActor, _1: false, _1: true, 2);
				}
				else
				{
					SetUIState2SelectSkillTarget(CastSkillInfo);
				}
			}
			else
			{
				SetUIState2MoveActor(ActionActor, _1: false, _1: true, 2);
			}
		}
	}

	public void OnCancelButtonClick()
	{
		Debug.Log("OnCancelButtonClick");
		if (BattleModeType == BattleModeType.SouShenCardTargetConfirm)
		{
			if (BattleStaticVar.mainBattle._0024xYC(BattleStaticVar.ActiveTeamControllerId, SouShenCardTargetData.CardInstanceId) <= 1)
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
			if (ActionActor._0024Ytb(SceneActorType.FaBaoActor))
			{
				List<BattleGridInfo4Attack> skillFinalRangeRegion2 = GetSkillFinalRangeRegion(CastSkillInfo);
				Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion2);
				CancelPreviewSceneActorBloodChange(skillFinalRangeRegion2);
				SetUIState2SelectSkillTarget(CastSkillInfo);
			}
			else if (BattleHelper._0024Avb(CastSkillInfo))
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
			else if (CastSkillInfo._0024oCA() || CastSkillInfo is ActorSkillExchangePosition)
			{
				List<BattleGridInfo4Attack> skillFinalRangeRegion4 = GetSkillFinalRangeRegion(CastSkillInfo);
				Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion4);
				CancelPreviewSceneActorBloodChange(skillFinalRangeRegion4);
				SetUIState2MoveActor(ActionActor, _1: true, _1: true, 2);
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

	public void SetCommonButtonState(BattleUILayoutEnum _1)
	{
		if (BattleUITask != null)
		{
			BattleUITask.SetCommonButtonState(_1, ActionActor);
		}
	}

	public void StartCastSkill(List<int> _1 = null)
	{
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
			Singleton<EventManager>.Instance._0024VNb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
			if (ActionActor._0024Ytb(SceneActorType.FaBaoActor) && BattleUITask != null)
			{
				BattleUITask.ExpandOrShrinkFaBaoSkillFunctionUI(_1: false);
				BattleUITask.ShowOrHideFaBaoSkillFunctionUI(_1: false);
			}
			List<BattleGridInfo4Attack> skillFinalRangeRegion = GetSkillFinalRangeRegion(CastSkillInfo);
			Set2DefaultMaterialOfActorOnGrid(skillFinalRangeRegion);
			CancelPreviewSceneActorBloodChange(skillFinalRangeRegion);
			BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId).SaveActorCurrentDir();
			if (ActionActor._0024kTb(CastSkillInfo._0024XsC(), SkillTarget, TargetGrid, out var _2, _1))
			{
				Debug.Log(string.Format("[BattleAction] {0} ({4}_{5}) start cast skill({6}), RawLocation {1}, SkillTarget: {2}  TargetGrid: {3}", ActionActor.Name, ActionActor.RawLocation, SkillTarget, TargetGrid, ActionActor.CharacterId, ActionActor.ActorId, CastSkillInfo._0024XsC()));
				ActionActor._0024Ntb(ActionActor.RawLocation);
				SetCommonButtonState(BattleUILayoutEnum.CastSkill);
				ActionEnd(_1: false);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
		}
	}

	public void ShowOrHideDangerRange(bool _1 = true)
	{
		if (_1)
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
				if (item.BattleActor._0024MFC() || item.BattleActor._0024ojC() || TeamUtility.IsFriendTeamType(item.TeamType) || !item.IsVisible)
				{
					continue;
				}
				if (item._0024oTb())
				{
					foreach (BattleGrid item2 in item.BattleActor._0024Xi())
					{
						list.Add(item2);
					}
					continue;
				}
				foreach (BattleGridInfo4Select item3 in item._0024tTb())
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

	public void MoveEndShowPreBattleActorInfo(BattleActorInfo _1, BattleActorInfo _1, Action _1, Action _1, Grid2D _1)
	{
		IsCanClickGridToMove = false;
		TargetGrid = _1;
		if (BattleUITask == null)
		{
			return;
		}
		BattleUITask.EventOnMoveEnd += () =>
		{
			if (_1.NormalSkill != null && _1.NormalSkill._0024CSC(out var _) && _1.NormalSkill._0024jtC(_1._0024pTb()).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && _1.BattleActor._0024CI(battleGridInfo4Select.m_battleGrid)))
			{
				ImmediateShowPreBattleActorInfo(_1, _1, _1, _1, _1.NormalSkillId);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CastSkillFail);
				if (_1 != null)
				{
					_1();
				}
			}
		};
	}

	public void ImmediateShowPreBattleActorInfo(BattleActorInfo _1, BattleActorInfo _1, Action _1, Action _1, int _1, bool _1 = true)
	{
		TurnBattleSceneActorDir(_1, _1.RawLocation);
		TurnBattleSceneActorDir(_1, _1.RawLocation);
		HandleTargetLocationAfterOtherCastSkillAttackerState(_1, _1, _1: true);
		SetCommonButtonState(BattleUILayoutEnum.None);
		MonoSingleton<BattleSceneCameraManager>.Instance.SetFollowActor(null);
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1.Location, false);
		if (BattleUITask != null)
		{
			BattleUITask.ShowPreBattleActorInfo(_1, _1, _1, _1, _1, _1);
		}
	}

	public void TryToClosePreBattleActorInfo(Action _1 = null)
	{
		if (BattleUITask != null)
		{
			BattleUITask.ClosePreBattleActorInfo(_1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	public void SetCastSkillInfo(ActorSkillBase _1)
	{
		CastSkillInfo = _1;
	}

	public void SmartFocusButtonClick(List<BattleActorInfo> _1)
	{
		BattleActorInfo focusActor = null;
		if ((ActionActor != null && (ActionActor.IsNeedExtraAction || ActionActor.IsNeedExtraMove)) || BattleModeType == BattleModeType.SelectTeleportGrid || BattleModeType == BattleModeType.SelectSkillTarget || BattleModeType == BattleModeType.SelectSkillSecondTarget || BattleModeType == BattleModeType.SkillConfirm)
		{
			focusActor = ActionActor;
		}
		else if (_1.Count > 0)
		{
			focusActor = _1.get_Item(0);
			if (_1.Count > 1)
			{
				_1.Remove(focusActor);
				_1.Add(focusActor);
			}
			if (IsForceActorActive(_1))
			{
				while (!focusActor.BattleActor._0024MjC())
				{
					focusActor = _1.get_Item(0);
					_1.Remove(focusActor);
					_1.Add(focusActor);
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
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(posFollowGrid2D, _1: false, () =>
				{
					SetUIState2MoveActor(focusActor, _1: true, _1: true, 4);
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
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(posFollowGrid2D3, _1: false, () =>
			{
				SetUIState2MoveActor(focusActor, _1: true, _1: true, 4);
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

	public void ActionEnd(bool _1 = true)
	{
		if (ActionActor != null)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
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
		if (_1)
		{
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
		if (BattleModeType != BattleModeType.Withdrew)
		{
			BattleModeType = BattleModeType.Default;
		}
		PreviewSceneActorBloodPercent(null);
	}

	public void ShowFacilityInfo(Grid2D _1)
	{
		if (BattleUITask != null)
		{
			BattleUITask.ShowFacilityInfo(_1);
		}
	}

	public BattleActorInfo GetHighestPriorityForceMoveActorInfo()
	{
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (ControllerUtility.HasControllerPermission(item) && item.ControllerId == BattleStaticVar.activeTeam._0024oHA() && item.BattleActor._0024MjC())
			{
				BattleActorChar battleActorChar = item.BattleActor._0024GFC()._0024KHA();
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

	public void SetParentSkillId(int _1)
	{
		ParentSkillId = _1;
	}

	public void ClearParentSkillId()
	{
		ParentSkillId = 0;
	}

	public void StartSummonBeast()
	{
		HideAllGridAndGridEffect();
		SetCommonButtonState(BattleUILayoutEnum.CastSkill);
		Singleton<BattleManager>.Instance.mainBattle._0024RWA(ActiveControllerId, ActiveHuanShouId, TargetGrid, out var );
		Reset();
		if ( != 0)
		{
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			SetUIState2Default();
		}
	}

	private bool TryRedirectModeUIState(BattleModeType _1, BattleActorInfo _1)
	{
		bool result = false;
		switch (_1)
		{
		case BattleModeType.SelectNormalActor:
		case BattleModeType.SelectMoveActor:
			SetUIState2Default();
			break;
		case BattleModeType.Withdrew:
			SetUIState2Withdraw(_1);
			result = true;
			break;
		case BattleModeType.BattleReplay:
			SetUIState2BattleReplay(_1);
			result = true;
			break;
		}
		return result;
	}

	public void SetUIState2Default(BattleUILayoutEnum _1 = BattleUILayoutEnum.BasicCommonButton)
	{
		ResetActionActor();
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		UpdateActorActionStateEfx2Scene();
		SetCommonButtonState(_1);
		TryToClosePreBattleActorInfo();
		Reset();
		PreviewSceneActorBloodPercent(null);
		BattleModeType = BattleModeType.Default;
		Singleton<EventManager>.Instance._0024VNb(EventID.Battle_BattleModeTypeChange, BattleModeType);
	}

	public void Set2ShowFacilityRange(Grid2D _1, BattleActorInfo _1)
	{
		Singleton<BattleSceneGridManager>.Instance.HideInteractionGrid();
		if (_1 != null && _1.BattleActor is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie && battleActorFacilitie.CurrentState.Config != null && battleActorFacilitie.CurrentState.Config.EffectScope)
		{
			List<BattleGrid> fluenceGrids = ((BattleActorFacilitie)_1.BattleActor).FluenceGrids;
			Singleton<BattleSceneGridManager>.Instance.ShowInteractionGrid(_1, fluenceGrids);
		}
	}

	public void SetUIState2SelectNormalActor(BattleActorInfo _1)
	{
		Reset();
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		ShowMoveRangeRegion(_1, _1: true);
		UpdateActorActionStateEfx2Scene();
		ActionActor = _1;
		SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		ActionActor = null;
		BattleModeType = BattleModeType.SelectNormalActor;
		Singleton<EventManager>.Instance._0024VNb(EventID.Battle_BattleModeTypeChange, BattleModeType);
	}

	public void SetUIState2MoveActor(BattleActorInfo _1, bool _1 = true, bool _1 = true, int _1 = -1)
	{
		if (_1 == null || TryRedirectModeUIState(BattleModeType, _1))
		{
			return;
		}
		if (_1 != ActionActor)
		{
			Reset();
		}
		if (!ControllerUtility.HasControllerPermission(_1))
		{
			return;
		}
		ActionActor = _1;
		Debug.Log($"[BattleAction] {ActionActor.Name} ({ActionActor.CharacterId}_{ActionActor.ActorId}) ClickCanMoveActor, Location {ActionActor.Location}, OperatorFlag {_1}");
		if (!ActionActor._0024wtb())
		{
			SetUIState2SelectNormalActor(_1);
			return;
		}
		if (_1)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId);
			ActorSelectAnnounce(sceneActor, _1);
		}
		HideAllGridAndGridEffect();
		ResumeActorMaterial2Default();
		UpdateActorActionStateEfx2Scene();
		ShowMovePathRegion();
		SkillTarget = Grid2D.Null;
		TargetGrid = Grid2D.Null;
		CastSkillInfo = null;
		BattleModeType = BattleModeType.SelectMoveActor;
		Singleton<EventManager>.Instance._0024VNb(EventID.Battle_BattleModeTypeChange, BattleModeType);
		if (ActionActor.IsNeedExtraMove)
		{
			List<int> list = ActionActor.BattleActor._0024jFC();
			if (list != null && list.Count > 0)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(list.get_Item(0));
				if (Enumerable.Count(list) == 1 && configDataSkillInfo != null && configDataSkillInfo.ImmediatelyCast)
				{
					ActorSkillBase actorSkillBase = ActionActor.BattleActor._0024WHC(list.get_Item(0));
					if (configDataSkillInfo.GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf && actorSkillBase is ActorSkillTeleport)
					{
						CastSkillInfo = actorSkillBase;
						SetUIState2TeleportPosition(_1.RawLocation, BattleUILayoutEnum.Actor_OnlyStandby);
					}
					else
					{
						SetUIState2SelectSkillTarget(actorSkillBase, BattleUILayoutEnum.Actor_OnlyStandby);
					}
				}
				else
				{
					ShowMoveRangeRegion(ActionActor, _1: true);
					SetCommonButtonState(BattleUILayoutEnum.Actor_CastExtraSkill);
				}
			}
			else
			{
				ShowMoveRangeRegion(ActionActor, _1: true);
				SetCommonButtonState(BattleUILayoutEnum.Actor_OnlyStandby);
			}
		}
		else if (ActionActor._0024eTb())
		{
			ShowMoveRangeRegion(ActionActor, _1: true);
			SetCommonButtonState(BattleUILayoutEnum.Actor_Skill);
		}
		else
		{
			ShowMoveAndAttackRangeRegion(ActionActor, _1: true);
			SetCommonButtonState(BattleUILayoutEnum.Actor_Skill);
		}
	}

	public void SetUIState2SelectSummonBeastGrid(ControllerId _1, int _1, IEnumerable<BattleGrid> _1, BattleUILayoutEnum _1 = BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
	{
		HideAllGridAndGridEffect();
		SetCommonButtonState(_1);
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionBornGrid(_1);
		foreach (BattleGrid item in _1)
		{
			Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(new Grid2D(item._0024ueC(), item._0024UeC()), GridEffectType.SkillCureRange);
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		TargetGrid = Grid2D.Null;
		ActiveControllerId = _1;
		ActiveHuanShouId = _1;
		ValidSummonGrids = _1;
		BattleModeType = BattleModeType.SelectSummonBeastGrid;
	}

	public void SetUIState2SummonBeastConfirm(Grid2D _1)
	{
		TargetGrid = _1;
		if (ActiveHuanShouId == 0)
		{
			Debug.LogError("未选择要召唤的幻兽id");
			return;
		}
		HideAllGridAndGridEffect();
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1);
		Singleton<BattleSceneGridManager>.Instance.ShowSummonBeastTargetGrid(battleGrid);
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1, false);
		BattleModeType = BattleModeType.SummonBeastConfirm;
	}

	public void SetUIState2SelectSkillTarget(ActorSkillBase _1, BattleUILayoutEnum _1 = BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
	{
		CastSkillInfo = _1;
		if (ActionActor != null && CastSkillInfo != null)
		{
			HideAllGridAndGridEffect();
			ShowSkillRangeRegion(ActionActor, CastSkillInfo);
			SetCommonButtonState(_1);
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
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

	public void SetUIState2SelectSkillSecondTarget(Grid2D _1)
	{
		if (ActionActor != null && CastSkillInfo != null)
		{
			SkillTarget = _1;
			if (SouShenCardTargetData == null)
			{
				SouShenCardTargetData = new SouShenCardTargetData
				{
					FirstTarget = _1
				};
			}
			SouShenCardTargetData.FirstTarget = _1;
			SouShenCardTargetData souShenCardTargetData = SouShenCardTargetData;
			Grid2D secondTarget = (TargetGrid = Grid2D.Null);
			souShenCardTargetData.SecondTarget = secondTarget;
			HideAllGridAndGridEffect();
			ShowSkillRangeRegion(ActionActor, CastSkillInfo, _1, _1: true);
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024XsC());
			if (configDataSkillInfo.SkillFuncType != SkillFuncType.SkillFuncType_TeleportAndCastDirSkill && configDataSkillInfo.SkillFuncType != SkillFuncType.SkillFuncType_TeleportAndSummonRush)
			{
				SetMaterialOfActorOnGrid(configDataSkillInfo.SkillEffectType);
			}
			BattleUILayoutEnum commonButtonState = BattleUILayoutEnum.Actor_CastSkillConfirmBtn;
			if (NeedSelectSecondTargetBeforeConfirm(CastSkillInfo._0024gCA()))
			{
				commonButtonState = BattleUILayoutEnum.Actor_SelectSkillTargetBtn;
			}
			SetCommonButtonState(commonButtonState);
			BattleModeType = BattleModeType.SelectSkillSecondTarget;
		}
	}

	private bool NeedSelectSecondTargetBeforeConfirm(SkillFuncType _1)
	{
		if (_1 != SkillFuncType.SkillFuncType_SummonOnTwoPos && _1 != SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos && _1 != SkillFuncType.SkillFuncType_SelectTargetAndDir && _1 != SkillFuncType.SkillFuncType_NorNormalLine && _1 != SkillFuncType.SkillFuncType_TeleportAndCastDirSkill && _1 != SkillFuncType.SkillFuncType_TeleportAndSummonRush)
		{
			return _1 == SkillFuncType.SkillFuncType_DisplaceToFacilitie;
		}
		return true;
	}

	public void SetUIState2TeleportPosition(Grid2D _1, BattleUILayoutEnum _1 = BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
	{
		SkillTarget = _1;
		if (ActionActor != null && CastSkillInfo != null)
		{
			TurnBattleSceneActorDir(ActionActor, SkillTarget);
			if (CastSkillInfo is ActorSkillTeleport actorSkillTeleport)
			{
				HideAllGridAndGridEffect();
				ShowTeleportSkillRangeRegion(actorSkillTeleport);
				List<BattleGridInfo4Attack> list = CastSkillInfo._0024HSC(CastSkillInfo._0024rdA()._0024tEd(_1));
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024XsC());
				Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillAttackGrid(list, TargetGrid, configDataSkillInfo.SkillEffectType);
				SetMaterialOfActorOnGrid(configDataSkillInfo.SkillEffectType);
				SetCommonButtonState(_1);
				BattleModeType = BattleModeType.SelectTeleportGrid;
			}
		}
	}

	public void SetUIState2TeleportConfirm(Grid2D _1)
	{
		if (ActionActor != null && CastSkillInfo != null)
		{
			TargetGrid = _1;
			BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(SkillTarget, _1: true);
			TurnBattleSceneActorDir(actorWithRawLocation, TargetGrid, 0);
			HideAllGridAndGridEffect();
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(TargetGrid, false);
			SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
			List<BattleGridInfo4Attack> list = CastSkillInfo._0024HSC(CastSkillInfo._0024rdA()._0024tEd(_1));
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024XsC());
			Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillAttackGrid(list, TargetGrid, configDataSkillInfo.SkillEffectType);
			BattleModeType = BattleModeType.SkillConfirm;
		}
	}

	public void SetUIState2ConfirmSkill(Grid2D _1)
	{
		SkillTarget = _1;
		if (ActionActor == null || CastSkillInfo == null)
		{
			return;
		}
		Grid2D? grid2D = SkillTarget;
		bool flag = false;
		if (BattleHelper._0024Avb(CastSkillInfo) && SouShenCardTargetData != null)
		{
			SouShenCardTargetData souShenCardTargetData = SouShenCardTargetData;
			Grid2D secondTarget = (TargetGrid = _1);
			souShenCardTargetData.SecondTarget = secondTarget;
			SkillTarget = SouShenCardTargetData.FirstTarget;
			grid2D = TargetGrid;
			flag = true;
		}
		HideAllGridAndGridEffect();
		ShowSkillFinalRangeRegion(CastSkillInfo);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024XsC());
		SkillEffectType skillEffectType = configDataSkillInfo.SkillEffectType;
		if (flag)
		{
			if (configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndCastDirSkill || configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndSummonRush || skillEffectType == SkillEffectType.SkillEffectType_None)
			{
				grid2D = null;
			}
			skillEffectType = configDataSkillInfo.SkillEffectType2;
		}
		SetMaterialOfActorOnGrid(skillEffectType, grid2D);
		PreviewSceneActorBloodChange(skillEffectType, ActionActor, SkillTarget);
		TurnBattleSceneActorDir(ActionActor, SkillTarget, 0);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId);
		if (sceneActor != null)
		{
			sceneActor.LookAtGrid2D(SkillTarget, 0, _1: true);
		}
		BattleActorInfo skillPreBattleTarget = GetSkillPreBattleTarget(configDataSkillInfo);
		if (skillPreBattleTarget == null)
		{
			Grid2D grid2D3 = SkillTarget;
			if (CastSkillInfo._0024vub())
			{
				grid2D3 = ActionActor.RawLocation;
			}
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(grid2D3, false);
			SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		}
		else
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(SkillTarget, false);
			ImmediateShowPreBattleActorInfo(ActionActor, skillPreBattleTarget, () =>
			{
				StartCastSkill();
			}, () =>
			{
				SetUIState2MoveActor(ActionActor, _1: true, _1: true, 3);
			}, CastSkillInfo._0024XsC());
		}
		BattleModeType = BattleModeType.SkillConfirm;
	}

	private BattleActorInfo GetSkillPreBattleTarget(ConfigDataSkillInfo _1)
	{
		if (_1.IsFadeCamera <= 0 || _1.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndSummonRush)
		{
			return null;
		}
		BattleGrid battleGrid = CastSkillInfo._0024rdA()._0024tEd(SkillTarget);
		if (battleGrid != null && battleGrid._0024tH(_1.CanSelectFacilitie ? 2 : 0) is BattleActorFacilitie)
		{
			return null;
		}
		return BattleActorInfoManager.Instance.GetActor(SkillTarget, _1: true);
	}

	public void SetUIState2Withdraw(BattleActorInfo _1)
	{
		if (_1 != null && _1.IsVisible && !_1.BattleActor._0024kIC())
		{
			ActionActor = _1;
			HideAllGridAndGridEffect();
			ResumeActorMaterial2Default();
			ShowMoveRangeRegion(ActionActor, _1: false);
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

	public void SetUIState2BattleReplay(BattleActorInfo _1)
	{
		ActionActor = _1;
		if (ActionActor != null)
		{
			CastSkillInfo = null;
			HideAllGridAndGridEffect();
			ShowMoveRangeRegion(ActionActor, _1: false);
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

	public void ChangeSkillTarget(Grid2D _1, BattleActorInfo _1, ActorSkillBase _1, List<BattleGridInfo4Attack> _1, int _1 = 200)
	{
		SkillTarget = _1;
		if (_1 != null)
		{
			ActionActor = _1;
		}
		if (_1 != null)
		{
			CastSkillInfo = _1;
		}
		if (ActionActor == null || CastSkillInfo == null)
		{
			return;
		}
		HideAllGridAndGridEffect();
		ShowSkillFinalRangeRegion(CastSkillInfo, _1);
		ConfigDataSkillInfo skillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024XsC());
		SetMaterialOfActorOnGrid(skillInfo.SkillEffectType);
		PreviewSceneActorBloodChange(skillInfo.SkillEffectType, ActionActor, SkillTarget);
		TurnBattleSceneActorDir(ActionActor, SkillTarget, _1);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(ActionActor.ActorId);
		if (sceneActor != null && sceneActor.canRotate)
		{
			sceneActor.LookAtGrid2D(SkillTarget, _1, _1: true);
		}
		Action action = () =>
		{
			BattleActorInfo skillPreBattleTarget = GetSkillPreBattleTarget(skillInfo);
			if (skillPreBattleTarget == null)
			{
				Grid2D grid2D = SkillTarget;
				if (CastSkillInfo._0024vub())
				{
					grid2D = ActionActor.RawLocation;
				}
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(grid2D, false);
			}
			else
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(SkillTarget, false);
				ImmediateShowPreBattleActorInfo(ActionActor, skillPreBattleTarget, null, null, CastSkillInfo._0024XsC(), _1: false);
			}
		};
		if (_1 > 0)
		{
			Singleton<TimerManager>.Instance.Start((float)_1 / 1000f, action);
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
			Singleton<EventManager>.Instance._0024VNb(EventID.ResetPreviewSceneActorRideShiChange, ActionActor.ActorId);
			if (ControllerUtility.HasControllerPermission(ActionActor) && Singleton<BattleManager>.Instance.mainBattle._0024HWA(ActionActor.ControllerId, ActionActor.ActorId))
			{
				BattleHelper._0024FUb(ActionActor.ActorId, ActionActor.Location);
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
			if (item != null && item.BattleActor != null && item._0024Vtb() && ControllerUtility.HasControllerPermission(item) && item._0024Ytb(SceneActorType.Character) && (!IsForceActorAction || item.BattleActor._0024MjC()) && !Grid2D._0024Bfb(item.RawLocation, item.Location) && !item.BattleActor._0024bGC(FightLogicFlag.FightLogicFlag_OutOfControl))
			{
				if (item == ActionActor)
				{
					Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item.RawLocation, GridEffectType.Active);
				}
				else if (!IsForceActorAction || (IsForceActorAction && item.BattleActor._0024MjC()))
				{
					Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item.RawLocation, GridEffectType.Activable);
				}
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	private void ActorSelectAnnounce(SceneActorBase _1, bool _1 = true)
	{
		if (Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn || _1 == null)
		{
			return;
		}
		_1.ResetAnimatorTrigger("SelectAnnounce");
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = _1.DramaContainer._0024oub(ConstDefine.m_selectAnnounceClipName);
		DramaTimeline dramaTimeline = ((dramaSequenceAnimationWrap != null) ? dramaSequenceAnimationWrap.Register(_1) : MonoSingleton<DramaManager>.Instance.CreateDramaTimeline());
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation == null)
		{
			DramaSequence dramaSequence = new DramaSequence();
			dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
			DramaPlayAnimation dramaPlayAnimation2 = dramaPlayAnimation;
			dramaPlayAnimation2.actionOnStart = (Action)Delegate.Combine(dramaPlayAnimation2.actionOnStart, (Action)(() =>
			{
				_1.SetAnimatorTrigger("SelectAnnounce");
			}));
			dramaTimeline.AddDramaSequence(dramaSequence);
		}
		dramaPlayAnimation.actor = _1;
		dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
		dramaPlayAnimation.replaceName = ConstDefine.m_selectAnnounceClipName;
		dramaPlayAnimation.blendIdleTrigger = true;
		if (_1)
		{
			string text = string.Empty;
			if (_1.BattleActorInfo != null && _1.BattleActorInfo.CharacterShowInfo != null)
			{
				text = _1.BattleActorInfo.CharacterShowInfo.SelectAnnounceVoice;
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
				dramaPlaySound.actorId = _1.ActorId;
				dramaPlaySound.Set("path", text);
				dramaPlaySound.ParseData();
			}
		}
		foreach (DramaPlayEfx item in dramaTimeline.FindDramas<DramaPlayEfx>())
		{
			item.AddActorId(_1.ActorId);
		}
		dramaTimeline.Start();
	}

	private void TurnBattleSceneActorDir(BattleActorInfo _1, Grid2D _1, int _1 = 200)
	{
		if (_1 != null)
		{
			Vector3 vector = new Vector3(_1.m_x - _1.RawLocation.m_x, 0f, _1.m_y - _1.RawLocation.m_y);
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.ActorId);
			if (Grid2D._0024Bfb(sceneActor.BattleActorInfo.RawLocation, _1) && sceneActor.canRotate)
			{
				sceneActor.UpdateActorPhysicalDir(vector, _1);
			}
		}
	}

	private void HandleTargetLocationAfterOtherCastSkillAttackerState(BattleActorInfo _1, BattleActorInfo _1, bool _1)
	{
		if (_1 != null && _1 != null)
		{
			BattleActorChar battleActorChar = _1.BattleActor._0024MI(_1.BattleActor);
			if (battleActorChar != null)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(battleActorChar._0024AFC());
				Vector3 vector = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1.Location) - sceneActor.transform.position;
				sceneActor.UpdateActorPhysicalDir(vector, 0, _1: true);
			}
		}
	}

	private void SetMaterialOfActorOnGrid(SkillEffectType _1, Grid2D? _1 = null)
	{
		foreach (BattleGridInfo4Attack item in GetSkillFinalRangeRegion(CastSkillInfo, _1))
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(item.m_battleGrid._0024DH(), ActorType.Actor);
			if (!(sceneActor == null) && item.m_attackable)
			{
				switch (_1)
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

	private void Set2DefaultMaterialOfActorOnGrid(List<BattleGridInfo4Attack> _1)
	{
		foreach (BattleGridInfo4Attack item in _1)
		{
			if (item.m_attackable)
			{
				Set2DefaultMaterialOfActorOnGrid(item.m_battleGrid._0024DH());
			}
		}
	}

	private void Set2DefaultMaterialOfActorOnGrid(Grid2D _1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1, ActorType.Actor);
		if (sceneActor != null)
		{
			sceneActor.SceneActorMaterialHandle.SkillSelectInfo = SceneActorMaterialHandle.SkillSelectType.None;
		}
	}

	private void PreviewSceneActorBloodChange(SkillEffectType _1, BattleActorInfo _1, Grid2D _1)
	{
		if (!LocalUserConfig.IsNeedShowCombatDamagePreview() || _1 == SkillEffectType.SkillEffectType_BounceDamage || _1 == SkillEffectType.SkillEffectType_BounceHeal)
		{
			return;
		}
		List<MirrorSkillPreviewPart> mirrorSkillPreviewParts = GetMirrorSkillPreviewParts(CastSkillInfo, SkillTarget);
		if (mirrorSkillPreviewParts.Count > 0)
		{
			PreviewMirrorSkillSceneActorBloodChange(_1, _1, _1, mirrorSkillPreviewParts);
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
				BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), _1: true);
				if (actorWithRawLocation != null)
				{
					num++;
					list2.Add(actorWithRawLocation.BattleActor);
				}
			}
		}
		if (CastSkillInfo._0024gCA() == SkillFuncType.SkillFuncType_NonNormalWithLineDampedDamage)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1);
			(CastSkillInfo as ActorSkillNonNormalWithLineDampedDamage)._0024mFA(_1.BattleActor, battleGrid, list, list2);
		}
		HashSet<int> hashSet = ((actorSkillNonNormalWithTridentDamageShare != null || CastSkillInfo is ActorSkillNonNormalWithFirstTargetPerLine) ? new HashSet<int>() : null);
		foreach (BattleGridInfo4Attack item2 in skillFinalRangeRegion)
		{
			BattleActorInfo actorWithRawLocation2 = BattleActorInfoManager.Instance.GetActorWithRawLocation(item2.m_battleGrid._0024DH(), _1: true);
			if (actorWithRawLocation2 == null || !item2.m_attackable || (hashSet != null && !hashSet.Add(actorWithRawLocation2.ActorId)) || !(CastSkillInfo is ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase))
			{
				continue;
			}
			int _2;
			int _3;
			if (actorSkillNonNormalWithTridentDamageShare != null)
			{
				actorSkillNonNormalWithTridentDamageShare._0024tFA(actorWithRawLocation2.BattleActor, Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1), list, list2, out _2, out _3);
			}
			else
			{
				actorSkillNonNormalAttackBase._0024FFA(actorWithRawLocation2.BattleActor, out _2, out _3);
			}
			SkillDamageType skillDamageType = actorSkillNonNormalAttackBase._0024LuC();
			switch (_1)
			{
			case SkillEffectType.SkillEffectType_Damage:
			case SkillEffectType.SkillEffectType_DirDamage:
			case SkillEffectType.SkillEffectType_ExtraMoveDamage:
				if (actorSkillNonNormalWithTridentDamageShare == null && CastSkillInfo._0024TdA())
				{
					_2 /= num;
				}
				if (skillDamageType != SkillDamageType.SkillDamageType_None)
				{
					Singleton<EventManager>.Instance._0024wNb(EventID.PreviewSceneActorBlood, actorWithRawLocation2.ActorId, -_2);
				}
				break;
			case SkillEffectType.SkillEffectType_Heal:
			case SkillEffectType.SkillEffectType_ExtraMoveHeal:
				Singleton<EventManager>.Instance._0024wNb(EventID.PreviewSceneActorBlood, actorWithRawLocation2.ActorId, _3);
				break;
			}
		}
	}

	private void PreviewMirrorSkillSceneActorBloodChange(SkillEffectType _1, BattleActorInfo _1, Grid2D _1, List<MirrorSkillPreviewPart> _1)
	{
		BattleGrid battleGrid = (CastSkillInfo._0024vub() ? _1._0024pTb() : Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1));
		BattleGrid battleGrid2 = (SecondTargetGrid.HasValue ? Singleton<BattleManager>.Instance.mainBattle._0024YwA(SecondTargetGrid.Value) : null);
		List<BattleGridInfo4Attack> list = CastSkillInfo._0024HSC(battleGrid, _1: false, _1: false, battleGrid2);
		List<MirrorSkillPreviewPart> list2 = new List<MirrorSkillPreviewPart>();
		list2.Add(new MirrorSkillPreviewPart(_1.BattleActor, CastSkillInfo, battleGrid, battleGrid2, list));
		list2.AddRange(_1);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (MirrorSkillPreviewPart item in list2)
		{
			if (!(item.Skill is ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase))
			{
				continue;
			}
			List<BattleActorChar> list3 = item.Skill._0024mtC(item.Caster._0024SFC(), item.SelectGrid1, item.SelectGrid2);
			list3.RemoveAll((BattleActorChar battleActorChar) => battleActorChar == null);
			if (list3.Count == 0)
			{
				continue;
			}
			ActorSkillNonNormalWithTridentDamageShare actorSkillNonNormalWithTridentDamageShare = item.Skill as ActorSkillNonNormalWithTridentDamageShare;
			ActorSkillNonNormalWithLineDampedDamage actorSkillNonNormalWithLineDampedDamage = item.Skill as ActorSkillNonNormalWithLineDampedDamage;
			List<BattleGrid> list4 = null;
			List<BattleActorBase> list5 = null;
			if (actorSkillNonNormalWithLineDampedDamage != null || actorSkillNonNormalWithTridentDamageShare != null)
			{
				list4 = new List<BattleGrid>();
				foreach (BattleGridInfo4Attack attackGrid in item.AttackGrids)
				{
					list4.Add(attackGrid.m_battleGrid);
				}
				list5 = new List<BattleActorBase>();
				foreach (BattleActorChar item2 in list3)
				{
					list5.Add(item2);
				}
				actorSkillNonNormalWithLineDampedDamage?._0024mFA(item.Caster, item.SelectGrid1, list4, list5);
			}
			foreach (BattleActorChar item3 in list3)
			{
				int _2;
				int _3;
				if (actorSkillNonNormalWithTridentDamageShare != null)
				{
					actorSkillNonNormalWithTridentDamageShare._0024tFA(item3, item.SelectGrid1, list4, list5, out _2, out _3);
				}
				else
				{
					actorSkillNonNormalAttackBase._0024FFA(item3, out _2, out _3);
				}
				int num = 0;
				switch (_1)
				{
				case SkillEffectType.SkillEffectType_Damage:
				case SkillEffectType.SkillEffectType_DirDamage:
				case SkillEffectType.SkillEffectType_ExtraMoveDamage:
					if (actorSkillNonNormalWithTridentDamageShare == null && item.Skill._0024TdA())
					{
						_2 /= list3.Count;
					}
					if (actorSkillNonNormalAttackBase._0024LuC() != SkillDamageType.SkillDamageType_None)
					{
						num = -_2;
					}
					break;
				case SkillEffectType.SkillEffectType_Heal:
				case SkillEffectType.SkillEffectType_ExtraMoveHeal:
					num = _3;
					break;
				}
				if (num != 0)
				{
					dictionary.TryGetValue(item3._0024AFC(), out var value);
					dictionary.set_Item(item3._0024AFC(), value + num);
				}
			}
		}
		foreach (KeyValuePair<int, int> item4 in dictionary)
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.PreviewSceneActorBlood, item4.Key, item4.Value);
		}
	}

	private void CancelPreviewSceneActorBloodChange(List<BattleGridInfo4Attack> _1)
	{
		if (!LocalUserConfig.IsNeedShowCombatDamagePreview())
		{
			return;
		}
		foreach (BattleGridInfo4Attack item in _1)
		{
			BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), _1: true);
			if (actorWithRawLocation != null)
			{
				Singleton<EventManager>.Instance._0024VNb(EventID.CancelPreviewSceneActorBlood, actorWithRawLocation.ActorId);
			}
		}
	}

	private void PreviewSceneActorBloodPercent4SelectGrid(List<BattleGridInfo4Select> _1)
	{
		m_needShowBloodPercentActors.Clear();
		if (ActionActor != null)
		{
			m_needShowBloodPercentActors.Add(ActionActor.ActorId);
		}
		if (_1 != null)
		{
			foreach (BattleGridInfo4Select item in _1)
			{
				if (item.m_selectable)
				{
					BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), _1: true);
					if (actorWithRawLocation != null)
					{
						m_needShowBloodPercentActors.Add(actorWithRawLocation.ActorId);
					}
				}
			}
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, ActionActor);
	}

	private void PreviewAllSceneActorBloodPercent(int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		bool flag = _1 == 2;
		m_needShowBloodPercentActors.Clear();
		if (ActionActor != null)
		{
			m_needShowBloodPercentActors.Add(ActionActor.ActorId);
		}
		if (_1 == 0)
		{
			return;
		}
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (ActionActor._0024stb(item) == flag)
			{
				m_needShowBloodPercentActors.Add(item.ActorId);
			}
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, ActionActor);
	}

	private void PreviewSceneActorBloodPercent4AttackGrid(List<BattleGridInfo4Attack> _1)
	{
		m_needShowBloodPercentActors.Clear();
		if (ActionActor != null)
		{
			m_needShowBloodPercentActors.Add(ActionActor.ActorId);
		}
		if (_1 != null)
		{
			foreach (BattleGridInfo4Attack item in _1)
			{
				if (item.m_attackable)
				{
					BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(item.m_battleGrid._0024DH(), _1: true);
					if (actorWithRawLocation != null)
					{
						m_needShowBloodPercentActors.Add(actorWithRawLocation.ActorId);
					}
				}
			}
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, ActionActor);
	}

	private void PreviewSceneActorBloodPercent4ActionActor(BattleActorInfo _1)
	{
		m_needShowBloodPercentActors.Clear();
		if (_1 != null)
		{
			m_needShowBloodPercentActors.Add(_1.ActorId);
		}
		PreviewSceneActorBloodPercent(m_needShowBloodPercentActors, _1);
	}

	private void PreviewSceneActorBloodPercent(HashSet<int> _1, BattleActorInfo _1 = null)
	{
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (item != null)
			{
				int actorId = item.ActorId;
				bool flag = _1?.Contains(actorId) ?? false;
				int num = _1?.ActorId ?? 0;
				Singleton<EventManager>.Instance._0024WNb(EventID.PreviewSceneActorBloodPercentValue, flag, actorId, num);
			}
		}
	}

	public void HideAllGridAndGridEffect()
	{
		if (BattlePerformUITask.HasInstance)
		{
			BattlePerformUITask.Instance.ShowOrHideActorSignState(false);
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
			Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		}
		if (Singleton<BattleLineHandler>.HasInstance)
		{
			Singleton<BattleLineHandler>.Instance.HideAllBattleLine();
		}
	}

	private void ShowMoveAndAttackRangeRegion(BattleActorInfo _1, bool _1)
	{
		int num;
		List<BattleGridInfo4Move> list;
		if (!_1.IsNeedExtraMove)
		{
			num = (_1.IsNeedExtraAction ? 1 : 0);
			if (num == 0)
			{
				list = _1._0024sTb();
				goto IL_0022;
			}
		}
		else
		{
			num = 1;
		}
		list = _1._0024TTb();
		goto IL_0022;
		IL_0022:
		List<BattleGridInfo4Move> list2 = list;
		list2 = AdjustMoveAble(list2, _1);
		List<BattleGridInfo4Select> list3 = ((num != 0) ? _1._0024UTb() : _1._0024tTb());
		BattlePerformUITask.Instance.ShowOrHideActorSignState(_1: true, _1, list3, _1.NormalSkillId);
		OtherGridSet otherGridSet = new OtherGridSet();
		if (_1.BattleActor._0024FJC())
		{
			List<BattleGrid> list4 = _1.BattleActor._0024EJC();
			if (list4.Count > 0)
			{
				otherGridSet.m_countlessTiesGrids.AddRange(list4);
			}
		}
		otherGridSet.m_cooperateGrids = GetCooperateRangeRegion(_1, list2);
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionGrid(_1._0024VTb(), list2, list3, otherGridSet, _1);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: true);
		ShowBattleAttackHelpLine(list3, ActionActor.BattleActor._0024QIC());
		PreviewSceneActorBloodPercent4SelectGrid(list3);
	}

	private void ShowMoveRangeRegion(BattleActorInfo _1, bool _1)
	{
		bool flag = _1.IsNeedExtraMove || _1.IsNeedExtraAction;
		List<BattleGridInfo4Move> list = (flag ? _1._0024TTb() : _1._0024sTb());
		list = AdjustMoveAble(list, _1);
		List<BattleGridInfo4Select> list2 = null;
		if (!_1.IsNeedExtraMove && !_1._0024eTb())
		{
			if (_1._0024oTb())
			{
				list2 = new List<BattleGridInfo4Select>();
				foreach (BattleGrid item in _1.BattleActor._0024Xi())
				{
					list2.Add(new BattleGridInfo4Select
					{
						m_battleGrid = item,
						m_selectable = true
					});
				}
			}
			else
			{
				list2 = (flag ? _1._0024UTb() : _1._0024tTb());
			}
		}
		OtherGridSet otherGridSet = new OtherGridSet();
		if (_1.BattleActor._0024FJC())
		{
			List<BattleGrid> list3 = _1.BattleActor._0024EJC();
			if (list3.Count > 0)
			{
				otherGridSet.m_countlessTiesGrids.AddRange(list3);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionGrid(_1._0024VTb(), list, list2, otherGridSet);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: true);
		if (_1)
		{
			PreviewSceneActorBloodPercent4ActionActor(_1);
		}
	}

	private void ShowSkillRangeRegion(BattleActorInfo _1, ActorSkillBase _1, Grid2D? _1 = null, bool _1 = false)
	{
		Grid2D grid2D = _1.RawLocation;
		List<BattleGridInfo4Select> list;
		if (_1 && _1.HasValue)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1.Value);
			list = _1._0024VeA(battleGrid);
			grid2D = _1.Value;
		}
		else
		{
			list = _1._0024jtC(_1._0024pTb());
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
		bool flag = _1._0024Ytb(SceneActorType.FaBaoActor);
		SkillEffectType skillEffectType = (_1 ? configDataSkillInfo.SkillEffectType2 : configDataSkillInfo.SkillEffectType);
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillGrid(grid2D, list, skillEffectType, flag, _1);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		ShowBattleAttackHelpLineByTarget(list, _1);
		PreviewSceneActorBloodPercent4SelectGrid(list);
	}

	private void ShowTeleportSkillRangeRegion(ActorSkillTeleport _1)
	{
		List<BattleGridInfo4Select> list = _1._0024OgA(SkillTarget).ToList();
		BattleGridInfo4Select item = list.Find((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), SkillTarget));
		if (item.m_battleGrid != null)
		{
			item.m_selectable = false;
			list.Remove(item);
			list.Insert(0, item);
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillGrid(SkillTarget, list, configDataSkillInfo.SkillEffectType);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		PreviewSceneActorBloodPercent4SelectGrid(list);
	}

	private void ShowSkillFinalRangeRegion(ActorSkillBase _1, List<BattleGridInfo4Attack> _1 = null)
	{
		if (_1.IsNullOrEmpty())
		{
			_1 = GetSkillFinalRangeRegion(_1);
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
		GetSpecialGridType(_1, _1);
		GetSecondTargetGridInfo(_1);
		SkillEffectType skillEffectType = configDataSkillInfo.SkillEffectType;
		if (SecondTargetGrid.HasValue)
		{
			skillEffectType = configDataSkillInfo.SkillEffectType2;
		}
		Singleton<BattleSceneGridManager>.Instance.ShowInteractionSkillAttackGrid(_1, SkillTarget, skillEffectType, SecondTargetGrid);
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
		if (configDataSkillInfo2 != null && configDataSkillInfo2.ShowAllHpPercentInSkillSelectTarget != 0)
		{
			PreviewAllSceneActorBloodPercent(configDataSkillInfo2.ShowAllHpPercentInSkillSelectTarget);
		}
		else
		{
			PreviewSceneActorBloodPercent4AttackGrid(_1);
		}
	}

	private void GetSecondTargetGridInfo(List<BattleGridInfo4Attack> _1)
	{
		if (!SecondTargetGrid.HasValue)
		{
			return;
		}
		foreach (BattleGridInfo4Attack item in _1)
		{
			if (item._0024QEd() != null && Grid2D._0024bfb(item._0024QEd()._0024DH(), SecondTargetGrid.Value))
			{
				return;
			}
		}
		_1.Add(new BattleGridInfo4Attack
		{
			m_battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(SecondTargetGrid.Value),
			m_attackable = false
		});
	}

	private void GetSpecialGridType(ActorSkillBase _1, List<BattleGridInfo4Attack> _1)
	{
		if (_1._0024GCA() == PassiveMoveType.PassiveMoveType_DrawByVerticalDirection)
		{
			GetSpecialGridType4DrawByVerticalDirection(_1, _1);
		}
		else if (_1._0024GCA() == PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2)
		{
			GetSpecialGridType4PushByVerticalDirectionVersion2(_1, _1);
		}
	}

	private void GetSpecialGridType4DrawByVerticalDirection(ActorSkillBase _1, List<BattleGridInfo4Attack> _1)
	{
		BattleGrid battleGrid = (_1._0024vub() ? ActionActor._0024pTb() : Singleton<BattleManager>.Instance.mainBattle._0024YwA(SkillTarget));
		Grid2D grid2D = _1._0024ysC()._0024lFC();
		Grid2D? grid2D2 = _1._0024NeA();
		if (!grid2D2.HasValue)
		{
			grid2D2 = new Grid2D(Grid2D._0024Efb(battleGrid._0024DH(), grid2D));
		}
		int count = _1.Count;
		for (int i = 0; i < count; i++)
		{
			BattleGridInfo4Attack value = _1.get_Item(i);
			Grid2D grid2D3 = value.m_battleGrid._0024DH();
			if (grid2D2.Value.Y == 0)
			{
				if (grid2D3.Y == battleGrid._0024UeC())
				{
					continue;
				}
				if (grid2D2.Value.X > 0)
				{
					if ((Math.Abs(grid2D3.X - battleGrid._0024ueC()) % 2 == 0 && grid2D3.Y < grid2D.Y) || (Math.Abs(grid2D3.X - battleGrid._0024ueC()) % 2 == 1 && grid2D3.Y > grid2D.Y))
					{
						continue;
					}
				}
				else if ((Math.Abs(grid2D3.X - battleGrid._0024ueC()) % 2 == 1 && grid2D3.Y < grid2D.Y) || (Math.Abs(grid2D3.X - battleGrid._0024ueC()) % 2 == 0 && grid2D3.Y > grid2D.Y))
				{
					continue;
				}
				value.m_dir = ((grid2D3.Y >= grid2D.Y) ? 2 : 0);
				value.m_gridInfoType = GridInfoType.Arrow;
			}
			if (grid2D2.Value.X == 0)
			{
				if (grid2D3.X == battleGrid._0024ueC())
				{
					continue;
				}
				if (grid2D2.Value.Y > 0)
				{
					if ((Math.Abs(grid2D3.Y - battleGrid._0024UeC()) % 2 == 1 && grid2D3.X < grid2D.X) || (Math.Abs(grid2D3.Y - battleGrid._0024UeC()) % 2 == 0 && grid2D3.X > grid2D.X))
					{
						continue;
					}
				}
				else if ((Math.Abs(grid2D3.Y - battleGrid._0024UeC()) % 2 == 0 && grid2D3.X < grid2D.X) || (Math.Abs(grid2D3.Y - battleGrid._0024UeC()) % 2 == 1 && grid2D3.X > grid2D.X))
				{
					continue;
				}
				value.m_dir = ((grid2D3.X < grid2D.X) ? 1 : 3);
				value.m_gridInfoType = GridInfoType.Arrow;
			}
			_1.set_Item(i, value);
		}
	}

	private void GetSpecialGridType4PushByVerticalDirectionVersion2(ActorSkillBase _1, List<BattleGridInfo4Attack> _1)
	{
		BattleGrid battleGrid = (_1._0024vub() ? ActionActor._0024pTb() : Singleton<BattleManager>.Instance.mainBattle._0024YwA(SkillTarget));
		Grid2D grid2D = _1._0024ysC()._0024lFC();
		Grid2D? grid2D2 = _1._0024NeA();
		if (!grid2D2.HasValue)
		{
			grid2D2 = new Grid2D(Grid2D._0024Efb(battleGrid._0024DH(), grid2D));
		}
		int count = _1.Count;
		for (int i = 0; i < count; i++)
		{
			BattleGridInfo4Attack value = _1.get_Item(i);
			Grid2D grid2D3 = value.m_battleGrid._0024DH();
			if (grid2D3.X != grid2D.X && grid2D3.Y != grid2D.Y)
			{
				continue;
			}
			if (grid2D2.Value.Y == 0)
			{
				int num = grid2D.X - grid2D3.X;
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
			else if (grid2D2.Value.X == 0)
			{
				int num2 = grid2D.Y - grid2D3.Y;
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
			_1.set_Item(i, value);
		}
	}

	private void ShowBattleAttackHelpLine(List<BattleGridInfo4Select> _1, ActorSkillBase _1)
	{
		if (_1.Count == 0 || !_1._0024MDA())
		{
			return;
		}
		m_battleLines.Clear();
		foreach (BattleGridInfo4Select item in _1)
		{
			if (item.m_selectable)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item.m_battleGrid._0024DH(), _1: true);
				if (actor != null)
				{
					BattleActorChar battleActorChar = ActionActor.BattleActor._0024WIC(actor.BattleActor, _1: true);
					GetCooperateAttackGrid(battleActorChar, item.m_battleGrid._0024DH(), ref m_battleLines, _1: false);
					BattleActorChar battleActorChar2 = ActionActor.BattleActor._0024WIC(actor.BattleActor, _1: false);
					GetCooperateAttackGrid(battleActorChar2, item.m_battleGrid._0024DH(), ref m_battleLines);
					BattleActorChar battleActorChar3 = ActionActor.BattleActor._0024MI(actor.BattleActor);
					GetDamageAfterOtherCastSkillAttackGrid(battleActorChar3, item.m_battleGrid._0024DH(), ref m_battleLines);
				}
			}
		}
		Singleton<BattleLineHandler>.Instance.ShowBattleLine(m_battleLines);
		m_battleLines.Clear();
	}

	private void ShowBattleAttackHelpLineByTarget(List<BattleGridInfo4Select> _1, ActorSkillBase _1)
	{
		if (_1.Count == 0 || !_1._0024MDA())
		{
			return;
		}
		m_battleLines.Clear();
		foreach (BattleGridInfo4Select item in _1)
		{
			if (item.m_selectable)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item.m_battleGrid._0024DH(), _1: true);
				if (actor != null)
				{
					BattleActorChar battleActorChar = ActionActor.BattleActor._0024wIC(actor.BattleActor);
					GetCooperateAttackGrid(battleActorChar, item.m_battleGrid._0024DH(), ref m_battleLines);
				}
			}
		}
		Singleton<BattleLineHandler>.Instance.ShowBattleLine(m_battleLines);
		m_battleLines.Clear();
	}

	private void GetCooperateAttackGrid(BattleActorChar _1, Grid2D _1, ref List<BattleLineData> _1, bool _1 = true)
	{
		if (_1 == null)
		{
			return;
		}
		CooperateAttackInfo cooperateAttackInfo = _1._0024xIC();
		if (cooperateAttackInfo == null)
		{
			return;
		}
		Singleton<EventManager>.Instance._0024wNb(EventID.PreviewSceneActorCooperateSign, _1._0024AFC(), _1: true);
		if (_1 && cooperateAttackInfo._0024AYA())
		{
			BattleSceneActor helper = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(_1._0024AFC());
			BattleSceneActor hitter = BattleSceneActorManager.Instance.GetSceneActor(_1, ActorType.Actor) as BattleSceneActor;
			if (helper != null && hitter != null && _1.FindIndex((BattleLineData battleLineData) => battleLineData.m_fromId == helper.ActorId && battleLineData.m_toId == hitter.ActorId) == -1)
			{
				BattleLineData item = new BattleLineData
				{
					m_fromId = helper.ActorId,
					m_from = helper.BoneBinder._0024Jub(CharacterSocketType.CharacterSocketType_Head).position,
					m_toId = hitter.ActorId,
					m_to = hitter.BoneBinder._0024Jub(CharacterSocketType.CharacterSocketType_Head).position
				};
				_1.Add(item);
			}
		}
	}

	private void GetDamageAfterOtherCastSkillAttackGrid(BattleActorChar _1, Grid2D _1, ref List<BattleLineData> _1)
	{
		if (_1 != null)
		{
			BattleSceneActor helper = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(_1._0024AFC());
			BattleSceneActor hitter = BattleSceneActorManager.Instance.GetSceneActor(_1, ActorType.Actor) as BattleSceneActor;
			if (helper != null && hitter != null && _1.FindIndex((BattleLineData battleLineData) => battleLineData.m_fromId == helper.ActorId && battleLineData.m_toId == hitter.ActorId) == -1)
			{
				BattleLineData item = new BattleLineData
				{
					m_fromId = helper.ActorId,
					m_from = helper.BoneBinder._0024Jub(CharacterSocketType.CharacterSocketType_Head).position,
					m_toId = hitter.ActorId,
					m_to = hitter.BoneBinder._0024Jub(CharacterSocketType.CharacterSocketType_Head).position
				};
				_1.Add(item);
			}
		}
	}

	private List<BattleGridInfo4Attack> GetSkillFinalRangeRegion(ActorSkillBase _1, Grid2D? _1 = null)
	{
		if (!_1.HasValue)
		{
			_1 = SkillTarget;
		}
		BattleGrid battleGrid = (_1._0024vub() ? ActionActor._0024pTb() : Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1.Value));
		BattleGrid battleGrid2 = (SecondTargetGrid.HasValue ? Singleton<BattleManager>.Instance.mainBattle._0024YwA(SecondTargetGrid.Value) : null);
		List<BattleGridInfo4Attack> list = _1._0024HSC(battleGrid, _1: false, _1: false, battleGrid2);
		foreach (MirrorSkillPreviewPart mirrorSkillPreviewPart in GetMirrorSkillPreviewParts(_1, _1.Value))
		{
			foreach (BattleGridInfo4Attack mirrorGrid in mirrorSkillPreviewPart.AttackGrids)
			{
				int num = list.FindIndex((BattleGridInfo4Attack battleGridInfo4Attack) => Grid2D._0024bfb(battleGridInfo4Attack.m_battleGrid._0024DH(), mirrorGrid.m_battleGrid._0024DH()));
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

	private List<MirrorSkillPreviewPart> GetMirrorSkillPreviewParts(ActorSkillBase _1, Grid2D _1)
	{
		List<MirrorSkillPreviewPart> list = new List<MirrorSkillPreviewPart>();
		if (ActionActor == null || ActionActor.BattleActor == null || _1 == null)
		{
			return list;
		}
		Grid2D grid2D = (_1._0024vub() ? ActionActor.RawLocation : _1);
		MirrorSkillCastContext mirrorSkillCastContext = ActorBufMirrorSkill._0024CP(ActionActor.BattleActor, _1._0024XsC(), grid2D, TargetGrid, null);
		if (mirrorSkillCastContext == null)
		{
			return list;
		}
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)ActionActor.BattleActor)._0024qsC();
		foreach (int relationActorId in mirrorSkillCastContext.RelationActorIds)
		{
			BattleActorChar battleActorChar = battleActorEnv._0024Tdd(relationActorId) as BattleActorChar;
			if (ActorBufMirrorSkill._0024dP(battleActorChar, mirrorSkillCastContext, out var _2, out var _3, out var _4, out var _))
			{
				List<BattleGridInfo4Attack> list2 = _2._0024HSC(_3, _1: false, _1: false, _4);
				list.Add(new MirrorSkillPreviewPart(battleActorChar, _2, _3, _4, list2));
			}
		}
		return list;
	}

	private List<BattleGrid> GetCooperateRangeRegion(BattleActorInfo _1, List<BattleGridInfo4Move> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (_1.ActorId == item.ActorId || !_1._0024stb(item))
			{
				continue;
			}
			CooperateAttackInfo cooperateAttackInfo = item._0024KTb();
			if (cooperateAttackInfo == null || !cooperateAttackInfo._0024aYA())
			{
				continue;
			}
			List<BattleGrid> list2 = cooperateAttackInfo._0024YyA().ToList();
			bool flag = false;
			foreach (BattleGridInfo4Move item2 in _1)
			{
				if (flag)
				{
					break;
				}
				foreach (BattleGrid item3 in list2)
				{
					if (item2.m_stayable && Grid2D._0024bfb(item2.m_battleGrid._0024DH(), item3._0024DH()))
					{
						Singleton<EventManager>.Instance._0024wNb(EventID.PreviewSceneActorCooperateSign, item.ActorId, _1: true);
						flag = true;
						break;
					}
				}
			}
			list.AddRange(list2);
		}
		return list;
	}

	private List<BattleGridInfo4Move> AdjustMoveAble(List<BattleGridInfo4Move> _1, BattleActorInfo _1)
	{
		List<BattleGridInfo4Move> list = new List<BattleGridInfo4Move>();
		for (int i = 0; i < _1.Count; i++)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1.get_Item(i).m_battleGrid._0024DH(), _1: true);
			if (_1._0024Stb(_1.get_Item(i).m_battleGrid) && (actor == null || (_1._0024stb(actor) && !actor._0024aTb()) || (actor._0024aTb() && _1 == actor)))
			{
				list.Add(new BattleGridInfo4Move
				{
					m_battleGrid = _1.get_Item(i).m_battleGrid,
					m_stayable = true
				});
			}
			else
			{
				list.Add(new BattleGridInfo4Move
				{
					m_battleGrid = _1.get_Item(i).m_battleGrid,
					m_stayable = false
				});
			}
		}
		return list;
	}

	private void ShowMovePathRegion()
	{
		List<BattleGrid> list = ActionActor._0024LTb(ActionActor.RawLocation);
		Singleton<BattleSceneGridManager>.Instance.ShowGuidePath(list);
	}

	public bool IsForceActorActive(List<BattleActorInfo> _1)
	{
		bool result = false;
		int num = BattleStaticVar.activeTeam._0024GHA();
		foreach (BattleActorInfo item in _1)
		{
			if (num == item.TeamId && item.BattleActor._0024MjC())
			{
				result = true;
				break;
			}
		}
		return result;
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
			BattleStaticVar.mainBattle._0024eUC(BattleStaticVar.ActiveTeamControllerId)._0024cHC(m_temporarySkillId.Value);
			m_temporarySkillId = null;
		}
	}

	public void StartCastRefinerSkill()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = BattleCardGameHelper.GetPlayerRefiner();
		if (playerRefiner == null || !playerRefiner._0024DHA())
		{
			InternalStartCastRefinerSkill();
			return;
		}
		SetCommonButtonState(BattleUILayoutEnum.CastSkill);
		List<int> list = playerRefiner._0024EHA();
		BattleFirstHandUITask.StartTask(InternalStartCastRefinerSkill, BattleFirstHandUITask.SelectType.CardSelect, list);
	}

	private void InternalStartCastRefinerSkill(int _1 = 0)
	{
		int _2;
		if (_1 == -1)
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (!GameStaticVar.playerContext.ManualActionCtxMakeCastMonsterRefinerSpell(BattleStaticVar.hostTeamControllerId, TargetGrid, Grid2D.Null, _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			BattleCardGameHelper.SetSkipNextActorActiveProcess(_1: true);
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
		Singleton<EventManager>.Instance._0024VNb(EventID.SouShenBattlePlayerStartPlayCard, souShenCardTargetData);
	}

	public void SwitchUIStateBetweenShouShenHandCardAndActorDetail(BattleActorInfo _1)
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
		ShowMoveRangeRegion(_1, _1: true);
		UpdateActorActionStateEfx2Scene();
		ActionActor = _1;
		SetCommonButtonState(BattleUILayoutEnum.SouShenBasicBasicCommon);
		ActionActor = null;
		BattleModeType = BattleModeType.SelectNormalActor;
		Singleton<EventManager>.Instance._0024VNb(EventID.Battle_BattleModeTypeChange, BattleModeType);
	}

	public void SetUIState2SelectRefinerSkillTarget()
	{
		HideAllGridAndGridEffect();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		SkillTarget = Grid2D.Null;
		TargetGrid = Grid2D.Null;
		if (!BattleStaticVar.mainBattle._0024vYC(BattleStaticVar.hostTeamControllerId, out var _, out var _2))
		{
			SetUiState2RefinerSkillTargetConfirm(Grid2D.Null, _1: false);
			return;
		}
		BattleModeType = BattleModeType.SelectRefinerSkillTarget;
		SetCommonButtonState(BattleUILayoutEnum.Actor_SelectSkillTargetBtn);
		List<GridDecalData> list = new List<GridDecalData>();
		foreach (Grid2D item in _2)
		{
			list.Add(new GridDecalData
			{
				m_grid2D = item,
				m_gridDecalType = BattleGridDecalType.Skill
			});
		}
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(list);
	}

	public void SetUiState2RefinerSkillTargetConfirm(Grid2D _1, bool _1)
	{
		TargetGrid = _1;
		HideAllGridAndGridEffect();
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		BattleModeType = BattleModeType.RefinerSkillTargetConfirm;
		if (_1 && Grid2D._0024bfb(_1, Grid2D.Null))
		{
			SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			return;
		}
		ActorSkillBase actorSkillBase = BattleStaticVar.mainBattle._0024eUC(BattleStaticVar.ActiveTeamControllerId)._0024dHA();
		if (actorSkillBase != null)
		{
			HandleRefinerConfirmForNormalSkill(BattleStaticVar.ActiveTeamControllerId, actorSkillBase);
		}
		else
		{
			HandleRefinerSkillForNotNormalSkill();
		}
	}

	private void HandleRefinerConfirmForNormalSkill(ControllerId _1, ActorSkillBase _1)
	{
		HandleCardConfirmForNormalSkill(_1, _1, TargetGrid);
	}

	private void HandleRefinerSkillForNotNormalSkill()
	{
		List<GridDecalData> souShenCardSkillTargetDecal = BattleCardGameHelper.GetSouShenCardSkillTargetDecal(BattleStaticVar.ActiveTeamControllerId, TargetGrid, Grid2D.Null);
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(souShenCardSkillTargetDecal);
	}

	public void SetUIState2SelectSouShenCardTarget(ControllerId _1, int _1, Grid2D _1)
	{
		HideAllGridAndGridEffect();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		if (BattleCardGameHelper.IsSingleTargetCard(_1, _1))
		{
			SetUIState2SouShenCardTargetConfirm(_1, _1, _1, _1: true);
			return;
		}
		SouShenCardTargetData = new SouShenCardTargetData
		{
			CardInstanceId = _1,
			FirstTarget = _1
		};
		List<GridDecalData> dragCardGridDecal = BattleCardGameHelper.GetDragCardGridDecal(_1, _1, SouShenCardTargetData.FirstTarget, Grid2D.Null);
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal);
		BattleCardGameHelper.ShowSpellCardTargetGridEffectForSecondTarget(_1, _1, _1);
		SetCommonButtonState(BattleUILayoutEnum.Actor_SelectSkillTargetBtn);
		BattleModeType = BattleModeType.SelectSouShenCardTarget;
	}

	public void SetUIState2SouShenCardTargetConfirm(ControllerId _1, Grid2D _1, int _1, bool _1)
	{
		HideAllGridAndGridEffect();
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		BattleModeType = BattleModeType.SouShenCardTargetConfirm;
		if (Grid2D._0024bfb(_1, Grid2D.Null))
		{
			Debug.LogError("clickGrid== Grid2D.Null");
			return;
		}
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024bVC(_1, _1);
		if (SouShenCardTargetData == null)
		{
			SouShenCardTargetData = new SouShenCardTargetData
			{
				CardInstanceId = _1
			};
		}
		if (_1)
		{
			SouShenCardTargetData.FirstTarget = _1;
		}
		else
		{
			SouShenCardTargetData.SecondTarget = _1;
		}
		if (BattleCardGameHelper.TryGetSpellCardNormalSkillObj(_1, battleSouShenCard._0024rLA(), out var _2))
		{
			HandleCardConfirmForNormalSkill(_1, _2, SouShenCardTargetData.FirstTarget);
		}
		else
		{
			HandleCardConfirmForNotNormalSkill(_1);
		}
	}

	public void SetUI2NoneTargetNormalSkillSpellCardConfirm(ControllerId _1, int _1)
	{
		HideAllGridAndGridEffect();
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictGridEffect(_1: false);
		SetCommonButtonState(BattleUILayoutEnum.Actor_CastSkillConfirmBtn);
		BattleModeType = BattleModeType.SouShenCardTargetConfirm;
		if (SouShenCardTargetData == null)
		{
			SouShenCardTargetData = new SouShenCardTargetData();
		}
		SouShenCardTargetData.CardInstanceId = _1;
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024bVC(_1, _1);
		if (BattleCardGameHelper.TryGetSpellCardNormalSkillObj(_1, battleSouShenCard._0024rLA(), out var _2))
		{
			HandleCardConfirmForNormalSkill(_1, _2, Grid2D.Null);
		}
		else
		{
			Debug.LogError($"无法获取法术卡战棋技能对象 controllerId:{_1} cardInstanceId:{_1}");
		}
	}

	private void HandleCardConfirmForNormalSkill(ControllerId _1, ActorSkillBase _1, Grid2D _1)
	{
		SkillTarget = _1;
		CastSkillInfo = _1;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024eUC(_1);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(battleActorSouShenMonsterRefiner._0024AFC());
		ActionActor = actor;
		ShowSkillFinalRangeRegion(CastSkillInfo);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(CastSkillInfo._0024XsC());
		SetMaterialOfActorOnGrid(configDataSkillInfo.SkillEffectType);
		PreviewSceneActorBloodChange(configDataSkillInfo.SkillEffectType, ActionActor, SkillTarget);
		if (Grid2D._0024Bfb(SkillTarget, Grid2D.Null))
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(SkillTarget, false);
		}
	}

	private void HandleCardConfirmForNotNormalSkill(ControllerId _1)
	{
		List<GridDecalData> souShenCardSkillTargetDecal = BattleCardGameHelper.GetSouShenCardSkillTargetDecal(_1, SouShenCardTargetData.FirstTarget, SouShenCardTargetData.SecondTarget);
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(souShenCardSkillTargetDecal);
	}

	private void PreviewCardEffectDamage(ControllerId _1, int _1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return;
		}
		foreach (int cardEffect in configDataSouShenSpellCardInfo.CardEffects)
		{
			int num = SouShenHelper._0024YLb(cardEffect);
			if (num > 0)
			{
				battleActorSouShenMonsterRefiner._0024BHC(num);
				battleActorSouShenMonsterRefiner._0024cHC(num);
			}
		}
		battleActorSouShenMonsterRefiner._0024dHA();
	}

	private void PreviewSouShenSpellCardDamage(ControllerId _1, int _1)
	{
	}

	private void PreviewSouShenRefinerSkillDamage(ControllerId _1)
	{
	}
}
