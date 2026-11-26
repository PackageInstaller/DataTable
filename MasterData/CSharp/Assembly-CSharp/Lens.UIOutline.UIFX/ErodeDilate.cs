using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.UIOutline.UIFX;

public class ErodeDilate
{
	private static class ShaderProp
	{
		internal static int ErodeRadius = Shader.PropertyToID("_ErodeRadius");

		internal static int DilateRadius = Shader.PropertyToID("_DilateRadius");
	}

	private static class ShaderKeyword
	{
		public const string DistSquare = "DIST_SQUARE";

		public const string DistDiamond = "DIST_DIAMOND";

		public const string DistCircle = "DIST_CIRCLE";
	}

	private static class ShaderPass
	{
		internal const int ErodeAlpha = 0;

		internal const int DilateAlpha = 1;

		internal const int ErodeDilateAlpha = 2;

		internal const int Dilate = 3;

		internal const int CopyAlpha = 4;

		internal const int Null = 5;
	}

	private const string ShaderId = "Hidden/Lens Render Pipeline/UI/ErodeDilate";

	private float _erodeSize;

	private float _dilateSize;

	private DistanceShape _distanceShape = DistanceShape.Circle;

	private bool _alphaOnly;

	private Material _material;

	private RenderTexture _rtResult;

	private RenderTexture _sourceTexture;

	private RenderTexture _output;

	private bool _materialsDirty = true;

	private FilterBase _parentFilter;

	private uint _currentTextureHash;

	public float ErodeSize
	{
		get
		{
			return _erodeSize;
		}
		set
		{
			ChangeProperty(ref _erodeSize, value);
		}
	}

	public float DilateSize
	{
		get
		{
			return _dilateSize;
		}
		set
		{
			ChangeProperty(ref _dilateSize, value);
		}
	}

	public DistanceShape DistanceShape
	{
		get
		{
			return _distanceShape;
		}
		set
		{
			ChangeProperty(ref _distanceShape, value);
		}
	}

	public bool AlphaOnly
	{
		get
		{
			return _alphaOnly;
		}
		set
		{
			ChangeProperty(ref _alphaOnly, value);
		}
	}

	internal RenderTexture OutputTexture => _output;

	private ErodeDilate()
	{
	}

	public ErodeDilate(FilterBase parentFilter)
	{
		_parentFilter = parentFilter;
	}

	public void ForceDirty()
	{
		_materialsDirty = true;
	}

	private void ChangeProperty<T>(ref T backing, T value) where T : struct
	{
		if (ObjectHelper.ChangeProperty(ref backing, value))
		{
			backing = value;
			_materialsDirty = true;
		}
	}

	public void AdjustBoundsSize(ref Vector2Int leftDown, ref Vector2Int rightUp)
	{
		int num = Mathf.CeilToInt(GetScaledSize(_dilateSize));
		if (num > 0)
		{
			leftDown += new Vector2Int(num, num);
			rightUp += new Vector2Int(num, num);
		}
	}

	public RenderTexture Process(RenderTexture sourceTexture)
	{
		if (_erodeSize <= 0f && _dilateSize <= 0f)
		{
			FreeTextures();
			return sourceTexture;
		}
		RenderTexture active = RenderTexture.active;
		SetupResources(sourceTexture);
		if (_materialsDirty)
		{
			UpdateMaterials();
		}
		RenderTexture rt = null;
		RenderTexture source = _sourceTexture;
		_output = _sourceTexture;
		if (_alphaOnly)
		{
			rt = RenderTexture.GetTemporary(_rtResult.width, _rtResult.height, 0, _rtResult.format, RenderTextureReadWrite.Linear);
			Graphics.Blit(_sourceTexture, rt, _material, 4);
			rt.IncrementUpdateCount();
			source = rt;
		}
		if (_erodeSize <= 0f)
		{
			if (_dilateSize > 0f)
			{
				Graphics.Blit(source, _rtResult, _material, _alphaOnly ? 1 : 3);
				_rtResult.IncrementUpdateCount();
				_output = _rtResult;
			}
			else
			{
				if (_alphaOnly)
				{
					Graphics.Blit(source, _rtResult, _material, 4);
				}
				else
				{
					Graphics.Blit(source, _rtResult);
				}
				_rtResult.IncrementUpdateCount();
				_output = _rtResult;
			}
		}
		else if (_dilateSize > 0f)
		{
			Graphics.Blit(source, _rtResult, _material, 2);
			_rtResult.IncrementUpdateCount();
			_output = _rtResult;
		}
		else
		{
			Graphics.Blit(source, _rtResult, _material, 0);
			_rtResult.IncrementUpdateCount();
			_output = _rtResult;
		}
		RenderTextureHelper.ReleaseTemporary(ref rt);
		RenderTexture.active = active;
		return _output;
	}

	public void FreeResources()
	{
		FreeShaders();
		FreeTextures();
	}

	private uint CreateTextureHash(int width, int height, bool alphaOnly)
	{
		return (uint)((((0 | width) << 13) | height) << 13) | ((!alphaOnly) ? 1u : 0u);
	}

	private void SetupResources(RenderTexture sourceTexture)
	{
		uint num = 0u;
		if (sourceTexture != null)
		{
			num = CreateTextureHash(sourceTexture.width, sourceTexture.height, _alphaOnly);
		}
		if (num != _currentTextureHash)
		{
			FreeTextures();
			_materialsDirty = true;
		}
		if (_sourceTexture == null && sourceTexture != null)
		{
			CreateTextures(sourceTexture);
			_currentTextureHash = num;
		}
		if (_sourceTexture != sourceTexture)
		{
			_materialsDirty = true;
			_sourceTexture = sourceTexture;
		}
		if (_material == null)
		{
			CreateShaders();
		}
	}

	private float GetScaledSize(float size)
	{
		return size * _parentFilter.ResolutionScalingFactor;
	}

	private void UpdateMaterials()
	{
		_material.SetFloat(ShaderProp.ErodeRadius, GetScaledSize(_erodeSize));
		_material.SetFloat(ShaderProp.DilateRadius, GetScaledSize(_dilateSize));
		if (_distanceShape == DistanceShape.Square)
		{
			_material.DisableKeyword("DIST_DIAMOND");
			_material.DisableKeyword("DIST_CIRCLE");
			_material.EnableKeyword("DIST_SQUARE");
		}
		else if (_distanceShape == DistanceShape.Diamond)
		{
			_material.DisableKeyword("DIST_SQUARE");
			_material.DisableKeyword("DIST_CIRCLE");
			_material.EnableKeyword("DIST_DIAMOND");
		}
		else if (_distanceShape == DistanceShape.Circle)
		{
			_material.DisableKeyword("DIST_SQUARE");
			_material.DisableKeyword("DIST_DIAMOND");
			_material.EnableKeyword("DIST_CIRCLE");
		}
		_materialsDirty = false;
	}

	private static Material CreateMaterialFromShader(string shaderName)
	{
		Material result = null;
		Shader shader = Shader.Find(shaderName);
		if (shader != null)
		{
			result = AssetManager.Instance.NewMaterial("ErodeDilate", shader);
		}
		return result;
	}

	private void CreateShaders()
	{
		_material = CreateMaterialFromShader("Hidden/Lens Render Pipeline/UI/ErodeDilate");
		_materialsDirty = true;
	}

	private void CreateTextures(RenderTexture sourceTexture)
	{
		int width = sourceTexture.width / 1;
		int height = sourceTexture.height / 1;
		RenderTextureFormat format = RenderTextureFormat.ARGBHalf;
		if ((Filters.PerfHint & PerformanceHint.UseLessPrecision) != 0)
		{
			format = RenderTextureFormat.ARGB32;
		}
		if (_alphaOnly)
		{
			format = RenderTextureFormat.RHalf;
			if ((Filters.PerfHint & PerformanceHint.UseLessPrecision) != 0)
			{
				format = RenderTextureFormat.R8;
			}
		}
		_rtResult = RenderTexture.GetTemporary(width, height, 0, format, RenderTextureReadWrite.Linear);
	}

	private void FreeShaders()
	{
		AssetManager.Instance.DestroyNewAsset(ref _material);
	}

	public void FreeTextures()
	{
		RenderTextureHelper.ReleaseTemporary(ref _rtResult);
		_currentTextureHash = 0u;
		_sourceTexture = null;
		_output = null;
	}
}
