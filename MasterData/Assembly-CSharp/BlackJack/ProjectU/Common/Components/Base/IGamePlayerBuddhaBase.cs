using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBuddhaBase
{
	bool _0024lFD(int _1, int _1, out int _1);

	void _0024LFD(int _1, int _1);

	bool _0024mFD(int _1, List<int> _1, List<int> _1, out int _1);

	void _0024MFD(int _1, List<int> _1, List<int> _1);

	void _0024nFD(int _1, bool _1, BattleResultStatInfo _1, int _1);

	ILBOperationalActivityBase _0024TFD(int _1);

	int _0024uFD(int _1);

	List<int> _0024VFD(int _1);

	List<int> _0024wFD(int _1);

	int _0024RFD(int _1);

	int _0024QFD(int _1);

	int _0024rFD(int _1);

	int _0024pFD(int _1);

	BuddhaUnitInfo _0024PFD(int _1);

	BuddhaLevelInfo _0024qFD(int _1);

	bool _0024SFD(int _1, out int _1);

	BuddhaHighestInfo _0024tFD(OldRegionCopyBattleType _1);
}
