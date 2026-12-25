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

	private ProcessClip HandleMoveList(List<ActionProcess> p1)
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		ActionProcess process = p1.get_Item(0);
		int num = process.m_owner._0024wgC();
		BattleSceneActor sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num) as BattleSceneActor;
		if (sceneActor != null)
		{
			if (!m_isInSceneAction && sceneActor.BattleActorInfo._0024Eub())
			{
				CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
				cameraFocusPosProcessClip.lookAtTrans = sceneActor.transform;
				sequenceProcessClip.Add(cameraFocusPosProcessClip);
				sequenceProcessClip.Add(DelayProcessClip.Create(BattlePipelineTimeSetting.Instance.m_focuPlayerWaitTime, p2: true));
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
			bool flag = sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo.BattleActor != null && sceneActor.BattleActorInfo._0024mub(FightLogicFlag.FightLogicFlag_MoveRapid);
			if (flag)
			{
				ActorMoveStartProcessClip actorMoveStartProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorMoveStartProcessClip>();
				actorMoveStartProcessClip.actorId = num;
				sequenceProcessClip.Add(actorMoveStartProcessClip);
			}
			bool needMove = false;
			for (int i = 0; i < p1.Count; i++)
			{
				process = p1.get_Item(i);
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
					sceneActor.SetAnimatorParam("Move", p2: false);
				}
				Singleton<EventManager>.Instance._0024BOb(EventID.CombatFlow_OnMoveSectionEnd, process.m_owner._0024wgC());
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

	private ProcessClip GetMoveClip(ActionProcessMove p1, SceneActorBase p2, bool p3, out bool p4)
	{
		p4 = false;
		int actorId = p1.m_owner._0024wgC();
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		bool flag = true;
		for (int i = 0; i < p1.m_path.Count; i++)
		{
			Grid2D grid2D = p1.m_path.get_Item(i)._0024DH();
			Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(grid2D);
			int p5 = i;
			if (!FindNextDestination(p1, p2.BattleActorInfo, ref p5, out var p6, out var p7))
			{
				continue;
			}
			Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p6);
			if (p7)
			{
				flag = true;
				sequenceProcessClip.Add(GetMoveClip(p2, p1.m_moveType > 0, p3));
				if (CanShowPath(p2))
				{
					List<BattleGrid> gridList = p2.BattleActorInfo._0024tub(p6);
					ShowGuidePathProcessClip showGuidePathProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ShowGuidePathProcessClip>();
					showGuidePathProcessClip.gridList = gridList;
					sequenceProcessClip.Add(showGuidePathProcessClip);
				}
				ActorQingGongMoveProcessClip actorQingGongMoveProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorQingGongMoveProcessClip>();
				actorQingGongMoveProcessClip.actorId = actorId;
				actorQingGongMoveProcessClip.destPos = posFollowGrid2D;
				actorQingGongMoveProcessClip.isLarge = Grid2D._0024gFb(grid2D, p6) > 3;
				actorQingGongMoveProcessClip.isRapid = p3;
				sequenceProcessClip.Add(actorQingGongMoveProcessClip);
				ActorSetRawLocationProcessClip actorSetRawLocationProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorSetRawLocationProcessClip>();
				actorSetRawLocationProcessClip.actorId = actorId;
				actorSetRawLocationProcessClip.grid = p6;
				sequenceProcessClip.Add(actorSetRawLocationProcessClip);
			}
			else
			{
				flag = false;
				m_wayPointList.Add(grid2D);
			}
			i = p5 - 1;
			p4 = true;
		}
		if (!flag)
		{
			m_wayPointList.Add(p1.m_path.get_Item(p1.m_path.Count - 1)._0024DH());
		}
		sequenceProcessClip.Add(GetMoveClip(p2, p1.m_moveType > 0, p3));
		return sequenceProcessClip;
	}

	private ProcessClip GetMoveClip(SceneActorBase p1, bool p2, bool p3)
	{
		if (m_wayPointList.Count == 0)
		{
			return null;
		}
		ActorMoveProcessClipNew actorMoveProcessClipNew = Singleton<ClassPoolManager>.Instance.Fetch<ActorMoveProcessClipNew>();
		actorMoveProcessClipNew.actorId = p1.ActorId;
		actorMoveProcessClipNew.waypointList.AddRange(m_wayPointList);
		if (CanShowPath(p1))
		{
			for (int i = 1; i < m_wayPointList.Count; i++)
			{
				List<BattleGrid> item = p1.BattleActorInfo._0024tub(m_wayPointList.get_Item(i));
				actorMoveProcessClipNew.showPathList.Add(item);
			}
		}
		m_wayPointList.Clear();
		actorMoveProcessClipNew.isWalk = p2;
		actorMoveProcessClipNew.isRapid = p3;
		return actorMoveProcessClipNew;
	}

	private bool CanShowPath(SceneActorBase p1)
	{
		if (ControllerUtility.HasControllerPermission(p1) && !p1.BattleActorInfo._0024Eub() && !BattleLocalManager.Instance.IsReplaying && !m_isInSceneAction)
		{
			return true;
		}
		return false;
	}

	private bool FindNextDestination(ActionProcessMove p1, BattleActorInfo p2, ref int p3, out Grid2D p4, out bool p5)
	{
		p5 = false;
		for (int i = p3 + 1; i < p1.m_path.Count; i++)
		{
			Grid2D grid2D = p1.m_path.get_Item(i)._0024DH();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(grid2D, p2: true);
			bool flag = actor == null || p2._0024ZTb(actor);
			BattleGrid p6 = Singleton<BattleManager>.Instance.curBattle._0024SWA(grid2D);
			if (p2.BattleActor._0024Ri() && !p2._0024aub(p6))
			{
				p5 = true;
				continue;
			}
			if (p2.MoveType == MoveType.MoveType_QingKuang && (!flag || !p2._0024aub(p6)))
			{
				p5 = true;
				continue;
			}
			p3 = i;
			p4 = grid2D;
			return true;
		}
		p4 = default;
		return false;
	}

	public bool IsCanPass(BattleActorInfo p1, BattleGrid p2)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)p2._0024cH());
		if (p1.MoveType == MoveType.MoveType_Fly)
		{
			if ((configDataBattleGridTypeInfo.GridStayFlags & 2) != 0)
			{
				return true;
			}
		}
		else if ((p1.MoveType == MoveType.MoveType_Walk || p1.MoveType == MoveType.MoveType_QingKuang || p1.MoveType == MoveType.MoveType_Jump) && (configDataBattleGridTypeInfo.GridStayFlags & 1) != 0)
		{
			return true;
		}
		return false;
	}
}
