using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
public class EffectCharFireHelper : SubEffectBase
{
	private const string Owner = "EffectCharFireHelper";

	private static readonly int ThicknessID = Shader.PropertyToID("_Thickness");

	private static readonly int CharFireZOffsetID = Shader.PropertyToID("_CharFireZOffset");

	private static readonly int PositionOffsetID = Shader.PropertyToID("_PositionOffset");

	[Header("Renderer")]
	public GameObject characterRoot;

	public List<Renderer> renderers = new List<Renderer>();

	public string[] cullings;

	[Header("General")]
	[Range(0f, 100f)]
	public float thickness = 1f;

	[Space(10f)]
	[Header("Other")]
	[Range(0f, 1f)]
	public float charFireZOffset = 1f;

	public Vector4 positionOffset = Vector4.zero;

	private MaterialPropertyBlock props;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		EnsurePropertyBlock();
		renderers.Clear();
		CollectRenderer();
		SetProps();
	}

	private void OnDisable()
	{
		ClearProps();
		renderers.Clear();
		props = null;
	}

	protected override void Bind(IModel model)
	{
		ClearProps();
		renderers.Clear();
		characterRoot = model.gameObject;
		if (gameObject.activeSelf)
		{
			CollectRenderer();
			SetProps();
		}
	}

	protected override void UnBind()
	{
		ClearProps();
		renderers.Clear();
	}

	private void Update()
	{
		SetProps();
	}

	private void CollectRenderer()
	{
		if (characterRoot == null)
		{
			return;
		}
		List<Renderer> list = CollectionPool<List<Renderer>, Renderer>.Get();
		characterRoot.GetComponentsInChildren(list);
		foreach (Renderer item in list)
		{
			bool flag = false;
			if (cullings != null)
			{
				string[] array = cullings;
				foreach (string value in array)
				{
					if (item.name.Contains(value))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				renderers.Add(item);
			}
		}
		list.Clear();
		CollectionPool<List<Renderer>, Renderer>.Release(list);
	}

	private void SetProps()
	{
		if (renderers == null)
		{
			return;
		}
		EnsurePropertyBlock();
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				renderer.AZGetPropertyBlock("EffectCharFireHelper", props);
				props.SetFloat(ThicknessID, thickness);
				props.SetFloat(CharFireZOffsetID, charFireZOffset);
				props.SetVector(PositionOffsetID, positionOffset);
				renderer.AZSetPropertyBlock("EffectCharFireHelper", props);
			}
		}
	}

	private void ClearProps()
	{
		if (renderers == null || props == null)
		{
			return;
		}
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				props.Clear();
				renderer.AZSetPropertyBlock("EffectCharFireHelper", props);
			}
		}
	}

	private void EnsurePropertyBlock()
	{
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
	}
}
