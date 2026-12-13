using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeBase : IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase
{
	T _0024zAe<T>(HomeBuildingType _1) where T : class, IHomeBuilding;

	T _0024ZAe<T>(int _1) where T : class, IHomeBuilding;

	bool _0024abe(int _1, out int _1);

	void _0024Abe(int _1);

	bool _0024bbe(int _1, out int _1);

	bool _0024Bbe(int _1, out int _1);

	void _0024cbe(int _1);

	HomeSceneCustsomizeObjectInfo _0024Cbe(HomeSceneCustsomizePosType _1);

	IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024dbe();

	bool _0024Dbe(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1);

	bool _0024ebe(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1);

	bool _0024Ebe(HomeSceneCustsomizePosType _1, out int _1);

	void _0024fbe(IEnumerable<int> _1);

	void _0024Fbe(HomeSceneCustsomizePosType _1);

	IEnumerable<int> _0024gbe();

	IEnumerable<int> _0024Gbe();

	MusicGameSongInfo _0024hbe(int _1);

	void _0024Hbe(MusicGameSongPlayResult _1);

	int _0024ibe();

	bool _0024Ibe(int _1, out int _1);

	bool _0024jbe(out int _1);

	bool _0024Jbe(out int _1);

	bool _0024kbe(int _1, List<HomeAutoTravelData> _1, out int _1);

	bool _0024Kbe(out int _1);

	HomeAutoData _0024lbe();

	List<int> _0024Lbe();

	bool _0024mbe();
}
