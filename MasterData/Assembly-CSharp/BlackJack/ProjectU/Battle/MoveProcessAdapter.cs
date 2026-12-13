using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class MoveProcessAdapter : BlockProcessAdapter
{
	private bool m_isInSceneAction;

	private List<Grid2D> m_wayPointList = new List<Grid2D>();

	public override void OnRelease()
	{
		base.OnRelease();
		m_wayPointList.Clear();
	}

	protected override void OnPrepareGetClip()
	{
		m_isInSceneAction = HasParentOf(ProcessType.ProcessType_SceneActionBegin);
	}

	protected override void OnInit()
	{
		base.OnInit();
	}

	protected override ProcessClip OnGetClip()
	{
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		for (int i = 0; i < m_processList.Count; i++)
		{
			ActionProcess actionProcess = m_processList.get_Item(i);
			if (actionProcess.m_trigerByProcessId == 0)
			{
				do
				{
					BlockProcessAdapter.m_tempProcessList.Add(actionProcess);
					actionProcess = GetProcessByTrigerByProcessId(m_processList, actionProcess.m_id);
				}
				while (actionProcess != null);
				parallelProcessClip.Add(HandleMoveList(BlockProcessAdapter.m_tempProcessList));
				BlockProcessAdapter.m_tempProcessList.Clear();
			}
		}
		return parallelProcessClip;
	}

	private ProcessClip HandleMoveList(List<ActionProcess> _1)
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		ActionProcess process = _1.get_Item(0);
		int num = process.m_owner._0024AFC();
		BattleSceneActor sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num) as BattleSceneActor;
		if (sceneActor != null)
		{
			if (!m_isInSceneAction && sceneActor.BattleActorInfo._0024xtb())
			{
				CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
				cameraFocusPosProcessClip.lookAtTrans = sceneActor.transform;
				sequenceProcessClip.Add(cameraFocusPosProcessClip);
				sequenceProcessClip.Add(DelayProcessClip.Create(BattlePipelineTimeSetting.Instance.m_focuPlayerWaitTime, _1: true));
			}
			NotifyMoveSectionChangeProcessClip notifyMoveSectionChangeProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<NotifyMoveSectionChangeProcessClip>();
			notifyMoveSectionChangeProcessClip.actorId = num;
			notifyMoveSectionChangeProcessClip.isBegin = true;
			sequenceProcessClip.Add(notifyMoveSectionChangeProcessClip);
			if (!m_isInSceneAction && sceneActor.BattleActorInfo.IsVisible)
			{
				CameraSetFollowActorProcessClip cameraSetFollowActorProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraSetFollowActorProcessClip>();
				cameraSetFollowActorProcessClip.transform = sceneActor.transform;
				cameraSetFollowActorProcessClip.mode = (ControllerUtility.HasControllerPermission(sceneActor) ? CameraFollowMode.RangeProtect : CameraFollowMode.Follow);
				sequenceProcessClip.Add(cameraSetFollowActorProcessClip);
			}
			bool flag = sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo.BattleActor != null && sceneActor.BattleActorInfo._0024ETb(FightLogicFlag.FightLogicFlag_MoveRapid);
			if (flag)
			{
				ActorMoveStartProcessClip actorMoveStartProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorMoveStartProcessClip>();
				actorMoveStartProcessClip.actorId = num;
				sequenceProcessClip.Add(actorMoveStartProcessClip);
			}
			bool needMove = false;
			for (int i = 0; i < _1.Count; i++)
			{
				process = _1.get_Item(i);
				if (process.Type != ProcessType.ProcessType_Move)
				{
					ProcessClip processClip = ActionProcessFactory.CreateProcessClip(process);
					if (processClip != null)
					{
						sequenceProcessClip.Add(processClip);
					}
				}
				else
				{
					ActorSetMoveStateProcessClip actorSetMoveStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorSetMoveStateProcessClip>();
					actorSetMoveStateProcessClip.actorId = num;
					actorSetMoveStateProcessClip.isMoving = true;
					sequenceProcessClip.Add(actorSetMoveStateProcessClip);
					sequenceProcessClip.Add(GetMoveClip(process as ActionProcessMove, sceneActor, flag, out needMove));
				}
			}
			if (flag)
			{
				ActorMoveEndProcessClip actorMoveEndProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorMoveEndProcessClip>();
				actorMoveEndProcessClip.actorId = num;
				sequenceProcessClip.Add(actorMoveEndProcessClip);
			}
			sequenceProcessClip.Add(GetCallbackClip(() =>
			{
				if (needMove)
				{
					sceneActor.SetAnimatorParam("Move", _1: false);
				}
				Singleton<EventManager>.Instance._0024VNb(EventID.CombatFlow_OnMoveSectionEnd, process.m_owner._0024AFC());
				if (m_isInSceneAction)
				{
					sceneActor.SaveActorCurrentDir();
				}
				else
				{
					MonoSingleton<BattleSceneCameraManager>.Instance.SetFollowActor(null);
				}
				sceneActor.IsMoving = false;
				sceneActor.IsCancelMoveAction = false;
			}));
		}
		else
		{
			Debug.LogErrorFormat("BattleSceneActorManager 中不存在角色信息， ID:{0}", num);
		}
		return sequenceProcessClip;
	}

	private ProcessClip GetMoveClip(ActionProcessMove _1, SceneActorBase _1, bool _1, out bool _1)
	{
		_1 = false;
		int actorId = _1.m_owner._0024AFC();
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		bool flag = true;
		for (int i = 0; i < _1.m_path.Count; i++)
		{
			Grid2D grid2D = _1.m_path.get_Item(i)._0024DH();
			Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(grid2D);
			int _2 = i;
			if (!FindNextDestination(_1, _1.BattleActorInfo, ref _2, out var _3, out var _4))
			{
				continue;
			}
			Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_3);
			if (_4)
			{
				flag = true;
				sequenceProcessClip.Add(GetMoveClip(_1, _1.m_moveType > 0, _1));
				if (CanShowPath(_1))
				{
					List<BattleGrid> gridList = _1.BattleActorInfo._0024LTb(_3);
					ShowGuidePathProcessClip showGuidePathProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ShowGuidePathProcessClip>();
					showGuidePathProcessClip.gridList = gridList;
					sequenceProcessClip.Add(showGuidePathProcessClip);
				}
				ActorQingGongMoveProcessClip actorQingGongMoveProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorQingGongMoveProcessClip>();
				actorQingGongMoveProcessClip.actorId = actorId;
				actorQingGongMoveProcessClip.destPos = posFollowGrid2D;
				actorQingGongMoveProcessClip.isLarge = Grid2D._0024afb(grid2D, _3) > 3;
				actorQingGongMoveProcessClip.isRapid = _1;
				sequenceProcessClip.Add(actorQingGongMoveProcessClip);
				ActorSetRawLocationProcessClip actorSetRawLocationProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorSetRawLocationProcessClip>();
				actorSetRawLocationProcessClip.actorId = actorId;
				actorSetRawLocationProcessClip.grid = _3;
				sequenceProcessClip.Add(actorSetRawLocationProcessClip);
			}
			else
			{
				flag = false;
				m_wayPointList.Add(grid2D);
			}
			i = _2 - 1;
			_1 = true;
		}
		if (!flag)
		{
			m_wayPointList.Add(_1.m_path.get_Item(_1.m_path.Count - 1)._0024DH());
		}
		sequenceProcessClip.Add(GetMoveClip(_1, _1.m_moveType > 0, _1));
		return sequenceProcessClip;
	}

	private ProcessClip GetMoveClip(SceneActorBase _1, bool _1, bool _1)
	{
		if (m_wayPointList.Count == 0)
		{
			return null;
		}
		ActorMoveProcessClipNew actorMoveProcessClipNew = Singleton<ClassPoolManager>.Instance.Fetch<ActorMoveProcessClipNew>();
		actorMoveProcessClipNew.actorId = _1.ActorId;
		actorMoveProcessClipNew.waypointList.AddRange(m_wayPointList);
		if (CanShowPath(_1))
		{
			for (int i = 1; i < m_wayPointList.Count; i++)
			{
				List<BattleGrid> item = _1.BattleActorInfo._0024LTb(m_wayPointList.get_Item(i));
				actorMoveProcessClipNew.showPathList.Add(item);
			}
		}
		m_wayPointList.Clear();
		actorMoveProcessClipNew.isWalk = _1;
		actorMoveProcessClipNew.isRapid = _1;
		return actorMoveProcessClipNew;
	}

	private bool CanShowPath(SceneActorBase _1)
	{
		if (ControllerUtility.HasControllerPermission(_1) && !_1.BattleActorInfo._0024xtb() && !BattleLocalManager.Instance.IsReplaying && !m_isInSceneAction)
		{
			return true;
		}
		return false;
	}

	private bool FindNextDestination(ActionProcessMove _1, BattleActorInfo _1, ref int _1, out Grid2D _1, out bool _1)
	{
		_1 = false;
		for (int i = _1 + 1; i < _1.m_path.Count; i++)
		{
			Grid2D grid2D = _1.m_path.get_Item(i)._0024DH();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(grid2D, _1: true);
			bool flag = actor == null || _1._0024stb(actor);
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.curBattle._0024YwA(grid2D);
			if (_1.BattleActor._0024Ri() && !_1._0024Stb(battleGrid))
			{
				_1 = true;
				continue;
			}
			if (_1.MoveType == MoveType.MoveType_QingKuang && (!flag || !_1._0024Stb(battleGrid)))
			{
				_1 = true;
				continue;
			}
			_1 = i;
			_1 = grid2D;
			return true;
		}
		_1 = default;
		return false;
	}

	public bool IsCanPass(BattleActorInfo _1, BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_1._0024cH());
		if (_1.MoveType == MoveType.MoveType_Fly)
		{
			if ((configDataBattleGridTypeInfo.GridStayFlags & 2) != 0)
			{
				return true;
			}
		}
		else if ((_1.MoveType == MoveType.MoveType_Walk || _1.MoveType == MoveType.MoveType_QingKuang || _1.MoveType == MoveType.MoveType_Jump) && (configDataBattleGridTypeInfo.GridStayFlags & 1) != 0)
		{
			return true;
		}
		return false;
	}
}
