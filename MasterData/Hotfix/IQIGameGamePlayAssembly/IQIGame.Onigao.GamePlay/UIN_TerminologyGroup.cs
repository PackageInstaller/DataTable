using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_TerminologyGroup : UIBaseNode
{
	protected class UIB_UIN_TerminologyGroup
	{
		public ExText text_Off { get; protected set; }

		public ExText text_On { get; protected set; }

		public RedDotComponent redDot { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public GameObject imageOff { get; protected set; }

		public GameObject image_LastOneOff { get; protected set; }

		public GameObject imageOn { get; protected set; }

		public GameObject image_LastOneOn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Off", out var value);
			text_Off = value;
			__binding.TryGetVariableValue<ExText>("text_On", out var value2);
			text_On = value2;
			__binding.TryGetVariableValue<RedDotComponent>("redDot", out var value3);
			redDot = value3;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value4);
			dynamicRedDot = value4;
			__binding.TryGetVariableValue<GameObject>("imageOff", out var value5);
			imageOff = value5;
			__binding.TryGetVariableValue<GameObject>("image_LastOneOff", out var value6);
			image_LastOneOff = value6;
			__binding.TryGetVariableValue<GameObject>("imageOn", out var value7);
			imageOn = value7;
			__binding.TryGetVariableValue<GameObject>("image_LastOneOn", out var value8);
			image_LastOneOn = value8;
		}
	}

	public int group { get; private set; }

	protected UIB_UIN_TerminologyGroup ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_TerminologyGroup();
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
		ui.dynamicRedDot?.RemoveSelf();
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

	public void SetData(int group, string groupName, bool islast)
	{
		this.group = group;
		ui.text_Off.text = groupName;
		ui.text_On.text = groupName;
		bool flag = group == 0;
		ui.redDot.gameObject.SetActive(flag);
		ui.dynamicRedDot.gameObject.SetActive(!flag);
		ui.imageOff.SetActive(!islast);
		ui.imageOn.SetActive(!islast);
		ui.image_LastOneOff.SetActive(islast);
		ui.image_LastOneOn.SetActive(islast);
		if (flag)
		{
			ui.redDot.RefrehID(RedDotId.TerminologyArchive);
		}
		else
		{
			ui.dynamicRedDot.Refresh(RedDotId.TerminologyArchiveGroup, group);
		}
	}
}
