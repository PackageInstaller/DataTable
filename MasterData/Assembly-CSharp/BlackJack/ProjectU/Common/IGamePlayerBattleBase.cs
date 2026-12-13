using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerBattleBase
{
	BattleType _0024iJd();

	int _0024IJd(int _1);

	int[] _0024jJd();

	void _0024JJd(BattleType _1, params int[] _1);

	int _0024kJd();

	void _0024KJd(int _1);

	ControllerId _0024lJd();

	bool _0024LJd(ControllerId _1);

	void _0024mJd(ControllerId _1);

	void _0024MJd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1);

	bool _0024OJd(out int _1);

	void _0024PJd();

	List<int> _0024qJd();

	List<int> _0024QJd();

	BattleFormationArchiveInfo _0024rJd(BattleFormationArchiveType _1);

	void _0024RJd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	int _0024sJd();

	bool _0024SJd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1);

	bool _0024tJd(BattleRecord _1, out int _1, out BattleResultStatInfo _1);

	BattleBase _0024Lkd(BattleType _1, IPropertiesCalculaterPool _1 = null);

	ulong _0024TJd();

	void _0024uJd(ulong _1);

	bool _0024UJd();

	void _0024vJd(bool _1);

	PlayerEnvironmentInfo _0024ekd(BattleType _1, params int[] _1);

	IEnumerable<int> _0024Ekd(BattleType _1, params int[] _1);

	void _0024fkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<int> _1, out List<int> _1);

	void _0024Fkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<ParticularBufInfo> _1, out List<ParticularBufInfo> _1);

	void _0024gkd(BattleType _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1);

	IEnumerable<int> _0024VJd(BattleType _1);

	bool _0024wJd(int _1);

	bool _0024YJd(int _1);

	int _0024Gkd(int _1);

	int _0024hkd(ConfigDataBattleSceneInfo _1);

	ISouShenProviderForBattle _0024kkd(BattleType _1);

	ICustomizedFaBaoProviderForBattle _0024lkd(BattleType _1);

	bool _0024mkd();

	List<BotGameAidBattleInfo> _0024Mkd(bool _1);

	bool _0024nkd(string _1, CharInstanceInfo _1, out int _1);

	bool _0024Nkd(List<string> _1, out int _1);

	bool _0024okd(List<string> _1, out int _1);

	List<Dictionary<string, object>> _0024Okd();

	bool _0024pkd(BattleType _1);
}
