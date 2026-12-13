using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeBase : IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase
{
	T _0024HVD<T>(HomeBuildingType _1) where T : class, IHomeBuilding;

	T _0024iVD<T>(int _1) where T : class, IHomeBuilding;

	bool _0024IVD(int _1, out int _1);

	void _0024jVD(int _1);

	bool _0024JVD(int _1, out int _1);

	bool _0024kVD(int _1, out int _1);

	void _0024KVD(int _1);

	HomeSceneCustsomizeObjectInfo _0024lVD(HomeSceneCustsomizePosType _1);

	IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024LVD();

	bool _0024mVD(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1);

	bool _0024MVD(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1);

	bool _0024nVD(HomeSceneCustsomizePosType _1, out int _1);

	void _0024NVD(IEnumerable<int> _1);

	void _0024oVD(HomeSceneCustsomizePosType _1);

	IEnumerable<int> _0024OVD();

	IEnumerable<int> _0024pVD();

	MusicGameSongInfo _0024PVD(int _1);

	void _0024qVD(MusicGameSongPlayResult _1);

	int _0024QVD();

	bool _0024rVD(int _1, out int _1);

	bool _0024RVD(out int _1);

	bool _0024sVD(out int _1);

	bool _0024SVD(int _1, List<HomeAutoTravelData> _1, out int _1);

	bool _0024tVD(out int _1);

	HomeAutoData _0024TVD();

	List<int> _0024uVD();

	bool _0024UVD();
}
