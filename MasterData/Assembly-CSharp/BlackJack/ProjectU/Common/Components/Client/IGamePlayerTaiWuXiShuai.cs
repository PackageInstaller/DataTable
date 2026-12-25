using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTaiWuXiShuai : IGamePlayerTaiWuXiShuaiBase
{
	int _0024eDD();

	void _0024EDD(int p1, int p2, int p3);

	void _0024fDD(TaiWuXiShuaiCaptureStartResult p1);

	void _0024FDD(int p1, TaiWuXiShuaiCaptureToolUseResult p2);

	void _0024gDD(int p1, TaiWuXiShuaiCaptureCommitResult p2);

	void _0024GDD(int p1);

	void _0024hDD(int p1, IEnumerable<long> p2, IEnumerable<BagItem> p3);

	void _0024HDD(int p1, IEnumerable<BagItem> p2);

	void _0024iDD(int p1, IEnumerable<long> p2);

	void _0024IDD(TaiWuXiShuaiIdentifyResult p1);

	void _0024jDD(int p1, int p2, IEnumerable<BagItem> p3);

	void _0024JDD(int p1, int p2, bool p3, IEnumerable<BagItem> p4);

	void _0024kDD(int p1, int p2, IEnumerable<BagItem> p3);
}
