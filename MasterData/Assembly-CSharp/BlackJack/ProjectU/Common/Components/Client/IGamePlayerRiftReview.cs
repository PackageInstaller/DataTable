using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRiftReview : IGamePlayerRiftReviewBase
{
	void _0024SZd(int _1);

	void _0024tZd(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, List<RiftReviewSectionInfo> _1);

	void _0024TZd(RiftChapterDifficult _1, out ItemInfo _1, out int _1, out int _1);

	void _0024uZd(int _1, out ItemInfo _1, out int _1, out int _1);

	void _0024UZd(int _1);

	bool _0024vZd(int _1, out int _1, out int _1);
}
