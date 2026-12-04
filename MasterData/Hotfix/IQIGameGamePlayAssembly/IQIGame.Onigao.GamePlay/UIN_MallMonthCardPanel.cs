using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallMonthCardPanel : UIBaseNode
{
	protected class UIB_UIN_MallMonthCardPanel
	{
		public RectTransform viewContainer { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("viewContainer", out var value);
			viewContainer = value;
		}
	}

	private UIN_MonthCardTemplate monthCardTemplate;

	private CfgMallType cfgMallType;

	protected UIB_UIN_MallMonthCardPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallMonthCardPanel();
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
		monthCardTemplate = null;
		cfgMallType = null;
	}

	public void Show(CfgMallType cfgMallType)
	{
		ViewmonthCard(cfgMallType).Forget();
	}

	private async UniTaskVoid ViewmonthCard(CfgMallType cfgMallType)
	{
		string text = this.cfgMallType?.BG;
		this.cfgMallType = cfgMallType;
		Show();
		string bG = this.cfgMallType.BG;
		if (text == bG)
		{
			monthCardTemplate?.Show(this.cfgMallType);
			return;
		}
		if (monthCardTemplate != null)
		{
			DestroyChildNode(monthCardTemplate);
			monthCardTemplate = null;
		}
		if (!string.IsNullOrEmpty(bG))
		{
			monthCardTemplate = await InitChildNodeAsync<UIN_MonthCardTemplate>(bG, ui.viewContainer, showFollowParent: true);
			monthCardTemplate?.Show(this.cfgMallType);
		}
	}
}
