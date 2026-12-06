using UnityEngine;

namespace GameLogic.UI;

public class ChapterTouchSwitch : UserTouchSensor
{
	public UICtrl_chapterChooseList uiCtrl_chapterList;

	private void Start()
	{
		RegisterSwipeAction((float x) =>
		{
			if (x > 0f)
			{
				uiCtrl_chapterList.MovePre();
			}
			else if (x < 0f)
			{
				uiCtrl_chapterList.MoveNext();
			}
			swipping = false;
		}, null);
		RegisterDragAction((Vector2 x) =>
		{
			uiCtrl_chapterList.UpdatePosition(x);
		});
		RegisterClickAction(() =>
		{
			uiCtrl_chapterList.EnterChapter();
		});
		RegisterReleaseAction(() =>
		{
			if (!swipping)
			{
				uiCtrl_chapterList.AutoMediate();
			}
		});
	}
}
