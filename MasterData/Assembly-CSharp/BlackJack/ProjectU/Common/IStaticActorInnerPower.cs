using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorInnerPower
{
	int _0024xMd(InnerPowerBranch p1);

	int _0024XMd(InnerPowerBranch p1);

	ConfigDataInnerPowerUnitInfo _0024yMd(InnerPowerBranch p1);

	bool _0024YMd(InnerPowerBranch p1, out int p2, int p3 = -1);

	bool _0024zMd(InnerPowerBranch p1, out int p2);

	IEnumerable<ItemInfo> _0024ZMd(InnerPowerBranch p1, int p2 = -1);

	int _0024and(InnerPowerBranch p1);

	int _0024And();

	bool _0024bnd();

	int _0024Bnd(int p1);

	List<int> _0024cnd(InnerPowerBranch p1, int p2);

	CharacterInnerForceInfo _0024Cnd();

	InnerForceRefinedInfo _0024dnd();

	bool _0024Dnd(out int p1);

	void _0024end(InnerForceRefinedInfo p1);

	bool _0024End(int p1, out int p2);

	void _0024fnd(int p1, bool p2);

	int _0024Fnd();

	bool _0024gnd(int p1, out int p2);

	List<ItemInfo> _0024Gnd(int p1);

	void _0024hnd(int p1);

	void _0024Hnd(int p1, out int p2, out int p3);

	bool _0024ind(int p1, out int p2);

	void _0024Ind(int p1);

	double _0024jnd();

	ConfigDataInnerForceRefinedTemplateStageInfo _0024Jnd();

	bool _0024knd(int p1, out bool p2);

	bool _0024Knd(int p1, out int p2);

	void _0024lnd(bool p1);

	void _0024Lnd(int p1, int p2, int p3);

	void _0024mnd(bool p1, int p2);
}
