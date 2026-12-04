using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class ExCircleRegion : ExCircleRegionBase
{
	[Range(0f, 1f)]
	[SerializeField]
	private float _fillProgress;

	[SerializeField]
	private Transform _circle;

	[SerializeField]
	private MeshRenderer _circleRenderer;

	private static readonly int ProgressShaderID = Shader.PropertyToID("_FillProgress");

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if ((bool)_circle)
		{
			_circle.localScale = Vector3.one * 2f * Radius;
			_circle.localPosition = new Vector3(Offset.x, _circle.localPosition.y, Offset.y);
		}
	}
}
