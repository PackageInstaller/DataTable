using Lens.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Internal;

[ExecuteInEditMode]
public class RendererDataReference : MonoBehaviour, IRendererDataActivator
{
	public ScriptableRendererData rendererData;

	public int priority => 0;

	public ScriptableRendererData data => rendererData;

	private void OnEnable()
	{
		RefreshRendererData();
	}

	private void OnDisable()
	{
		RendererDataManager.RemoveFromStack(this);
	}

	protected void RefreshRendererData()
	{
		RendererDataManager.RemoveFromStack(this);
		if (isActiveAndEnabled && (bool)rendererData)
		{
			RendererDataManager.PutInStack(this);
		}
	}
}
