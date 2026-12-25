using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SouShenMapActorChangeMaterialContainer : MonoBehaviour
{
	private readonly List<BattleSceneActorChangeMaterial> m_changeMaterials = new List<BattleSceneActorChangeMaterial>();

	public void Init()
	{
		m_changeMaterials.Clear();
		BattleSceneActorChangeMaterial[] componentsInChildren = GetComponentsInChildren<BattleSceneActorChangeMaterial>();
		BattleSceneActorChangeMaterial[] array = componentsInChildren;
		foreach (BattleSceneActorChangeMaterial obj in array)
		{
			obj.Init(null);
			obj.SetTransparentAlpha(1f, p2: true);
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

	public void SetActorAlpha(float p1)
	{
		foreach (BattleSceneActorChangeMaterial changeMaterial in m_changeMaterials)
		{
			changeMaterial.SetTransparentAlpha(p1);
		}
	}
}
