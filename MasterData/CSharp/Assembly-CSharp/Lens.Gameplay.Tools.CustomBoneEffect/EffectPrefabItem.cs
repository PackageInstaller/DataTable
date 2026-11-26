using System;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

[Serializable]
public class EffectPrefabItem
{
	public string name;

	public GameObject m_effectPrefab;

	public string path;

	public string guid;

	public EffectPrefabItem(UnityEngine.Object item)
	{
		name = item.name;
		SetItem(item);
	}

	public void SetItem(UnityEngine.Object item)
	{
	}

	public GameObject GetPrefab()
	{
		_ = Define.projectType;
		return m_effectPrefab;
	}
}
