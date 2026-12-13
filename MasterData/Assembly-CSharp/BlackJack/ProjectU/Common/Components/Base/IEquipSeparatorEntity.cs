using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IEquipSeparatorEntity
{
	EquipSeparatorType _0024VLD();

	bool _0024wLD();

	int _0024WLD();

	int _0024xLD();

	void _0024XLD();

	bool _0024yLD(int _1, out int _1);

	EquipSeparatorCharacterInfo _0024YLD(int _1, bool _1);

	IEnumerable<EquipSeparatorCharacterInfo> _0024zLD();

	EquipSeparatorCharacterInfo _0024ZLD(int _1);

	bool _0024amD(int _1, int _1, bool _1, bool _1, out int _1);

	bool _0024AmD(int _1, int _1, List<int> _1, out int _1);

	bool _0024bmD(IStaticActor _1, int _1, bool _1, bool _1, out int _1);

	void _0024BmD(int _1, int _1, bool _1, bool _1);

	bool _0024cmD(int _1, out int _1, out int _1, out List<int> _1, out List<int> _1);

	bool _0024CmD(int _1);

	void _0024dmD(int _1);

	bool _0024DmD(int _1, int _1, long _1, bool _1, out int _1);

	void _0024emD(int _1, int _1, long _1, bool _1, out List<int> _1);

	bool _0024EmD(int _1, long _1, int _1, bool _1, out int _1);

	void _0024fmD(int _1, long _1, int _1, bool _1, out List<int> _1);

	bool _0024FmD(int _1, int _1, int _1, bool _1, out int _1);

	void _0024gmD(int _1, int _1, int _1, bool _1);

	bool _0024GmD(int _1, int _1, out int _1);

	void _0024hmD(int _1, int _1);

	bool _0024HmD(int _1, int _1, out int _1);

	void _0024imD(int _1, int _1, out List<int> _1);

	bool _0024ImD(int _1, int _1, out int _1);

	InstanceBagItem _0024jmD(List<InstanceBagItem> _1);

	void _0024JmD(int _1, int _1, out List<int> _1);

	bool _0024kmD(int _1, bool _1, ref int _1, int _1, out int _1);

	void _0024KmD(int _1, bool _1, int _1, int _1, out int _1);

	int _0024lmD(int _1);

	IStaticActor _0024LmD(int _1);

	int _0024mmD(long _1);

	int _0024MmD(long _1);

	int _0024nmD(int _1, int _1);

	int _0024NmD(int _1, out int _1);

	IEnumerable<int> _0024omD();

	bool _0024OmD();

	bool _0024pmD(int _1);

	IEnumerable<int> _0024PmD();

	ConfigDataEquipSeparatorKongFuSetupInfo _0024qmD(int _1);

	bool _0024QmD(int _1, out int _1, out int _1, out int _1);

	IEnumerable<IStaticActor> _0024rmD();

	void _0024RmD(int _1);

	void _0024smD(long _1);

	void _0024SmD(long _1);

	void _0024tmD(int _1, int _1, int _1, bool _1);

	void _0024TmD(int _1, int _1);

	IStaticActor _0024umD(int _1, int _1, int _1);
}
