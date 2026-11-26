using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class SplineDeform : MonoBehaviour
{
	private int _splinePosID = Shader.PropertyToID("_SplinePos");

	private int _splineOffsetID = Shader.PropertyToID("_SplineOffsetPos");

	[Header("Asset Input")]
	public Texture2D splineTex;

	public Mesh mesh;

	public Material material;

	[Header("Color")]
	[ColorUsage(false, true)]
	public Color baseColor = Color.white;

	[ColorUsage(false, true)]
	public Color specularColor = Color.white;

	[ColorUsage(false, true)]
	public Color reflectionColor = Color.white;

	[Header("Render Setting")]
	[Range(0f, 1f)]
	public float transparency = 0.9f;

	[Range(0f, 1f)]
	public float distortionIntensity = 0.1f;

	[Range(0f, 1f)]
	public float fresnelIntensity = 1f;

	[Range(0.5f, 10f)]
	public float fresnelControl = 3f;

	[Range(10f, 300f)]
	public float specularRange = 200f;

	[Range(0f, 0.5f)]
	public float fadeDist = 0.05f;

	public int renderQueue = 4500;

	[Header("Spline Deform Setting")]
	public bool isClosedShape;

	public float timePeriod = 6f;

	[Range(0.1f, 1f)]
	public float splineScale = 0.25f;

	[Range(0.1f, 10f)]
	public float splineThickness = 1f;

	[Range(-6f, 6f)]
	public float splineTwist;

	private bool _isMaterialCommonPropertyDirty;

	private Material _deformMaterial;

	private float _realSplineScale;

	private int _segmentCount;

	private MaterialPropertyBlock _materialPropertyBlock;

	private float[] _posPropertyArray;

	private Vector4[] _offsetPropertyArray;

	private Matrix4x4[] _matArray;

	private Matrix4x4 _localMatrix;

	private void Start()
	{
		ApplySettings();
	}

	private void OnDisable()
	{
		_deformMaterial = null;
	}

	private void UpdateMaterialCommonProperties()
	{
		_isMaterialCommonPropertyDirty = false;
		if ((bool)_deformMaterial)
		{
			_deformMaterial.renderQueue = renderQueue;
			_deformMaterial.SetFloat("_SplineScale", _realSplineScale);
			_deformMaterial.SetFloat("_SplineThickness", splineThickness);
			float value = splineTwist;
			if (isClosedShape)
			{
				value = Mathf.Round(splineTwist);
			}
			_deformMaterial.SetFloat("_Twist", value);
			_deformMaterial.SetFloat("_SpecularRange", specularRange);
			_deformMaterial.SetFloat("_DistortionIntensity", distortionIntensity);
			_deformMaterial.SetFloat("_FresnelControl", fresnelControl);
			_deformMaterial.SetFloat("_FresnelIntensity", fresnelIntensity);
			_deformMaterial.SetColor("_AlbedoColor", baseColor);
			_deformMaterial.SetColor("_SpecularColor", specularColor);
			_deformMaterial.SetColor("_ReflectionColor", reflectionColor);
			_deformMaterial.SetFloat("_BackgroundTransparency", transparency);
			_deformMaterial.SetFloat("_FadeDist", fadeDist);
			_deformMaterial.SetTexture("_SplineTex", splineTex);
			_deformMaterial.SetFloat("_isClosed", isClosedShape ? 1f : 0f);
		}
	}

	private Material EnsureDeformMaterial()
	{
		if (!_deformMaterial)
		{
			if ((bool)material)
			{
				_deformMaterial = material;
			}
			else
			{
				Material deformMaterial = new Material(Shader.Find("Lens Render Pipeline/Effect/Spline Deform"));
				_deformMaterial = deformMaterial;
			}
			_deformMaterial.enableInstancing = true;
			UpdateMaterialCommonProperties();
		}
		return _deformMaterial;
	}

	private MaterialPropertyBlock EnsureMaterialPropertyBlock()
	{
		if (_materialPropertyBlock == null)
		{
			_materialPropertyBlock = new MaterialPropertyBlock();
		}
		return _materialPropertyBlock;
	}

	private void ApplySettings()
	{
		_isMaterialCommonPropertyDirty = true;
		_realSplineScale = splineScale;
		if (isClosedShape)
		{
			_realSplineScale = GetIntegerSegmentScale(splineScale);
		}
		_segmentCount = Mathf.CeilToInt(1f / _realSplineScale) + 1;
		_posPropertyArray = new float[_segmentCount];
		_offsetPropertyArray = new Vector4[_segmentCount];
		_matArray = new Matrix4x4[_segmentCount];
	}

	private void OnValidate()
	{
		ApplySettings();
	}

	private Vector3 DecodePosFromColor(Color color)
	{
		return new Vector3(color.r, color.g, color.b) * 512f - 256f * Vector3.one;
	}

	private float GetIntegerSegmentScale(float x)
	{
		float num = Mathf.Ceil(1f / x);
		return 1f / num;
	}

	private void Update()
	{
		if ((bool)splineTex && (bool)mesh)
		{
			_localMatrix = transform.localToWorldMatrix;
			_materialPropertyBlock = EnsureMaterialPropertyBlock();
			Material material = EnsureDeformMaterial();
			if (_isMaterialCommonPropertyDirty)
			{
				UpdateMaterialCommonProperties();
			}
			float num = Time.time % timePeriod / timePeriod * (float)(_segmentCount - 1) * _realSplineScale;
			for (int i = 0; i < _segmentCount; i++)
			{
				float num2 = num + (float)(i - 1) * _realSplineScale;
				num2 = (((double)num2 < 1.0) ? num2 : (num2 - (float)_segmentCount * _realSplineScale));
				_posPropertyArray[i] = num2;
				Color pixelBilinear = splineTex.GetPixelBilinear(num2 + _realSplineScale * 0.5f, 0f);
				Vector3 vector = DecodePosFromColor(pixelBilinear);
				_offsetPropertyArray[i] = vector;
				Vector3 pos = vector;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				Matrix4x4 matrix4x = _localMatrix * Matrix4x4.TRS(pos, identity, one);
				_matArray[i] = matrix4x;
			}
			_materialPropertyBlock.Clear();
			_materialPropertyBlock.SetFloatArray(_splinePosID, _posPropertyArray);
			_materialPropertyBlock.SetVectorArray(_splineOffsetID, _offsetPropertyArray);
			Graphics.DrawMeshInstanced(mesh, 0, material, _matArray, _segmentCount, _materialPropertyBlock);
		}
	}
}
