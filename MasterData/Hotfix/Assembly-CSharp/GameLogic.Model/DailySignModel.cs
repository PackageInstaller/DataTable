using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.Model;

public class DailySignModel : IDataModel
{
	private List<VectItemInt> _listMonthlyReward = new List<VectItemInt>();

	private List<GameData_DailySign> _listDailySign = new List<GameData_DailySign>();

	public List<VectItemInt> MonthlyRewards => _listMonthlyReward;

	public List<RewardGet> GetSignStage(int count, out List<GameData_DailySign> listSign)
	{
		List<RewardGet> result = null;
		listSign = null;
		if (_listDailySign == null || _listDailySign.Count == 0)
		{
			return result;
		}
		int num = count % _listDailySign.Count;
		num = ((num > 0) ? num : _listDailySign.Count);
		listSign = new List<GameData_DailySign>();
		result = new List<RewardGet>();
		int round = _listDailySign.get_Item(num - 1).round;
		for (int i = 0; i < _listDailySign.Count; i++)
		{
			if (_listDailySign.get_Item(i).round != round)
			{
				continue;
			}
			listSign.Add(_listDailySign.get_Item(i));
			if (i < num - 1)
			{
				result.Add(RewardGet.Got);
			}
			else if (i == num - 1)
			{
				if (Singleton<SignRewardManager>.Get().FirstOpenToday)
				{
					result.Add(RewardGet.CanGet);
				}
				else
				{
					result.Add(RewardGet.Got);
				}
			}
			else
			{
				result.Add(RewardGet.None);
			}
		}
		return result;
	}

	public void Reset()
	{
		_listMonthlyReward.Clear();
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_MONTHLY_CARD_ITEMS).Split('|');
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					continue;
				}
				string[] array2 = array[i].Split(';');
				if (array2.Length < 2)
				{
					continue;
				}
				int result = 0;
				int result2 = 0;
				if (int.TryParse(array2[0], out result) && int.TryParse(array2[1], out result2))
				{
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
					if (data != null && result2 > 0)
					{
						_listMonthlyReward.Add(new VectItemInt(data, result2));
					}
				}
			}
		}
		_listDailySign.Clear();
		Singleton<DataHub>.Get().GetDataList(out _listDailySign);
	}

	public void Dispose()
	{
		_listMonthlyReward.Clear();
		_listMonthlyReward = null;
		_listDailySign.Clear();
		_listDailySign = null;
	}
}
