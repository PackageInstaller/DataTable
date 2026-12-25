using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRiftReview : IGamePlayerRiftReviewBase
{
	void _0024UAD(int p1);

	void _0024vAD(int p1, bool p2, List<int> p3, List<int> p4, BattleRecord p5, List<RiftReviewSectionInfo> p6);

	void _0024VAD(RiftChapterDifficult p1, out ItemInfo p2, out int p3, out int p4);

	void _0024wAD(int p1, out ItemInfo p2, out int p3, out int p4);

	void _0024WAD(int p1);

	bool _0024xAD(int p1, out int p2, out int p3);
}
