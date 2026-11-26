using System;
using System.Collections.Generic;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI.BlackMask;

namespace Azur.Gameplay.Task;

public class TaskEntityNarration : TaskEntityBase
{
	private int m_executeSession;

	private TaskNarrationData m_DialogData => GetContentData<TaskNarrationData>();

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
		int executeSession = ++m_executeSession;
		Action onDialogEnd = () =>
		{
			OnDialogEnd(executeSession);
		};
		Action<bool> action = (bool success) =>
		{
			onDialogEnd();
		};
		bool flag = !m_DialogData.noBlock;
		switch ((EDialogType)m_DialogData.dialogType)
		{
		case EDialogType.BlackDialog:
			ShowDialog(DialogUIStyle.kBlackScreen, flag, onDialogEnd);
			break;
		case EDialogType.NarrationDialog:
			ShowDialog(DialogUIStyle.textSubtitle, flag, onDialogEnd);
			break;
		case EDialogType.LoadingN:
			AzurWorld.actWaitMgr.ShowDialogType((EDialogType)m_DialogData.dialogType);
			break;
		case EDialogType.LoadingB:
			ShowLoadingMask(ELoadingMaskMode.BlackShow, isWhite: false, flag, action);
			return;
		case EDialogType.LoadingW:
			ShowLoadingMask(ELoadingMaskMode.WhiteShow, isWhite: true, flag, action);
			return;
		case EDialogType.LoadingClose:
			if (!GameFlow.inLoading)
			{
				BlackMaskManager instance = BlackMaskManager.Instance;
				bool isContinuous = m_DialogData.isContinuous;
				Action<bool> onClosed = action;
				instance.Close(EBlackMaskSource.Transfer, "LoadingClose", null, onClosed, isContinuous);
				return;
			}
			break;
		default:
			ShowDialog(DialogUIStyle.kBlackScreen, flag, onDialogEnd);
			break;
		}
		if (!flag)
		{
			onDialogEnd?.Invoke();
		}
	}

	private void ShowLoadingMask(ELoadingMaskMode mode, bool isWhite, bool waitEnd, Action<bool> onLoadingMaskEnd)
	{
		BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreateLoadingMask(mode, isWhite, m_DialogData.fadeInTime, 0f, m_DialogData.fadeOutTime, m_DialogData.isContinuous, waitEnd ? null : onLoadingMaskEnd);
		if (waitEnd)
		{
			blackMaskRequest.OnClosed = onLoadingMaskEnd;
		}
		BlackMaskManager.Instance.Play(blackMaskRequest);
	}

	public override void Delete()
	{
		base.Delete();
		m_executeSession++;
	}

	public override void Complate()
	{
		base.Complate();
	}

	private void ShowDialog(DialogUIStyle dialogType, bool waitEnd, Action closeAction)
	{
		TaskNarrationData dialogData = m_DialogData;
		bool flag = dialogType == DialogUIStyle.textSubtitle;
		PageStoryCommonTextData pageStoryCommonTextData = ToPageStoryCommonTextData(dialogData, flag);
		if (pageStoryCommonTextData != null)
		{
			pageStoryCommonTextData.showType = (int)dialogType;
			if (waitEnd)
			{
				pageStoryCommonTextData.onClosed = closeAction;
			}
			if (flag)
			{
				pageStoryCommonTextData.enableInput = !IsDisableInteract(dialogData);
			}
			AzurWorld.StoryMgr.pageCommon.ShowDialog(pageStoryCommonTextData);
		}
		else if (waitEnd)
		{
			closeAction?.Invoke();
		}
	}

	private void OnDialogEnd(int executeSession)
	{
		if (executeSession == m_executeSession && GetState() && !IsComplate() && !IsStepOver())
		{
			StepOver();
			Complate();
		}
	}

	private static bool IsDisableInteract(TaskNarrationData dialogData)
	{
		return TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetData(dialogData.narrationId).disableInteract != 0;
	}

	private static PageStoryCommonTextData ToPageStoryCommonTextData(TaskNarrationData dialogData, bool isNarration)
	{
		TDWordsNarration data = TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetData(dialogData.narrationId);
		if (data.id <= 0)
		{
			MJLog.LogError(ZString.Format("[TaskExec][Action][Narration] Narration table has no id {0}", dialogData.narrationId));
			return null;
		}
		return new PageStoryCommonTextData
		{
			fadeInTime = data.fadeInTime,
			fadeOutTime = data.fadeOutTime,
			clickNext = (!isNarration && data.canClick != 0),
			writerInterval = data.writerInterval,
			showSkip = (data.canSkip != 0),
			messages = GetMessages(data, isNarration)
		};
	}

	private static List<PageStoryCommonTextDataMessage> GetMessages(TDWordsNarration tableData, bool isNarration)
	{
		List<PageStoryCommonTextDataMessage> list = new List<PageStoryCommonTextDataMessage>();
		string text = tableData.content?.value;
		if (text == null)
		{
			return list;
		}
		if (isNarration)
		{
			string[] array = text.Split('|');
			if (array.Length > 1)
			{
				string[] array2 = array;
				foreach (string content in array2)
				{
					PageStoryCommonTextDataMessage item = new PageStoryCommonTextDataMessage
					{
						speaker = "",
						duration = tableData.duration,
						content = content
					};
					list.Add(item);
				}
			}
			else
			{
				PageStoryCommonTextDataMessage item2 = new PageStoryCommonTextDataMessage
				{
					speaker = "",
					duration = tableData.duration,
					content = text
				};
				list.Add(item2);
			}
		}
		else
		{
			text = text.Replace('|', '\n');
			PageStoryCommonTextDataMessage item3 = new PageStoryCommonTextDataMessage
			{
				speaker = "",
				duration = tableData.duration,
				content = text
			};
			list.Add(item3);
		}
		return list;
	}
}
