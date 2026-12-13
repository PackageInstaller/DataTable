using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PushDataSection : PushDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		PushInfoDataSectionNtf pushInfoDataSectionNtf = _1 as PushInfoDataSectionNtf;
		_0024kcb((ushort)pushInfoDataSectionNtf.Version);
		m_isAlreadyGotReward = pushInfoDataSectionNtf.IsAlreadyGotReward;
		foreach (int pushType in pushInfoDataSectionNtf.PushTypes)
		{
			m_openPushTypes.Add((SystemPushType)pushType);
		}
	}
}
