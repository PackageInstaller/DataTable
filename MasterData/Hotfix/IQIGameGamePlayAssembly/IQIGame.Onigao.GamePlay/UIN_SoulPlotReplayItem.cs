using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SoulPlotReplayItem : UIBaseNode
{
	protected class UIB_UIN_SoulPlotReplayItem
	{
		public ExText text { get; protected set; }

		public ExButton button { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
		}
	}

	private int _storyId;

	protected UIB_UIN_SoulPlotReplayItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SoulPlotReplayItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnBtnClicked);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Refresh(int storyId)
	{
		_storyId = storyId;
		CfgStoryDialog cfgStoryDialog = TableCenter.storyDialog.Get(storyId);
		ui.text.text = cfgStoryDialog.NpcSelectionName;
	}

	private void OnBtnClicked()
	{
		Singleton<StoryManager>.Instance.StartPlayStoryById(_storyId).Forget();
	}
}
