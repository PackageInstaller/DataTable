using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;

namespace GameLogic.GameModules.MessageModule;

public struct CompBuddyPlay : IDynamicData
{
	public GameData_CharacterPlay Data;

	public CommonActivityData Activity;

	public static CompBuddyPlay Default => new CompBuddyPlay(null);

	public CompBuddyPlay(GameData_CharacterPlay buddyPlayData)
	{
		Data = buddyPlayData;
		if (buddyPlayData != null)
		{
			GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(buddyPlayData.actId);
			CSV_Activity cSV_Activity = ClientCsvCacheSystem.Get_activity(data.ID);
			if (data != null && cSV_Activity != null)
			{
				Activity = new CommonActivityData(data, cSV_Activity);
			}
			else
			{
				Activity = null;
			}
		}
		else
		{
			Activity = null;
		}
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.BuddyPlay;
	}

	public bool Valid()
	{
		if (Data != null)
		{
			return Activity != null;
		}
		return false;
	}

	public void Dispose()
	{
	}
}
