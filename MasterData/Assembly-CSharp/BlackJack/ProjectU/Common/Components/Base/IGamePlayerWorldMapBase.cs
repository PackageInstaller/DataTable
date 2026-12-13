using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerWorldMapBase
{
	WorldInfo _0024iWD(int _1);

	bool _0024IWD(int _1);

	void _0024EWD(int _1);

	bool _0024fWD(int _1, out int _1, out int _1);

	void _0024FWD(int _1, int _1);

	IChapter _0024gWD(int _1);

	bool _0024HWD(int _1);

	bool _0024GWD(int _1, out int _1);

	void _0024hWD(int _1);

	IPointNode _0024jWD(int _1);

	WayPointInfo _0024cWD(int _1);

	int _0024bWD();

	void _0024BWD(int _1, ConfigDataWorldMapInfo _1);

	bool _0024CWD(int _1, out int _1);

	bool _0024dWD(int _1, int _1 = 0);

	List<int> _0024DWD(int _1);

	List<int> _0024eWD(int _1);

	bool _0024JWD(int _1, int _1, int _1, out int _1);

	bool _0024kWD(int _1, int _1);

	void _0024KWD(RandomEvent _1);

	bool _0024lWD(int _1, int _1, int _1, out int _1);

	bool _0024LWD(int _1, out int _1);

	bool _0024mWD(IDictionary<int, int> _1, out int _1);
}
