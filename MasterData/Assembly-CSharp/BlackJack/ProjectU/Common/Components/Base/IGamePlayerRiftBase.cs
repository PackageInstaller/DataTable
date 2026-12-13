using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerRiftBase
{
	RiftBattleLevelInfo _0024vrD(int _1);

	bool _0024VrD(int _1, out int _1);

	bool _0024wrD(int _1, int _1, out int _1);

	bool _0024WrD(int _1, int _1);

	bool _0024xrD(int _1, int _1, out int _1);

	bool _0024XrD(int _1, out int _1);

	bool _0024yrD(int _1, out int _1);

	bool _0024YrD(int _1);

	int _0024zrD(int _1);

	bool _0024ZrD(int _1, List<BagItem> _1, out int _1);

	bool _0024aRD(int _1);

	int _0024ARD();

	int _0024bRD();

	int _0024BRD();

	int _0024cRD();

	ConfigDataRiftUnrealSeaInfo _0024CRD();

	bool _0024dRD(int _1);

	bool _0024DRD(int _1, out int _1);
}
