using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IESEntityDataContainer
{
	EquipSeparatorType _0024TQD();

	ConfigDataEquipSeparatorTypeInfo _0024uQD();

	bool _0024UQD();

	int _0024vQD();

	void _0024VQD(int _1, long _1, int _1);

	void _0024wQD(int _1, CharacterEquipType _1, long _1);

	void _0024WQD(int _1, int _1);

	void _0024xQD(int _1, int _1, int _1);

	void _0024XQD(IEnumerable<EquipSeparatorCharacterInfo> _1);

	void _0024yQD(int _1);

	int _0024YQD();

	IEnumerable<EquipSeparatorCharacterInfo> _0024zQD();

	IEnumerable<int> _0024ZQD();

	bool _0024arD(int _1);

	void _0024ArD();

	bool _0024brD(int _1);

	void _0024BrD(EquipSeparatorCharacterInfo _1);

	EquipSeparatorCharacterInfo _0024crD(int _1);

	void _0024CrD(int _1, int _1, bool _1, bool _1);

	long _0024drD(int _1, CharacterEquipType _1);

	void _0024DrD(int _1, CharacterEquipType _1, long _1, bool _1);

	long _0024erD(int _1, int _1);

	void _0024ErD(int _1, long _1, int _1, bool _1);

	void _0024frD(int _1, List<int> _1, List<int> _1);

	void _0024FrD(int _1, long _1);

	void _0024grD(int _1, int _1, long _1);

	void _0024GrD(int _1, long _1);

	void _0024hrD(int _1, CharacterEquipType _1, long _1);

	void _0024HrD(int _1, int _1);

	void _0024irD(int _1, int _1, int _1);

	void _0024IrD(int _1, int _1);

	void _0024jrD(int _1, int _1, int _1, bool _1);

	void _0024JrD(int _1, int _1);

	int _0024krD(int _1, bool _1, int _1, int _1, int _1);

	bool _0024KrD(int _1, int _1, out bool _1, out int _1, out int _1);

	void _0024lrD(int _1, bool _1, int _1, int _1);
}
