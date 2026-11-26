using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class ColorfulAvatarModel : AvatarModelBase
{
	private const float DefaultScaleOffset = 1f;

	private Dictionary<Renderer, List<Material>> m_map;

	private ColorfulData? m_tempData;

	private AssetOperation m_opHandle;

	public override string modelName => "ColorfulAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public bool isStarColorfulEnabled => m_map != null;

	public override void OnInitialize()
	{
		if (sData.colorfulId > 0)
		{
			SetColorfulById(sData.colorfulId);
		}
	}

	public override void OnDestroy()
	{
		DisableStarColorful();
	}

	public void EnableStarColorful()
	{
		if (m_map == null)
		{
			m_map = new Dictionary<Renderer, List<Material>>();
			avatar.AddAllPartUpdateListener(GenerateColorfulMaterial);
		}
	}

	private void GenerateColorfulMaterial()
	{
		if (m_map == null)
		{
			return;
		}
		avatar.RemoveAllPartUpdateListener(GenerateColorfulMaterial);
		foreach (CustomMatParam datum in sData.material.matParamAsset.data)
		{
			if (datum.colorType != NewMatParamConfigSO.ChangeColorType.starColor)
			{
				continue;
			}
			List<Material> list = CollectionPool<List<Material>, Material>.Get();
			for (int i = 0; i < datum.customMaterials.Length; i++)
			{
				CustomMaterial customMaterial = datum.customMaterials[i];
				if ((bool)customMaterial.value)
				{
					Material item = AssetManager.Instance.NewMaterial(customMaterial.value.name, customMaterial.value);
					list.Add(item);
				}
			}
			for (int j = 0; j < datum.rendererNames.Count; j++)
			{
				string rendererName = datum.rendererNames.get_Item(j);
				SkinnedMeshRenderer renderer = avatar.GetRenderer(rendererName);
				if ((bool)renderer)
				{
					if (!m_map.TryGetValue(renderer, out var value))
					{
						value = new List<Material>();
						m_map.Add(renderer, value);
					}
					value.AddRange(list);
					renderer.AddShareMaterialsRange(list);
					renderer.AZInjectAllSetter();
				}
			}
			CollectionPool<List<Material>, Material>.Release(list);
		}
		SetScaleOffset();
		SetHarmonyFlag();
		if (m_tempData.HasValue)
		{
			SetColorfulData(m_tempData.Value);
		}
	}

	private void SetHarmonyFlag()
	{
		if (m_map == null)
		{
			return;
		}
		float value = ((AppConfigManager.Platform == EAppPlatform.Harmony) ? 1f : 0f);
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				if (item2.HasProperty(MaterialPropId.IsHarmony))
				{
					item2.SetFloat(MaterialPropId.IsHarmony, value);
				}
			}
		}
	}

	private void SetScaleOffset()
	{
		if (m_map == null)
		{
			return;
		}
		float value = 1f;
		if ((bool)avatar && (bool)avatar.transform)
		{
			float num = Mathf.Abs(avatar.transform.lossyScale.x);
			if (!Mathf.Approximately(num, 0f))
			{
				value = num;
			}
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetFloat(MaterialPropId.ScaleOffset, value);
			}
		}
	}

	public void DisableStarColorful()
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			item.Key.RemoveShareMaterialsRange(item.Value);
			foreach (Material item2 in item.Value)
			{
				AssetManager.Instance.DestroyInstantiatedObj(item2);
			}
		}
		m_opHandle.Dispose();
		m_map.Clear();
		m_map = null;
		avatar.RemoveAllPartUpdateListener(GenerateColorfulMaterial);
	}

	public void SetRgb1(Color c)
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetColor(MaterialPropId.Layer1GradualColor1, c);
			}
		}
	}

	public void SetRgb2(Color c)
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetColor(MaterialPropId.Layer1GradualColor2, c);
			}
		}
	}

	public void SetHsv(Vector3 v3)
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetFloat(MaterialPropId.Hue, v3.x);
				item2.SetFloat(MaterialPropId.Saturation, v3.y);
				item2.SetFloat(MaterialPropId.Value, v3.z);
			}
		}
	}

	public void SetFlowColor(Color c)
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetColor(MaterialPropId.FlowColor, c);
			}
		}
	}

	public void SetTexture(Texture tex)
	{
		if (m_map == null || !tex)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetTexture(MaterialPropId.InnerTex1, tex);
			}
		}
	}

	public void SetTintColor(Color c)
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetColor(MaterialPropId.TintColor, c);
			}
		}
	}

	public void SetTintRange(float range)
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetFloat(MaterialPropId.TintRange, range);
			}
		}
	}

	public void SetRimPower(float power)
	{
		if (m_map == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in m_map)
		{
			foreach (Material item2 in item.Value)
			{
				item2.SetFloat(MaterialPropId.RimPower, power);
			}
		}
	}

	public ColorfulData SetColorfulById(int id)
	{
		ColorfulData colorfulData = GetColorfulData(id);
		m_tempData = colorfulData;
		if (isStarColorfulEnabled)
		{
			SetColorfulData(colorfulData);
		}
		else
		{
			EnableStarColorful();
		}
		return m_tempData.Value;
	}

	public void SetColorfulData(ColorfulData data)
	{
		SetRgb1(data.colorRgb1);
		SetRgb2(data.colorRgb2);
		SetFlowColor(data.flowColor);
		SetHsv(data.colorHsv);
		SetTexture(data.texture);
		SetTintColor(data.tintColor);
		SetTintRange(data.tintRange);
		SetRimPower(data.rimPower);
	}

	private ColorfulData GetColorfulData(int id)
	{
		TDPetColor petColorData = TDPetColorTable.GetPetColorData(id);
		ColorfulData result = default;
		if (petColorData != null)
		{
			result.colorRgb1 = petColorData.GetRgb1Color();
			result.colorRgb2 = petColorData.GetRgb2Color();
			result.flowColor = petColorData.GetFlowColor();
			result.tintColor = petColorData.GetTintColor();
			result.colorHsv = new Vector3(petColorData.colorHsv.get_Item(0), petColorData.colorHsv.get_Item(1), petColorData.colorHsv.get_Item(2));
			if (petColorData.configId.Length != 0)
			{
				string address = petColorData.configId[0];
				if (Application.isPlaying)
				{
					m_opHandle.Dispose();
					m_opHandle = AssetManager.Instance.LoadAssetSync<Texture>(address, EAssetOperationModule.Battle);
					result.texture = m_opHandle.GetAsset<Texture>();
				}
			}
			result.rimPower = petColorData.rimPower;
			result.tintRange = petColorData.tintRange;
		}
		return result;
	}
}
