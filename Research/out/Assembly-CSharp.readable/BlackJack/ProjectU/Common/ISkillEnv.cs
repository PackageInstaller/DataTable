using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public interface ISkillEnv
{
	IBattleActorEnv _0024ERC();

	bool _0024wUC(BattleActorBase p1);

	bool _0024WUC(BattleActorBase p1);

	bool _0024xUC(BattleActorBase p1);

	void _0024XUC(IEnumerator p1);

	List<ActorBufBase> _0024yUC(BufFuncType p1);

	List<ActorBufBase> _0024YUC();

	ActorSkillBase _0024zUC(int p1);

	BattleGrid _0024ZUC(Grid2D p1);

	BattleGrid _0024avC(int p1, int p2);

	BattleGrid[,] _0024JRC();

	BattleActorChar _0024AvC();

	BattleActorBase _0024bvC();

	ListUsePool<BattleGrid> _0024BvC(BattleGrid p1, SkillFormType p2, BattleDir? p3, bool p4 = false, bool p5 = false, int p6 = 0);

	ListUsePool<BattleGrid> _0024cvC(BattleGrid p1, SkillFormType p2, BattleDir? p3);

	void _0024CvC(ActionProcess p1);

	void _0024dvC(IEnumerable<ActionProcess> p1);

	void _0024DvC();

	void _0024evC(LogicEvent p1);

	IPropertiesGet _0024oRC(ActorSkillBase p1);
}
