using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICustomizedProviderForBattle
{
	IEnumerable<BattleType> _0024Pkd();

	bool _0024qkd(BattleType _1, out int _1);

	IEnumerable<int> _0024Qkd(BattleType _1);

	BattleBase _0024rkd(BattleType _1, IPropertiesCalculaterPool _1 = null);

	void _0024Rkd(BattleType _1);

	void _0024skd(BattleType _1, out int _1);

	BattleCamp _0024Skd(BattleType _1);

	bool _0024tkd(BattleType _1);

	bool _0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1);

	bool _0024wjd(BattleType _1);

	bool _0024Wjd(BattleType _1, int _1, out int _1);

	void _0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1);

	void _0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1);

	void _0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1);

	void _0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1);

	IEnumerable<int> _0024wkd(BattleType _1);
}
