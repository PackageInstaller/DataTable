using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITaiWuXiShuaiDataContainerBase
{
	TaiWuXiShuaiEntryInfo _0024SBE(int _1);

	bool _0024tBE(int _1);

	bool _0024TBE(int _1);

	IEnumerable<TaiWuXiShuaiEntryInfo> _0024uBE();

	bool _0024UBE(int _1);

	void _0024vBE(int _1);

	void _0024VBE(int _1, int _1);

	TaiWuXiShuaiCatchNodeState _0024wBE(int _1, int _1);

	TaiWuXiShuaiCatchNodeState _0024WBE(int _1, int _1, int _1, int _1);

	void _0024xBE(int _1, TaiWuXiShuaiCatchNodeState _1);

	TaiWuXiShuaiCricketInfo _0024XBE(int _1, long _1);

	IEnumerable<TaiWuXiShuaiCricketInfo> _0024yBE(int _1);

	int _0024YBE(int _1);

	IReadOnlyList<long> _0024zBE(int _1);

	void _0024ZBE(int _1, IEnumerable<long> _1);

	int _0024acE(int _1, int _1);

	void _0024AcE(int _1, int _1, int _1);

	void _0024bcE(int _1, int _1, int _1);

	bool _0024BcE(int _1, int _1, int _1);

	long _0024ccE(int _1);

	void _0024CcE(int _1, TaiWuXiShuaiCricketInfo _1);

	void _0024dcE(int _1, TaiWuXiShuaiCricketInfo _1);

	bool _0024DcE(int _1, long _1);

	bool _0024ecE(int _1, TaiWuXiShuaiCricketInfo _1, int _1);

	int _0024EcE(int _1);

	bool _0024fcE(int _1, int _1);

	void _0024FcE(int _1, int _1);

	bool _0024gcE(int _1, int _1);

	void _0024GcE(int _1, int _1);

	bool _0024hcE(int _1, int _1);

	void _0024HcE(int _1, int _1);

	void _0024icE(int _1, TaiWuXiShuaiCaptureSessionInfo _1);

	TaiWuXiShuaiCaptureSessionInfo _0024IcE(int _1);

	void _0024jcE(int _1);
}
