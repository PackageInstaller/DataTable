using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorSkill
{
	IEnumerable<ActorSkillBase> _0024biC();

	IEnumerable<ActorSkillBase> _0024BiC();

	int _0024CiC(int p1);

	int _0024ciC();

	int _0024diC();

	int _0024DiC();

	int _0024eiC();

	ActorSkillBase _0024piC(int p1);

	ActorSkillBase _0024PiC(int p1);

	int _0024qiC(int p1);

	IEnumerable<ActorPassiveSkill> _0024PIC(bool p1 = true);

	IEnumerable<ActorPassiveSkill> _0024qIC();

	void _0024QIC(IEnumerable<ActorSkillBase> p1, IEnumerable<ActorPassiveSkill> p2);

	ActorPassiveSkill _0024rIC(int p1);

	ActorPassiveSkill _0024QiC(int p1);

	int _0024riC(int p1);

	ActorSkillBase _0024RiC(int p1);

	bool _0024siC(int p1, out int p2, List<int> p3 = null);

	bool _0024SiC(int p1, Grid2D p2, Grid2D p3, out int p4, bool p5 = false, bool p6 = false);

	bool _0024TiC(int p1, Grid2D p2, Grid2D p3, out int p4, Action<bool> p5 = null, bool p6 = false, List<int> p7 = null);

	int _0024uiC(int p1);

	void _0024UiC(int p1, int p2, bool p3 = false, bool p4 = false);

	void _0024viC(int p1, int p2, bool p3 = false);

	bool _0024RIC();

	IEnumerable<ActorSkillBase> _0024sIC();

	ActorSkillBase _0024SIC(int p1);

	void _0024tIC(int p1);

	bool _0024TIC(ISkill p1);

	void _0024uIC();

	void _0024EiC(ISkill p1, int p2 = 0);

	int _0024fiC();

	void _0024ViC(int p1);

	void _0024wiC(int p1);

	void _0024WiC(int p1);

	void _0024xiC(int p1);

	ActorSkillBase _0024XiC(int p1);

	void _0024yiC(int p1);

	void _0024YiC(int p1, int p2);

	void _0024ziC(int p1, int p2);

	ActorSkillBase _0024ZiC(int p1);

	void _0024aIC(List<int> p1, List<int> p2);

	void _0024AIC(List<int> p1, List<int> p2);

	void _0024bIC(int p1, int p2, bool p3, bool p4, bool p5 = true);

	bool _0024BIC(out ActorSkillBase p1, out int p2, out ActorPassiveSkill p3);

	bool _0024cIC(out ActorSkillBase p1, out int p2, out ActorPassiveSkill p3, out bool p4);

	void _0024CIC(bool p1);

	void _0024dIC();

	void _0024DIC();

	bool _0024eIC();

	void _0024EIC();

	void _0024fIC();

	void _0024FIC();

	void _0024gIC(int p1, int p2);
}
