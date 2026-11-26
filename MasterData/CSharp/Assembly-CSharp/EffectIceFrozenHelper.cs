using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

[ExecuteAlways]
public class EffectIceFrozenHelper : MonoBehaviour
{
	[Header("Renderer")]
	public GameObject characterRoot;

	public List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer>();

	public string[] cullings = new string[0];

	[Header("基础设置")]
	public bool _Ice;

	[Tooltip("IceMap : RG通道(法线): B通道(表面Noise贴图): A通道(裂纹贴图)")]
	public Texture _IceMap;

	public Vector4 _IceMapTiling;

	public Color _IceTint = Color.white;

	[Range(0f, 1f)]
	public float _IceAlphaIntensity = 1f;

	[Header("Matcap")]
	public Texture _MatCap;

	public Color _MatCapTint = Color.white;

	[Range(0f, 1f)]
	public float _MatCapIntensity = 1f;

	[Header("Noise效果_IceMap_B通道")]
	[ColorUsage(true, true)]
	public Color _IceIceMapBColor = Color.white;

	public float _IceSurPower;

	[Header("裂纹效果_IceMap_A通道")]
	[ColorUsage(true, true)]
	public Color _IceIceMapAColor = Color.white;

	public float _IceSurfaceIntensity = 1f;

	[Header("边缘光")]
	[ColorUsage(true, true)]
	public Color _IceFresnelCol = Color.white;

	[Range(0f, 1f)]
	public float _IceFresnelIntensity = 0.2f;

	[Range(10f, 0f)]
	public float _IceFresnelRange = 1.3f;

	[Header("法线")]
	[Range(0f, 1f)]
	public float _IceBumpScale = 1f;

	private int IceKeyWord;

	private MaterialPropertyBlock _propertyBlock;

	private Dictionary<Renderer, Material[]> _materialCache;

	private void OnEnable()
	{
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		CollectRenderer();
		CacheMaterials();
		ApplyIceEffectToAllRenderers();
	}

	private void OnDisable()
	{
		renderers.Clear();
		_materialCache.Clear();
		_propertyBlock = null;
	}

	private void CacheMaterials()
	{
		_materialCache = new Dictionary<Renderer, Material[]>();
		foreach (SkinnedMeshRenderer renderer in renderers)
		{
			_materialCache.set_Item((Renderer)renderer, renderer.sharedMaterials);
		}
	}

	public void ApplyIceEffectToAllRenderers()
	{
		if (_propertyBlock == null)
		{
			_propertyBlock = new MaterialPropertyBlock();
		}
		BattleConfigData.FrozenControl args = new BattleConfigData.FrozenControl
		{
			frozenIceMap = _IceMap,
			frozenIceMapTiling = _IceMapTiling,
			frozenIceTint = _IceTint,
			frozenIceAlphaIntensity = _IceAlphaIntensity,
			frozenMatCap = _MatCap,
			frozenMatCapTint = _MatCapTint,
			frozenMatCapIntensity = _MatCapIntensity,
			frozenIceIceMapBColor = _IceIceMapBColor,
			frozenIceSurPower = _IceSurPower,
			frozenIceIceMapAColor = _IceIceMapAColor,
			frozenIceSurfaceIntensity = _IceSurfaceIntensity,
			frozenIceFresnelCol = _IceFresnelCol,
			frozenIceFresnelIntensity = _IceFresnelIntensity,
			frozenIceFresnelRange = _IceFresnelRange,
			frozenIceBumpScale = _IceBumpScale
		};
		foreach (SkinnedMeshRenderer renderer in renderers)
		{
			if (renderer.enabled)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				foreach (Material mat in sharedMaterials)
				{
					EffectUtility.SetIceOn(mat, _Ice);
					EffectUtility.InitIceConfig(mat, in args);
				}
			}
		}
	}

	public void CollectRenderer()
	{
		renderers.Clear();
		SkinnedMeshRenderer[] componentsInChildren = characterRoot.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			bool flag = false;
			string[] array = cullings;
			foreach (string str in array)
			{
				if (skinnedMeshRenderer.name.MEquals(str))
				{
					flag = true;
					break;
				}
			}
			if (skinnedMeshRenderer.name.Contains("mesh_") && !flag)
			{
				renderers.Add(skinnedMeshRenderer);
			}
		}
	}
}
