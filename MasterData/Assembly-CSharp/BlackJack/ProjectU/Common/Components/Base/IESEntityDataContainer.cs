using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IESEntityDataContainer
{
	EquipSeparatorType _0024VRD();

	ConfigDataEquipSeparatorTypeInfo _0024wRD();

	bool _0024WRD();

	int _0024xRD();

	void _0024XRD(int p1, long p2, int p3);

	void _0024yRD(int p1, CharacterEquipType p2, long p3);

	void _0024YRD(int p1, int p2);

	void _0024zRD(int p1, int p2, int p3);

	void _0024ZRD(IEnumerable<EquipSeparatorCharacterInfo> p1);

	void _0024asD(int p1);

	int _0024AsD();

	IEnumerable<EquipSeparatorCharacterInfo> _0024bsD();

	IEnumerable<int> _0024BsD();

	bool _0024csD(int p1);

	void _0024CsD();

	bool _0024dsD(int p1);

	void _0024DsD(EquipSeparatorCharacterInfo p1);

	EquipSeparatorCharacterInfo _0024esD(int p1);

	void _0024EsD(int p1, int p2, bool p3, bool p4);

	long _0024fsD(int p1, CharacterEquipType p2);

	void _0024FsD(int p1, CharacterEquipType p2, long p3, bool p4);

	long _0024gsD(int p1, int p2);

	void _0024GsD(int p1, long p2, int p3, bool p4);

	void _0024hsD(int p1, List<int> p2, List<int> p3);

	void _0024HsD(int p1, long p2);

	void _0024isD(int p1, int p2, long p3);

	void _0024IsD(int p1, long p2);

	void _0024jsD(int p1, CharacterEquipType p2, long p3);

	void _0024JsD(int p1, int p2);

	void _0024ksD(int p1, int p2, int p3);

	void _0024KsD(int p1, int p2);

	void _0024lsD(int p1, int p2, int p3, bool p4);

	void _0024LsD(int p1, int p2);

	int _0024msD(int p1, bool p2, int p3, int p4, int p5);

	bool _0024MsD(int p1, int p2, out bool p3, out int p4, out int p5);

	void _0024nsD(int p1, bool p2, int p3, int p4);
}
