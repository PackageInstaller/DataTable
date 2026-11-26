using UnityEngine;

namespace Lens.RenderPipeline.Splines;

[ExecuteInEditMode]
public class SplineMeshBaker : MonoBehaviour, ISplineChange
{
	public Mesh inputMesh;

	public Material[] previewMaterials;

	[Header("Spline Deform Setting")]
	public bool isClosedShape;

	public bool isMirror;

	[Range(0.01f, 1f)]
	public float splineSegmentScale = 0.25f;

	[Range(0f, 1f)]
	public float splineOffset;

	[Range(0.1f, 10f)]
	public float splineThickness = 1f;

	[Range(-6f, 6f)]
	public float splineTwist;

	[Range(-1f, 1f)]
	public float splineRotate;

	public Vector2 splineYZOffset = new Vector2(0f, 0f);

	[Header("Normal Calculation")]
	public bool recalculateNormalTangent;

	[Range(0f, 180f)]
	public float softEdgeThreshold = 60f;

	private Material _simpleLitMaterial;

	private float _realSplineScale;

	private int _segmentCount;

	private Bounds _inputMeshBound;

	private Mesh[] _subMeshSplitMeshes;

	private CombineInstance[] _splineMeshInstances;

	private CombineInstance[] _subMeshInstances;

	private Mesh _combinedMesh;

	private float _realTwist;

	private SplinePath _splinePath;

	public void OnSplineChange()
	{
	}
}
