using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ActivitySignSoulHead : UIBaseNode
{
	protected class UIB_UIN_ActivitySignSoulHead
	{
		public ExImage image_HeadIcon { get; protected set; }

		public ExText text_Name { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_HeadIcon", out var value);
			image_HeadIcon = value;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value2);
			text_Name = value2;
		}
	}

	protected UIB_UIN_ActivitySignSoulHead ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ActivitySignSoulHead();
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

	public void Show(int soulID)
	{
		CfgSoul cfgSoul = TableCenter.soul.Get(soulID);
		CfgSkin cfgSkin = TableCenter.skin.Get(cfgSoul.DefaultSkin);
		ui.text_Name.text = cfgSoul.Name;
		SetImageSprite(ui.image_HeadIcon, cfgSkin.LittleStoryHeadIcon_fullPath);
	}
}
