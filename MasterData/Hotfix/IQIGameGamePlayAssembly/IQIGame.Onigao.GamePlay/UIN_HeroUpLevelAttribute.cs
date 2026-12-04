using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroUpLevelAttribute : UIBaseNode
{
	protected class UIB_UIN_HeroUpLevelAttribute
	{
		public ExImage icon { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textCurent { get; protected set; }

		public ExText textLast { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<ExText>("textCurent", out var value3);
			textCurent = value3;
			__binding.TryGetVariableValue<ExText>("textLast", out var value4);
			textLast = value4;
		}
	}

	protected UIB_UIN_HeroUpLevelAttribute ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroUpLevelAttribute();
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

	public void Show(int cid, int last, int current)
	{
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(cid);
		if (cfgAttribute == null)
		{
			Hide();
			return;
		}
		Show();
		SetImageSprite(ui.icon, cfgAttribute.Icon_fullPath);
		ui.textName.text = cfgAttribute.Name;
		ui.textLast.text = last.ToString();
		ui.textCurent.text = current.ToString();
	}
}
