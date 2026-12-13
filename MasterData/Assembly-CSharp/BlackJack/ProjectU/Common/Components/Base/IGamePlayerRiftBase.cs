using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerRiftBase
{
	RiftBattleLevelInfo _0024MWD(int _1);

	bool _0024nWD(int _1, out int _1);

	bool _0024NWD(int _1, int _1, out int _1);

	bool _0024oWD(int _1, int _1);

	bool _0024OWD(int _1, int _1, out int _1);

	bool _0024pWD(int _1, out int _1);

	bool _0024PWD(int _1, out int _1);

	bool _0024qWD(int _1);

	int _0024QWD(int _1);

	bool _0024rWD(int _1, List<BagItem> _1, out int _1);

	bool _0024RWD(int _1);

	int _0024sWD();

	int _0024SWD();

	int _0024tWD();

	int _0024TWD();

	ConfigDataRiftUnrealSeaInfo _0024uWD();

	bool _0024UWD(int _1);

	bool _0024vWD(int _1, out int _1);
}
