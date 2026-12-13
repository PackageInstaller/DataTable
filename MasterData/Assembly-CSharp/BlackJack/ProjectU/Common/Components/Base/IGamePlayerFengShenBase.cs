using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFengShenBase
{
	ConfigDataFengShenEntryInfo _0024SND();

	bool _0024tND(int _1, int _1, out int _1);

	bool _0024TND(out int _1);

	bool _0024uND(int _1, out int _1);

	bool _0024UND(int _1, int _1, bool _1, out int _1);

	bool _0024vND(int _1, int _1, bool _1, out int _1);

	bool _0024VND(int _1, out int _1);

	bool _0024wND(out int _1);

	bool _0024WND(List<int> _1, out int _1);

	bool _0024xND(out int _1);

	bool _0024PoD(int _1, out int _1);

	void _0024qoD(int _1);

	bool _0024QoD(List<int> _1, int _1, out int _1);

	IStaticActor _0024YND(int _1);

	IEnumerable<IStaticActor> _0024zND();

	int _0024ZND();

	IEnumerable<FengShenTrainingPropertyType> _0024XND(int _1);

	IEnumerable<int> _0024yND(int _1);

	bool _0024OoD(int _1, int _1, int _1, out int _1);

	void _0024poD(int _1, int _1, int _1);
}
