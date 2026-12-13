using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerHome : IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase
{
	void _0024vxd(int _1, int _1, int _1, HomeTravelHistoryInfo _1);

	void _0024Vxd(int _1, int _1, int _1, HomeTravelHistoryInfo _1);

	void _0024wxd(Dictionary<int, int> _1, Dictionary<int, int> _1);

	void _0024Wxd(int _1);

	void _0024dXd(int _1, List<BagItem> _1, int _1);

	void _0024Xxd(int _1, int _1, int _1, DateTime _1, DateTime _1, List<PlantSeedEventInfo> _1);

	void _0024yxd(int _1, IEnumerable<PlantSeedEventInfo> _1);

	void _0024Yxd(DateTime _1);

	void _0024zxd();

	void _0024Zxd(HomeAutoData _1);

	void _0024aXd(DateTime _1);

	List<ItemInfo> _0024AXd();

	List<ItemInfo> _0024bXd(List<HomeAutoTravelData> _1, int _1);

	int _0024BXd(List<HomeAutoTravelData> _1);

	void _0024cXd(List<HomeTravelInfo> _1);

	void _0024CXd(Dictionary<int, int> _1, Dictionary<int, int> _1);
}
