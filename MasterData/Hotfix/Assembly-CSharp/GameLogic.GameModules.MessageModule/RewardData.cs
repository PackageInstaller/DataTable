using GameLogic.Data;

namespace GameLogic.GameModules.MessageModule;

public struct RewardData : IDynamicData
{
	private GameData_Item _data;

	public GameData_Item Data => _data;

	public RewardData(GameData_Item data)
	{
		_data = data;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Reward;
	}

	public bool Valid()
	{
		return _data != null;
	}

	public void Dispose()
	{
		_data = null;
	}
}
