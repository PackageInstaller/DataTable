using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICustomizedProviderForBattle
{
	IEnumerable<BattleType> _0024nFd();

	bool _0024NFd(BattleType _1, out int _1);

	IEnumerable<int> _0024oFd(BattleType _1);

	BattleBase _0024OFd(BattleType _1, IPropertiesCalculaterPool _1 = null);

	void _0024pFd(BattleType _1);

	void _0024PFd(BattleType _1, out int _1);

	BattleCamp _0024qFd(BattleType _1);

	bool _0024QFd(BattleType _1);

	bool _0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1);

	bool _0024uEd(BattleType _1);

	bool _0024UEd(BattleType _1, int _1, out int _1);

	void _0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1);

	void _0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1);

	void _0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1);

	void _0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1);

	IEnumerable<int> _0024TFd(BattleType _1);
}
