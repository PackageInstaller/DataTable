using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class RotateChallengeDetailModel : IDataModel
{
	private GameData_RotationDungeon _rotationDungeon;

	public int CurrentGroup;

	private List<int> _rotateChips = new List<int>();

	public GameData_RotationDungeon RotationDungeon => _rotationDungeon;

	public int OtherGroup
	{
		get
		{
			if (CurrentGroup == 0)
			{
				return 1;
			}
			return 0;
		}
	}

	public List<int> RotateChips => _rotateChips;

	public void Reset()
	{
	}

	public void Dispose()
	{
	}

	public void InitData(GameData_RotationDungeon rotationDungeon)
	{
		_rotationDungeon = rotationDungeon;
		if (_rotateChips == null)
		{
			return;
		}
		List<int> rotateChipSetting = Singleton<RotateActivityManager>.Get().GetRotateChipSetting(_rotationDungeon.ID);
		if (rotateChipSetting.Count < 4)
		{
			for (int i = rotateChipSetting.Count; i < 4; i++)
			{
				rotateChipSetting.Add(0);
			}
		}
		_rotateChips = rotateChipSetting;
	}

	public List<Buddy> GetTeamBuddyList(int group)
	{
		List<Buddy> list = new List<Buddy>();
		if (_rotationDungeon != null)
		{
			int dungeonId = _rotationDungeon.GetDungeonId(group);
			List<int> rotationDungeonTeam = Singleton<RotateActivityManager>.Get().GetRotationDungeonTeam(dungeonId);
			for (int i = 0; i < rotationDungeonTeam.Count; i++)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(rotationDungeonTeam.get_Item(i));
				if (buddy == null)
				{
					buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(rotationDungeonTeam.get_Item(i));
				}
				if (buddy != null)
				{
					list.Add(buddy);
				}
			}
		}
		return list;
	}

	public int GetDungeonId(int group)
	{
		if (_rotationDungeon != null)
		{
			return _rotationDungeon.GetDungeonId(group);
		}
		return 0;
	}

	public void SetRotateChip(int index, int id)
	{
		if (index >= 0 && index < _rotateChips.Count)
		{
			_rotateChips.set_Item(index, id);
			Singleton<RotateActivityManager>.Get().SetRotateChipSetting(_rotationDungeon.ID, _rotateChips);
		}
	}
}
