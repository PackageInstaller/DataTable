using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class UI_Fx_Transparent_Two_Mask : MonoBehaviour
{
	public enum AlphaBlendType
	{
		AlphaBlend,
		Additive
	}

	private bool m_HasInstantiate;

	private Material mat;

	private Image img;

	public float _Cull;

	private float _CullLastValue;

	public float _ZWrite;

	private float _ZWriteLastValue;

	public float _ZTest;

	private float _ZTestLastValue;

	public float _SoftHard;

	private float _SoftHardLastValue;

	public float _Alpha;

	private float _AlphaLastValue;

	public Color _MainColor;

	private Color _MainColorLastValue;

	public Vector2 _MainTexScale;

	public Vector2 _MainTexOffset;

	private Vector2 _MainTexScaleLastValue;

	private Vector2 _MainTexOffsetLastValue;

	public float _MainTexBrightness;

	private float _MainTexBrightnessLastValue;

	public float _MainTexContrast;

	private float _MainTexContrastLastValue;

	public float _MainTexPannerX;

	private float _MainTexPannerXLastValue;

	public float _MainTexPannerY;

	private float _MainTexPannerYLastValue;

	public Vector2 _MaskTexScale;

	public Vector2 _MaskTexOffset;

	private Vector2 _MaskTexScaleLastValue;

	private Vector2 _MaskTexOffsetLastValue;

	public float _MaskTexPannerX;

	private float _MaskTexPannerXLastValue;

	public float _MaskTexPannerY;

	private float _MaskTexPannerYLastValue;

	public Vector2 _MaskTex2Scale;

	public Vector2 _MaskTex2Offset;

	private Vector2 _MaskTex2ScaleLastValue;

	private Vector2 _MaskTex2OffsetLastValue;

	public float _MaskTex2PannerX;

	private float _MaskTex2PannerXLastValue;

	public float _MaskTex2PannerY;

	private float _MaskTex2PannerYLastValue;

	public float _UVToggle;

	private float _UVToggleLastValue;

	public Vector2 _TurbulenceTexScale;

	public Vector2 _TurbulenceTexOffset;

	private Vector2 _TurbulenceTexScaleLastValue;

	private Vector2 _TurbulenceTexOffsetLastValue;

	public float _UVEffectPower;

	private float _UVEffectPowerLastValue;

	public float _TurbTexPannerX;

	private float _TurbTexPannerXLastValue;

	public float _TurbTexPannerY;

	private float _TurbTexPannerYLastValue;

	public float _Dis;

	private float _DisLastValue;

	public float _UpScreenPosY;

	private float _UpScreenPosYLastValue;

	public float _DownScreenPosY;

	private float _DownScreenPosYLastValue;

	public float _UIScrollHideScale;

	private float _UIScrollHideScaleLastValue;

	public float _DISTOR;

	private float _DISTORLastValue;

	public float _MaskDisIntensity;

	private float _MaskDisIntensityLastValue;

	public float _maskIntensity;

	private float _maskIntensityLastValue;

	public float _FX_ORTHO;

	private float _FX_ORTHOLastValue;

	public float _StencilComp;

	private float _StencilCompLastValue;

	public float _Stencil;

	private float _StencilLastValue;

	public float _StencilOp;

	private float _StencilOpLastValue;

	public float _StencilWriteMask;

	private float _StencilWriteMaskLastValue;

	public float _StencilReadMask;

	private float _StencilReadMaskLastValue;

	public float _ColorMask;

	private float _ColorMaskLastValue;

	public float _UseUIAlphaClip;

	private float _UseUIAlphaClipLastValue;

	public AlphaBlendType _AlphaBlendType;

	private void Start()
	{
		GetMaterial();
		if (!(mat == null))
		{
			_Cull = mat.GetFloat("_Cull");
			_CullLastValue = _Cull;
			_ZWrite = mat.GetFloat("_ZWrite");
			_ZWriteLastValue = _ZWrite;
			_ZTest = mat.GetFloat("_ZTest");
			_ZTestLastValue = _ZTest;
			_SoftHard = mat.GetFloat("_SoftHard");
			_SoftHardLastValue = _SoftHard;
			_Alpha = mat.GetFloat("_Alpha");
			_AlphaLastValue = _Alpha;
			_MainColor = mat.GetColor("_MainColor");
			_MainColorLastValue = _MainColor;
			_MainTexScale = mat.GetTextureScale("_MainTex");
			_MainTexScaleLastValue = _MainTexScale;
			_MainTexOffset = mat.GetTextureOffset("_MainTex");
			_MainTexOffsetLastValue = _MainTexOffset;
			_MainTexBrightness = mat.GetFloat("_MainTexBrightness");
			_MainTexBrightnessLastValue = _MainTexBrightness;
			_MainTexContrast = mat.GetFloat("_MainTexContrast");
			_MainTexContrastLastValue = _MainTexContrast;
			_MainTexPannerX = mat.GetFloat("_MainTexPannerX");
			_MainTexPannerXLastValue = _MainTexPannerX;
			_MainTexPannerY = mat.GetFloat("_MainTexPannerY");
			_MainTexPannerYLastValue = _MainTexPannerY;
			_MaskTexScale = mat.GetTextureScale("_MaskTex");
			_MaskTexScaleLastValue = _MaskTexScale;
			_MaskTexOffset = mat.GetTextureOffset("_MaskTex");
			_MaskTexOffsetLastValue = _MaskTexOffset;
			_MaskTexPannerX = mat.GetFloat("_MaskTexPannerX");
			_MaskTexPannerXLastValue = _MaskTexPannerX;
			_MaskTexPannerY = mat.GetFloat("_MaskTexPannerY");
			_MaskTexPannerYLastValue = _MaskTexPannerY;
			_MaskTex2Scale = mat.GetTextureScale("_MaskTex2");
			_MaskTex2ScaleLastValue = _MaskTex2Scale;
			_MaskTex2Offset = mat.GetTextureOffset("_MaskTex2");
			_MaskTex2OffsetLastValue = _MaskTex2Offset;
			_MaskTex2PannerX = mat.GetFloat("_MaskTex2PannerX");
			_MaskTex2PannerXLastValue = _MaskTex2PannerX;
			_MaskTex2PannerY = mat.GetFloat("_MaskTex2PannerY");
			_MaskTex2PannerYLastValue = _MaskTex2PannerY;
			_UVToggle = mat.GetFloat("_UVToggle");
			_UVToggleLastValue = _UVToggle;
			_TurbulenceTexScale = mat.GetTextureScale("_TurbulenceTex");
			_TurbulenceTexScaleLastValue = _TurbulenceTexScale;
			_TurbulenceTexOffset = mat.GetTextureOffset("_TurbulenceTex");
			_TurbulenceTexOffsetLastValue = _TurbulenceTexOffset;
			_UVEffectPower = mat.GetFloat("_UVEffectPower");
			_UVEffectPowerLastValue = _UVEffectPower;
			_TurbTexPannerX = mat.GetFloat("_TurbTexPannerX");
			_TurbTexPannerXLastValue = _TurbTexPannerX;
			_TurbTexPannerY = mat.GetFloat("_TurbTexPannerY");
			_TurbTexPannerYLastValue = _TurbTexPannerY;
			_Dis = mat.GetFloat("_Dis");
			_DisLastValue = _Dis;
			_UpScreenPosY = mat.GetFloat("_UpScreenPosY");
			_UpScreenPosYLastValue = _UpScreenPosY;
			_DownScreenPosY = mat.GetFloat("_DownScreenPosY");
			_DownScreenPosYLastValue = _DownScreenPosY;
			_UIScrollHideScale = mat.GetFloat("_UIScrollHideScale");
			_UIScrollHideScaleLastValue = _UIScrollHideScale;
			_DISTOR = mat.GetFloat("_DISTOR");
			_DISTORLastValue = _DISTOR;
			_MaskDisIntensity = mat.GetFloat("_MaskDisIntensity");
			_MaskDisIntensityLastValue = _MaskDisIntensity;
			_maskIntensity = mat.GetFloat("_maskIntensity");
			_maskIntensityLastValue = _maskIntensity;
			_FX_ORTHO = mat.GetFloat("_FX_ORTHO");
			_FX_ORTHOLastValue = _FX_ORTHO;
			_StencilComp = mat.GetFloat("_StencilComp");
			_StencilCompLastValue = _StencilComp;
			_Stencil = mat.GetFloat("_Stencil");
			_StencilLastValue = _Stencil;
			_StencilOp = mat.GetFloat("_StencilOp");
			_StencilOpLastValue = _StencilOp;
			_StencilWriteMask = mat.GetFloat("_StencilWriteMask");
			_StencilWriteMaskLastValue = _StencilWriteMask;
			_StencilReadMask = mat.GetFloat("_StencilReadMask");
			_StencilReadMaskLastValue = _StencilReadMask;
			_ColorMask = mat.GetFloat("_ColorMask");
			_ColorMaskLastValue = _ColorMask;
			_UseUIAlphaClip = mat.GetFloat("_UseUIAlphaClip");
			_UseUIAlphaClipLastValue = _UseUIAlphaClip;
		}
	}

	private void Update()
	{
		if (!(mat == null))
		{
			if (_CullLastValue != _Cull)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_Cull", _Cull);
				_CullLastValue = _Cull;
			}
			if (_ZWriteLastValue != _ZWrite)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_ZWrite", _ZWrite);
				_ZWriteLastValue = _ZWrite;
			}
			if (_ZTestLastValue != _ZTest)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_ZTest", _ZTest);
				_ZTestLastValue = _ZTest;
			}
			if (_SoftHardLastValue != _SoftHard)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_SoftHard", _SoftHard);
				_SoftHardLastValue = _SoftHard;
			}
			if (_AlphaLastValue != _Alpha)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_Alpha", _Alpha);
				_AlphaLastValue = _Alpha;
			}
			if (_MainColorLastValue != _MainColor)
			{
				InstantiateMat();
				img.materialForRendering.SetColor("_MainColor", _MainColor);
				_MainColorLastValue = _MainColor;
			}
			if (_MainTexScaleLastValue != _MainTexScale)
			{
				InstantiateMat();
				mat.SetTextureScale("_MainTex", _MainTexScale);
				_MainTexScaleLastValue = _MainTexScale;
			}
			if (_MainTexOffsetLastValue != _MainTexOffset)
			{
				InstantiateMat();
				img.materialForRendering.SetTextureOffset("_MainTex", _MainTexOffset);
				_MainTexOffsetLastValue = _MainTexOffset;
			}
			if (_MainTexBrightnessLastValue != _MainTexBrightness)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MainTexBrightness", _MainTexBrightness);
				_MainTexBrightnessLastValue = _MainTexBrightness;
			}
			if (_MainTexContrastLastValue != _MainTexContrast)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MainTexContrast", _MainTexContrast);
				_MainTexContrastLastValue = _MainTexContrast;
			}
			if (_MainTexPannerXLastValue != _MainTexPannerX)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MainTexPannerX", _MainTexPannerX);
				_MainTexPannerXLastValue = _MainTexPannerX;
			}
			if (_MainTexPannerYLastValue != _MainTexPannerY)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MainTexPannerY", _MainTexPannerY);
				_MainTexPannerYLastValue = _MainTexPannerY;
			}
			if (_MaskTexScaleLastValue != _MaskTexScale)
			{
				InstantiateMat();
				mat.SetTextureScale("_MaskTex", _MaskTexScale);
				_MaskTexScaleLastValue = _MaskTexScale;
			}
			if (_MaskTexOffsetLastValue != _MaskTexOffset)
			{
				InstantiateMat();
				img.materialForRendering.SetTextureOffset("_MaskTex", _MaskTexOffset);
				_MaskTexOffsetLastValue = _MaskTexOffset;
			}
			if (_MaskTexPannerXLastValue != _MaskTexPannerX)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MaskTexPannerX", _MaskTexPannerX);
				_MaskTexPannerXLastValue = _MaskTexPannerX;
			}
			if (_MaskTexPannerYLastValue != _MaskTexPannerY)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MaskTexPannerY", _MaskTexPannerY);
				_MaskTexPannerYLastValue = _MaskTexPannerY;
			}
			if (_MaskTex2ScaleLastValue != _MaskTex2Scale)
			{
				InstantiateMat();
				mat.SetTextureScale("_MaskTex2", _MaskTex2Scale);
				_MaskTex2ScaleLastValue = _MaskTex2Scale;
			}
			if (_MaskTex2OffsetLastValue != _MaskTex2Offset)
			{
				InstantiateMat();
				img.materialForRendering.SetTextureOffset("_MaskTex2", _MaskTex2Offset);
				_MaskTex2OffsetLastValue = _MaskTex2Offset;
			}
			if (_MaskTex2PannerXLastValue != _MaskTex2PannerX)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MaskTex2PannerX", _MaskTex2PannerX);
				_MaskTex2PannerXLastValue = _MaskTex2PannerX;
			}
			if (_MaskTex2PannerYLastValue != _MaskTex2PannerY)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MaskTex2PannerY", _MaskTex2PannerY);
				_MaskTex2PannerYLastValue = _MaskTex2PannerY;
			}
			if (_UVToggleLastValue != _UVToggle)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_UVToggle", _UVToggle);
				_UVToggleLastValue = _UVToggle;
			}
			if (_TurbulenceTexScaleLastValue != _TurbulenceTexScale)
			{
				InstantiateMat();
				mat.SetTextureScale("_TurbulenceTex", _TurbulenceTexScale);
				_TurbulenceTexScaleLastValue = _TurbulenceTexScale;
			}
			if (_TurbulenceTexOffsetLastValue != _TurbulenceTexOffset)
			{
				InstantiateMat();
				img.materialForRendering.SetTextureOffset("_TurbulenceTex", _TurbulenceTexOffset);
				_TurbulenceTexOffsetLastValue = _TurbulenceTexOffset;
			}
			if (_UVEffectPowerLastValue != _UVEffectPower)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_UVEffectPower", _UVEffectPower);
				_UVEffectPowerLastValue = _UVEffectPower;
			}
			if (_TurbTexPannerXLastValue != _TurbTexPannerX)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_TurbTexPannerX", _TurbTexPannerX);
				_TurbTexPannerXLastValue = _TurbTexPannerX;
			}
			if (_TurbTexPannerYLastValue != _TurbTexPannerY)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_TurbTexPannerY", _TurbTexPannerY);
				_TurbTexPannerYLastValue = _TurbTexPannerY;
			}
			if (_DisLastValue != _Dis)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_Dis", _Dis);
				_DisLastValue = _Dis;
			}
			if (_UpScreenPosYLastValue != _UpScreenPosY)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_UpScreenPosY", _UpScreenPosY);
				_UpScreenPosYLastValue = _UpScreenPosY;
			}
			if (_DownScreenPosYLastValue != _DownScreenPosY)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_DownScreenPosY", _DownScreenPosY);
				_DownScreenPosYLastValue = _DownScreenPosY;
			}
			if (_UIScrollHideScaleLastValue != _UIScrollHideScale)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_UIScrollHideScale", _UIScrollHideScale);
				_UIScrollHideScaleLastValue = _UIScrollHideScale;
			}
			if (_DISTORLastValue != _DISTOR)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_DISTOR", _DISTOR);
				_DISTORLastValue = _DISTOR;
			}
			if (_MaskDisIntensityLastValue != _MaskDisIntensity)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_MaskDisIntensity", _MaskDisIntensity);
				_MaskDisIntensityLastValue = _MaskDisIntensity;
			}
			if (_maskIntensityLastValue != _maskIntensity)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_maskIntensity", _maskIntensity);
				_maskIntensityLastValue = _maskIntensity;
			}
			if (_FX_ORTHOLastValue != _FX_ORTHO)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_FX_ORTHO", _FX_ORTHO);
				_FX_ORTHOLastValue = _FX_ORTHO;
			}
			if (_StencilCompLastValue != _StencilComp)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_StencilComp", _StencilComp);
				_StencilCompLastValue = _StencilComp;
			}
			if (_StencilLastValue != _Stencil)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_Stencil", _Stencil);
				_StencilLastValue = _Stencil;
			}
			if (_StencilOpLastValue != _StencilOp)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_StencilOp", _StencilOp);
				_StencilOpLastValue = _StencilOp;
			}
			if (_StencilWriteMaskLastValue != _StencilWriteMask)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_StencilWriteMask", _StencilWriteMask);
				_StencilWriteMaskLastValue = _StencilWriteMask;
			}
			if (_StencilReadMaskLastValue != _StencilReadMask)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_StencilReadMask", _StencilReadMask);
				_StencilReadMaskLastValue = _StencilReadMask;
			}
			if (_ColorMaskLastValue != _ColorMask)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_ColorMask", _ColorMask);
				_ColorMaskLastValue = _ColorMask;
			}
			if (_UseUIAlphaClipLastValue != _UseUIAlphaClip)
			{
				InstantiateMat();
				img.materialForRendering.SetFloat("_UseUIAlphaClip", _UseUIAlphaClip);
				_UseUIAlphaClipLastValue = _UseUIAlphaClip;
			}
		}
	}

	private void OnEnable()
	{
	}

	private void GetMaterial()
	{
		img = gameObject.GetComponent<Image>();
		if (!(img == null))
		{
			Material material = img.material;
			if (material == img.defaultMaterial || material == null)
			{
				enabled = false;
				return;
			}
			mat = material;
			m_HasInstantiate = false;
		}
	}

	private void InstantiateMat()
	{
		if (!m_HasInstantiate)
		{
			Material material = img.material;
			if (Application.isPlaying)
			{
				mat = new Material(material);
				img.material = mat;
				m_HasInstantiate = true;
			}
			else
			{
				mat = material;
			}
		}
	}
}
