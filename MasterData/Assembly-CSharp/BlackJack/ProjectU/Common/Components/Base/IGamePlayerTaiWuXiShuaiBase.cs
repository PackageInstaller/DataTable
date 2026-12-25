using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTaiWuXiShuaiBase
{
	bool _0024age(int p1, out int p2);

	bool _0024Age(int p1, int p2, out int p3);

	bool _0024bge(int p1, int p2, int p3, out int p4);

	bool _0024Bge(int p1, int p2, int p3, out int p4);

	bool _0024cge(int p1, int p2, int p3, out int p4);

	bool _0024Cge(int p1, long p2, int p3, out int p4);

	bool _0024dge(int p1, long p2, int p3, out int p4);

	bool _0024Dge(int p1, long p2, out int p3);

	bool _0024ege(int p1, IReadOnlyList<long> p2, out int p3);

	bool _0024Ege(int p1, out int p2);

	bool _0024fge(int p1, IReadOnlyList<long> p2, out int p3);

	bool _0024Fge(int p1, long p2, out int p3);

	bool _0024gge(int p1, int p2, out int p3);

	bool _0024Gge(int p1, int p2, int p3, out int p4);

	bool _0024hge(int p1, int p2, int p3, out int p4);

	bool _0024Hge(int p1, int p2, int p3, out int p4);

	ConfigDataTaiWuXiShuaiEntryInfo _0024ige(int p1);

	TaiWuXiShuaiEntryInfo _0024Ige(int p1);

	IReadOnlyList<long> _0024jge(int p1);

	TaiWuXiShuaiCaptureSessionInfo _0024Jge(int p1);

	IEnumerable<TaiWuXiShuaiEntryInfo> _0024kge();

	int _0024Kge(int p1, int p2, int p3);

	int _0024lge(int p1);

	bool _0024Lge(int p1, int p2);

	bool _0024mge(IReadOnlyList<TaiWuXiShuaiCricketInfo> p1, ConfigDataTaiWuXiShuaiMasterNodeInfo p2, out TaiWuXiShuaiBattleCalcResult p3, out int p4);

	bool _0024Mge(int p1, out int p2);
}
