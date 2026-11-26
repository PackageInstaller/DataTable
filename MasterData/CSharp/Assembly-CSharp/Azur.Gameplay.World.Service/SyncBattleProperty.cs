using System.Collections.Generic;
using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service;

public class SyncBattleProperty : IClass
{
	private Dictionary<int, SyncBattlePropertyDataBlock> m_battlePropertyDataBlocks = new Dictionary<int, SyncBattlePropertyDataBlock>();

	public Dictionary<int, SyncBattlePropertyDataBlock> battlePropertyDataBlocks => m_battlePropertyDataBlocks;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		foreach (SyncBattlePropertyDataBlock value in m_battlePropertyDataBlocks.Values)
		{
			ClassManager.Free(value);
		}
		m_battlePropertyDataBlocks.Clear();
	}

	public void SetPropertyValue(List<BattleAttrbuteChangeInfo> attrbuteChangeInfos)
	{
		for (int i = 0; i < attrbuteChangeInfos.Count; i++)
		{
			BattleAttrbuteChangeInfo battleAttrbuteChangeInfo = attrbuteChangeInfos.get_Item(i);
			if (battleAttrbuteChangeInfo.attrValues == null)
			{
				break;
			}
			if (!m_battlePropertyDataBlocks.TryGetValue((int)battleAttrbuteChangeInfo.attrId, out var value))
			{
				value = ClassManager.Get<SyncBattlePropertyDataBlock>();
				value.propertyId = battleAttrbuteChangeInfo.attrId;
				m_battlePropertyDataBlocks.Add((int)battleAttrbuteChangeInfo.attrId, value);
			}
			value.SetPropertyValue(battleAttrbuteChangeInfo.attrValues);
		}
	}

	public bool GetBattlePropertyDataBlock(int attrId, out SyncBattlePropertyDataBlock propertyDataBlock)
	{
		return m_battlePropertyDataBlocks.TryGetValue(attrId, out propertyDataBlock);
	}
}
