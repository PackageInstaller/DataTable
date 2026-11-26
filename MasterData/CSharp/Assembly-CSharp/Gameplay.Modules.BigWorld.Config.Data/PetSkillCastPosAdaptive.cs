using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Config.Data;

[CreateAssetMenu(fileName = "PetSkillCastPosAdaptive", menuName = "MyCustomMenu/PetSkillCastPosConfig")]
public class PetSkillCastPosAdaptive : ScriptableObject
{
	[SerializeField]
	public List<SkillCastPosAdaptiveData> Datas;

	private Dictionary<int, SkillCastPosAdaptiveData> m_dataDict;

	public bool TryGetValue(int id, out SkillCastPosAdaptiveData data)
	{
		if (m_dataDict == null)
		{
			m_dataDict = new Dictionary<int, SkillCastPosAdaptiveData>();
			foreach (SkillCastPosAdaptiveData data2 in Datas)
			{
				m_dataDict.set_Item(data2.followedId, data2);
			}
		}
		return m_dataDict.TryGetValue(id, out data);
	}
}
