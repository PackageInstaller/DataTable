using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuideDragTargetTalk : UIBaseNode
{
	protected class UIB_UIN_GuideDragTargetTalk
	{
		public GameObject speaker { get; protected set; }

		public GameObject speak { get; protected set; }

		public ExRawImage image_Icon { get; protected set; }

		public ExText text_Talk { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("speaker", out var value);
			speaker = value;
			__binding.TryGetVariableValue<GameObject>("speak", out var value2);
			speak = value2;
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value3);
			image_Icon = value3;
			__binding.TryGetVariableValue<ExText>("text_Talk", out var value4);
			text_Talk = value4;
		}
	}

	protected UIB_UIN_GuideDragTargetTalk ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuideDragTargetTalk();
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

	public void Show(int speakerID, int cvId)
	{
		if (cvId > 0)
		{
			CfgCV cfgCV = TableCenter.cv.Get(cvId);
			ui.text_Talk.text = cfgCV.Text;
		}
		ui.speak.SetActive(cvId > 0);
		ui.speaker.SetActive(speakerID > 0);
		if (speakerID > 0)
		{
			CfgStoryNpc cfgStoryNpc = TableCenter.storyNpc.Get(speakerID);
			SetRawImageTexture(ui.image_Icon, cfgStoryNpc.HeadImage_fullPath);
		}
		Show();
	}
}
