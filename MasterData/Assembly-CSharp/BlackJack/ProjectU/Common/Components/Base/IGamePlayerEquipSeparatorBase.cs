using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerEquipSeparatorBase
{
	bool _0024YRD(EquipSeparatorType _1, out int _1);

	bool _0024zRD(EquipSeparatorType _1, out int _1);

	bool _0024AsD(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1, out int _1);

	bool _0024bsD(EquipSeparatorType _1, int _1, out int _1, out int _1, out List<int> _1, out List<int> _1);

	bool _0024BsD(EquipSeparatorType _1, int _1);

	bool _0024csD(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out int _1);

	bool _0024CsD(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out int _1);

	bool _0024dsD(EquipSeparatorType _1, int _1, int _1, int _1, bool _1, out int _1);

	bool _0024DsD(EquipSeparatorType _1, int _1, int _1, out int _1);

	bool _0024esD(EquipSeparatorType _1, int _1, int _1, out int _1);

	bool _0024EsD(EquipSeparatorType _1, int _1, int _1, out int _1);

	bool _0024fsD(EquipSeparatorType _1, int _1, bool _1, ref int _1, int _1, out int _1);

	int _0024FsD(EquipSeparatorType _1, int _1);

	InstanceBagItem _0024gsD(EquipSeparatorType _1, List<InstanceBagItem> _1);

	bool _0024ZRD(EquipSeparatorType _1, out int _1);

	bool _0024asD(EquipSeparatorType _1, int _1, out int _1);

	IStaticActor _0024GsD(EquipSeparatorType _1, int _1);

	List<int> _0024hsD(EquipSeparatorType _1);
}
