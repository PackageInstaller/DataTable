using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerYunShanBase
{
	bool _0024OFe(int _1);

	bool _0024DFD(int _1, int _1);

	bool _0024pFe(int _1, out int _1);

	IEnumerable<IStaticActor> _0024PFe(int _1);

	bool _0024qFe(int _1, out int _1);

	bool _0024QFe(int _1, YunShanEventBattleParam _1, out int _1);

	void _0024rFe(int _1, out int _1, out int _1);

	bool _0024RFe(int _1, int _1, ushort _1, int _1, out int _1);

	bool _0024sFe(int _1, int _1, ushort _1, out int _1);

	bool _0024SFe(int _1, int _1, bool _1, int _1, out int _1);

	bool _0024tFe(int _1, int _1, bool _1, int _1, out int _1);

	bool _0024TFe(int _1, out int _1);

	bool _0024uFe(int _1, out int _1);

	bool _0024UFe(int _1, int _1);

	bool _0024vFe(int _1, RefineDemonFireLevel _1);

	List<int> _0024VFe(int _1);

	int _0024wFe(int _1);

	ConfigDataRefineDemonOrderDispatchInfo _0024WFe(int _1);

	bool _0024xFe(int _1, out int _1);
}
