using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.EditorTool.DebugAutoGenerate;

public class DebugAutoGenerateBehavior : MonoBehaviour
{
	public DebugAutoGenerateAsset m_DebugAutoGenerateAsset;

	private List<int> m_AOISIDList = new List<int>();

	private bool m_HaveGenerated;

	public void Generate()
	{
		if (m_HaveGenerated || !m_DebugAutoGenerateAsset)
		{
			return;
		}
		m_HaveGenerated = true;
		m_AOISIDList.Clear();
		foreach (DebugAutoGenerateItem item in m_DebugAutoGenerateAsset.items)
		{
			int num = Mathf.Max(1, item.numX);
			int num2 = Mathf.Max(1, item.numY);
			int num3 = Mathf.Max(1, item.numZ);
			for (int i = 0; i < num; i++)
			{
				float x = Mathf.Lerp(item.startPosition.x, item.endPosition.x, (float)i * 1f / (float)num);
				for (int j = 0; j < num3; j++)
				{
					float z = Mathf.Lerp(item.startPosition.z, item.endPosition.z, (float)j * 1f / (float)num3);
					for (int k = 0; k < num2; k++)
					{
						float y = Mathf.Lerp(item.startPosition.y, item.endPosition.y, (float)k * 1f / (float)num2);
						AOIBaseInfo baseData = new AOIBaseInfo
						{
							pos = new Vector3(x, y, z),
							isAlways = false,
							logicType = EAOILogicType.Item,
							createSource = EAOIItemCreateSource.Debug
						};
						WorldInstanceCreationData createData = new WorldInstanceCreationData
						{
							spawnerId = item.spawnerID,
							pos = baseData.pos,
							rot = Quaternion.identity,
							scale = Vector3.one,
							objectType = EWorldObjectType.Item,
							basicType = EWorldBasicType.Item,
							loadPriority = LoadPriority.High
						};
						m_AOISIDList.Add(AzurWorld.AOI.CreateWorldEntity(baseData, createData));
					}
				}
			}
		}
	}

	public void Recycle()
	{
		if (!m_HaveGenerated || !m_DebugAutoGenerateAsset)
		{
			return;
		}
		m_HaveGenerated = false;
		foreach (int aOISID in m_AOISIDList)
		{
			AzurWorld.AOI.RemoveItem(aOISID);
		}
		m_AOISIDList.Clear();
	}
}
