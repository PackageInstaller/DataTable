using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Framework.UI.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public abstract class LGraphicMaterialSetterBase : MonoBehaviour, IMaterialModifier
{
	protected MaskableGraphic m_MaskableGraphic;

	private readonly Dictionary<Material, Material> m_MaskMaterials = new Dictionary<Material, Material>();

	protected readonly List<LGraphicMaterialFollowSetter> m_Follows = new List<LGraphicMaterialFollowSetter>();

	[SerializeField]
	protected bool m_ApplyChildren;

	public bool ApplyChildren
	{
		get
		{
			return m_ApplyChildren;
		}
		set
		{
			if (m_ApplyChildren != value)
			{
				m_ApplyChildren = value;
				SetChildrenDirty();
			}
		}
	}

	public virtual void SetChildrenDirty()
	{
		if (m_ApplyChildren)
		{
			List<MaskableGraphic> list = ListPool2<MaskableGraphic>.Get();
			GetComponentsInChildren(includeInactive: true, list);
			Type type = GetType();
			foreach (MaskableGraphic item in list)
			{
				if (item.GetComponent(type) == null)
				{
					LGraphicMaterialFollowSetter orAddComponent = item.gameObject.GetOrAddComponent<LGraphicMaterialFollowSetter>();
					if (orAddComponent.FollowSetter == null)
					{
						orAddComponent.FollowSetter = this;
					}
					else if (orAddComponent.FollowSetter != this)
					{
						orAddComponent = item.gameObject.AddComponent<LGraphicMaterialFollowSetter>();
						orAddComponent.FollowSetter = this;
					}
				}
			}
			ListPool2<MaskableGraphic>.Release(list);
			return;
		}
		List<LGraphicMaterialFollowSetter> list2 = ListPool2<LGraphicMaterialFollowSetter>.Get();
		GetComponentsInChildren(includeInactive: true, list2);
		if (list2.Count > 0)
		{
			foreach (LGraphicMaterialFollowSetter item2 in list2)
			{
				if (!(item2 == this) && !(item2.FollowSetter != this))
				{
					item2.FollowSetter = null;
				}
			}
		}
		ListPool2<LGraphicMaterialFollowSetter>.Release(list2);
	}

	public virtual void SetMaterialDirty()
	{
		ReleaseAllMaskMaterials();
		if (m_MaskableGraphic == null)
		{
			m_MaskableGraphic = GetComponent<MaskableGraphic>();
		}
		if (m_MaskableGraphic != null)
		{
			m_MaskableGraphic.SetMaterialDirty();
		}
		if (m_Follows.Count <= 0)
		{
			return;
		}
		foreach (LGraphicMaterialFollowSetter follow in m_Follows)
		{
			if (follow != null)
			{
				follow.SetMaterialDirty();
			}
		}
	}

	public Material GetModifiedMaterial(Material baseMaterial)
	{
		Material material = CreateModifiedMaterial(baseMaterial);
		if (material != baseMaterial)
		{
			if (m_MaskMaterials.TryGetValue(baseMaterial, out var value))
			{
				ReleaseModifiedMaterial(value);
			}
			m_MaskMaterials.set_Item(baseMaterial, material);
		}
		return material;
	}

	public void AddFollow(LGraphicMaterialFollowSetter setter)
	{
		m_Follows.Add(setter);
	}

	public void RemoveFollow(LGraphicMaterialFollowSetter setter)
	{
		m_Follows.Remove(setter);
	}

	public abstract Material CreateModifiedMaterial(Material baseMaterial);

	public abstract void ReleaseModifiedMaterial(Material baseMaterial);

	protected virtual void Awake()
	{
		SetChildrenDirty();
	}

	protected virtual void OnDestroy()
	{
		ReleaseAllMaskMaterials();
	}

	private void ReleaseAllMaskMaterials()
	{
		foreach (KeyValuePair<Material, Material> maskMaterial in m_MaskMaterials)
		{
			if (maskMaterial.Value != null)
			{
				ReleaseModifiedMaterial(maskMaterial.Value);
			}
		}
		m_MaskMaterials.Clear();
	}
}
