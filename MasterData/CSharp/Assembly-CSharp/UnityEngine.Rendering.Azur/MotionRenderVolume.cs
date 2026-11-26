using System;
using System.Collections.Generic;
using Lens.Framework.Extension;

namespace UnityEngine.Rendering.Azur;

public class MotionRenderVolume : RenderVolume
{
	public List<RenderField> renderFields;

	private Dictionary<RenderElement, MotionRenderVolumeFeature.ElementData> elementDatasMap = new Dictionary<RenderElement, MotionRenderVolumeFeature.ElementData>();

	private Dictionary<RenderElement, MotionRenderVolumeFeature.ElementData> removeElementDatasMap = new Dictionary<RenderElement, MotionRenderVolumeFeature.ElementData>();

	private MotionRenderVolumeFeature.MotionRenderData layerRenderDatas = new MotionRenderVolumeFeature.MotionRenderData();

	public List<RenderField> RenderFields
	{
		set
		{
			layerRenderDatas.currentArrayCount = CalculateRealArrayCount(value);
			layerRenderDatas.renderFieldDatas.Resize(value.Count);
			for (int i = 0; i < value.Count; i++)
			{
				RenderField renderField = value.get_Item(i);
				MotionRenderVolumeFeature.RenderFieldData renderFieldData = layerRenderDatas.renderFieldDatas.get_Item(i);
				if (renderFieldData == null)
				{
					renderFieldData = new MotionRenderVolumeFeature.RenderFieldData();
				}
				if (renderField != null)
				{
					renderFieldData.Transform = renderField.transform;
				}
			}
			renderFields = value;
		}
	}

	public List<RenderElement> referenceRenderElements
	{
		set
		{
			bool flag = false;
			removeElementDatasMap.Clear();
			foreach (KeyValuePair<RenderElement, MotionRenderVolumeFeature.ElementData> item in elementDatasMap)
			{
				if (item.Key == null || item.Key.elementRenderer == null)
				{
					flag = true;
					break;
				}
				removeElementDatasMap.Add(item.Key, item.Value);
			}
			if (flag)
			{
				elementDatasMap.Clear();
				removeElementDatasMap.Clear();
				layerRenderDatas.layerElementDatasMap.Clear();
			}
			for (int i = 0; i < value.Count; i++)
			{
				if (!(value.get_Item(i) == null))
				{
					if (removeElementDatasMap.Count > 0 && removeElementDatasMap.ContainsKey(value.get_Item(i)))
					{
						removeElementDatasMap.Remove(value.get_Item(i));
					}
					else
					{
						AddElement(value.get_Item(i));
					}
				}
			}
			foreach (KeyValuePair<RenderElement, MotionRenderVolumeFeature.ElementData> item2 in removeElementDatasMap)
			{
				RemoveElement(item2.Key);
			}
			UpdateElement();
		}
	}

	public void OnEnable()
	{
		layerRenderDatas.InitMotionRenderData(10, texureFormat, Math.Max(textureWidth, textureHeight), useRenderTextureArray);
		if (layerRenderDatas.renderFieldDatas == null)
		{
			layerRenderDatas.renderFieldDatas = new List<MotionRenderVolumeFeature.RenderFieldData>();
		}
		if (layerRenderDatas.layerElementDatasMap == null)
		{
			layerRenderDatas.layerElementDatasMap = new Dictionary<int, Dictionary<Material, MotionRenderVolumeFeature.MotionElementData>>();
		}
	}

	public void OnDisable()
	{
		if (renderFields != null)
		{
			renderFields.Clear();
			renderFields = null;
		}
		elementDatasMap.Clear();
		removeElementDatasMap.Clear();
		if (layerRenderDatas.renderFieldDatas != null)
		{
			layerRenderDatas.renderFieldDatas.Clear();
		}
		if (layerRenderDatas.layerElementDatasMap != null)
		{
			layerRenderDatas.layerElementDatasMap.Clear();
		}
	}

	public void Update()
	{
		MotionRenderVolumeFeature.Instance.SetUp(layerRenderDatas);
	}

	internal int CalculateRealArrayCount(List<RenderField> inRenderFields)
	{
		int num = 0;
		for (int i = 0; i < inRenderFields.Count; i++)
		{
			num = ((inRenderFields.get_Item(i) == null) ? num : Math.Max(num, inRenderFields.get_Item(i).maxLayer - inRenderFields.get_Item(i).minLayer + 1));
		}
		return num;
	}

	private void UpdateElement()
	{
		foreach (KeyValuePair<RenderElement, MotionRenderVolumeFeature.ElementData> item in elementDatasMap)
		{
			item.Value.layer = item.Key.layer;
			item.Value.elementFadeValue = item.Key.elementFadeValue;
			item.Value.localToWorldMatrix = item.Key.elementRenderer.localToWorldMatrix;
			item.Value.elementMesh = item.Key.elementMesh;
			item.Value.extraIntensity = item.Key.extraIntensity;
			item.Value.borderThickness = item.Key.borderThickness;
			item.Value.borderRange = item.Key.borderRange;
			item.Value.elementWorldPos = item.Key.transform.position;
		}
	}

	private MotionRenderVolumeFeature.ElementData GetElementData(RenderElement element)
	{
		return new MotionRenderVolumeFeature.ElementData
		{
			layer = element.layer,
			elementFadeValue = element.elementFadeValue,
			localToWorldMatrix = element.elementRenderer.localToWorldMatrix,
			elementMesh = element.elementMesh,
			extraIntensity = element.extraIntensity,
			borderThickness = element.borderThickness,
			borderRange = element.borderRange,
			elementWorldPos = element.transform.position
		};
	}

	private void AddElement(RenderElement element)
	{
		if (elementDatasMap.ContainsKey(element))
		{
			return;
		}
		if (!layerRenderDatas.layerElementDatasMap.TryGetValue(element.layer, out var value))
		{
			value = new Dictionary<Material, MotionRenderVolumeFeature.MotionElementData>();
			layerRenderDatas.layerElementDatasMap.Add(element.layer, value);
		}
		if (!(element.elementMaterial == null))
		{
			if (!value.TryGetValue(element.elementMaterial, out var value2))
			{
				value2 = new MotionRenderVolumeFeature.MotionElementData();
				value2.mpb = new MaterialPropertyBlock();
				value.Add(element.elementMaterial, value2);
			}
			MotionRenderVolumeFeature.ElementData elementData = GetElementData(element);
			value2.elementDatas.Add(elementData);
			elementDatasMap.Add(element, elementData);
			element.propertyBlock = value2.mpb;
		}
	}

	private void RemoveElement(RenderElement element)
	{
		if (!(element == null) && elementDatasMap.ContainsKey(element) && layerRenderDatas.layerElementDatasMap.TryGetValue(element.layer, out var value) && value.TryGetValue(element.elementMaterial, out var value2) && value2.elementDatas.Count != 0 && value2.elementDatas.Remove(elementDatasMap.get_Item(element)))
		{
			if (value2.elementDatas.Count == 0)
			{
				value.Remove(element.elementMaterial);
			}
			if (value.Count == 0)
			{
				layerRenderDatas.layerElementDatasMap.Remove(element.layer);
			}
			elementDatasMap.Remove(element);
		}
	}
}
