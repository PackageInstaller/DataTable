using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.UIFramework;

public abstract class APanelController : APanelController<PanelProperties>
{
	public static bool OpenUIPanelDebug;

	public bool NeedCheck;
}
public abstract class APanelController<T> : AUIScreenController<T>, IPanelController, IUIScreenController where T : IPanelProperties
{
	[FormerlySerializedAs("_inGameUILayer")]
	[Header("位于InGame层级，None为不在InGame下或者局外")]
	public InGameUILayer inGameUILayer;

	public PanelPriority Priority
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

	public bool AlwaysPlayAnim => Properties.AlwaysPlayAnim;

	public IParameterData Data => Properties.Data;

	public InGameUILayer InGameUILayer => inGameUILayer;

	public void SetParentUI(string parentIds)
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

	protected sealed override void SetProperties(T props)
	{
		base.SetProperties(props);
	}
}
