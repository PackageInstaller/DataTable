using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompAction : IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	void _0024eMC();

	void _0024iMC(int _1);

	void _0024IMC();

	void _0024fMC();

	void _0024hMC(bool _1);

	void _0024BMC(int _1);

	void _0024cMC(int _1);

	void _0024dMC(bool _1);

	void _0024DMC();

	void _0024ymC(bool _1 = false, BattleActorBase _1 = null);

	void _0024YmC(bool _1 = false, BattleActorBase _1 = null);

	void _0024zmC(int _1, bool _1 = false);

	void _0024bMC(int _1, IEnumerable<int> _1);

	void _0024aMC(int _1, IEnumerable<int> _1, ActorBufBase _1);

	void _0024AMC(int _1);

	void _0024ZmC(int _1);

	void _0024EMC();

	void _0024HMC(string _1 = "");

	void _0024GMC();

	void _0024CMC(int _1);

	void _0024FMC();

	void _0024gMC();
}
