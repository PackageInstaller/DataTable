using Lens.Gameplay.UI.BlackMask;

namespace Azur.Gameplay.Task;

public class TaskEntityBlack : TaskEntityBase
{
	private int m_executeSession;

	private TaskBlackData blackData => GetContentData<TaskBlackData>();

	public override void Execute()
	{
		int executeSession = ++m_executeSession;
		base.Execute();
		EDialogType dialogType = (EDialogType)blackData.dialogType;
		if (dialogType != EDialogType.BlackDialog && dialogType == EDialogType.BlackScreenClose)
		{
			BlackMaskManager.Instance.Close(EBlackMaskSource.TaskBlack, "BlackScreenClose", (!blackData.isContinuous && blackData.fadeOutTime > 0f) ? new float?(blackData.fadeOutTime) : ((float?)null), (bool success) =>
			{
				OnCloseCallback(executeSession);
			}, blackData.isContinuous);
			return;
		}
		BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreateTaskBlack(blackData.isWhite, blackData.fadeInTime, blackData.fadeOutTime, 0f, blackData.isContinuous, blackData.fadeInTime <= 0f, autoClose: false, blackData.closeKiboLoading, (bool success) =>
		{
			OnCloseCallback(executeSession);
		});
		blackMaskRequest.TimeoutSeconds = blackMaskRequest.Timing.FadeInSeconds + blackData.duringTime;
		BlackMaskManager.Instance.Play(blackMaskRequest);
	}

	public void OnCloseCallback(int executeSession)
	{
		if (executeSession == m_executeSession && GetState() && !IsComplate() && !IsStepOver())
		{
			StepOver();
			Complate();
		}
	}

	public override void Delete()
	{
		m_executeSession++;
		base.Delete();
	}
}
