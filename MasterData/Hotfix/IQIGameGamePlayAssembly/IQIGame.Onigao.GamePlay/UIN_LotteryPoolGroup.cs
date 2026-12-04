using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryPoolGroup : UIBaseNode
{
	protected class UIB_UIN_LotteryPoolGroup
	{
		public ExText textName { get; protected set; }

		public RectTransform toggleNode { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
			__binding.TryGetVariableValue<RectTransform>("toggleNode", out var value2);
			toggleNode = value2;
		}
	}

	protected UIB_UIN_LotteryPoolGroup ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public RectTransform toggleNode => ui.toggleNode;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryPoolGroup();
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

	public void SetType(int type)
	{
		ui.textName.text = APIUILottery.GetPoolTypeName(type);
	}
}
