using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompSelfBuildSectBase : IGamePlayerComp, IGamePlayerSelfBuildSectBase
{
	IEnumerable<IStaticActor> _0024efe();

	void _0024Efe(int _1);

	void _0024ffe(int _1);

	SBSectHuanShouPrefabInstance _0024tfe(int _1);

	bool _0024Ffe(out int _1);

	void _0024Ofe(int _1);

	bool _0024pfe(int _1, int _1, out int _1);

	bool _0024Pfe(int _1, out int _1);

	void _0024Qfe(int _1);

	void _0024rfe();

	void _0024Rfe(int _1);

	int _0024sfe(Predicate<SBSectHuanShouCrystalItemInfo> _1);

	int _0024Sfe();

	IEnumerable<SBSectOrganInfo> _0024Vfe();

	int _0024wfe(int _1, Predicate<SBSectDefenceOrganInfo> _1);

	void _0024Wfe(int _1, SBSectOrganSurgeryState _1);

	void _0024xfe(int _1, int _1);
}
