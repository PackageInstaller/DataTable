using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OnlyPlayerBirth : UIBaseNode
{
	protected class UIB_UIN_OnlyPlayerBirth
	{
		public ExText text_PlayerName { get; protected set; }

		public GameObject festival_Pop { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_PlayerName", out var value);
			text_PlayerName = value;
			__binding.TryGetVariableValue<GameObject>("festival_Pop", out var value2);
			festival_Pop = value2;
		}
	}

	private UIN_Festival _festival;

	protected UIB_UIN_OnlyPlayerBirth ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OnlyPlayerBirth();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_festival = InitChildNode<UIN_Festival>(ui.festival_Pop);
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
		ui.text_PlayerName.text = GameDataCenter.PlayerData.playerName;
		Show();
		if (signInData.hasFestival)
		{
			_festival.Show(signInData);
		}
		else
		{
			_festival.Hide();
		}
	}
}
