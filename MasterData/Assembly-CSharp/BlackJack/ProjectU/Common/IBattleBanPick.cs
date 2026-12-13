using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleBanPick
{
	bool _0024BxC(ControllerId _1, int _1, List<int> _1, out int _1);

	bool _0024cxC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1);

	bool _0024CxC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1);

	int _0024dxC();

	IEnumerable<BanPickInfo> _0024DxC(string _1);

	bool _0024exC(ControllerId _1, bool _1, out int _1);

	bool _0024ExC(ControllerId _1, bool _1, long _1, out int _1);

	bool _0024fxC(ControllerId _1, List<int> _1, out int _1);

	bool _0024FxC(ControllerId _1, List<int> _1, long _1, out int _1);

	string _0024gxC();

	bool _0024GxC();

	int _0024hxC(ControllerId _1);

	bool _0024HxC(ControllerId _1);
}
