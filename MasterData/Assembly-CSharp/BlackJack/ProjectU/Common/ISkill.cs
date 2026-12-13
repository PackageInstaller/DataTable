using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface ISkill : IBufProvider
{
	SkillTypeEnum _0024wsC();

	bool _0024WsC();

	bool _0024xsC();

	int _0024XsC();

	BattleActorBase _0024ysC();

	int _0024YsC();

	void _0024zsC(int _1);

	void _0024ZsC(int _1, bool _1 = true, bool _1 = false);

	bool _0024aSC();

	int _0024ASC();

	List<int> _0024bSC();

	bool _0024BSC();

	int _0024cSC();

	bool _0024CSC(out int _1, List<int> _1 = null);

	IEnumerable<int> _0024dSC();

	IEnumerable<int> _0024DSC();

	void _0024eSC(ISkill _1);

	bool _0024ESC();

	void _0024fSC(ISkill _1);
}
