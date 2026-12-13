using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFengShenBase
{
	ConfigDataFengShenEntryInfo _0024ItD();

	bool _0024jtD(int _1, int _1, out int _1);

	bool _0024JtD(out int _1);

	bool _0024ktD(int _1, out int _1);

	bool _0024KtD(int _1, int _1, bool _1, out int _1);

	bool _0024ltD(int _1, int _1, bool _1, out int _1);

	bool _0024LtD(int _1, out int _1);

	bool _0024mtD(out int _1);

	bool _0024MtD(List<int> _1, out int _1);

	bool _0024ntD(out int _1);

	bool _0024FTD(int _1, out int _1);

	void _0024gTD(int _1);

	bool _0024GTD(List<int> _1, int _1, out int _1);

	IStaticActor _0024OtD(int _1);

	IEnumerable<IStaticActor> _0024ptD();

	int _0024PtD();

	IEnumerable<FengShenTrainingPropertyType> _0024NtD(int _1);

	IEnumerable<int> _0024otD(int _1);

	bool _0024ETD(int _1, int _1, int _1, out int _1);

	void _0024fTD(int _1, int _1, int _1);
}
