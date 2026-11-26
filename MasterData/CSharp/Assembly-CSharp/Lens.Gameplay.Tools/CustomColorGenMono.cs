using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.Avatar;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class CustomColorGenMono : MonoBehaviour
{
	[Serializable]
	public class RendererData
	{
		public Renderer renderer;

		public List<MaterialPropertyBlock> blocks = new List<MaterialPropertyBlock>();

		public bool IsValid()
		{
			return !renderer.IsNull();
		}

		public void ClearColor()
		{
			if (!IsValid())
			{
				return;
			}
			for (int i = 0; i < blocks.Count; i++)
			{
				blocks.get_Item(i).Clear();
				if (renderer != null)
				{
					renderer.AZSetPropertyBlock("CustomColorGenMono", null, i);
				}
			}
		}

		public RendererData(Renderer renderer)
		{
			SetRenderer(renderer);
		}

		public void SetRenderer(Renderer renderer)
		{
			this.renderer = renderer;
			for (int i = 0; i < renderer.sharedMaterials.Length; i++)
			{
				blocks.Add(new MaterialPropertyBlock());
				renderer.AZGetPropertyBlock("CustomColorGenMono", blocks.get_Item(i), i);
			}
		}

		public void Apply(List<MaterialPropertyBlock> blocks)
		{
			if (!IsValid())
			{
				return;
			}
			for (int i = 0; i < blocks.Count; i++)
			{
				if (renderer != null)
				{
					renderer.AZSetPropertyBlock("CustomColorGenMono", blocks.get_Item(i), i);
				}
			}
		}

		public void SetData(CustomColorData data)
		{
			if (!IsValid())
			{
				return;
			}
			if (data.customColors != null)
			{
				CustomColor[] customColors = data.customColors;
				foreach (CustomColor customColor in customColors)
				{
					foreach (MaterialPropertyBlock block in blocks)
					{
						customColor.UpdateValueBlock(block);
					}
				}
			}
			if (data.customFloats != null)
			{
				for (int j = 0; j < renderer.sharedMaterials.Length; j++)
				{
					CustomFloat[] customFloats = data.customFloats;
					for (int i = 0; i < customFloats.Length; i++)
					{
						customFloats[i].UpdateValue(renderer.sharedMaterials[j]);
					}
				}
			}
			if (data.customKeywords != null)
			{
				for (int k = 0; k < renderer.sharedMaterials.Length; k++)
				{
					CustomKeyWord[] customKeywords = data.customKeywords;
					for (int i = 0; i < customKeywords.Length; i++)
					{
						customKeywords[i].UpdateValue(renderer.sharedMaterials[k]);
					}
				}
			}
			if (data.customTextures != null)
			{
				CustomTex[] customTextures = data.customTextures;
				foreach (CustomTex customTex in customTextures)
				{
					foreach (MaterialPropertyBlock block2 in blocks)
					{
						customTex.UpdateValueBlock(block2);
					}
				}
			}
			Apply(blocks);
		}

		public void OnDestroy()
		{
			for (int i = 0; i < blocks.Count; i++)
			{
				blocks.get_Item(i).Clear();
			}
		}
	}

	public string colorType;

	public CustomColorData defaultData;

	public CustomColorData data;

	public CustomColorData defaultSkinData;

	public CustomColorData skinData;

	public List<RendererData> rendererDatas = new List<RendererData>();

	private Vector3 m_ForwardWS;

	private Vector3 m_LeftWS;

	private bool m_IsChange;

	public bool isPreview;

	public void Revert()
	{
		if (!defaultData.IsNull())
		{
			data = defaultData.Copy();
		}
		if (!defaultSkinData.IsNull())
		{
			skinData = defaultSkinData.Copy();
		}
		ApplyColor();
	}

	public void OnDestroy()
	{
		for (int i = 0; i < rendererDatas.Count; i++)
		{
			rendererDatas.get_Item(i).OnDestroy();
		}
	}

	public void SetColorData(CustomColorData data)
	{
		if (data != null)
		{
			defaultData = data;
			this.data = defaultData.Copy();
			ApplyColor();
		}
	}

	public void SetSkinColorData(CustomColorData data)
	{
		if (data != null)
		{
			defaultSkinData = data;
			skinData = defaultSkinData.Copy();
			ApplyColor();
		}
	}

	public void SetObj(GameObject obj)
	{
		Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < rendererDatas.Count; i++)
		{
			rendererDatas.get_Item(i).OnDestroy();
		}
		rendererDatas.Clear();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			rendererDatas.Add(new RendererData(renderer));
		}
		ApplyColor();
	}

	public void ApplyColor()
	{
		if (data == null)
		{
			data = new CustomColorData();
			data.Set(colorType);
			defaultData = new CustomColorData();
			defaultData.Set(colorType);
		}
		if (skinData == null)
		{
			skinData = new CustomColorData();
			skinData.Set("skin");
			defaultSkinData = new CustomColorData();
			defaultSkinData.Set("skin");
		}
		foreach (RendererData rendererData in rendererDatas)
		{
			rendererData.SetData(data);
			rendererData.SetData(skinData);
		}
	}

	public void SetColorType(string colorType)
	{
		this.colorType = colorType;
		ApplyColor();
	}

	private void Update()
	{
		if (rendererDatas == null)
		{
			return;
		}
		if (isPreview)
		{
			if (Vector3.Distance(transform.forward, m_ForwardWS) > 0f || Vector3.Distance(transform.right, m_LeftWS) > 0f)
			{
				m_IsChange = true;
				m_ForwardWS = transform.forward;
				m_LeftWS = transform.right;
			}
		}
		else if (Vector3.Distance(transform.up, m_ForwardWS) > 0f || Vector3.Distance(transform.forward, m_LeftWS) > 0f)
		{
			m_IsChange = true;
			m_ForwardWS = transform.up;
			m_LeftWS = transform.forward;
		}
		if (!m_IsChange)
		{
			return;
		}
		m_IsChange = false;
		foreach (RendererData rendererData in rendererDatas)
		{
			foreach (MaterialPropertyBlock block in rendererData.blocks)
			{
				EffectUtility.SetFaceDirection(block, m_ForwardWS, m_LeftWS);
			}
			rendererData.Apply(rendererData.blocks);
		}
	}
}
