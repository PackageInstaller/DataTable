using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_StoryReviewItem : UIBaseWindow
{
	protected class UIB_UIN_StoryReviewItem
	{
		public ExText text_Name { get; protected set; }

		public ExText text_Speak { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Name", out var value);
			text_Name = value;
			__binding.TryGetVariableValue<ExText>("text_Speak", out var value2);
			text_Speak = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIN_StoryReviewItem",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	public static bool initRefreshing { get; set; } = false;

	protected UIB_UIN_StoryReviewItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_StoryReviewItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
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

	public void ShowReview(UIStoryReview.StoryReviewData data)
	{
		ui.text_Name.text = data.name;
		string text = ui.text_Speak.FormationPunctuationInLine(data.contents);
		ui.text_Speak.text = text;
		if (initRefreshing)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)gameObject.transform);
		}
	}
}
