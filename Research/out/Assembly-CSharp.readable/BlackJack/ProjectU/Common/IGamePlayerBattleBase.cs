using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerBattleBase
{
	BattleType _0024kKd();

	int _0024KKd(int p1);

	int[] _0024lKd();

	void _0024LKd(BattleType p1, params int[] p2);

	int _0024mKd();

	void _0024MKd(int p1);

	ControllerId _0024nKd();

	bool _0024NKd(ControllerId p1);

	void _0024oKd(ControllerId p1);

	void _0024OKd(string p1, string p2, bool p3, CharInstanceInfo p4, long p5);

	bool _0024QKd(out int p1);

	void _0024RKd();

	List<int> _0024sKd();

	List<int> _0024SKd();

	BattleFormationArchiveInfo _0024tKd(BattleFormationArchiveType p1);

	void _0024TKd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5);

	int _0024uKd();

	bool _0024UKd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5, out int p6);

	bool _0024vKd(BattleRecord p1, out int p2, out BattleResultStatInfo p3);

	BattleBase _0024Nld(BattleType p1, IPropertiesCalculaterPool p2 = null);

	ulong _0024VKd();

	void _0024wKd(ulong p1);

	bool _0024WKd();

	void _0024xKd(bool p1);

	PlayerEnvironmentInfo _0024gld(BattleType p1, params int[] p2);

	IEnumerable<int> _0024Gld(BattleType p1, params int[] p2);

	void _0024hld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, out List<int> p3, out List<int> p4);

	void _0024Hld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, out List<ParticularBufInfo> p3, out List<ParticularBufInfo> p4);

	void _0024ild(BattleType p1, out Dictionary<int, int> p2, out Dictionary<int, int> p3, out Dictionary<int, int> p4, out Dictionary<int, int> p5);

	IEnumerable<int> _0024XKd(BattleType p1);

	bool _0024yKd(int p1);

	bool _0024Ald(int p1);

	int _0024Ild(int p1);

	int _0024jld(ConfigDataBattleSceneInfo p1);

	ISouShenProviderForBattle _0024mld(BattleType p1);

	ICustomizedFaBaoProviderForBattle _0024nld(BattleType p1);

	bool _0024old();

	List<BotGameAidBattleInfo> _0024Old(bool p1);

	bool _0024pld(string p1, CharInstanceInfo p2, out int p3);

	bool _0024Pld(List<string> p1, out int p2);

	bool _0024qld(List<string> p1, out int p2);

	List<Dictionary<string, object>> _0024Qld();

	bool _0024rld(BattleType p1);
}
