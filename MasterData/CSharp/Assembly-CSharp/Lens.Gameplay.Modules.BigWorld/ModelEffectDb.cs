using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ModelEffectDb : ScriptableObject
{
	[SerializeField]
	private List<ModelEffectInfo> m_infoList = new List<ModelEffectInfo>();

	public ModelEffectInfo FindEffect(string eName)
	{
		for (int i = 0; i < m_infoList.Count; i++)
		{
			ModelEffectInfo modelEffectInfo = m_infoList.get_Item(i);
			if (modelEffectInfo.effectName == eName)
			{
				return modelEffectInfo;
			}
		}
		return null;
	}
}
