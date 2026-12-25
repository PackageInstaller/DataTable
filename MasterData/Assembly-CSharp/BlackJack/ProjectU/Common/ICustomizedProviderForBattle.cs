using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICustomizedProviderForBattle
{
	IEnumerable<BattleType> _0024Rld();

	bool _0024sld(BattleType p1, out int p2);

	IEnumerable<int> _0024Sld(BattleType p1);

	BattleBase _0024tld(BattleType p1, IPropertiesCalculaterPool p2 = null);

	void _0024Tld(BattleType p1);

	void _0024uld(BattleType p1, out int p2);

	BattleCamp _0024Uld(BattleType p1);

	bool _0024vld(BattleType p1);

	bool _0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3);

	bool _0024ykd(BattleType p1);

	bool _0024Ykd(BattleType p1, int p2, out int p3);

	void _0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5);

	void _0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4);

	void _0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4);

	void _0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4);

	IEnumerable<int> _0024yld(BattleType p1);
}
