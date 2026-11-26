using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LInstancingImage", 12)]
public class LInstancingImage : Graphic
{
	private LInstanceProxy m_proxy = new LInstanceProxy();

	private Material m_InstancingMaterial;

	private Mesh m_InstanceMesh;

	[Tooltip("要绘制的纹理")]
	[SerializeField]
	private Texture2D m_Texture;

	public int instanceCount => m_proxy.count;

	public Texture2D texture
	{
		get
		{
			return m_Texture;
		}
		set
		{
			if (m_Texture != value)
			{
				m_Texture = value;
				SetAllDirty();
			}
		}
	}

	public override Texture mainTexture
	{
		get
		{
			if (m_Texture == null)
			{
				if (material != null && material.mainTexture != null)
				{
					return material.mainTexture;
				}
				return Graphic.WhiteTexture;
			}
			return m_Texture;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ReleaseInstancingMaterial();
		ReleaseInstaceMesh();
	}

	protected virtual void LateUpdate()
	{
		DrawInstances();
	}

	public LUIInstanceData GetInstance(int index)
	{
		return m_proxy.GetInstance(index);
	}

	public void ClearInstances()
	{
		m_proxy.Clear();
	}

	public void AddInstance(LUIInstanceData instanceData)
	{
		m_proxy.AddInstance(instanceData);
	}

	public void AddInstances(List<LUIInstanceData> instances)
	{
		m_proxy.AddInstances(instances);
	}

	public void SetInstances(List<LUIInstanceData> instances)
	{
		m_proxy.SetInstances(instances);
	}

	public void UpdateInstance(int index, LUIInstanceData instanceData)
	{
		m_proxy.UpdateInstance(index, instanceData);
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		if (Application.isPlaying)
		{
			vh.Clear();
			GetInstanceMesh(isRebuild: true);
		}
		else
		{
			base.OnPopulateMesh(vh);
		}
	}

	protected override void UpdateMaterial()
	{
		if (!Application.isPlaying)
		{
			base.UpdateMaterial();
		}
	}

	private Mesh GetInstanceMesh(bool isRebuild = false)
	{
		if (m_InstanceMesh == null)
		{
			isRebuild = true;
			m_InstanceMesh = AssetManager.Instance.NewMesh("LInstancingImage");
		}
		if (isRebuild)
		{
			Rect rect = rectTransform.rect;
			Vector2 pivot = rectTransform.pivot;
			float num = (0f - rect.width) * pivot.x;
			float num2 = (0f - rect.height) * pivot.y;
			float x = num;
			float x2 = num + rect.width;
			float y = num2;
			float y2 = num2 + rect.height;
			m_InstanceMesh.vertices = new Vector3[4]
			{
				new Vector3(x, y, 0f),
				new Vector3(x2, y, 0f),
				new Vector3(x, y2, 0f),
				new Vector3(x2, y2, 0f)
			};
			m_InstanceMesh.uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f)
			};
			m_InstanceMesh.triangles = new int[6] { 0, 2, 1, 1, 2, 3 };
			m_InstanceMesh.RecalculateNormals();
			m_InstanceMesh.RecalculateBounds();
		}
		return m_InstanceMesh;
	}

	private void ReleaseInstaceMesh()
	{
		if (!(m_InstanceMesh == null))
		{
			AssetManager.Instance.DestroyNewAsset(m_InstanceMesh);
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(m_InstanceMesh);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_InstanceMesh);
			}
			m_InstanceMesh = null;
		}
	}

	private Material GetInstancingMaterial()
	{
		if (m_InstancingMaterial == null)
		{
			if (material != null)
			{
				m_InstancingMaterial = AssetManager.Instance.NewMaterial("LInstancingImage", material);
			}
			else
			{
				m_InstancingMaterial = AssetManager.Instance.NewMaterial("LInstancingImage", Shader.Find("Lens Render Pipeline/UI/DefaultInstanced"));
			}
			m_InstancingMaterial.enableInstancing = true;
			if (m_Texture != null)
			{
				m_InstancingMaterial.mainTexture = m_Texture;
			}
		}
		return m_InstancingMaterial;
	}

	private void ReleaseInstancingMaterial()
	{
		if (!(m_InstancingMaterial == null))
		{
			AssetManager.Instance.DestroyNewAsset(ref m_InstancingMaterial);
		}
	}

	public Vector2 GetTextureRealSize()
	{
		if (m_Texture == null)
		{
			return Vector2.one;
		}
		return new Vector2(m_Texture.width, m_Texture.height);
	}

	private void DrawInstances()
	{
		if (m_Texture == null || m_proxy.count == 0)
		{
			return;
		}
		Material instancingMaterial = GetInstancingMaterial();
		if (instancingMaterial.mainTexture != m_Texture)
		{
			instancingMaterial.mainTexture = m_Texture;
		}
		Mesh instanceMesh = GetInstanceMesh();
		m_proxy.UpdateParentMatrix(transform.localToWorldMatrix);
		try
		{
			m_proxy.DrawBatch(instanceMesh, instancingMaterial, ShadowCastingMode.Off, gameObject.layer);
		}
		catch (Exception)
		{
		}
	}

	public override void SetNativeSize()
	{
		if (m_Texture != null)
		{
			float x = m_Texture.width;
			float y = m_Texture.height;
			rectTransform.sizeDelta = new Vector2(x, y);
			SetAllDirty();
		}
	}
}
