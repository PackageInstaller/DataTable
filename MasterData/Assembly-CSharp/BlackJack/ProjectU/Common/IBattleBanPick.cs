using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleBanPick
{
	bool _0024zsC(ControllerId _1, int _1, List<int> _1, out int _1);

	bool _0024ZsC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1);

	bool _0024aSC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1);

	int _0024ASC();

	IEnumerable<BanPickInfo> _0024bSC(string _1);

	bool _0024BSC(ControllerId _1, bool _1, out int _1);

	bool _0024cSC(ControllerId _1, bool _1, long _1, out int _1);

	bool _0024CSC(ControllerId _1, List<int> _1, out int _1);

	bool _0024dSC(ControllerId _1, List<int> _1, long _1, out int _1);

	string _0024DSC();

	bool _0024eSC();

	int _0024ESC(ControllerId _1);

	bool _0024fSC(ControllerId _1);
}
