using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerHome : IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase
{
	void _0024QSd(int _1, int _1, int _1, HomeTravelHistoryInfo _1);

	void _0024rSd(int _1, int _1, int _1, HomeTravelHistoryInfo _1);

	void _0024RSd(Dictionary<int, int> _1, Dictionary<int, int> _1);

	void _0024sSd(int _1);

	void _0024YSd(int _1, List<BagItem> _1, int _1);

	void _0024tSd(int _1, int _1, int _1, DateTime _1, DateTime _1, List<PlantSeedEventInfo> _1);

	void _0024TSd(int _1, IEnumerable<PlantSeedEventInfo> _1);

	void _0024uSd(DateTime _1);

	void _0024USd();

	void _0024vSd(HomeAutoData _1);

	void _0024VSd(DateTime _1);

	List<ItemInfo> _0024wSd();

	List<ItemInfo> _0024WSd(List<HomeAutoTravelData> _1, int _1);

	int _0024xSd(List<HomeAutoTravelData> _1);

	void _0024XSd(List<HomeTravelInfo> _1);

	void _0024ySd(Dictionary<int, int> _1, Dictionary<int, int> _1);
}
