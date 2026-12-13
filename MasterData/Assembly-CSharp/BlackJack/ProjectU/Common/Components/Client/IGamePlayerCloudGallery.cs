using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCloudGallery : IGamePlayerCloudGalleryBase
{
	void _0024Bvd(int _1);

	void _0024cvd(int _1, List<int> _1);

	void _0024Cvd(int _1, int _1);

	void _0024dvd(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1);

	void _0024Dvd(int _1, List<BagItem> _1);

	int _0024evd(int _1);

	bool _0024Evd(int _1, out int _1);

	IEnumerable<CloudGalleryLevelInfo> _0024fvd(int _1);

	bool _0024Fvd(int _1, out int _1);

	int _0024gvd(int _1);

	bool _0024Gvd(int _1, int _1);

	int _0024hvd(int _1, int _1);
}
