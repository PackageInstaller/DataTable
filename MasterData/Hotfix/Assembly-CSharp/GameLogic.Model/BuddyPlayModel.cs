using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class BuddyPlayModel : IDataModel
{
	private Buddy _current;

	private CompBuddyPlay _buddyPlay = CompBuddyPlay.Default;

	public Buddy Current => _current;

	public CompBuddyPlay BuddyPlay => _buddyPlay;

	public bool GotReward { get; set; }

	public void SetData(int buddyId)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterPlay> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).buddyId == buddyId)
				{
					_buddyPlay = new CompBuddyPlay(dataList.get_Item(i));
					break;
				}
			}
		}
		if (BuddyPlay.Valid())
		{
			_current = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(BuddyPlay.Data.actor);
		}
	}

	public void Reset()
	{
		_current = null;
		GotReward = false;
		_buddyPlay = CompBuddyPlay.Default;
	}

	public void Dispose()
	{
		_current = null;
		GotReward = false;
		_buddyPlay = CompBuddyPlay.Default;
	}
}
