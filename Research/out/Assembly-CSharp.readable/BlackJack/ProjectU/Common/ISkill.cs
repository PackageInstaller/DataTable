using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface ISkill : IBufProvider
{
	SkillTypeEnum _0024UtC();

	bool _0024vtC();

	bool _0024VtC();

	int _0024wtC();

	BattleActorBase _0024WtC();

	int _0024xtC();

	void _0024XtC(int p1);

	void _0024ytC(int p1, bool p2 = true, bool p3 = false);

	bool _0024YtC();

	int _0024ztC();

	List<int> _0024ZtC();

	bool _0024aTC();

	int _0024ATC();

	bool _0024bTC(out int p1, List<int> p2 = null);

	IEnumerable<int> _0024BTC();

	IEnumerable<int> _0024cTC();

	void _0024CTC(ISkill p1);

	bool _0024dTC();

	void _0024DTC(ISkill p1);
}
