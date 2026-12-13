using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerEquipSeparator : IGamePlayerEquipSeparatorBase
{
	bool _0024FVd(EquipSeparatorType _1);

	void _0024gVd(EquipSeparatorType _1);

	void _0024GVd(EquipSeparatorType _1);

	void _0024hVd(EquipSeparatorType _1, int _1, bool _1);

	void _0024HVd(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1);

	void _0024iVd(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out List<int> _1);

	void _0024IVd(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out List<int> _1);

	void _0024jVd(EquipSeparatorType _1, int _1, int _1, int _1, bool _1);

	void _0024JVd(EquipSeparatorType _1, int _1, int _1);

	void _0024kVd(EquipSeparatorType _1, int _1, int _1, out List<int> _1);

	void _0024KVd(EquipSeparatorType _1, int _1, int _1, out List<int> _1);

	void _0024lVd(EquipSeparatorType _1, int _1, bool _1, int _1, int _1, out int _1);

	IEnumerable<IStaticActor> _0024LVd(EquipSeparatorType _1);

	IEnumerable<IStaticActor> _0024mVd(EquipSeparatorType _1);

	int _0024MVd(EquipSeparatorType _1, long _1);

	int _0024nVd(EquipSeparatorType _1, long _1);

	int _0024NVd(EquipSeparatorType _1, int _1, int _1);

	int _0024oVd(EquipSeparatorType _1, int _1, out int _1);

	bool _0024OVd(EquipSeparatorType _1);

	IEnumerable<int> _0024pVd(EquipSeparatorType _1);

	SoulPlanInfo _0024PVd(EquipSeparatorType _1, int _1);

	bool _0024qVd(EquipSeparatorType _1, int _1, out int _1, out int _1, out int _1);

	bool _0024QVd(EquipSeparatorType _1, IStaticActor _1, int _1, bool _1, bool _1, out int _1);

	bool _0024rVd(EquipSeparatorType _1, int _1, int _1, List<int> _1, out int _1);
}
