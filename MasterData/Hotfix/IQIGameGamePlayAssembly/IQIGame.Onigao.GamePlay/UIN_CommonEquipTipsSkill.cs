using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonEquipTipsSkill : UIBaseNode
{
	protected class UIB_UIN_CommonEquipTipsSkill
	{
		public ExText textDesc { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExText title { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDesc", out var value);
			textDesc = value;
			__binding.TryGetVariableValue<ExText>("textLv", out var value2);
			textLv = value2;
			__binding.TryGetVariableValue<ExText>("title", out var value3);
			title = value3;
		}
	}

	protected UIB_UIN_CommonEquipTipsSkill ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonEquipTipsSkill();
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

	public void Show(int lv, string name, string desc)
	{
		Show();
		ui.textLv.text = APICommon.GetLvStrZH(lv);
		ui.title.text = name;
		ui.textDesc.text = desc;
	}
}
