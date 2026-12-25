using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCloudGallery : IGamePlayerCloudGalleryBase
{
	void _0024Dwd(int p1);

	void _0024ewd(int p1, List<int> p2);

	void _0024Ewd(int p1, int p2);

	void _0024fwd(int p1, BattleRecord p2, BattleStatisticsInfo p3, List<int> p4);

	void _0024Fwd(int p1, List<BagItem> p2);

	int _0024gwd(int p1);

	bool _0024Gwd(int p1, out int p2);

	IEnumerable<CloudGalleryLevelInfo> _0024hwd(int p1);

	bool _0024Hwd(int p1, out int p2);

	int _0024iwd(int p1);

	bool _0024Iwd(int p1, int p2);

	int _0024jwd(int p1, int p2);
}
