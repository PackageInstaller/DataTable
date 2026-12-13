using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompSelfBuildSectBase : IGamePlayerComp, IGamePlayerSelfBuildSectBase
{
	IEnumerable<IStaticActor> _0024qle();

	void _0024Qle(int _1);

	void _0024rle(int _1);

	SBSectHuanShouPrefabInstance _0024fLe(int _1);

	bool _0024Rle(out int _1);

	void _0024ALe(int _1);

	bool _0024bLe(int _1, int _1, out int _1);

	bool _0024BLe(int _1, out int _1);

	void _0024CLe(int _1);

	void _0024dLe();

	void _0024DLe(int _1);

	int _0024eLe(Predicate<SBSectHuanShouCrystalItemInfo> _1);

	int _0024ELe();

	IEnumerable<SBSectOrganInfo> _0024HLe();

	int _0024iLe(int _1, Predicate<SBSectDefenceOrganInfo> _1);

	void _0024ILe(int _1, SBSectOrganSurgeryState _1);

	void _0024jLe(int _1, int _1);
}
