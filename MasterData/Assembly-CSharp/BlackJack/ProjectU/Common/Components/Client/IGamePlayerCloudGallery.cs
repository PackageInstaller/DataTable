using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCloudGallery : IGamePlayerCloudGalleryBase
{
	void _0024Xqd(int _1);

	void _0024yqd(int _1, List<int> _1);

	void _0024Yqd(int _1, int _1);

	void _0024zqd(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1);

	void _0024Zqd(int _1, List<BagItem> _1);

	int _0024aQd(int _1);

	bool _0024AQd(int _1, out int _1);

	IEnumerable<CloudGalleryLevelInfo> _0024bQd(int _1);

	bool _0024BQd(int _1, out int _1);

	int _0024cQd(int _1);

	bool _0024CQd(int _1, int _1);

	int _0024dQd(int _1, int _1);
}
