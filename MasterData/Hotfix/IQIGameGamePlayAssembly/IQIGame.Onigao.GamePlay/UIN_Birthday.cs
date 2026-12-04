using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Birthday : UIBaseNode
{
	protected class UIB_UIN_Birthday
	{
		public ExRawImage rawImage { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText text_Name { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("rawImage", out var value);
			rawImage = value;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value3);
			text_Name = value3;
		}
	}

	protected UIB_UIN_Birthday ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Birthday();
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

	public void Show(SignInDayData signInData)
	{
		if (signInData.birthdaySouls.Count > 0)
		{
			int key = signInData.birthdaySouls.get_Item(0);
			CfgSoul cfgSoul = TableCenter.soul.Get(key);
			ui.text_Name.text = cfgSoul.Name;
			CfgSkin cfgSkin = TableCenter.skin.Get(cfgSoul.DefaultSkin);
			SetRawImageTexture(ui.rawImage, cfgSkin.FormationPortraitIcon_fullPath);
			SetImageSprite(ui.image_Icon, cfgSkin.LittleStoryHeadIcon_fullPath);
		}
		Show();
	}
}
