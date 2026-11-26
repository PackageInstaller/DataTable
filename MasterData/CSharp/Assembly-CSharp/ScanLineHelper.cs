using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
[DefaultExecutionOrder(10)]
public class ScanLineHelper : SubEffectBase
{
	private const string Owner = "ScanLineHelper";

	private const string ScanLineShaderToken = "ScanLine";

	private static readonly int ScanSpeedID = Shader.PropertyToID("_ScanSpeed");

	private static readonly int IBForwardID = Shader.PropertyToID("_IB_Forward");

	private static readonly int IBScreenMapID = Shader.PropertyToID("_IB_ScreenMap");

	private static readonly int IBScreenPannerID = Shader.PropertyToID("_IB_ScreenPanner");

	private static readonly int IBScreenMapSTID = Shader.PropertyToID("_IB_ScreenMap_ST");

	private static readonly int IBColor2ID = Shader.PropertyToID("_IB_Color2");

	private static readonly int IBRotationID = Shader.PropertyToID("_IB_Rotation");

	private static readonly int IBSizeID = Shader.PropertyToID("_IB_Size");

	[Header("Renderer")]
	public GameObject root;

	public List<Renderer> renderers = new List<Renderer>();

	public string[] cullings = new string[0];

	[Space(10f)]
	[Header("Screen")]
	public Texture2D screenMap;

	[ColorUsage(true, true)]
	public Color screenColor = Color.white;

	public bool screenPanner;

	public Vector4 screenTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	[Space(10f)]
	[Header("LifeTime")]
	[Header("Loop")]
	public bool loop;

	public float loopTime = 1f;

	[Header("scanLineSpeed")]
	public bool trigger;

	public float scanLineDuration = 0.5f;

	public AnimationCurve scanLineSpeed = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	private float timer;

	[Space(10f)]
	[Header("Setting")]
	public float rotation;

	public Vector2 size = Vector2.one;

	[Space(10f)]
	[Header("Alpha Fade")]
	[Range(0f, 1f)]
	public float alpha = 1f;

	private MaterialPropertyBlock props;

	private float fadeClip;

	private bool forceRatio;

	private readonly List<int> matIdxs = new List<int>();

	private readonly List<int> matCount = new List<int>();

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	private float time01;

	private new void OnEnable()
	{
		if (root == null)
		{
			root = gameObject;
		}
		EnsurePropertyBlock();
		CollectRenderer();
		SetProps();
	}

	private void OnDisable()
	{
		ClearProps();
		renderers.Clear();
		matIdxs.Clear();
		matCount.Clear();
		tempSharedMaterials.Clear();
	}

	private void Update()
	{
		SetProps();
		if (!Application.isPlaying)
		{
			return;
		}
		if (trigger)
		{
			timer += Time.deltaTime;
			SetProps01();
			if (timer >= scanLineDuration)
			{
				trigger = false;
				timer = 0f;
			}
		}
		else if (loop && !trigger && loop)
		{
			timer += Time.deltaTime;
			if (timer >= loopTime)
			{
				trigger = true;
				timer = 0f;
			}
		}
	}

	private void SetProps01()
	{
		if (renderers == null)
		{
			return;
		}
		float value = scanLineSpeed.Evaluate(Mathf.Clamp01(timer / scanLineDuration));
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				renderer.AZGetPropertyBlock("ScanLineHelper", materialPropertyBlock);
				materialPropertyBlock.SetFloat(ScanSpeedID, value);
				renderer.AZSetPropertyBlock("ScanLineHelper", materialPropertyBlock);
			}
		}
	}

	private int FindMaterialIndex(List<Material> materials, string shaderName)
	{
		for (int i = 0; i < materials.Count; i++)
		{
			if (!(materials.get_Item(i) == null) && materials.get_Item(i).shader != null && materials.get_Item(i).shader.name.Contains(shaderName))
			{
				return i;
			}
		}
		return -1;
	}

	public void CollectRenderer()
	{
		renderers.Clear();
		matIdxs.Clear();
		matCount.Clear();
		if (root == null)
		{
			return;
		}
		List<Renderer> list = CollectionPool<List<Renderer>, Renderer>.Get();
		root.GetComponentsInChildren(list);
		foreach (Renderer item in list)
		{
			bool flag = false;
			if (cullings != null)
			{
				string[] array = cullings;
				foreach (string str in array)
				{
					if (item.name.MEquals(str))
					{
						flag = true;
						break;
					}
				}
			}
			if (item.name.Contains("_sl") && !flag)
			{
				renderers.Add(item);
				tempSharedMaterials.Clear();
				item.GetSharedMaterials(tempSharedMaterials);
				matIdxs.Add(FindMaterialIndex(tempSharedMaterials, "ScanLine"));
				matCount.Add(tempSharedMaterials.Count);
			}
		}
		CollectionPool<List<Renderer>, Renderer>.Release(list);
	}

	private bool TryUpdateMaterialIndex(int i)
	{
		if (renderers == null || i < 0 || i >= renderers.Count || renderers.get_Item(i) == null || i >= matCount.Count || i >= matIdxs.Count)
		{
			return false;
		}
		tempSharedMaterials.Clear();
		renderers.get_Item(i).GetSharedMaterials(tempSharedMaterials);
		if (tempSharedMaterials.Count != matCount.get_Item(i))
		{
			matIdxs.set_Item(i, FindMaterialIndex(tempSharedMaterials, "ScanLine"));
			matCount.set_Item(i, tempSharedMaterials.Count);
		}
		if (matIdxs.get_Item(i) > 0)
		{
			return matIdxs.get_Item(i) < tempSharedMaterials.Count;
		}
		return false;
	}

	private void SetProps()
	{
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		if (renderers.Count != matCount.Count)
		{
			matIdxs.Clear();
			matCount.Clear();
			foreach (Renderer renderer in renderers)
			{
				if (renderer == null)
				{
					matIdxs.Add(-1);
					matCount.Add(0);
					continue;
				}
				tempSharedMaterials.Clear();
				renderer.GetSharedMaterials(tempSharedMaterials);
				matIdxs.Add(FindMaterialIndex(tempSharedMaterials, "ScanLine"));
				matCount.Add(tempSharedMaterials.Count);
			}
		}
		foreach (Renderer renderer2 in renderers)
		{
			if (!(renderer2 == null))
			{
				renderer2.AZGetPropertyBlock("ScanLineHelper", materialPropertyBlock);
				materialPropertyBlock.SetFloat(MaterialPropId.AlphaIntensity, alpha);
				materialPropertyBlock.SetVector(IBForwardID, root.transform.forward);
				if ((bool)screenMap)
				{
					materialPropertyBlock.SetTexture(IBScreenMapID, screenMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(IBScreenMapID, Texture2D.whiteTexture);
				}
				materialPropertyBlock.SetInt(IBScreenPannerID, screenPanner ? 1 : 0);
				materialPropertyBlock.SetVector(IBScreenMapSTID, screenTilingOffset);
				materialPropertyBlock.SetColor(IBColor2ID, screenColor);
				materialPropertyBlock.SetFloat(IBRotationID, rotation);
				materialPropertyBlock.SetVector(IBSizeID, size);
				renderer2.AZSetPropertyBlock("ScanLineHelper", materialPropertyBlock);
			}
		}
	}

	private void ClearProps()
	{
		if (props == null)
		{
			return;
		}
		props.Clear();
		for (int i = 0; i < renderers.Count; i++)
		{
			Renderer renderer = renderers.get_Item(i);
			if (!(renderer == null))
			{
				renderer.AZSetPropertyBlock("ScanLineHelper", props);
				if (TryUpdateMaterialIndex(i))
				{
					renderer.AZSetPropertyBlock("ScanLineHelper", props, matIdxs.get_Item(i));
				}
			}
		}
	}

	private MaterialPropertyBlock EnsurePropertyBlock()
	{
		return props ?? (props = new MaterialPropertyBlock());
	}
}
