using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestChapterPopView : UIBaseNode
{
	protected class UIB_UIN_QuestChapterPopView
	{
		public ExText textTitle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTitle", out var value);
			textTitle = value;
		}
	}

	protected UIB_UIN_QuestChapterPopView ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestChapterPopView();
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
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgQuestChapter cfgQuestChapter)
	{
		ui.textTitle.text = cfgQuestChapter.Name;
	}
}
