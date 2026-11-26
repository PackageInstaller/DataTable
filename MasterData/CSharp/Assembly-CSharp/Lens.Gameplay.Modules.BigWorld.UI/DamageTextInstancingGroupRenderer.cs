using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextInstancingGroupRenderer
{
	public Mesh mesh;

	public Material material;

	private BaseDamageTextInstancingGroup m_damageTextGroup;

	public void BatchRender()
	{
		if (m_damageTextGroup != null)
		{
			float deltaTime = Time.deltaTime;
			m_damageTextGroup.Renderer(deltaTime);
		}
	}

	public void OnReset()
	{
		m_damageTextGroup.ClearDamage();
	}

	public void InitInstancing(Mesh _mesh, Material _material, EDamageTextMaterialType type)
	{
		m_damageTextGroup = new DamageUVTextInstancingGroup();
		mesh = _mesh;
		material = _material;
		m_damageTextGroup.Initialize(mesh, material);
	}

	public void Clear()
	{
		m_damageTextGroup.ClearDamage();
	}

	public void OnAdd(List<DamageTextData> datas)
	{
		if (datas != null && datas.Count > 0)
		{
			for (int i = 0; i < datas.Count; i++)
			{
				DamageTextData damageTextData = datas.get_Item(i);
				DamageText damageText = ClassManager.Get<DamageText>();
				damageText.Set(damageTextData);
				m_damageTextGroup.AddDamageText(damageText);
			}
			m_damageTextGroup.Sort();
		}
	}
}
