using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITaiWuXiShuaiDataContainerBase
{
	TaiWuXiShuaiEntryInfo _0024RJE(int p1);

	bool _0024sJE(int p1);

	bool _0024SJE(int p1);

	IEnumerable<TaiWuXiShuaiEntryInfo> _0024tJE();

	bool _0024TJE(int p1);

	void _0024uJE(int p1);

	void _0024UJE(int p1, int p2);

	TaiWuXiShuaiCatchNodeState _0024vJE(int p1, int p2);

	TaiWuXiShuaiCatchNodeState _0024VJE(int p1, int p2, int p3, int p4);

	void _0024wJE(int p1, TaiWuXiShuaiCatchNodeState p2);

	TaiWuXiShuaiCricketInfo _0024WJE(int p1, long p2);

	IEnumerable<TaiWuXiShuaiCricketInfo> _0024xJE(int p1);

	int _0024XJE(int p1);

	IReadOnlyList<long> _0024yJE(int p1);

	void _0024YJE(int p1, IEnumerable<long> p2);

	int _0024zJE(int p1, int p2);

	void _0024ZJE(int p1, int p2, int p3);

	void _0024akE(int p1, int p2, int p3);

	bool _0024AkE(int p1, int p2, int p3);

	long _0024bkE(int p1);

	void _0024BkE(int p1, TaiWuXiShuaiCricketInfo p2);

	void _0024ckE(int p1, TaiWuXiShuaiCricketInfo p2);

	bool _0024CkE(int p1, long p2);

	bool _0024dkE(int p1, TaiWuXiShuaiCricketInfo p2, int p3);

	int _0024DkE(int p1);

	bool _0024ekE(int p1, int p2);

	void _0024EkE(int p1, int p2);

	bool _0024fkE(int p1, int p2);

	void _0024FkE(int p1, int p2);

	bool _0024gkE(int p1, int p2);

	void _0024GkE(int p1, int p2);

	void _0024hkE(int p1, TaiWuXiShuaiCaptureSessionInfo p2);

	TaiWuXiShuaiCaptureSessionInfo _0024HkE(int p1);

	void _0024ikE(int p1);
}
