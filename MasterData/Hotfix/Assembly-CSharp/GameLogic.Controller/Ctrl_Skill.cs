using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Skill : UIController<GrowupModel>
{
	private int _buddyId;

	private Character _character;

	public int BuddyId => _buddyId;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddy);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddy);
	}

	private void CallBack_RefreshBuddy(GameData_CharacterPlayer buddyData, AnimDir dir)
	{
		RP_GetSkillData();
	}

	public void RP_GetSkillData()
	{
		FlushData_RefreshBaseInfo();
	}

	private void FlushData_RefreshBaseInfo()
	{
		List<GameData_Skill> list = new List<GameData_Skill>();
		List<Skill> list2 = new List<Skill>();
		Buddy currentBuddy = GetBindModel().CurrentBuddy;
		if (currentBuddy == null)
		{
			return;
		}
		List<Character> charactersByID = Singleton<CharacterManager>.Get().GetCharactersByID(currentBuddy.ID);
		_character = charactersByID.get_Item(0);
		_buddyId = currentBuddy.ID;
		List<int> characterSkills = DataMisc.GetCharacterSkills(currentBuddy.ID);
		if (characterSkills == null)
		{
			return;
		}
		for (int i = 0; i < characterSkills.Count; i++)
		{
			GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(characterSkills.get_Item(i));
			Skill skillById = _character.SkillSystem.GetSkillById(data.ID);
			if (data.showType != 0)
			{
				list.Add(data);
				list2.Add(skillById);
			}
		}
		list.Sort((GameData_Skill left, GameData_Skill right) =>
		{
			if (left.showType > right.showType)
			{
				return 1;
			}
			return (left.showType != right.showType) ? (-1) : 0;
		});
		list2.Sort((Skill left, Skill right) =>
		{
			if (left.Data.showType > right.Data.showType)
			{
				return 1;
			}
			return (left.Data.showType != right.Data.showType) ? (-1) : 0;
		});
	}
}
