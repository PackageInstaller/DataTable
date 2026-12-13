using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PushDataSectionBase : DataSection
{
	public readonly HashSet<SystemPushType> m_openPushTypes = new HashSet<SystemPushType>();

	public readonly HashSet<SystemPushType> m_newPushTypes = new HashSet<SystemPushType>();

	public bool m_isAlreadyGotReward;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Push;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_openPushTypes.Clear();
		m_newPushTypes.Clear();
	}
}
