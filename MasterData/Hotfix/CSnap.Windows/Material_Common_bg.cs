using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class Material_Common_bg : MonoBehaviour
{
	private Material mat;

	private MaskableGraphic img;

	public float _Cull;

	private float _CullLastValue;

	public float _ZWrite;

	private float _ZWriteLastValue;

	public float _ZTest;

	private float _ZTestLastValue;

	public float _Alpha;

	private float _AlphaLastValue;

	public Color _MainColor;

	private Color _MainColorLastValue;

	public float _Tex_Color_Int;

	private float _Tex_Color_IntLastValue;

	public Vector2 _MainTexScale;

	public Vector2 _MainTexOffset;

	private Vector2 _MainTexScaleLastValue;

	private Vector2 _MainTexOffsetLastValue;

	public Vector2 _Mask2Scale;

	public Vector2 _Mask2Offset;

	private Vector2 _Mask2ScaleLastValue;

	private Vector2 _Mask2OffsetLastValue;

	public Color _MainColor2;

	private Color _MainColor2LastValue;

	public float _Ge_Emission_Int;

	private float _Ge_Emission_IntLastValue;

	public Vector2 _dablock1Scale;

	public Vector2 _dablock1Offset;

	private Vector2 _dablock1ScaleLastValue;

	private Vector2 _dablock1OffsetLastValue;

	public float _Pian_Int;

	private float _Pian_IntLastValue;

	public float _Pian_IntV;

	private float _Pian_IntVLastValue;

	public float _Usegrow;

	private float _UsegrowLastValue;

	public float _Flow3;

	private float _Flow3LastValue;

	public float _Chu_PianYi;

	private float _Chu_PianYiLastValue;

	public float _Min;

	private float _MinLastValue;

	public float _MAX;

	private float _MAXLastValue;

	public Vector2 _jianbiantuScale;

	public Vector2 _jianbiantuOffset;

	private Vector2 _jianbiantuScaleLastValue;

	private Vector2 _jianbiantuOffsetLastValue;

	public float _BlockRotator;

	private float _BlockRotatorLastValue;

	public float _Keyword1;

	private float _Keyword1LastValue;

	public Vector2 _DistTexScale;

	public Vector2 _DistTexOffset;

	private Vector2 _DistTexScaleLastValue;

	private Vector2 _DistTexOffsetLastValue;

	public float _Dist_U;

	private float _Dist_ULastValue;

	public float _Dist_V;

	private float _Dist_VLastValue;

	public float _LerpRemap_Min;

	private float _LerpRemap_MinLastValue;

	public float _LerpRemap_Max;

	private float _LerpRemap_MaxLastValue;

	public float _Keyword0;

	private float _Keyword0LastValue;

	public float _Pixel_X;

	private float _Pixel_XLastValue;

	public float _Pixel_Y;

	private float _Pixel_YLastValue;

	public Vector2 _DistTex_MaskScale;

	public Vector2 _DistTex_MaskOffset;

	private Vector2 _DistTex_MaskScaleLastValue;

	private Vector2 _DistTex_MaskOffsetLastValue;

	public float _Dist_Mask_U;

	private float _Dist_Mask_ULastValue;

	public float _Dist_Mask_V;

	private float _Dist_Mask_VLastValue;

	public Vector2 _Dis_Mask2Scale;

	public Vector2 _Dis_Mask2Offset;

	private Vector2 _Dis_Mask2ScaleLastValue;

	private Vector2 _Dis_Mask2OffsetLastValue;

	public float _Dist_Mask2_U;

	private float _Dist_Mask2_ULastValue;

	public float _Dist_Mask2_V;

	private float _Dist_Mask2_VLastValue;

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
			_Alpha = mat.GetFloat("_Alpha");
			_AlphaLastValue = _Alpha;
			_MainColor = mat.GetColor("_MainColor");
			_MainColorLastValue = _MainColor;
			_Tex_Color_Int = mat.GetFloat("_Tex_Color_Int");
			_Tex_Color_IntLastValue = _Tex_Color_Int;
			_MainTexScale = mat.GetTextureScale("_MainTex");
			_MainTexScaleLastValue = _MainTexScale;
			_MainTexOffset = mat.GetTextureOffset("_MainTex");
			_MainTexOffsetLastValue = _MainTexOffset;
			_Mask2Scale = mat.GetTextureScale("_Mask2");
			_Mask2ScaleLastValue = _Mask2Scale;
			_Mask2Offset = mat.GetTextureOffset("_Mask2");
			_Mask2OffsetLastValue = _Mask2Offset;
			_MainColor2 = mat.GetColor("_MainColor2");
			_MainColor2LastValue = _MainColor2;
			_Ge_Emission_Int = mat.GetFloat("_Ge_Emission_Int");
			_Ge_Emission_IntLastValue = _Ge_Emission_Int;
			_dablock1Scale = mat.GetTextureScale("_dablock1");
			_dablock1ScaleLastValue = _dablock1Scale;
			_dablock1Offset = mat.GetTextureOffset("_dablock1");
			_dablock1OffsetLastValue = _dablock1Offset;
			_Pian_Int = mat.GetFloat("_Pian_Int");
			_Pian_IntLastValue = _Pian_Int;
			_Pian_IntV = mat.GetFloat("_Pian_IntV");
			_Pian_IntVLastValue = _Pian_IntV;
			_Usegrow = mat.GetFloat("_Usegrow");
			_UsegrowLastValue = _Usegrow;
			_Flow3 = mat.GetFloat("_Flow3");
			_Flow3LastValue = _Flow3;
			_Chu_PianYi = mat.GetFloat("_Chu_PianYi");
			_Chu_PianYiLastValue = _Chu_PianYi;
			_Min = mat.GetFloat("_Min");
			_MinLastValue = _Min;
			_MAX = mat.GetFloat("_MAX");
			_MAXLastValue = _MAX;
			_jianbiantuScale = mat.GetTextureScale("_jianbiantu");
			_jianbiantuScaleLastValue = _jianbiantuScale;
			_jianbiantuOffset = mat.GetTextureOffset("_jianbiantu");
			_jianbiantuOffsetLastValue = _jianbiantuOffset;
			_BlockRotator = mat.GetFloat("_BlockRotator");
			_BlockRotatorLastValue = _BlockRotator;
			_Keyword1 = mat.GetFloat("_Keyword1");
			_Keyword1LastValue = _Keyword1;
			_DistTexScale = mat.GetTextureScale("_DistTex");
			_DistTexScaleLastValue = _DistTexScale;
			_DistTexOffset = mat.GetTextureOffset("_DistTex");
			_DistTexOffsetLastValue = _DistTexOffset;
			_Dist_U = mat.GetFloat("_Dist_U");
			_Dist_ULastValue = _Dist_U;
			_Dist_V = mat.GetFloat("_Dist_V");
			_Dist_VLastValue = _Dist_V;
			_LerpRemap_Min = mat.GetFloat("_LerpRemap_Min");
			_LerpRemap_MinLastValue = _LerpRemap_Min;
			_LerpRemap_Max = mat.GetFloat("_LerpRemap_Max");
			_LerpRemap_MaxLastValue = _LerpRemap_Max;
			_Keyword0 = mat.GetFloat("_Keyword0");
			_Keyword0LastValue = _Keyword0;
			_Pixel_X = mat.GetFloat("_Pixel_X");
			_Pixel_XLastValue = _Pixel_X;
			_Pixel_Y = mat.GetFloat("_Pixel_Y");
			_Pixel_YLastValue = _Pixel_Y;
			_DistTex_MaskScale = mat.GetTextureScale("_DistTex_Mask");
			_DistTex_MaskScaleLastValue = _DistTex_MaskScale;
			_DistTex_MaskOffset = mat.GetTextureOffset("_DistTex_Mask");
			_DistTex_MaskOffsetLastValue = _DistTex_MaskOffset;
			_Dist_Mask_U = mat.GetFloat("_Dist_Mask_U");
			_Dist_Mask_ULastValue = _Dist_Mask_U;
			_Dist_Mask_V = mat.GetFloat("_Dist_Mask_V");
			_Dist_Mask_VLastValue = _Dist_Mask_V;
			_Dis_Mask2Scale = mat.GetTextureScale("_Dis_Mask2");
			_Dis_Mask2ScaleLastValue = _Dis_Mask2Scale;
			_Dis_Mask2Offset = mat.GetTextureOffset("_Dis_Mask2");
			_Dis_Mask2OffsetLastValue = _Dis_Mask2Offset;
			_Dist_Mask2_U = mat.GetFloat("_Dist_Mask2_U");
			_Dist_Mask2_ULastValue = _Dist_Mask2_U;
			_Dist_Mask2_V = mat.GetFloat("_Dist_Mask2_V");
			_Dist_Mask2_VLastValue = _Dist_Mask2_V;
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
		}
	}

	private void Update()
	{
		if (!(mat == null))
		{
			if (_CullLastValue != _Cull)
			{
				img.materialForRendering.SetFloat("_Cull", _Cull);
				_CullLastValue = _Cull;
			}
			if (_ZWriteLastValue != _ZWrite)
			{
				img.materialForRendering.SetFloat("_ZWrite", _ZWrite);
				_ZWriteLastValue = _ZWrite;
			}
			if (_ZTestLastValue != _ZTest)
			{
				img.materialForRendering.SetFloat("_ZTest", _ZTest);
				_ZTestLastValue = _ZTest;
			}
			if (_AlphaLastValue != _Alpha)
			{
				img.materialForRendering.SetFloat("_Alpha", _Alpha);
				_AlphaLastValue = _Alpha;
			}
			if (_MainColorLastValue != _MainColor)
			{
				img.materialForRendering.SetColor("_MainColor", _MainColor);
				_MainColorLastValue = _MainColor;
			}
			if (_Tex_Color_IntLastValue != _Tex_Color_Int)
			{
				img.materialForRendering.SetFloat("_Tex_Color_Int", _Tex_Color_Int);
				_Tex_Color_IntLastValue = _Tex_Color_Int;
			}
			if (_MainTexScaleLastValue != _MainTexScale)
			{
				mat.SetTextureScale("_MainTex", _MainTexScale);
				_MainTexScaleLastValue = _MainTexScale;
			}
			if (_MainTexOffsetLastValue != _MainTexOffset)
			{
				img.materialForRendering.SetTextureOffset("_MainTex", _MainTexOffset);
				_MainTexOffsetLastValue = _MainTexOffset;
			}
			if (_Mask2ScaleLastValue != _Mask2Scale)
			{
				mat.SetTextureScale("_Mask2", _Mask2Scale);
				_Mask2ScaleLastValue = _Mask2Scale;
			}
			if (_Mask2OffsetLastValue != _Mask2Offset)
			{
				img.materialForRendering.SetTextureOffset("_Mask2", _Mask2Offset);
				_Mask2OffsetLastValue = _Mask2Offset;
			}
			if (_MainColor2LastValue != _MainColor2)
			{
				img.materialForRendering.SetColor("_MainColor2", _MainColor2);
				_MainColor2LastValue = _MainColor2;
			}
			if (_Ge_Emission_IntLastValue != _Ge_Emission_Int)
			{
				img.materialForRendering.SetFloat("_Ge_Emission_Int", _Ge_Emission_Int);
				_Ge_Emission_IntLastValue = _Ge_Emission_Int;
			}
			if (_dablock1ScaleLastValue != _dablock1Scale)
			{
				mat.SetTextureScale("_dablock1", _dablock1Scale);
				_dablock1ScaleLastValue = _dablock1Scale;
			}
			if (_dablock1OffsetLastValue != _dablock1Offset)
			{
				img.materialForRendering.SetTextureOffset("_dablock1", _dablock1Offset);
				_dablock1OffsetLastValue = _dablock1Offset;
			}
			if (_Pian_IntLastValue != _Pian_Int)
			{
				img.materialForRendering.SetFloat("_Pian_Int", _Pian_Int);
				_Pian_IntLastValue = _Pian_Int;
			}
			if (_Pian_IntVLastValue != _Pian_IntV)
			{
				img.materialForRendering.SetFloat("_Pian_IntV", _Pian_IntV);
				_Pian_IntVLastValue = _Pian_IntV;
			}
			if (_UsegrowLastValue != _Usegrow)
			{
				img.materialForRendering.SetFloat("_Usegrow", _Usegrow);
				_UsegrowLastValue = _Usegrow;
			}
			if (_Flow3LastValue != _Flow3)
			{
				img.materialForRendering.SetFloat("_Flow3", _Flow3);
				_Flow3LastValue = _Flow3;
			}
			if (_Chu_PianYiLastValue != _Chu_PianYi)
			{
				img.materialForRendering.SetFloat("_Chu_PianYi", _Chu_PianYi);
				_Chu_PianYiLastValue = _Chu_PianYi;
			}
			if (_MinLastValue != _Min)
			{
				img.materialForRendering.SetFloat("_Min", _Min);
				_MinLastValue = _Min;
			}
			if (_MAXLastValue != _MAX)
			{
				img.materialForRendering.SetFloat("_MAX", _MAX);
				_MAXLastValue = _MAX;
			}
			if (_jianbiantuScaleLastValue != _jianbiantuScale)
			{
				mat.SetTextureScale("_jianbiantu", _jianbiantuScale);
				_jianbiantuScaleLastValue = _jianbiantuScale;
			}
			if (_jianbiantuOffsetLastValue != _jianbiantuOffset)
			{
				img.materialForRendering.SetTextureOffset("_jianbiantu", _jianbiantuOffset);
				_jianbiantuOffsetLastValue = _jianbiantuOffset;
			}
			if (_BlockRotatorLastValue != _BlockRotator)
			{
				img.materialForRendering.SetFloat("_BlockRotator", _BlockRotator);
				_BlockRotatorLastValue = _BlockRotator;
			}
			if (_Keyword1LastValue != _Keyword1)
			{
				img.materialForRendering.SetFloat("_Keyword1", _Keyword1);
				_Keyword1LastValue = _Keyword1;
			}
			if (_DistTexScaleLastValue != _DistTexScale)
			{
				mat.SetTextureScale("_DistTex", _DistTexScale);
				_DistTexScaleLastValue = _DistTexScale;
			}
			if (_DistTexOffsetLastValue != _DistTexOffset)
			{
				img.materialForRendering.SetTextureOffset("_DistTex", _DistTexOffset);
				_DistTexOffsetLastValue = _DistTexOffset;
			}
			if (_Dist_ULastValue != _Dist_U)
			{
				img.materialForRendering.SetFloat("_Dist_U", _Dist_U);
				_Dist_ULastValue = _Dist_U;
			}
			if (_Dist_VLastValue != _Dist_V)
			{
				img.materialForRendering.SetFloat("_Dist_V", _Dist_V);
				_Dist_VLastValue = _Dist_V;
			}
			if (_LerpRemap_MinLastValue != _LerpRemap_Min)
			{
				img.materialForRendering.SetFloat("_LerpRemap_Min", _LerpRemap_Min);
				_LerpRemap_MinLastValue = _LerpRemap_Min;
			}
			if (_LerpRemap_MaxLastValue != _LerpRemap_Max)
			{
				img.materialForRendering.SetFloat("_LerpRemap_Max", _LerpRemap_Max);
				_LerpRemap_MaxLastValue = _LerpRemap_Max;
			}
			if (_Keyword0LastValue != _Keyword0)
			{
				img.materialForRendering.SetFloat("_Keyword0", _Keyword0);
				_Keyword0LastValue = _Keyword0;
			}
			if (_Pixel_XLastValue != _Pixel_X)
			{
				img.materialForRendering.SetFloat("_Pixel_X", _Pixel_X);
				_Pixel_XLastValue = _Pixel_X;
			}
			if (_Pixel_YLastValue != _Pixel_Y)
			{
				img.materialForRendering.SetFloat("_Pixel_Y", _Pixel_Y);
				_Pixel_YLastValue = _Pixel_Y;
			}
			if (_DistTex_MaskScaleLastValue != _DistTex_MaskScale)
			{
				mat.SetTextureScale("_DistTex_Mask", _DistTex_MaskScale);
				_DistTex_MaskScaleLastValue = _DistTex_MaskScale;
			}
			if (_DistTex_MaskOffsetLastValue != _DistTex_MaskOffset)
			{
				img.materialForRendering.SetTextureOffset("_DistTex_Mask", _DistTex_MaskOffset);
				_DistTex_MaskOffsetLastValue = _DistTex_MaskOffset;
			}
			if (_Dist_Mask_ULastValue != _Dist_Mask_U)
			{
				img.materialForRendering.SetFloat("_Dist_Mask_U", _Dist_Mask_U);
				_Dist_Mask_ULastValue = _Dist_Mask_U;
			}
			if (_Dist_Mask_VLastValue != _Dist_Mask_V)
			{
				img.materialForRendering.SetFloat("_Dist_Mask_V", _Dist_Mask_V);
				_Dist_Mask_VLastValue = _Dist_Mask_V;
			}
			if (_Dis_Mask2ScaleLastValue != _Dis_Mask2Scale)
			{
				mat.SetTextureScale("_Dis_Mask2", _Dis_Mask2Scale);
				_Dis_Mask2ScaleLastValue = _Dis_Mask2Scale;
			}
			if (_Dis_Mask2OffsetLastValue != _Dis_Mask2Offset)
			{
				img.materialForRendering.SetTextureOffset("_Dis_Mask2", _Dis_Mask2Offset);
				_Dis_Mask2OffsetLastValue = _Dis_Mask2Offset;
			}
			if (_Dist_Mask2_ULastValue != _Dist_Mask2_U)
			{
				img.materialForRendering.SetFloat("_Dist_Mask2_U", _Dist_Mask2_U);
				_Dist_Mask2_ULastValue = _Dist_Mask2_U;
			}
			if (_Dist_Mask2_VLastValue != _Dist_Mask2_V)
			{
				img.materialForRendering.SetFloat("_Dist_Mask2_V", _Dist_Mask2_V);
				_Dist_Mask2_VLastValue = _Dist_Mask2_V;
			}
			if (_StencilCompLastValue != _StencilComp)
			{
				img.materialForRendering.SetFloat("_StencilComp", _StencilComp);
				_StencilCompLastValue = _StencilComp;
			}
			if (_StencilLastValue != _Stencil)
			{
				img.materialForRendering.SetFloat("_Stencil", _Stencil);
				_StencilLastValue = _Stencil;
			}
			if (_StencilOpLastValue != _StencilOp)
			{
				img.materialForRendering.SetFloat("_StencilOp", _StencilOp);
				_StencilOpLastValue = _StencilOp;
			}
			if (_StencilWriteMaskLastValue != _StencilWriteMask)
			{
				img.materialForRendering.SetFloat("_StencilWriteMask", _StencilWriteMask);
				_StencilWriteMaskLastValue = _StencilWriteMask;
			}
			if (_StencilReadMaskLastValue != _StencilReadMask)
			{
				img.materialForRendering.SetFloat("_StencilReadMask", _StencilReadMask);
				_StencilReadMaskLastValue = _StencilReadMask;
			}
			if (_ColorMaskLastValue != _ColorMask)
			{
				img.materialForRendering.SetFloat("_ColorMask", _ColorMask);
				_ColorMaskLastValue = _ColorMask;
			}
		}
	}

	private void OnEnable()
	{
	}

	private void GetMaterial()
	{
		img = gameObject.GetComponent<MaskableGraphic>();
		Material material = img.material;
		if (material == img.defaultMaterial || material == null)
		{
			enabled = false;
		}
		else if (Application.isPlaying)
		{
			mat = new Material(material);
			img.material = mat;
		}
		else
		{
			mat = material;
		}
	}
}
