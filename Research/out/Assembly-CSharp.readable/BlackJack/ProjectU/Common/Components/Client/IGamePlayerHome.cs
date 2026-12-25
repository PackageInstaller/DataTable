using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerHome : IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase
{
	void _0024xyd(int p1, int p2, int p3, HomeTravelHistoryInfo p4);

	void _0024Xyd(int p1, int p2, int p3, HomeTravelHistoryInfo p4);

	void _0024yyd(Dictionary<int, int> p1, Dictionary<int, int> p2);

	void _0024Yyd(int p1);

	void _0024fYd(int p1, List<BagItem> p2, int p3);

	void _0024Zyd(int p1, int p2, int p3, DateTime p4, DateTime p5, List<PlantSeedEventInfo> p6);

	void _0024aYd(int p1, IEnumerable<PlantSeedEventInfo> p2);

	void _0024AYd(DateTime p1);

	void _0024bYd();

	void _0024BYd(HomeAutoData p1);

	void _0024cYd(DateTime p1);

	List<ItemInfo> _0024CYd();

	List<ItemInfo> _0024dYd(List<HomeAutoTravelData> p1, int p2);

	int _0024DYd(List<HomeAutoTravelData> p1);

	void _0024eYd(List<HomeTravelInfo> p1);

	void _0024EYd(Dictionary<int, int> p1, Dictionary<int, int> p2);
}
