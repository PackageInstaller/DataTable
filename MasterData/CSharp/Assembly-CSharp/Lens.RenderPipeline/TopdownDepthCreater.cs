using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

public class TopdownDepthCreater : MonoBehaviour
{
	[Header("需要添加用于烘焙的 RendererData")]
	public GameObject[] targets;

	public string path = "Assets";

	public string filename = "tex";

	public int size = 256;

	public ScriptableRendererData rendererData;

	private Camera m_camera;

	private List<List<Transform>> m_targets;
}
