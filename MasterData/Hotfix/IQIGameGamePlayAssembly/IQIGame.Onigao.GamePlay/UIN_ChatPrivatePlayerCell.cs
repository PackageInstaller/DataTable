using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatPrivatePlayerCell : UIBaseNode
{
	protected class UIB_UIN_ChatPrivatePlayerCell
	{
		public GameObject commonPlayerHead { get; protected set; }

		public GameObject redDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value);
			commonPlayerHead = value;
			__binding.TryGetVariableValue<GameObject>("redDot", out var value2);
			redDot = value2;
		}
	}

	private UIN_CommonPlayerHead playerHead;

	protected UIB_UIN_ChatPrivatePlayerCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatPrivatePlayerCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		playerHead = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead, showFollowParent: true);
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

	public void ShowInfo(PrivateChatPlayerData pod)
	{
		Show();
		playerHead.SetData(pod.player.avatar, pod.player.avatarFrame, pod.player.level);
		ui.redDot.SetActive(pod.haveNewMessage);
	}

	public void SetRedDotActive(bool active)
	{
		ui.redDot.SetActive(active);
	}
}
