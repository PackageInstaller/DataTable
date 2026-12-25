using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerRiftBase
{
	RiftBattleLevelInfo _0024OXD(int p1);

	bool _0024pXD(int p1, out int p2);

	bool _0024PXD(int p1, int p2, out int p3);

	bool _0024qXD(int p1, int p2);

	bool _0024QXD(int p1, int p2, out int p3);

	bool _0024rXD(int p1, out int p2);

	bool _0024RXD(int p1, out int p2);

	bool _0024sXD(int p1);

	int _0024SXD(int p1);

	bool _0024tXD(int p1, List<BagItem> p2, out int p3);

	bool _0024TXD(int p1);

	int _0024uXD();

	int _0024UXD();

	int _0024vXD();

	int _0024VXD();

	ConfigDataRiftUnrealSeaInfo _0024wXD();

	bool _0024WXD(int p1);

	bool _0024xXD(int p1, out int p2);
}
