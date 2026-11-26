using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.UIOutline.UIFX;

public class DistanceMap
{
	private static class ShaderProp
	{
		public static int StepSize = Shader.PropertyToID("_StepSize");

		public static int DownSample = Shader.PropertyToID("_DownSample");

		public static int InsideTex = Shader.PropertyToID("_InsideTex");
	}

	private static class ShaderPass
	{
		public const int AlphaToUV = 0;

		public const int InvAlphaToUV = 1;

		public const int JumpFlood = 2;

		public const int JumpFloodSingleAxis = 3;

		public const int ResolveDistance = 4;

		public const int ResolveDistanceInOutMax = 5;

		public const int ResolveDistanceSDF = 6;
	}

	private static class ShaderKeyword
	{
		public const string DistSquare = "DIST_SQUARE";

		public const string DistDiamond = "DIST_DIAMOND";

		public const string DistCircle = "DIST_CIRCLE";
	}

	private const string ShaderId = "Hidden/Lens Render Pipeline/UI/DistanceMap";

	private DistanceMapResult _resultType;

	private DistanceShape _distanceShape = DistanceShape.Circle;

	private int _maxDistance = 8192;

	private int _downSample = 1;

	private Material _material;

	private RenderTexture _rtAlphaUV;

	private RenderTexture[] _rtJumpFlood = new RenderTexture[2];

	private RenderTexture _rtDistance;

	private RenderTexture _sourceTexture;

	private RenderTexture _outputTexture;

	private bool _materialsDirty = true;

	private FilterBase _parentFilter;

	public DistanceMapResult Result
	{
		get
		{
			return _resultType;
		}
		set
		{
			ChangeProperty(ref _resultType, value);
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

	public int MaxDistance
	{
		get
		{
			return _maxDistance;
		}
		set
		{
			ChangeProperty(ref _maxDistance, value);
		}
	}

	private DistanceMap()
	{
	}

	public DistanceMap(FilterBase parentFilter)
	{
		_parentFilter = parentFilter;
		_downSample = 1;
		if ((Filters.PerfHint & PerformanceHint.AllowDownsampling) != 0)
		{
			_downSample = 2;
		}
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

	public RenderTexture Process(RenderTexture sourceTexture)
	{
		RenderTexture active = RenderTexture.active;
		SetupResources(sourceTexture);
		if (_materialsDirty)
		{
			UpdateMaterials();
		}
		_outputTexture = _sourceTexture;
		if (_sourceTexture != null)
		{
			if (_resultType == DistanceMapResult.Outside || _resultType == DistanceMapResult.Inside)
			{
				RenderTexture rt = GetTempJumpFloodTexture();
				RenderTexture rt2 = GetTempJumpFloodTexture();
				ProcessPrime(_resultType == DistanceMapResult.Outside, rt);
				RenderTexture jfa = ProcessJumpFlood(rt, rt, rt2);
				ProcessResolveDistance(jfa);
				RenderTextureHelper.ReleaseTemporary(ref rt2);
				RenderTextureHelper.ReleaseTemporary(ref rt);
			}
			else
			{
				RenderTexture rt3 = GetTempJumpFloodTexture();
				RenderTexture rt4 = GetTempJumpFloodTexture();
				ProcessPrime(isOutside: true, rt3);
				RenderTexture renderTexture = ProcessJumpFlood(rt3, rt3, rt4);
				RenderTexture rt5 = GetTempJumpFloodTexture();
				RenderTexture flopTexture = ((renderTexture == rt3) ? rt4 : rt3);
				ProcessPrime(isOutside: false, rt5);
				RenderTexture jfaIn = ProcessJumpFlood(rt5, rt5, flopTexture);
				ProcessResolveDistanceSDF(renderTexture, jfaIn);
				RenderTextureHelper.ReleaseTemporary(ref rt5);
				RenderTextureHelper.ReleaseTemporary(ref rt4);
				RenderTextureHelper.ReleaseTemporary(ref rt3);
			}
			_outputTexture = _rtDistance;
		}
		RenderTexture.active = active;
		return _outputTexture;
	}

	private void ProcessPrime(bool isOutside, RenderTexture targetTexture)
	{
		int pass = ((!isOutside) ? 1 : 0);
		Graphics.Blit(_sourceTexture, targetTexture, _material, pass);
		targetTexture.IncrementUpdateCount();
	}

	private void ProcessResolveDistance(RenderTexture jfa)
	{
		Graphics.Blit(jfa, _rtDistance, _material, 4);
		_rtDistance.IncrementUpdateCount();
	}

	private void ProcessResolveDistanceSDF(RenderTexture jfaOut, RenderTexture jfaIn)
	{
		_material.SetTexture(ShaderProp.InsideTex, jfaIn);
		int pass = ((_resultType == DistanceMapResult.SDF) ? 6 : 5);
		Graphics.Blit(jfaOut, _rtDistance, _material, pass);
		_rtDistance.IncrementUpdateCount();
	}

	private RenderTexture ProcessJumpFlood(RenderTexture srcTexture, RenderTexture flipTexture, RenderTexture flopTexture)
	{
		RenderTexture result = srcTexture;
		int num = Mathf.Min(_maxDistance, srcTexture.width) / 2;
		int num2 = Mathf.Min(_maxDistance, srcTexture.height) / 2;
		int num3 = Mathf.FloorToInt(Mathf.Log(Mathf.NextPowerOfTwo(Mathf.Min(_maxDistance, Mathf.Max(srcTexture.width, srcTexture.height))), 2f));
		int pass = 2;
		for (int i = 0; i < num3; i++)
		{
			_material.SetVector(ShaderProp.StepSize, new Vector2(num, num2));
			RenderTexture renderTexture = ((srcTexture == flipTexture) ? flopTexture : flipTexture);
			Graphics.Blit(srcTexture, renderTexture, _material, pass);
			renderTexture.IncrementUpdateCount();
			result = renderTexture;
			if (num == 1)
			{
				num = 0;
				pass = 3;
			}
			if (num2 == 1)
			{
				num2 = 0;
				pass = 3;
			}
			if (num > 1)
			{
				num /= 2;
			}
			if (num2 > 1)
			{
				num2 /= 2;
			}
			srcTexture = renderTexture;
			if (num == 0 && num2 == 0)
			{
				break;
			}
		}
		return result;
	}

	public RenderTexture GetOutputTexture()
	{
		return _outputTexture;
	}

	public void FreeResources()
	{
		FreeShaders();
		FreeTextures();
	}

	private void SetupResources(RenderTexture sourceTexture)
	{
		if (_sourceTexture != null && (sourceTexture == null || _sourceTexture.width != sourceTexture.width || _sourceTexture.height != sourceTexture.height))
		{
			FreeTextures();
			_materialsDirty = true;
		}
		if (_sourceTexture == null && sourceTexture != null)
		{
			CreateTextures(sourceTexture);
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

	private void UpdateMaterials()
	{
		_material.SetInt(ShaderProp.DownSample, _downSample);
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
			result = AssetManager.Instance.NewMaterial("DistanceMap", shader);
		}
		return result;
	}

	private void CreateShaders()
	{
		_material = CreateMaterialFromShader("Hidden/Lens Render Pipeline/UI/DistanceMap");
		_materialsDirty = true;
	}

	private RenderTexture GetTempJumpFloodTexture()
	{
		int width = _sourceTexture.width / _downSample;
		int height = _sourceTexture.height / _downSample;
		RenderTextureFormat format = RenderTextureFormat.RGHalf;
		if ((Filters.PerfHint & PerformanceHint.UseMorePrecision) != 0)
		{
			format = RenderTextureFormat.RGFloat;
		}
		RenderTextureReadWrite readWrite = RenderTextureReadWrite.Linear;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, format, readWrite);
		temporary.filterMode = FilterMode.Point;
		temporary.wrapMode = TextureWrapMode.Clamp;
		return temporary;
	}

	private void CreateTextures(RenderTexture sourceTexture)
	{
		int width = Mathf.Max(1, sourceTexture.width / _downSample);
		int height = Mathf.Max(1, sourceTexture.height / _downSample);
		RenderTextureFormat format = RenderTextureFormat.RHalf;
		if ((Filters.PerfHint & PerformanceHint.UseMorePrecision) != 0)
		{
			format = RenderTextureFormat.RFloat;
		}
		RenderTextureReadWrite readWrite = RenderTextureReadWrite.Linear;
		_rtDistance = RenderTexture.GetTemporary(width, height, 0, format, readWrite);
	}

	private void FreeShaders()
	{
		AssetManager.Instance.DestroyNewAsset(ref _material);
	}

	public void FreeTextures()
	{
		RenderTextureHelper.ReleaseTemporary(ref _rtDistance);
		_sourceTexture = null;
	}
}
