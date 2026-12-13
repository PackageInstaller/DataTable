using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerWorldMapBase
{
	WorldInfo _0024QrD(int _1);

	bool _0024rrD(int _1);

	void _0024nrD(int _1);

	bool _0024NrD(int _1, out int _1, out int _1);

	void _0024orD(int _1, int _1);

	IChapter _0024OrD(int _1);

	bool _0024qrD(int _1);

	bool _0024prD(int _1, out int _1);

	void _0024PrD(int _1);

	IPointNode _0024RrD(int _1);

	WayPointInfo _0024KrD(int _1);

	int _0024JrD();

	void _0024krD(int _1, ConfigDataWorldMapInfo _1);

	bool _0024lrD(int _1, out int _1);

	bool _0024LrD(int _1, int _1 = 0);

	List<int> _0024mrD(int _1);

	List<int> _0024MrD(int _1);

	bool _0024srD(int _1, int _1, int _1, out int _1);

	bool _0024SrD(int _1, int _1);

	void _0024trD(RandomEvent _1);

	bool _0024TrD(int _1, int _1, int _1, out int _1);

	bool _0024urD(int _1, out int _1);

	bool _0024UrD(IDictionary<int, int> _1, out int _1);
}
