using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeBase : IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase
{
	T _0024bce<T>(HomeBuildingType p1) where T : class, IHomeBuilding;

	T _0024Bce<T>(int p1) where T : class, IHomeBuilding;

	bool _0024cce(int p1, out int p2);

	void _0024Cce(int p1);

	bool _0024dce(int p1, out int p2);

	bool _0024Dce(int p1, out int p2);

	void _0024ece(int p1);

	HomeSceneCustsomizeObjectInfo _0024Ece(HomeSceneCustsomizePosType p1);

	IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024fce();

	bool _0024Fce(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3, out int p4);

	bool _0024gce(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3, out int p4);

	bool _0024Gce(HomeSceneCustsomizePosType p1, out int p2);

	void _0024hce(IEnumerable<int> p1);

	void _0024Hce(HomeSceneCustsomizePosType p1);

	IEnumerable<int> _0024ice();

	IEnumerable<int> _0024Ice();

	MusicGameSongInfo _0024jce(int p1);

	void _0024Jce(MusicGameSongPlayResult p1);

	int _0024kce();

	bool _0024Kce(int p1, out int p2);

	bool _0024lce(out int p1);

	bool _0024Lce(out int p1);

	bool _0024mce(int p1, List<HomeAutoTravelData> p2, out int p3);

	bool _0024Mce(out int p1);

	HomeAutoData _0024nce();

	List<int> _0024Nce();

	bool _0024oce();
}
