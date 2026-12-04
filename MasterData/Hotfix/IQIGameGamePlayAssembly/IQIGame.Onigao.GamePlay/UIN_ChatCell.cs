using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatCell : UIBaseNode
{
	protected class UIB_UIN_ChatCell
	{
		public GameObject left_Mould { get; protected set; }

		public GameObject right_Mould { get; protected set; }

		public GameObject system_Mould { get; protected set; }

		public ExText textTime { get; protected set; }

		public ExText systemText { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("left_Mould", out var value);
			left_Mould = value;
			__binding.TryGetVariableValue<GameObject>("right_Mould", out var value2);
			right_Mould = value2;
			__binding.TryGetVariableValue<GameObject>("system_Mould", out var value3);
			system_Mould = value3;
			__binding.TryGetVariableValue<ExText>("textTime", out var value4);
			textTime = value4;
			__binding.TryGetVariableValue<ExText>("systemText", out var value5);
			systemText = value5;
		}
	}

	private UIN_ChatMsgCell _leftChatMsgCell;

	private UIN_ChatMsgCell _rightChatMsgCell;

	private UIN_ChatSystemMsgCell _systemChatMsgCell;

	public RectTransform activeTransform;

	public bool isLast;

	protected UIB_UIN_ChatCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_leftChatMsgCell = InitChildNode<UIN_ChatMsgCell>(ui.left_Mould);
		_rightChatMsgCell = InitChildNode<UIN_ChatMsgCell>(ui.right_Mould);
		_systemChatMsgCell = InitChildNode<UIN_ChatSystemMsgCell>(ui.system_Mould);
	}

	protected override void OnShow()
	{
		activeTransform = transform;
	}

	protected override void OnHide()
	{
		activeTransform = null;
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

	public void ShowChat(SChatPOD chatPod, bool isLast)
	{
		this.isLast = isLast;
		if (chatPod.channel == ChatChannel.SYSTEM)
		{
			ui.left_Mould.SetActive(value: false);
			ui.right_Mould.SetActive(value: false);
			_systemChatMsgCell.Show(chatPod);
		}
		else
		{
			_systemChatMsgCell.Hide();
			if (chatPod.sender != null && chatPod.sender.pid == GameDataCenter.PlayerData.pid)
			{
				ui.left_Mould.SetActive(value: false);
				ui.right_Mould.SetActive(value: true);
				_rightChatMsgCell.SetData(chatPod, left: false);
			}
			else
			{
				ui.left_Mould.SetActive(value: true);
				ui.right_Mould.SetActive(value: false);
				_leftChatMsgCell.SetData(chatPod, left: true);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)gameObject.transform);
	}
}
