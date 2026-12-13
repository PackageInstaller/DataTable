using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTaiWuXiShuaiBase
{
	bool _0024TzD(int _1, out int _1);

	bool _0024uzD(int _1, int _1, out int _1);

	bool _0024UzD(int _1, int _1, int _1, out int _1);

	bool _0024vzD(int _1, int _1, int _1, out int _1);

	bool _0024VzD(int _1, int _1, int _1, out int _1);

	bool _0024wzD(int _1, long _1, int _1, out int _1);

	bool _0024WzD(int _1, long _1, int _1, out int _1);

	bool _0024xzD(int _1, long _1, out int _1);

	bool _0024XzD(int _1, IReadOnlyList<long> _1, out int _1);

	bool _0024yzD(int _1, out int _1);

	bool _0024YzD(int _1, IReadOnlyList<long> _1, out int _1);

	bool _0024zzD(int _1, long _1, out int _1);

	bool _0024ZzD(int _1, int _1, out int _1);

	bool _0024aZD(int _1, int _1, int _1, out int _1);

	bool _0024AZD(int _1, int _1, int _1, out int _1);

	bool _0024bZD(int _1, int _1, int _1, out int _1);

	ConfigDataTaiWuXiShuaiEntryInfo _0024BZD(int _1);

	TaiWuXiShuaiEntryInfo _0024cZD(int _1);

	IReadOnlyList<long> _0024CZD(int _1);

	TaiWuXiShuaiCaptureSessionInfo _0024dZD(int _1);

	IEnumerable<TaiWuXiShuaiEntryInfo> _0024DZD();

	int _0024eZD(int _1, int _1, int _1);

	int _0024EZD(int _1);

	bool _0024fZD(int _1, int _1);

	bool _0024FZD(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, ConfigDataTaiWuXiShuaiMasterNodeInfo _1, out TaiWuXiShuaiBattleCalcResult _1, out int _1);

	bool _0024gZD(int _1, out int _1);
}
