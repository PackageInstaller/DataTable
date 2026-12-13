using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class HotSpringDataSection : HotSpringDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		HotSpringDataSectionNtf hotSpringDataSectionNtf = _1 as HotSpringDataSectionNtf;
		_0024Kcb((ushort)hotSpringDataSectionNtf.Version, (ushort)hotSpringDataSectionNtf.Version);
		foreach (KeyValuePair<int, int> levelScore in hotSpringDataSectionNtf.LevelScores)
		{
			m_levelScores.Add(levelScore.Key, levelScore.Value);
		}
		foreach (ProHotSpringRoleInfo roleInfo in hotSpringDataSectionNtf.RoleInfos)
		{
			HotSpringRoleInfo hotSpringRoleInfo = PBTransformer._0024xbB(roleInfo);
			m_roleInfos.Add(hotSpringRoleInfo.RoleId, hotSpringRoleInfo);
		}
		StartLevelId = hotSpringDataSectionNtf.StartLevelId;
		StartRandomSeed = hotSpringDataSectionNtf.StartRandomSeed;
		foreach (int randomRole in hotSpringDataSectionNtf.RandomRoles)
		{
			m_randomRoles.Add(randomRole);
		}
	}
}
