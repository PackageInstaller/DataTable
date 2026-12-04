using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SoulPlotReplay : UIBaseNode
{
	protected class UIB_UIN_SoulPlorReplay
	{
		public ExLoopVerticalScrollRect storyList { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("storyList", out var value);
			storyList = value;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value2);
			button_Close = value2;
		}
	}

	private LoopScrollAdapter<UIN_SoulPlotReplayItem> _replays;

	private List<int> _storys = new List<int>();

	protected UIB_UIN_SoulPlorReplay ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SoulPlorReplay();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_replays = InitLoopScroll<UIN_SoulPlotReplayItem>(ui.storyList, OnStoryGroupChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(Hide);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Refresh(UIN_SoulPlotChapterItem.ChapterItem item)
	{
		_storys.Clear();
		_storys.AddRange(item.config.StoryDialogGroup);
		_replays.RefillCells(_storys.Count);
		Show();
	}

	private void OnStoryGroupChanged(UIN_SoulPlotReplayItem item, int index)
	{
		item.Refresh(_storys.get_Item(index));
	}
}
