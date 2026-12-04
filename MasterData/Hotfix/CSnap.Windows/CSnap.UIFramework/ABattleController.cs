using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.UIFramework;

public abstract class ABattleController<TProps> : ABattlePanelController, IPanelController, IUIScreenController where TProps : IPanelProperties
{
	[FormerlySerializedAs("_inGameUILayer")]
	[Header("位于InGame层级，None为不在InGame下或者局外")]
	public new InGameUILayer inGameUILayer;

	public new PanelPriority Priority
	{
		get
		{
			if (Properties != null)
			{
				return Properties.Priority;
			}
			return PanelPriority.None;
		}
	}

	public new bool AlwaysPlayAnim => Properties.AlwaysPlayAnim;

	public new IParameterData Data => Properties.Data;

	public new InGameUILayer InGameUILayer => inGameUILayer;

	public new void SetParentUI(string parentIds)
	{
		if (string.IsNullOrEmpty(parentIds))
		{
			switch (inGameUILayer)
			{
			default:
				return;
			case InGameUILayer.HUD:
				parentIds = "InGameHudPanelController";
				break;
			case InGameUILayer.Hurt:
				parentIds = "InGameHurtPanelController";
				break;
			case InGameUILayer.Dynamic:
				parentIds = "InGameDynamicPanelController";
				break;
			case InGameUILayer.Info:
				parentIds = "InGameInfoPanelController";
				break;
			case InGameUILayer.Function:
				parentIds = "InGameFunctionPanelController";
				break;
			case InGameUILayer.Input:
				parentIds = "InGameInputPanelController";
				break;
			case InGameUILayer.Tips:
				parentIds = "InGameTipsPanelController";
				break;
			}
		}
		if (UiFrame.GetRegisteredScreen(parentIds, out var ctl))
		{
			ParentUI = ctl;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	protected override void OnBattleUpdate()
	{
	}

	protected override void OnBattleLateUpdate()
	{
	}

	protected override void OnBattleFixedUpdate()
	{
	}
}
public abstract class ABattleController : ABattleController<PanelProperties>
{
	public new static bool OpenUIPanelDebug;

	public new bool NeedCheck;
}
