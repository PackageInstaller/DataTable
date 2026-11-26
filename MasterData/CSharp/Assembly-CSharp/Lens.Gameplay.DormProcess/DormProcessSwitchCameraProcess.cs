using System;
using Azur.Gameplay.Core;
using Cinemachine;
using Lens.Framework.Managers;

namespace Lens.Gameplay.DormProcess;

public class DormProcessSwitchCameraProcess : DormProcessProcess
{
	private float m_WaitTime;

	private Action m_WaitCallback;

	public override void OnReset()
	{
		base.OnReset();
		m_WaitTime = 0f;
		m_WaitCallback = null;
	}

	protected override void OnStart(VarList args = null)
	{
		state = EDormProcessProcessState.Ready;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_WaitCallback != null && m_WaitTime > 0f)
		{
			m_WaitTime -= deltaTime;
			if (m_WaitTime <= 0f)
			{
				m_WaitTime = 0f;
				m_WaitCallback();
				m_WaitCallback = null;
			}
		}
	}

	public void Revert()
	{
		if (isComplete)
		{
			return;
		}
		if (controller.storyType == EDormProcessType.NpcDialog)
		{
			if (controller.isForceDispose)
			{
				state = EDormProcessProcessState.Complete;
				return;
			}
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.HomeDorm);
			if (tactics != null && tactics.enable)
			{
				float cameraPovH = tactics.GetCameraPovH();
				float cameraPovV = tactics.GetCameraPovV();
				float cameraPOVHorizontal = cameraPovH;
				float cameraPOVVertical = cameraPovV;
				CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom, 1000);
				m_WaitTime = 1.5f;
				m_WaitCallback = OnBlendCompleteWaitEnd;
				CameraManager.DeactivateTactics(ECameraType.HomeDorm);
				CameraManager.GetTactics(ECameraType.NewWorld)?.SetCameraPOVHorizontal(cameraPOVHorizontal);
				CameraManager.GetTactics(ECameraType.NewWorld)?.SetCameraPOVVertical(cameraPOVVertical);
			}
			else
			{
				OnRevertComplete();
			}
		}
		else
		{
			state = EDormProcessProcessState.Complete;
		}
	}

	private void OnRevertComplete()
	{
		state = EDormProcessProcessState.Complete;
	}

	private void OnBlendComplete()
	{
		m_WaitTime = 0.5f;
		m_WaitCallback = OnBlendCompleteWaitEnd;
	}

	private void OnBlendCompleteWaitEnd()
	{
		CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
		OnRevertComplete();
	}
}
