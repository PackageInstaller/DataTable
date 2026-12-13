using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITaiWuXiShuaiDataContainerBase
{
	TaiWuXiShuaiEntryInfo _0024bIE(int _1);

	bool _0024BIE(int _1);

	bool _0024cIE(int _1);

	IEnumerable<TaiWuXiShuaiEntryInfo> _0024CIE();

	bool _0024dIE(int _1);

	void _0024DIE(int _1);

	void _0024eIE(int _1, int _1);

	TaiWuXiShuaiCatchNodeState _0024EIE(int _1, int _1);

	TaiWuXiShuaiCatchNodeState _0024fIE(int _1, int _1, int _1, int _1);

	void _0024FIE(int _1, TaiWuXiShuaiCatchNodeState _1);

	TaiWuXiShuaiCricketInfo _0024gIE(int _1, long _1);

	IEnumerable<TaiWuXiShuaiCricketInfo> _0024GIE(int _1);

	int _0024hIE(int _1);

	IReadOnlyList<long> _0024HIE(int _1);

	void _0024iIE(int _1, IEnumerable<long> _1);

	int _0024IIE(int _1, int _1);

	void _0024jIE(int _1, int _1, int _1);

	void _0024JIE(int _1, int _1, int _1);

	bool _0024kIE(int _1, int _1, int _1);

	long _0024KIE(int _1);

	void _0024lIE(int _1, TaiWuXiShuaiCricketInfo _1);

	void _0024LIE(int _1, TaiWuXiShuaiCricketInfo _1);

	bool _0024mIE(int _1, long _1);

	bool _0024MIE(int _1, TaiWuXiShuaiCricketInfo _1, int _1);

	int _0024nIE(int _1);

	bool _0024NIE(int _1, int _1);

	void _0024oIE(int _1, int _1);

	bool _0024OIE(int _1, int _1);

	void _0024pIE(int _1, int _1);

	bool _0024PIE(int _1, int _1);

	void _0024qIE(int _1, int _1);

	void _0024QIE(int _1, TaiWuXiShuaiCaptureSessionInfo _1);

	TaiWuXiShuaiCaptureSessionInfo _0024rIE(int _1);

	void _0024RIE(int _1);
}
