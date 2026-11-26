using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Story;

public class StoryManagerPageCommon
{
	private PageStoryCommonTextData m_CurData;

	private Queue<PageStoryCommonTextData> m_Queue = new Queue<PageStoryCommonTextData>();

	public void OnCreate()
	{
	}

	public void OnDispose()
	{
		m_CurData = null;
		m_Queue.Clear();
	}

	private void ClosePageMask()
	{
		UIManager.Close("pageMask");
	}

	private void CloseDialog()
	{
		if (m_CurData == null)
		{
			return;
		}
		Action onCLosed = m_CurData.onClosed;
		if (m_CurData.fadeOutTime > 0f)
		{
			WorldAdapter.StoryOpenPageMask(new StoryPageMaskParam
			{
				isNewStory = false,
				coverdTime = m_CurData.fadeOutTime,
				fadeOut = true,
				isCompleteClose = false,
				callback = (int reason) =>
				{
					_ClosePageMask();
				}
			});
		}
		else
		{
			_ClosePageMask();
		}
		UIManager.Close<PageStoryCommon>();
		m_CurData = null;
		m_Queue.Clear();
		void _ClosePageMask()
		{
			ClosePageMask();
			if (onCLosed != null)
			{
				onCLosed();
			}
		}
	}

	public void ShowDialog(PageStoryCommonTextData data)
	{
		if (data != null && data.messages != null && data.messages.Count != 0)
		{
			if (m_CurData == null)
			{
				m_CurData = data;
				ShowDialogWithData();
			}
			else
			{
				m_Queue.Enqueue(data);
			}
		}
	}

	private void ShowDialogWithData()
	{
		if (m_CurData == null)
		{
			return;
		}
		if (m_CurData.fadeInTime > 0f)
		{
			WorldAdapter.StoryOpenPageMask(new StoryPageMaskParam
			{
				isNewStory = false,
				coverdTime = m_CurData.fadeInTime,
				fadeIn = true,
				isCompleteClose = false,
				callback = (int reason) =>
				{
					LoadDialogWindow();
				}
			});
		}
		else
		{
			LoadDialogWindow();
		}
	}

	private void LoadDialogWindow()
	{
		if (m_CurData == null)
		{
			ClosePageMask();
		}
		else if (UIManager.GetPage("dialogWindow_Common") == null)
		{
			UIManager.Open<PageStoryCommon>(null, (bool isShow) =>
			{
				SetDialogData();
				ClosePageMask();
			});
		}
		else
		{
			SetDialogData();
			ClosePageMask();
		}
	}

	private void SetDialogData()
	{
		if (m_CurData == null)
		{
			UIManager.Close<PageStoryCommon>();
		}
		else
		{
			(UIManager.GetPage("dialogWindow_Common") as PageStoryCommon).SetTextData(m_CurData, OnCurrentDialogEnd);
		}
	}

	private void OnCurrentDialogEnd()
	{
		if (m_Queue.Count <= 0 || UIManager.GetPage("dialogWindow_Common") == null)
		{
			CloseDialog();
			return;
		}
		m_CurData = m_Queue.Dequeue();
		ShowDialogWithData();
	}
}
