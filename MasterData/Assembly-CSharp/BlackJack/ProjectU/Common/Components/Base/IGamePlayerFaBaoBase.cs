using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFaBaoBase : IGamePlayerFaBaoConditionBase
{
	bool _0024vsD(out int _1);

	bool _0024VsD(out int _1);

	IEnumerable<IFaBaoActor> _0024wsD();

	IFaBaoActor _0024WsD(int _1);

	bool _0024xsD(int _1, out int _1);

	bool _0024XsD(int _1, int _1, out int _1);

	bool _0024ysD(int _1, out int _1);

	bool _0024YsD(int _1, int _1, out int _1);

	bool _0024zsD(int _1, int _1, out int _1);

	bool _0024ZsD(int _1, int _1, int _1, out int _1);

	int _0024aSD();

	bool _0024ASD(int _1);

	bool _0024bSD(int _1, int _1, int _1, out int _1);

	IFaBaoActor _0024CSD(int _1);

	Dictionary<int, IFaBaoActor> _0024dSD();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024BSD();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024cSD(FaBaoLinbaoType _1);

	bool _0024DSD(int _1);

	int _0024eSD(int _1);

	bool _0024ESD(int _1);

	IEnumerable<FaBaoModeLimitOpenInfo> _0024fSD();

	bool _0024FSD(int _1, out int _1);

	bool _0024gSD(Dictionary<int, int> _1, out int _1);
}
