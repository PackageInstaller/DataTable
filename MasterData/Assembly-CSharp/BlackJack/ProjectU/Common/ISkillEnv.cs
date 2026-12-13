using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public interface ISkillEnv
{
	IBattleActorEnv _0024gQC();

	bool _0024VTC(BattleActorBase _1);

	bool _0024wTC(BattleActorBase _1);

	bool _0024WTC(BattleActorBase _1);

	void _0024xTC(IEnumerator _1);

	List<ActorBufBase> _0024XTC(BufFuncType _1);

	List<ActorBufBase> _0024yTC();

	ActorSkillBase _0024YTC(int _1);

	BattleGrid _0024zTC(Grid2D _1);

	BattleGrid _0024ZTC(int _1, int _1);

	BattleGrid[,] _0024lQC();

	BattleActorChar _0024auC();

	BattleActorBase _0024AuC();

	ListUsePool<BattleGrid> _0024buC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1 = false, bool _1 = false, int _1 = 0);

	ListUsePool<BattleGrid> _0024BuC(BattleGrid _1, SkillFormType _1, BattleDir? _1);

	void _0024cuC(ActionProcess _1);

	void _0024CuC(IEnumerable<ActionProcess> _1);

	void _0024duC();

	void _0024DuC(LogicEvent _1);

	IPropertiesGet _0024PQC(ActorSkillBase _1);
}
