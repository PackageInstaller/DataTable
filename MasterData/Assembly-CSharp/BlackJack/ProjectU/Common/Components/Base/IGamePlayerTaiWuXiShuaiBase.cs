using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTaiWuXiShuaiBase
{
	bool _0024REe(int _1, out int _1);

	bool _0024sEe(int _1, int _1, out int _1);

	bool _0024SEe(int _1, int _1, int _1, out int _1);

	bool _0024tEe(int _1, int _1, int _1, out int _1);

	bool _0024TEe(int _1, int _1, int _1, out int _1);

	bool _0024uEe(int _1, long _1, int _1, out int _1);

	bool _0024UEe(int _1, long _1, int _1, out int _1);

	bool _0024vEe(int _1, long _1, out int _1);

	bool _0024VEe(int _1, IReadOnlyList<long> _1, out int _1);

	bool _0024wEe(int _1, out int _1);

	bool _0024WEe(int _1, IReadOnlyList<long> _1, out int _1);

	bool _0024xEe(int _1, long _1, out int _1);

	bool _0024XEe(int _1, int _1, out int _1);

	bool _0024yEe(int _1, int _1, int _1, out int _1);

	bool _0024YEe(int _1, int _1, int _1, out int _1);

	bool _0024zEe(int _1, int _1, int _1, out int _1);

	ConfigDataTaiWuXiShuaiEntryInfo _0024ZEe(int _1);

	TaiWuXiShuaiEntryInfo _0024afe(int _1);

	IReadOnlyList<long> _0024Afe(int _1);

	TaiWuXiShuaiCaptureSessionInfo _0024bfe(int _1);

	IEnumerable<TaiWuXiShuaiEntryInfo> _0024Bfe();

	int _0024cfe(int _1, int _1, int _1);

	int _0024Cfe(int _1);

	bool _0024dfe(int _1, int _1);

	bool _0024Dfe(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, ConfigDataTaiWuXiShuaiMasterNodeInfo _1, out TaiWuXiShuaiBattleCalcResult _1, out int _1);

	bool _0024efe(int _1, out int _1);
}
