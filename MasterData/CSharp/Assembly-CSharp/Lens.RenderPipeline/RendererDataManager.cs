using System.Collections.Generic;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

public static class RendererDataManager
{
	public static readonly List<IRendererDataActivator> stack = new List<IRendererDataActivator>();

	public static void PutInStack(IRendererDataActivator mono)
	{
		stack.Add(mono);
		RefreshStack();
	}

	public static void RemoveFromStack(IRendererDataActivator mono)
	{
		stack.Remove(mono);
		RefreshStack();
	}

	public static void RefreshStack()
	{
		stack.Sort((IRendererDataActivator a, IRendererDataActivator b) => a.priority.CompareTo(b.priority));
		while (stack.Count > 0 && stack.get_Item(stack.Count - 1).data == null)
		{
			stack.RemoveAt(stack.Count - 1);
		}
		UniversalRenderPipeline.asset.sceneRendererData = ((stack.Count > 0) ? stack.get_Item(stack.Count - 1).data : null);
	}
}
