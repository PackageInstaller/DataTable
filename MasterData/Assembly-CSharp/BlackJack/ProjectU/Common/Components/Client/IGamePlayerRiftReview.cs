using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRiftReview : IGamePlayerRiftReviewBase
{
	void _0024Ivd(int _1);

	void _0024jvd(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, List<RiftReviewSectionInfo> _1);

	void _0024Jvd(RiftChapterDifficult _1, out ItemInfo _1, out int _1, out int _1);

	void _0024kvd(int _1, out ItemInfo _1, out int _1, out int _1);

	void _0024Kvd(int _1);

	bool _0024lvd(int _1, out int _1, out int _1);
}
