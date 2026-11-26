using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal static class MiniMapEdgeGuideFeature
{
	public static void Refresh(MiniMapFeatureContext context, ModuleMainMiniMap.MapMarkAndTaskData node, Vector3 entityPos, Vector3 localPos, Vector3 playerPos, Vector3 playerUIPos, bool enableEdgeGuide, bool hideWhenInside)
	{
		if (context != null && !(node?.Obj == null) && !(node.Trans == null))
		{
			if (context.JudgeOutMask(node, entityPos, localPos, playerPos, playerUIPos, out var result) & enableEdgeGuide)
			{
				Show(context, node, result, outMap: true);
			}
			else if (hideWhenInside)
			{
				Hide(context, node);
			}
			else
			{
				Show(context, node, localPos, outMap: false, enableEdgeGuide);
			}
		}
	}

	public static void Show(MiniMapFeatureContext context, ModuleMainMiniMap.MapMarkAndTaskData node, Vector3 uiPos, bool outMap, bool playTraceEffect = false)
	{
		if (!(node?.Obj == null) && !(node.Trans == null))
		{
			node.OutMap = outMap;
			if (!node.Obj.activeSelf)
			{
				node.Obj.ActiveTrans(isActive: true);
			}
			node.Trans.SetAnchoredPosition(uiPos.x, uiPos.y);
			UpdateEffect(context, node, outMap | playTraceEffect);
		}
	}

	public static void Hide(MiniMapFeatureContext context, ModuleMainMiniMap.MapMarkAndTaskData node, bool deactivateRuntime = false)
	{
		if (node == null)
		{
			return;
		}
		if (deactivateRuntime)
		{
			node.ActiveNode = false;
		}
		if (!(node.Obj == null))
		{
			node.OutMap = false;
			if (node.Obj.activeSelf)
			{
				node.Obj.ActiveTrans(isActive: false);
			}
			UpdateEffect(context, node, shouldPlay: false);
		}
	}

	private static void UpdateEffect(MiniMapFeatureContext context, ModuleMainMiniMap.MapMarkAndTaskData node, bool shouldPlay)
	{
		if (context?.Timer == null || node.EffectTimer == null)
		{
			return;
		}
		if (shouldPlay)
		{
			if (!node.Resume)
			{
				if (context.Timer.FindTimer(node.EffectTimer))
				{
					context.Timer.ResumeTimer(node.EffectTimer);
					node.Resume = true;
				}
			}
			else if (node.EffectControlNode != null && node.EffectControlNode.effect != null && !node.EffectControlNode.effect.activeSelf)
			{
				node.EffectControlNode.Play();
			}
		}
		else if (node.Resume)
		{
			context.Timer.PauseTimer(node.EffectTimer);
			node.Resume = false;
		}
	}
}
