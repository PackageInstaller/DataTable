using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerEquipSeparator : IGamePlayerEquipSeparatorBase
{
	bool _0024HWd(EquipSeparatorType p1);

	void _0024iWd(EquipSeparatorType p1);

	void _0024IWd(EquipSeparatorType p1);

	void _0024jWd(EquipSeparatorType p1, int p2, bool p3);

	void _0024JWd(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5);

	void _0024kWd(EquipSeparatorType p1, int p2, int p3, long p4, bool p5, out List<int> p6);

	void _0024KWd(EquipSeparatorType p1, int p2, long p3, int p4, bool p5, out List<int> p6);

	void _0024lWd(EquipSeparatorType p1, int p2, int p3, int p4, bool p5);

	void _0024LWd(EquipSeparatorType p1, int p2, int p3);

	void _0024mWd(EquipSeparatorType p1, int p2, int p3, out List<int> p4);

	void _0024MWd(EquipSeparatorType p1, int p2, int p3, out List<int> p4);

	void _0024nWd(EquipSeparatorType p1, int p2, bool p3, int p4, int p5, out int p6);

	IEnumerable<IStaticActor> _0024NWd(EquipSeparatorType p1);

	IEnumerable<IStaticActor> _0024oWd(EquipSeparatorType p1);

	int _0024OWd(EquipSeparatorType p1, long p2);

	int _0024pWd(EquipSeparatorType p1, long p2);

	int _0024PWd(EquipSeparatorType p1, int p2, int p3);

	int _0024qWd(EquipSeparatorType p1, int p2, out int p3);

	bool _0024QWd(EquipSeparatorType p1);

	IEnumerable<int> _0024rWd(EquipSeparatorType p1);

	SoulPlanInfo _0024RWd(EquipSeparatorType p1, int p2);

	bool _0024sWd(EquipSeparatorType p1, int p2, out int p3, out int p4, out int p5);

	bool _0024SWd(EquipSeparatorType p1, IStaticActor p2, int p3, bool p4, bool p5, out int p6);

	bool _0024tWd(EquipSeparatorType p1, int p2, int p3, List<int> p4, out int p5);
}
