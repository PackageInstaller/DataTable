using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerBattleBase
{
	BattleType _0024gfd();

	int _0024Gfd(int _1);

	int[] _0024hfd();

	void _0024Hfd(BattleType _1, params int[] _1);

	int _0024ifd();

	void _0024Ifd(int _1);

	ControllerId _0024jfd();

	bool _0024Jfd(ControllerId _1);

	void _0024kfd(ControllerId _1);

	void _0024Kfd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1);

	bool _0024Mfd(out int _1);

	void _0024Nfd();

	List<int> _0024ofd();

	List<int> _0024Ofd();

	BattleFormationArchiveInfo _0024pfd(BattleFormationArchiveType _1);

	void _0024Pfd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	int _0024qfd();

	bool _0024Qfd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1);

	bool _0024rfd(BattleRecord _1, out int _1, out BattleResultStatInfo _1);

	BattleBase _0024jFd(BattleType _1, IPropertiesCalculaterPool _1 = null);

	ulong _0024Rfd();

	void _0024sfd(ulong _1);

	bool _0024Sfd();

	void _0024tfd(bool _1);

	PlayerEnvironmentInfo _0024BFd(BattleType _1, params int[] _1);

	IEnumerable<int> _0024cFd(BattleType _1, params int[] _1);

	void _0024CFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<int> _1, out List<int> _1);

	void _0024dFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<ParticularBufInfo> _1, out List<ParticularBufInfo> _1);

	void _0024DFd(BattleType _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1);

	IEnumerable<int> _0024Tfd(BattleType _1);

	bool _0024ufd(int _1);

	bool _0024Wfd(int _1);

	int _0024eFd(int _1);

	int _0024EFd(ConfigDataBattleSceneInfo _1);

	ISouShenProviderForBattle _0024HFd(BattleType _1);

	ICustomizedFaBaoProviderForBattle _0024IFd(BattleType _1);

	bool _0024JFd();

	List<BotGameAidBattleInfo> _0024kFd(bool _1);

	bool _0024KFd(string _1, CharInstanceInfo _1, out int _1);

	bool _0024lFd(List<string> _1, out int _1);

	bool _0024LFd(List<string> _1, out int _1);

	List<Dictionary<string, object>> _0024mFd();

	bool _0024MFd(BattleType _1);
}
