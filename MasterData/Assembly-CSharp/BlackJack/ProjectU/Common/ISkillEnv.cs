using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public interface ISkillEnv
{
	IBattleActorEnv _0024JmC();

	bool _0024zpC(BattleActorBase _1);

	bool _0024ZpC(BattleActorBase _1);

	bool _0024aPC(BattleActorBase _1);

	void _0024APC(IEnumerator _1);

	List<ActorBufBase> _0024bPC(BufFuncType _1);

	List<ActorBufBase> _0024BPC();

	ActorSkillBase _0024cPC(int _1);

	BattleGrid _0024CPC(Grid2D _1);

	BattleGrid _0024dPC(int _1, int _1);

	BattleGrid[,] _0024OmC();

	BattleActorChar _0024DPC();

	BattleActorBase _0024ePC();

	ListUsePool<BattleGrid> _0024EPC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1 = false, bool _1 = false, int _1 = 0);

	ListUsePool<BattleGrid> _0024fPC(BattleGrid _1, SkillFormType _1, BattleDir? _1);

	void _0024FPC(ActionProcess _1);

	void _0024gPC(IEnumerable<ActionProcess> _1);

	void _0024GPC();

	void _0024hPC(LogicEvent _1);

	IPropertiesGet _0024tmC(ActorSkillBase _1);
}
