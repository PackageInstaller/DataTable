using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SkillLvPreviewCell : UIBaseNode
{
	protected class UIB_UIN_SkillLvPreviewCell
	{
		public ExText textDes { get; protected set; }

		public ExText textAddLv { get; protected set; }

		public ExImage icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDes", out var value);
			textDes = value;
			__binding.TryGetVariableValue<ExText>("textAddLv", out var value2);
			textAddLv = value2;
			__binding.TryGetVariableValue<ExImage>("icon", out var value3);
			icon = value3;
		}
	}

	protected UIB_UIN_SkillLvPreviewCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SkillLvPreviewCell();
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

	public void Show(int currentLev, CfgSkillLevel cfgSkillLevel, bool unlocking)
	{
		SetImageSprite(ui.icon, TableCenter.skill.Get(cfgSkillLevel.SkillID).Icon_fullPath);
		ui.textAddLv.text = cfgSkillLevel.SkillLevel.ToString();
		ui.textDes.text = cfgSkillLevel.SkillStrengthen;
	}
}
