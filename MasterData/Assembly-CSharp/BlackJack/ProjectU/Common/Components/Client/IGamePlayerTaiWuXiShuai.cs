using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTaiWuXiShuai : IGamePlayerTaiWuXiShuaiBase
{
	int _0024sXd();

	void _0024SXd(int _1, int _1, int _1);

	void _0024tXd(TaiWuXiShuaiCaptureStartResult _1);

	void _0024TXd(int _1, TaiWuXiShuaiCaptureToolUseResult _1);

	void _0024uXd(int _1, TaiWuXiShuaiCaptureCommitResult _1);

	void _0024UXd(int _1);

	void _0024vXd(int _1, IEnumerable<long> _1, IEnumerable<BagItem> _1);

	void _0024VXd(int _1, IEnumerable<BagItem> _1);

	void _0024wXd(int _1, IEnumerable<long> _1);

	void _0024WXd(TaiWuXiShuaiIdentifyResult _1);

	void _0024xXd(int _1, int _1, IEnumerable<BagItem> _1);

	void _0024XXd(int _1, int _1, bool _1, IEnumerable<BagItem> _1);

	void _0024yXd(int _1, int _1, IEnumerable<BagItem> _1);
}
