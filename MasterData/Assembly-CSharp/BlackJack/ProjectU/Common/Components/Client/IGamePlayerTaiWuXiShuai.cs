using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTaiWuXiShuai : IGamePlayerTaiWuXiShuaiBase
{
	int _0024cCD();

	void _0024CCD(int _1, int _1, int _1);

	void _0024dCD(TaiWuXiShuaiCaptureStartResult _1);

	void _0024DCD(int _1, TaiWuXiShuaiCaptureToolUseResult _1);

	void _0024eCD(int _1, TaiWuXiShuaiCaptureCommitResult _1);

	void _0024ECD(int _1);

	void _0024fCD(int _1, IEnumerable<long> _1, IEnumerable<BagItem> _1);

	void _0024FCD(int _1, IEnumerable<BagItem> _1);

	void _0024gCD(int _1, IEnumerable<long> _1);

	void _0024GCD(TaiWuXiShuaiIdentifyResult _1);

	void _0024hCD(int _1, int _1, IEnumerable<BagItem> _1);

	void _0024HCD(int _1, int _1, bool _1, IEnumerable<BagItem> _1);

	void _0024iCD(int _1, int _1, IEnumerable<BagItem> _1);
}
