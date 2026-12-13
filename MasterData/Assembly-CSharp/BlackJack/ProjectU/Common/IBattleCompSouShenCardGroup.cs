using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSouShenCardGroup : IBattleCompBase, ISouShenBattleEventListener, IBattlePlayerCardGroupEnv, IBattleSouShenCardEnv, IBattleSouShenCardGroup
{
	void _0024KVC(ControllerId _1, SouShenCardGroupInfo _1);

	void _0024lVC();

	void _0024LVC(ControllerId _1, List<BattleSouShenCard> _1, SouShenCardSrcType _1);

	void _0024mVC(ControllerId _1, List<BattleSouShenCard> _1);

	void _0024MVC(ControllerId _1, BattleSouShenCard _1);

	void _0024nVC(ControllerId _1, BattleSouShenCard _1);

	void _0024NVC(ControllerId _1, BattleSouShenCard _1);

	void _0024oVC(ControllerId _1, List<int> _1);

	bool _0024OVC(ControllerId _1, List<int> _1, out int _1);

	void _0024pVC(ControllerId _1, int _1);

	void _0024PVC(ControllerId _1);

	ControllerId _0024qVC(ControllerId _1);

	void _0024QVC(ControllerId _1, IEnumerable<int> _1);

	List<int> _0024rVC(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1);

	void _0024RVC(ControllerId _1, int _1, out int _1);

	void _0024sVC(ControllerId _1, BattleSouShenCard _1);

	void _0024SVC(ControllerId _1, FightCmd _1, BattleSouShenCard _1);

	void _0024tVC(ControllerId _1, FightCmd _1, BattleSouShenCard _1);

	void _0024TVC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null);

	void _0024uVC(ControllerId _1, BattleSouShenCard _1);

	void _0024UVC(ControllerId _1, int _1, ISouShenBufOwner _1 = null);

	void _0024vVC(ControllerId _1, IEnumerable<int> _1, ISouShenBufOwner _1 = null);

	void _0024VVC(ControllerId _1, IEnumerable<int> _1, bool _1);

	void _0024wVC(ControllerId _1, BattleActorBase _1);

	void _0024WVC(ControllerId _1, int _1);

	int _0024xVC(ControllerId _1);

	void _0024XVC(ControllerId _1);

	void _0024yVC();

	BattleSouShenCard _0024YVC(ControllerId _1, int _1);

	BattleSouShenCard _0024zVC(ControllerId _1, int _1);

	void _0024ZVC(ControllerId _1, BattleSouShenCard _1, BattleSouShenCard _1);

	void _0024awC(ControllerId _1, int _1);

	FightCmd _0024AwC(ControllerId _1, BattleActorChar _1);
}
