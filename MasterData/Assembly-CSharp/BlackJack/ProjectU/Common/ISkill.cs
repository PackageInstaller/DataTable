using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface ISkill : IBufProvider
{
	SkillTypeEnum _0024zNC();

	bool _0024ZNC();

	bool _0024aoC();

	int _0024AoC();

	BattleActorBase _0024boC();

	int _0024BoC();

	void _0024coC(int _1);

	void _0024CoC(int _1, bool _1 = true, bool _1 = false);

	bool _0024doC();

	int _0024DoC();

	List<int> _0024eoC();

	bool _0024EoC();

	int _0024foC();

	bool _0024FoC(out int _1, List<int> _1 = null);

	IEnumerable<int> _0024goC();

	IEnumerable<int> _0024GoC();

	void _0024hoC(ISkill _1);

	bool _0024HoC();

	void _0024ioC(ISkill _1);
}
