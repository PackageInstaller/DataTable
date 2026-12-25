using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IEquipSeparatorEntity
{
	EquipSeparatorType _0024NsD();

	bool _0024osD();

	int _0024OsD();

	int _0024psD();

	void _0024PsD();

	bool _0024qsD(int p1, out int p2);

	EquipSeparatorCharacterInfo _0024QsD(int p1, bool p2);

	IEnumerable<EquipSeparatorCharacterInfo> _0024rsD();

	EquipSeparatorCharacterInfo _0024RsD(int p1);

	bool _0024ssD(int p1, int p2, bool p3, bool p4, out int p5);

	bool _0024SsD(int p1, int p2, List<int> p3, out int p4);

	bool _0024tsD(IStaticActor p1, int p2, bool p3, bool p4, out int p5);

	void _0024TsD(int p1, int p2, bool p3, bool p4);

	bool _0024usD(int p1, out int p2, out int p3, out List<int> p4, out List<int> p5);

	bool _0024UsD(int p1);

	void _0024vsD(int p1);

	bool _0024VsD(int p1, int p2, long p3, bool p4, out int p5);

	void _0024wsD(int p1, int p2, long p3, bool p4, out List<int> p5);

	bool _0024WsD(int p1, long p2, int p3, bool p4, out int p5);

	void _0024xsD(int p1, long p2, int p3, bool p4, out List<int> p5);

	bool _0024XsD(int p1, int p2, int p3, bool p4, out int p5);

	void _0024ysD(int p1, int p2, int p3, bool p4);

	bool _0024YsD(int p1, int p2, out int p3);

	void _0024zsD(int p1, int p2);

	bool _0024ZsD(int p1, int p2, out int p3);

	void _0024aSD(int p1, int p2, out List<int> p3);

	bool _0024ASD(int p1, int p2, out int p3);

	InstanceBagItem _0024bSD(List<InstanceBagItem> p1);

	void _0024BSD(int p1, int p2, out List<int> p3);

	bool _0024cSD(int p1, bool p2, ref int p3, int p4, out int p5);

	void _0024CSD(int p1, bool p2, int p3, int p4, out int p5);

	int _0024dSD(int p1);

	IStaticActor _0024DSD(int p1);

	int _0024eSD(long p1);

	int _0024ESD(long p1);

	int _0024fSD(int p1, int p2);

	int _0024FSD(int p1, out int p2);

	IEnumerable<int> _0024gSD();

	bool _0024GSD();

	bool _0024hSD(int p1);

	IEnumerable<int> _0024HSD();

	ConfigDataEquipSeparatorKongFuSetupInfo _0024iSD(int p1);

	bool _0024ISD(int p1, out int p2, out int p3, out int p4);

	IEnumerable<IStaticActor> _0024jSD();

	void _0024JSD(int p1);

	void _0024kSD(long p1);

	void _0024KSD(long p1);

	void _0024lSD(int p1, int p2, int p3, bool p4);

	void _0024LSD(int p1, int p2);

	IStaticActor _0024mSD(int p1, int p2, int p3);
}
