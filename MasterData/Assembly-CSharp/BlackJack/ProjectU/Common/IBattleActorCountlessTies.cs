using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCountlessTies
{
	List<UTuple<BattleActorChar, BattleActorChar>> _0024BKC();

	List<BattleGrid> _0024cKC();

	List<BattleActorChar> _0024CKC(BattleGrid p1);

	bool _0024dKC();

	bool _0024DKC();

	List<BattleActorChar> _0024eKC();
}
