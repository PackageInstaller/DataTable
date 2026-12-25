using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompSelfBuildSectBase : IGamePlayerComp, IGamePlayerSelfBuildSectBase
{
	IEnumerable<IStaticActor> _0024fMe();

	void _0024FMe(int p1);

	void _0024gMe(int p1);

	SBSectHuanShouPrefabInstance _0024uMe(int p1);

	bool _0024GMe(out int p1);

	void _0024PMe(int p1);

	bool _0024qMe(int p1, int p2, out int p3);

	bool _0024QMe(int p1, out int p2);

	void _0024RMe(int p1);

	void _0024sMe();

	void _0024SMe(int p1);

	int _0024tMe(Predicate<SBSectHuanShouCrystalItemInfo> p1);

	int _0024TMe();

	IEnumerable<SBSectOrganInfo> _0024WMe();

	int _0024xMe(int p1, Predicate<SBSectDefenceOrganInfo> p2);

	void _0024XMe(int p1, SBSectOrganSurgeryState p2);

	void _0024yMe(int p1, int p2);
}
