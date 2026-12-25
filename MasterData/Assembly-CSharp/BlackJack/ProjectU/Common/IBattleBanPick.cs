using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleBanPick
{
	bool _0024cyC(ControllerId p1, int p2, List<int> p3, out int p4);

	bool _0024CyC(ControllerId p1, int p2, List<int> p3, long p4, out int p5, ref List<CharInstanceInfo> p6);

	bool _0024dyC(out ControllerId p1, out int p2, out List<int> p3, out List<CharInstanceInfo> p4);

	int _0024DyC();

	IEnumerable<BanPickInfo> _0024eyC(string p1);

	bool _0024EyC(ControllerId p1, bool p2, out int p3);

	bool _0024fyC(ControllerId p1, bool p2, long p3, out int p4);

	bool _0024FyC(ControllerId p1, List<int> p2, out int p3);

	bool _0024gyC(ControllerId p1, List<int> p2, long p3, out int p4);

	string _0024GyC();

	bool _0024hyC();

	int _0024HyC(ControllerId p1);

	bool _0024iyC(ControllerId p1);
}
