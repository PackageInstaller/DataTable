using System;
using Azur.Gameplay.Units.World;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntitySetLookAt : TaskEntityBase
{
	private enum ESelectType
	{
		Position,
		WorldmapNpcId,
		TaskCreateNpcId
	}

	private bool m_WaitingForCamera;

	private Vector3 m_LookAtForward;

	private Action<NewCameraTacticsBase, ECameraSwitchState> m_CameraSwitchCallback;

	public override void Execute()
	{
		CancelCameraWait();
		base.Execute();
		base.RegisterLinstener(TryToExecute);
	}

	public override void Delete()
	{
		CancelCameraWait();
		WorldAdapter.UnRegisterCallBack(m_taskId, m_nodeId, index);
	}

	protected override void TryToExecute()
	{
		if (m_WaitingForCamera)
		{
			return;
		}
		bool flag = false;
		Vector3 lookAtPos = Vector3.zero;
		TaskSetLookAtData contentData = GetContentData<TaskSetLookAtData>();
		if (contentData == null)
		{
			StepOver();
			return;
		}
		if (contentData.selectType == 0)
		{
			lookAtPos = contentData.selectPosition;
			flag = true;
		}
		else if (contentData.selectType == 1)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(checked((int)contentData.selectNpcId));
			if (worldMapUnit != null)
			{
				lookAtPos = worldMapUnit.GetCurrentPos();
				flag = true;
			}
		}
		else if (contentData.selectType == 2 && AzurWorld.TaskMgr.GetTaskCreateNpc(m_taskId, contentData.selectNpcId) is TaskNpcObject taskNpcObject)
		{
			lookAtPos = taskNpcObject.npcPos;
			flag = true;
		}
		if (!flag || !TaskHelper.TrySetPlayerLookAtDirection(lookAtPos, contentData.playTurnAnimation, out m_LookAtForward))
		{
			StepOver();
			return;
		}
		if (TryApplyCamera(CameraManager.GetTactics(), contentData))
		{
			StepOver();
			return;
		}
		if (m_CameraSwitchCallback == null)
		{
			m_CameraSwitchCallback = OnCameraSwitched;
		}
		m_WaitingForCamera = true;
		CameraManager.cameraSwicthStateHandler.Add(m_CameraSwitchCallback);
	}

	private bool TryApplyCamera(NewCameraTacticsBase tactics, TaskSetLookAtData data)
	{
		return TaskHelper.TrySetPlayerLookAtCamera(tactics, m_LookAtForward, data.cameraMove, data.animTime, data.finalAngle, data.cameraCurveData);
	}

	private void OnCameraSwitched(NewCameraTacticsBase tactics, ECameraSwitchState state)
	{
		if (m_WaitingForCamera && state == ECameraSwitchState.SwitchEnter)
		{
			TaskSetLookAtData contentData = GetContentData<TaskSetLookAtData>();
			if (contentData == null || AzurWorld.TaskMgr.IsFullReconnectPending)
			{
				CancelCameraWait();
			}
			else if (TryApplyCamera(tactics, contentData))
			{
				CancelCameraWait();
				StepOver();
			}
		}
	}

	private void CancelCameraWait()
	{
		if (m_WaitingForCamera)
		{
			m_WaitingForCamera = false;
			CameraManager.cameraSwicthStateHandler.Remove(m_CameraSwitchCallback);
		}
	}
}
