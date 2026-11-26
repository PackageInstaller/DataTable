using UnityEngine;

namespace Lens.RenderPipeline;

public class ToonMeshHandleData : MonoBehaviour
{
	[SerializeField]
	private Color[] _colors;

	public Color[] colors
	{
		get
		{
			return _colors;
		}
		set
		{
			_colors = value;
		}
	}
}
