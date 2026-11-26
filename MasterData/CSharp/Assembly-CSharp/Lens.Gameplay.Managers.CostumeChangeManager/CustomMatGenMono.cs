using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Tools.CustomBoneEffect;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[ExecuteAlways]
public class CustomMatGenMono : MonoBehaviour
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
					renderer.AZSetPropertyBlock("CustomMatGenMono", blocks.get_Item(i), i);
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
			blocks.Clear();
			for (int i = 0; i < renderer.sharedMaterials.Length; i++)
			{
				blocks.Add(new MaterialPropertyBlock());
				renderer.AZGetPropertyBlock("CustomMatGenMono", blocks.get_Item(i), i);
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
					renderer.AZSetPropertyBlock("CustomMatGenMono", blocks.get_Item(i), i);
				}
			}
		}

		public void SetBlockData(CustomBase customBase)
		{
			foreach (MaterialPropertyBlock block in blocks)
			{
				customBase.UpdateValueBlock(block);
			}
		}

		public void SetMaterialData(CustomBase customBase)
		{
			if (renderer != null)
			{
				customBase.UpdateValue(renderer.sharedMaterial);
			}
		}

		public void SetDirection(Vector3 forward, Vector3 up)
		{
			foreach (MaterialPropertyBlock block in blocks)
			{
				EffectUtility.SetFaceDirection(block, forward, up);
			}
		}

		public void SetSharedMaterialData(CustomBase customBase)
		{
			for (int i = 0; i < renderer.sharedMaterials.Length; i++)
			{
				customBase.UpdateValue(renderer.sharedMaterials[i]);
			}
		}

		public void Apply()
		{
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

	private const string StarColorSuffix = "_starcolor";

	public CustomMatParamAsset matParamAsset;

	public CustomDictionary<string, List<RendererData>> rendererDict = new CustomDictionary<string, List<RendererData>>();

	private Dictionary<string, List<CustomBase>> matParamDict = new Dictionary<string, List<CustomBase>>();

	public Transform head;

	public bool m_isChange = true;

	private Vector3 m_forwardWS;

	private Vector3 m_leftWS;

	public bool isPreview;

	public bool isStarColor;

	private static readonly string[] FacePartTypes = new string[4] { "head", "eyelash", "mouth", "ear" };

	public void Clear()
	{
		rendererDict.Clear();
	}

	public void ClearParam()
	{
		foreach (List<RendererData> value in rendererDict.Values)
		{
			foreach (RendererData item in value)
			{
				item.ClearColor();
			}
		}
		matParamDict.Clear();
	}

	public void AddMatParamAsset(CustomMatParamAsset matParamAsset)
	{
		this.matParamAsset = matParamAsset;
		UpdateMatParamAsset();
		UpdateRendererColorData();
	}

	public void UpdateMatParamAsset()
	{
		matParamDict.Clear();
		foreach (CustomMatParam datum in matParamAsset.data)
		{
			if (datum.colorType == NewMatParamConfigSO.ChangeColorType.starColor && (datum.rendererNames.Count == 0 || datum.customMaterials.Length == 0))
			{
				continue;
			}
			if (datum.customMaterials != null)
			{
				CustomMaterial[] customMaterials = datum.customMaterials;
				foreach (CustomMaterial customParam in customMaterials)
				{
					AddDictPartType(customParam);
				}
			}
			CustomColor[] customColors = datum.customColors;
			foreach (CustomColor customParam2 in customColors)
			{
				AddDictPartType(customParam2);
			}
			CustomFloat[] customFloats = datum.customFloats;
			foreach (CustomFloat customParam3 in customFloats)
			{
				AddDictPartType(customParam3);
			}
			CustomTex[] customTextures = datum.customTextures;
			foreach (CustomTex customParam4 in customTextures)
			{
				AddDictPartType(customParam4);
			}
			CustomKeyWord[] customKeywords = datum.customKeywords;
			foreach (CustomKeyWord customParam5 in customKeywords)
			{
				AddDictPartType(customParam5);
			}
		}
		void AddDict(string partType, CustomBase item)
		{
			if (!matParamDict.ContainsKey(partType))
			{
				matParamDict.set_Item(partType, new List<CustomBase>());
			}
			matParamDict.get_Item(partType).Add(item);
		}
		void AddDictPartType(CustomBase customBase, string partType = "")
		{
			foreach (PartAsset.PartType value in Enum.GetValues(typeof(PartAsset.PartType)))
			{
				if (value != PartAsset.PartType.all && value != PartAsset.PartType.none && value != PartAsset.PartType.face && ((customBase.partType & value) == value || customBase.partType == value))
				{
					if (value == PartAsset.PartType.eye)
					{
						AddDict("eyelash", customBase);
					}
					else
					{
						AddDict(string.IsNullOrEmpty(partType) ? value.ToString() : partType, customBase);
					}
				}
			}
		}
	}

	public void AddRenderer(string partType, params Renderer[] renderers)
	{
		List<RendererData> list = new List<RendererData>();
		for (int i = 0; i < renderers.Length; i++)
		{
			list.Add(new RendererData(renderers[i]));
		}
		rendererDict[partType] = list;
		UpdateRendererColorData();
	}

	public void RemoveRenderer(string partType)
	{
		rendererDict.Remove(partType);
	}

	public void UpdateRendererColorData()
	{
		foreach (KeyValuePair<string, List<CustomBase>> item in matParamDict)
		{
			if (!rendererDict.TryGetValue(item.Key, out var value))
			{
				continue;
			}
			foreach (RendererData item2 in value)
			{
				if (item2.renderer == null)
				{
					continue;
				}
				foreach (CustomBase item3 in item.Value)
				{
					if (item3.rendererNames.Count <= 0 || item3.rendererNames.Contains(item2.renderer.name))
					{
						if (item3.isBlock)
						{
							item2.SetBlockData(item3);
						}
						else
						{
							item2.SetMaterialData(item3);
						}
					}
				}
			}
		}
		foreach (List<RendererData> value2 in rendererDict.Values)
		{
			foreach (RendererData item4 in value2)
			{
				item4.Apply();
			}
		}
		UpdateFaceDirection();
	}

	private void Update()
	{
		if (head == null)
		{
			head = transform;
		}
		if (isPreview)
		{
			if (Vector3.Distance(head.forward, m_forwardWS) > 0f || Vector3.Distance(-head.right, m_leftWS) > 0f)
			{
				m_isChange = true;
				m_forwardWS = head.forward;
				m_leftWS = -head.right;
			}
		}
		else if (Vector3.Distance(head.up, m_forwardWS) > 0f || Vector3.Distance(head.forward, m_leftWS) > 0f)
		{
			m_isChange = true;
			m_forwardWS = head.up;
			m_leftWS = head.forward;
		}
		if (m_isChange)
		{
			m_isChange = false;
			UpdateFaceDirection();
		}
	}

	public void UpdateFaceDirection()
	{
		string[] facePartTypes = FacePartTypes;
		foreach (string key in facePartTypes)
		{
			if (!rendererDict.TryGetValue(key, out var value))
			{
				continue;
			}
			foreach (RendererData item in value)
			{
				item.SetDirection(m_forwardWS, m_leftWS);
				item.Apply();
			}
		}
	}
}
