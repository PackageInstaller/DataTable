using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFaBaoBase : IGamePlayerFaBaoConditionBase
{
	bool _0024xtD(out int p1);

	bool _0024XtD(out int p1);

	IEnumerable<IFaBaoActor> _0024ytD();

	IFaBaoActor _0024YtD(int p1);

	bool _0024ztD(int p1, out int p2);

	bool _0024ZtD(int p1, int p2, out int p3);

	bool _0024aTD(int p1, out int p2);

	bool _0024ATD(int p1, int p2, out int p3);

	bool _0024bTD(int p1, int p2, out int p3);

	bool _0024BTD(int p1, int p2, int p3, out int p4);

	int _0024cTD();

	bool _0024CTD(int p1);

	bool _0024dTD(int p1, int p2, int p3, out int p4);

	IFaBaoActor _0024ETD(int p1);

	Dictionary<int, IFaBaoActor> _0024fTD();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024DTD();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024eTD(FaBaoLinbaoType p1);

	bool _0024FTD(int p1);

	int _0024gTD(int p1);

	bool _0024GTD(int p1);

	IEnumerable<FaBaoModeLimitOpenInfo> _0024hTD();

	bool _0024HTD(int p1, out int p2);

	bool _0024iTD(Dictionary<int, int> p1, out int p2);
}
