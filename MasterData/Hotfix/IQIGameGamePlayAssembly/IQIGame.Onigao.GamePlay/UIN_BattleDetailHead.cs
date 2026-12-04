using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleDetailHead : UIBaseNode
{
	protected class UIB_UIN_BattleDetailHead
	{
		public ExImage headImage { get; protected set; }

		public ExToggle toggle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("headImage", out var value);
			headImage = value;
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value2);
			toggle = value2;
		}
	}

	private bool _isHero;

	private Action<int> _onClick;

	private int _btnIndex = -1;

	protected UIB_UIN_BattleDetailHead ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public ExToggle toggle => ui.toggle;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleDetailHead();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.toggle.onValueChanged.AddListener((bool x) =>
		{
			if (x)
			{
				_onClick?.Invoke(_btnIndex);
			}
		});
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

	public void Refresh(bool isHero, int cid)
	{
		string empty = string.Empty;
		empty = (isHero ? TableCenter.skin.Get(cid).HeadIcon_fullPath : TableCenter.monster.Get(cid).MonsterHeadIcon_fullPath);
		if (!string.IsNullOrEmpty(empty))
		{
			SetImageSprite(ui.headImage, empty);
		}
	}

	public void RegisterButton(int index, Action<int> onClick)
	{
		_btnIndex = index;
		_onClick = onClick;
	}
}
