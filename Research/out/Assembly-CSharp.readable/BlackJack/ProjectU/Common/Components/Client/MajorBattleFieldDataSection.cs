using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class MajorBattleFieldDataSection : MajorBattleFieldDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		if (!(p1 is MajorBattleFieldDataSectionNtf { State: not null, Version: <=65535u } majorBattleFieldDataSectionNtf))
		{
			throw new ArgumentException("Invalid MajorBattleField snapshot", "objData");
		}
		Dictionary<int, MajorBattleFieldEntryInfo> entries = PBTransformer._0024scB(majorBattleFieldDataSectionNtf.State);
		_0024PCb((ushort)majorBattleFieldDataSectionNtf.Version, (ushort)majorBattleFieldDataSectionNtf.Version);
		Entries = entries;
	}
}
