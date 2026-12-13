using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorChangeMaterialContainer : MonoBehaviour
{
	private readonly List<BattleSceneActorChangeMaterial> m_changeMaterials = new List<BattleSceneActorChangeMaterial>();

	public void Init(ActorBase _1)
	{
		m_changeMaterials.Clear();
		BattleSceneActorChangeMaterial[] componentsInChildren = GetComponentsInChildren<BattleSceneActorChangeMaterial>();
		BattleSceneActorChangeMaterial[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Init(_1);
		}
		m_changeMaterials.AddRange(componentsInChildren);
	}

	public void UnInit()
	{
		foreach (BattleSceneActorChangeMaterial changeMaterial in m_changeMaterials)
		{
			changeMaterial.UnInit();
		}
		m_changeMaterials.Clear();
	}

	public void AddChangeMaterial(BattleSceneActorChangeMaterial _1)
	{
		if (!m_changeMaterials.Contains(_1))
		{
			m_changeMaterials.Add(_1);
		}
	}
}
