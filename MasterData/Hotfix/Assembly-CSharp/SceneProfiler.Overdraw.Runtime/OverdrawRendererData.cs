using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SceneProfiler.Overdraw.Runtime;

[CreateAssetMenu(fileName = "OverdrawRendererData", menuName = "Rendering/Overdraw Renderer Data", order = 2)]
public class OverdrawRendererData : ScriptableRendererData
{
	[SerializeField]
	private Material _overdrawOpaque;

	[SerializeField]
	private Material _overdrawTransparent;

	public Material OverdrawOpaque => _overdrawOpaque;

	public Material OverdrawTransparent => _overdrawTransparent;

	protected override ScriptableRenderer Create()
	{
		return new EAEEMGOIGOJ(this);
	}
}
