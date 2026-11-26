using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class GraphicMaterialSwitcher : MonoBehaviour
{
	public List<Material> switchMaterials;

	private Material m_switchMaterialInst;

	public bool includeChildren = true;

	private int m_switchIndex = -1;

	private List<Graphic> m_graphicList = new List<Graphic>();

	private Dictionary<Graphic, Material> m_originalMatDict = new Dictionary<Graphic, Material>();

	public int SwitchIndex
	{
		get
		{
			return m_switchIndex;
		}
		set
		{
			Switch(value);
		}
	}

	public bool Switched => m_switchIndex >= 0;

	private void CollectGraphicInfo()
	{
		m_originalMatDict.Clear();
		if (includeChildren)
		{
			GetComponentsInChildren(includeInactive: true, m_graphicList);
		}
		else
		{
			m_graphicList.Clear();
			Graphic component = GetComponent<Graphic>();
			if ((bool)component)
			{
				m_graphicList.Add(component);
			}
		}
		foreach (Graphic graphic in m_graphicList)
		{
			Material material = graphic.material;
			if (material == graphic.defaultMaterial)
			{
				material = null;
			}
			m_originalMatDict.Add(graphic, material);
		}
	}

	public void Switch(int index = 0)
	{
		if (index == m_switchIndex)
		{
			return;
		}
		if (index < 0 || index >= switchMaterials.Count)
		{
			Restore();
			return;
		}
		m_switchIndex = index;
		CollectGraphicInfo();
		TryCreateMaterialInst();
		foreach (Graphic graphic in m_graphicList)
		{
			graphic.material = m_switchMaterialInst;
		}
	}

	[ContextMenu("Test - Restore")]
	public void Restore()
	{
		if (!Switched)
		{
			return;
		}
		m_switchIndex = -1;
		foreach (Graphic graphic in m_graphicList)
		{
			if ((bool)graphic && m_originalMatDict.TryGetValue(graphic, out var value))
			{
				graphic.material = value;
			}
		}
		m_originalMatDict.Clear();
		m_graphicList.Clear();
	}

	private void TryCreateMaterialInst()
	{
		TryDestroyMaterialInst();
		Material material = switchMaterials.get_Item(m_switchIndex);
		if ((bool)material)
		{
			m_switchMaterialInst = AssetManager.Instance.NewMaterial("GraphicMaterialSwitcher", material);
			m_switchMaterialInst = new Material(material);
		}
	}

	private void TryDestroyMaterialInst()
	{
		if ((bool)m_switchMaterialInst)
		{
			AssetManager.Instance.DestroyNewAsset(m_switchMaterialInst);
			m_switchMaterialInst = null;
		}
	}

	private void OnDestroy()
	{
		TryDestroyMaterialInst();
	}
}
