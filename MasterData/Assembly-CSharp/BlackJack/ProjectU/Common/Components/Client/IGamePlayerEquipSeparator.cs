using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerEquipSeparator : IGamePlayerEquipSeparatorBase
{
	bool _0024Brd(EquipSeparatorType _1);

	void _0024crd(EquipSeparatorType _1);

	void _0024Crd(EquipSeparatorType _1);

	void _0024drd(EquipSeparatorType _1, int _1, bool _1);

	void _0024Drd(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1);

	void _0024erd(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out List<int> _1);

	void _0024Erd(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out List<int> _1);

	void _0024frd(EquipSeparatorType _1, int _1, int _1, int _1, bool _1);

	void _0024Frd(EquipSeparatorType _1, int _1, int _1);

	void _0024grd(EquipSeparatorType _1, int _1, int _1, out List<int> _1);

	void _0024Grd(EquipSeparatorType _1, int _1, int _1, out List<int> _1);

	void _0024hrd(EquipSeparatorType _1, int _1, bool _1, int _1, int _1, out int _1);

	IEnumerable<IStaticActor> _0024Hrd(EquipSeparatorType _1);

	IEnumerable<IStaticActor> _0024ird(EquipSeparatorType _1);

	int _0024Ird(EquipSeparatorType _1, long _1);

	int _0024jrd(EquipSeparatorType _1, long _1);

	int _0024Jrd(EquipSeparatorType _1, int _1, int _1);

	int _0024krd(EquipSeparatorType _1, int _1, out int _1);

	bool _0024Krd(EquipSeparatorType _1);

	IEnumerable<int> _0024lrd(EquipSeparatorType _1);

	SoulPlanInfo _0024Lrd(EquipSeparatorType _1, int _1);

	bool _0024mrd(EquipSeparatorType _1, int _1, out int _1, out int _1, out int _1);

	bool _0024Mrd(EquipSeparatorType _1, IStaticActor _1, int _1, bool _1, bool _1, out int _1);

	bool _0024nrd(EquipSeparatorType _1, int _1, int _1, List<int> _1, out int _1);
}
