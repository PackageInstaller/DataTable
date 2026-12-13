using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorSkill
{
	IEnumerable<ActorSkillBase> _0024JCC();

	IEnumerable<ActorSkillBase> _0024kCC();

	int _0024lCC(int _1);

	int _0024KCC();

	int _0024LCC();

	int _0024mCC();

	int _0024MCC();

	ActorSkillBase _0024XCC(int _1);

	ActorSkillBase _0024yCC(int _1);

	int _0024YCC(int _1);

	IEnumerable<ActorPassiveSkill> _0024ydC(bool _1 = true);

	IEnumerable<ActorPassiveSkill> _0024YdC();

	void _0024zdC(IEnumerable<ActorSkillBase> _1, IEnumerable<ActorPassiveSkill> _1);

	ActorPassiveSkill _0024ZdC(int _1);

	ActorPassiveSkill _0024zCC(int _1);

	int _0024ZCC(int _1);

	ActorSkillBase _0024adC(int _1);

	bool _0024AdC(int _1, out int _1, List<int> _1 = null);

	bool _0024bdC(int _1, Grid2D _1, Grid2D _1, out int _1, bool _1 = false, bool _1 = false);

	bool _0024cdC(int _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null);

	int _0024CdC(int _1);

	void _0024ddC(int _1, int _1, bool _1 = false, bool _1 = false);

	void _0024DdC(int _1, int _1, bool _1 = false);

	bool _0024aDC();

	IEnumerable<ActorSkillBase> _0024ADC();

	ActorSkillBase _0024bDC(int _1);

	void _0024BDC(int _1);

	bool _0024cDC(ISkill _1);

	void _0024CDC();

	void _0024nCC(ISkill _1, int _1 = 0);

	int _0024NCC();

	void _0024edC(int _1);

	void _0024EdC(int _1);

	void _0024fdC(int _1);

	void _0024FdC(int _1);

	ActorSkillBase _0024gdC(int _1);

	void _0024GdC(int _1);

	void _0024hdC(int _1, int _1);

	void _0024HdC(int _1, int _1);

	ActorSkillBase _0024idC(int _1);

	void _0024IdC(List<int> _1, List<int> _1);

	void _0024jdC(List<int> _1, List<int> _1);

	void _0024JdC(int _1, int _1, bool _1, bool _1, bool _1 = true);

	bool _0024kdC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1);

	bool _0024KdC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1, out bool _1);

	void _0024ldC(bool _1);

	void _0024LdC();

	void _0024mdC();

	bool _0024MdC();

	void _0024ndC();

	void _0024NdC();

	void _0024odC();

	void _0024OdC(int _1, int _1);
}
