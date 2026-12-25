using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerEquipSeparatorBase
{
	bool _0024AtD(EquipSeparatorType p1, out int p2);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024TOE(EquipSeparatorType p1);

	void _0024uOE(EquipSeparatorType p1, List<PlayerTeamBattleFormationInfo.ReInforceItem> p2);

	bool _0024btD(EquipSeparatorType p1, out int p2);

	bool _0024CtD(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5, out int p6);

	bool _0024dtD(EquipSeparatorType p1, int p2, out int p3, out int p4, out List<int> p5, out List<int> p6);

	bool _0024DtD(EquipSeparatorType p1, int p2);

	bool _0024etD(EquipSeparatorType p1, int p2, int p3, long p4, bool p5, out int p6);

	bool _0024EtD(EquipSeparatorType p1, int p2, long p3, int p4, bool p5, out int p6);

	bool _0024ftD(EquipSeparatorType p1, int p2, int p3, int p4, bool p5, out int p6);

	bool _0024FtD(EquipSeparatorType p1, int p2, int p3, out int p4);

	bool _0024gtD(EquipSeparatorType p1, int p2, int p3, out int p4);

	bool _0024GtD(EquipSeparatorType p1, int p2, int p3, out int p4);

	bool _0024htD(EquipSeparatorType p1, int p2, bool p3, ref int p4, int p5, out int p6);

	int _0024HtD(EquipSeparatorType p1, int p2);

	InstanceBagItem _0024itD(EquipSeparatorType p1, List<InstanceBagItem> p2);

	bool _0024BtD(EquipSeparatorType p1, out int p2);

	bool _0024ctD(EquipSeparatorType p1, int p2, out int p3);

	IStaticActor _0024ItD(EquipSeparatorType p1, int p2);

	List<int> _0024jtD(EquipSeparatorType p1);
}
