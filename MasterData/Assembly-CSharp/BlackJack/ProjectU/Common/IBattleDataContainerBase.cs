using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleDataContainerBase
{
	BattleProcessInfo _0024Tmd();

	void _0024umd(BattleType _1, params int[] _1);

	int _0024Umd();

	void _0024vmd(int _1);

	ControllerId _0024Vmd();

	void _0024wmd(ControllerId _1);

	void _0024Wmd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1);

	FriendAidBattleInfo _0024xmd();

	void _0024Xmd();

	void _0024ymd();

	void _0024Ymd(string _1, int _1, CharInstanceInfo _1);

	List<BotGameAidBattleInfo> _0024zmd();

	void _0024Zmd(string _1, int _1, bool _1);

	void _0024aMd();

	void _0024AMd();

	List<int> _0024bMd();

	void _0024BMd(int _1);

	bool _0024cMd(int _1);

	void _0024CMd(int _1);

	List<int> _0024dMd();

	void _0024DMd(int _1);

	bool _0024eMd(int _1);

	void _0024EMd(int _1);

	BattleFormationArchiveInfo _0024fMd(BattleFormationArchiveType _1);

	void _0024FMd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	ulong _0024gMd();

	void _0024GMd(ulong _1);
}
