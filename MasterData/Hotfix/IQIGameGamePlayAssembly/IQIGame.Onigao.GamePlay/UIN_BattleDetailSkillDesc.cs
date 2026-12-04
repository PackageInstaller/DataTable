using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleDetailSkillDesc : UIBaseNode
{
	protected class UIB_UIN_SkillDesc
	{
		public ExImage icon { get; protected set; }

		public ExText textDes { get; protected set; }

		public ExText textTittle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textDes", out var value2);
			textDes = value2;
			__binding.TryGetVariableValue<ExText>("textTittle", out var value3);
			textTittle = value3;
		}
	}

	protected UIB_UIN_SkillDesc ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SkillDesc();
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

	public void Refresh(string name, string desc)
	{
		ui.textTittle.text = name;
		ui.textDes.text = desc;
	}
}
