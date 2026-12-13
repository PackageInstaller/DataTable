using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerEquipSeparatorBase
{
	bool _0024IMD(EquipSeparatorType _1, out int _1);

	bool _0024jMD(EquipSeparatorType _1, out int _1);

	bool _0024KMD(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1, out int _1);

	bool _0024lMD(EquipSeparatorType _1, int _1, out int _1, out int _1, out List<int> _1, out List<int> _1);

	bool _0024LMD(EquipSeparatorType _1, int _1);

	bool _0024mMD(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out int _1);

	bool _0024MMD(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out int _1);

	bool _0024nMD(EquipSeparatorType _1, int _1, int _1, int _1, bool _1, out int _1);

	bool _0024NMD(EquipSeparatorType _1, int _1, int _1, out int _1);

	bool _0024oMD(EquipSeparatorType _1, int _1, int _1, out int _1);

	bool _0024OMD(EquipSeparatorType _1, int _1, int _1, out int _1);

	bool _0024pMD(EquipSeparatorType _1, int _1, bool _1, ref int _1, int _1, out int _1);

	int _0024PMD(EquipSeparatorType _1, int _1);

	InstanceBagItem _0024qMD(EquipSeparatorType _1, List<InstanceBagItem> _1);

	bool _0024JMD(EquipSeparatorType _1, out int _1);

	bool _0024kMD(EquipSeparatorType _1, int _1, out int _1);

	IStaticActor _0024QMD(EquipSeparatorType _1, int _1);

	List<int> _0024rMD(EquipSeparatorType _1);
}
