using System;
using Azur.Gameplay.Flows;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityBlackDialog : TaskEntityBase
{
	public TaskBlackDialogData m_dialogData => GetContentData<TaskBlackDialogData>();

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		switch ((EDialogType)m_dialogData.dialogType)
		{
		case EDialogType.BlackDialog:
			AzurWorld.actWaitMgr.ShowPageMask(m_dialogData.isWhite);
			break;
		case EDialogType.BlackScreenClose:
			AzurWorld.actWaitMgr.ClosePageMaskUI();
			break;
		case EDialogType.NarrationDialog:
			ShowDialog(4);
			break;
		case EDialogType.LoadingN:
		case EDialogType.LoadingB:
		case EDialogType.LoadingW:
			AzurWorld.actWaitMgr.ShowDialogType((EDialogType)m_dialogData.dialogType);
			break;
		case EDialogType.LoadingClose:
			if (!GameFlow.inLoading)
			{
				AzurWorld.actWaitMgr.ShowDialogType((EDialogType)m_dialogData.dialogType);
			}
			break;
		default:
			ShowDialog(1);
			break;
		}
		StepOver();
		Complate();
	}

	private void ShowDialog(int type)
	{
		PageStoryCommonTextData pageStoryCommonTextData = new PageStoryCommonTextData();
		pageStoryCommonTextData.fadeInTime = m_dialogData.fadeInTime;
		pageStoryCommonTextData.fadeOutTime = m_dialogData.fadeOutTime;
		pageStoryCommonTextData.showType = type;
		pageStoryCommonTextData.showSkip = m_dialogData.isSkip;
		pageStoryCommonTextData.clickNext = m_dialogData.isClick;
		pageStoryCommonTextData.writerInterval = m_dialogData.writerInterval;
		if (m_dialogData.dialogData != null)
		{
			for (int i = 0; i < m_dialogData.dialogData.Count; i++)
			{
				BlackDialogInfo blackDialogInfo = m_dialogData.dialogData.get_Item(i);
				pageStoryCommonTextData.messages.Add(new PageStoryCommonTextDataMessage
				{
					speaker = blackDialogInfo.speaker,
					content = blackDialogInfo.content,
					duration = blackDialogInfo.duration
				});
			}
		}
		AzurWorld.StoryMgr.pageCommon.ShowDialog(pageStoryCommonTextData);
	}

	public override void Complate()
	{
		base.Complate();
	}
}
