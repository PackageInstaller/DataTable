using UnityEngine;

namespace Lens.UIOutline.UIFX;

public class OutlineFilter : FilterBase
{
	private new static class ShaderProp
	{
		public static readonly int SourceAlpha = Shader.PropertyToID("_SourceAlpha");

		public static readonly int OutlineWidth = Shader.PropertyToID("_DilateRadius01");

		public static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");

		public static readonly int Size = Shader.PropertyToID("_Size");
	}

	private static class ShaderKeyword
	{
		public const string Both = "DIR_BOTH";

		public const string Inside = "DIR_INSIDE";

		public const string Outside = "DIR_OUTSIDE";

		public const string DistanceMap = "DISTANCEMAP";
	}

	private OutlineMethod _method = OutlineMethod.Dilate;

	[Range(0f, 1f)]
	[SerializeField]
	private float _outlineWidth = 0.5f;

	private float _size = 40f;

	private DistanceShape _distanceShape = DistanceShape.Circle;

	private float _blur;

	private float _softness = 2f;

	private float _sourceAlpha = 1f;

	[Tooltip("The color of the outline.")]
	[SerializeField]
	private Color _color = Color.black;

	private OutlineDirection _direction = OutlineDirection.Outside;

	private ErodeDilate _erodeDilate;

	private DistanceMap _distanceMap;

	private const string BlendOutlineShaderPath = "Hidden/Lens Render Pipeline/UI/Blend-Outline";

	public OutlineMethod Method
	{
		get
		{
			return _method;
		}
		set
		{
			ChangeProperty(ref _method, value);
		}
	}

	public float Size
	{
		get
		{
			return _size;
		}
		set
		{
			ChangeProperty(ref _size, value);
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

	public float Blur
	{
		get
		{
			return _blur;
		}
		set
		{
			ChangeProperty(ref _blur, value);
		}
	}

	public float Softness
	{
		get
		{
			return _softness;
		}
		set
		{
			ChangeProperty(ref _softness, value);
		}
	}

	public float SourceAlpha
	{
		get
		{
			return _sourceAlpha;
		}
		set
		{
			ChangeProperty(ref _sourceAlpha, Mathf.Clamp01(value));
		}
	}

	public Color Color
	{
		get
		{
			return _color;
		}
		set
		{
			ChangeProperty(ref _color, value);
		}
	}

	public OutlineDirection Direction
	{
		get
		{
			return _direction;
		}
		set
		{
			ChangeProperty(ref _direction, value);
		}
	}

	protected override string GetDisplayShaderPath()
	{
		return "Hidden/Lens Render Pipeline/UI/Blend-Outline";
	}

	internal override bool CanApplyFilter()
	{
		if (_erodeDilate == null)
		{
			return false;
		}
		return base.CanApplyFilter();
	}

	protected override bool DoParametersModifySource()
	{
		if (base.DoParametersModifySource())
		{
			if (_color.a <= 0f)
			{
				return false;
			}
			if (_method == OutlineMethod.DistanceMap && _size <= 0f)
			{
				return false;
			}
			if (_method == OutlineMethod.Dilate && _size <= 0f && _blur <= 0f)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	protected override void OnEnable()
	{
		_erodeDilate = new ErodeDilate(this);
		_distanceMap = new DistanceMap(this);
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		if (_distanceMap != null)
		{
			_distanceMap.FreeResources();
			_distanceMap = null;
		}
		if (_erodeDilate != null)
		{
			_erodeDilate.FreeResources();
			_erodeDilate = null;
		}
		base.OnDisable();
	}

	protected override void GetFilterAdjustSize(ref Vector2Int leftDown, ref Vector2Int rightUp)
	{
		if (_method == OutlineMethod.DistanceMap)
		{
			if (_distanceMap != null && _direction != OutlineDirection.Inside)
			{
				int num = Mathf.CeilToInt(_size * _strength * ResolutionScalingFactor);
				leftDown += new Vector2Int(num, num);
				rightUp += new Vector2Int(num, num);
			}
		}
		else if (_method == OutlineMethod.Dilate && _erodeDilate != null)
		{
			SetupFilterParams();
			_erodeDilate.AdjustBoundsSize(ref leftDown, ref rightUp);
		}
		if (_direction == OutlineDirection.Inside)
		{
			leftDown += new Vector2Int(1, 1);
			rightUp += new Vector2Int(1, 1);
		}
	}

	protected override void SetupDisplayMaterial(Texture source, Texture result)
	{
		if (Strength >= 1f)
		{
			_displayMaterial.SetFloat(ShaderProp.SourceAlpha, _sourceAlpha);
			_displayMaterial.SetColor(ShaderProp.OutlineColor, _color);
			_displayMaterial.SetFloat(ShaderProp.OutlineWidth, _outlineWidth);
		}
		else
		{
			_displayMaterial.SetFloat(ShaderProp.SourceAlpha, Mathf.LerpUnclamped(1f, _sourceAlpha, Strength));
			_displayMaterial.SetColor(ShaderProp.OutlineColor, _color);
		}
		switch (_direction)
		{
		case OutlineDirection.Both:
			_displayMaterial.EnableKeyword("DIR_BOTH");
			_displayMaterial.DisableKeyword("DIR_INSIDE");
			_displayMaterial.DisableKeyword("DIR_OUTSIDE");
			break;
		case OutlineDirection.Inside:
			_displayMaterial.DisableKeyword("DIR_BOTH");
			_displayMaterial.EnableKeyword("DIR_INSIDE");
			_displayMaterial.DisableKeyword("DIR_OUTSIDE");
			break;
		case OutlineDirection.Outside:
			_displayMaterial.DisableKeyword("DIR_BOTH");
			_displayMaterial.DisableKeyword("DIR_INSIDE");
			_displayMaterial.EnableKeyword("DIR_OUTSIDE");
			break;
		}
		if (_method == OutlineMethod.DistanceMap)
		{
			float x = _size * _strength * ResolutionScalingFactor;
			float y = _softness * _strength * ResolutionScalingFactor;
			_displayMaterial.SetVector(ShaderProp.Size, new Vector2(x, y));
			_displayMaterial.EnableKeyword("DISTANCEMAP");
		}
		else
		{
			_displayMaterial.DisableKeyword("DISTANCEMAP");
		}
		base.SetupDisplayMaterial(source, result);
	}

	private void SetupFilterParams()
	{
		if (_method == OutlineMethod.DistanceMap)
		{
			_distanceMap.DistanceShape = _distanceShape;
			_distanceMap.MaxDistance = Mathf.CeilToInt(_size * _strength * ResolutionScalingFactor * 1.5f + 1f);
			if (_direction == OutlineDirection.Both)
			{
				_distanceMap.Result = DistanceMapResult.InOutMax;
			}
			else if (_direction == OutlineDirection.Inside)
			{
				_distanceMap.Result = DistanceMapResult.Inside;
			}
			else if (_direction == OutlineDirection.Outside)
			{
				_distanceMap.Result = DistanceMapResult.Outside;
			}
		}
		else if (_method == OutlineMethod.Dilate)
		{
			_erodeDilate.AlphaOnly = true;
			_erodeDilate.DistanceShape = _distanceShape;
			if (_direction == OutlineDirection.Both)
			{
				ErodeDilate erodeDilate = _erodeDilate;
				float erodeSize = (_erodeDilate.DilateSize = _size * _strength);
				erodeDilate.ErodeSize = erodeSize;
			}
			else if (_direction == OutlineDirection.Inside)
			{
				_erodeDilate.ErodeSize = _size * _strength;
				_erodeDilate.DilateSize = 0f;
			}
			else if (_direction == OutlineDirection.Outside)
			{
				_erodeDilate.ErodeSize = 0f;
				_erodeDilate.DilateSize = _size * _strength;
			}
		}
	}

	protected override RenderTexture RenderFilters(RenderTexture source)
	{
		SetupFilterParams();
		if (_method == OutlineMethod.DistanceMap)
		{
			return _distanceMap.Process(source);
		}
		if (_method == OutlineMethod.Dilate)
		{
			RenderTexture renderTexture;
			if ((renderTexture = _erodeDilate.Process(source)) != renderTexture)
			{
				_erodeDilate.FreeTextures();
			}
			return renderTexture;
		}
		return source;
	}
}
