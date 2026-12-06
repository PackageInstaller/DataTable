using System.Collections.Generic;
using App.GameLogic.Model;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace App.GameLogic.Controller;

public class Ctrl_RogueTalent : UIController<RogueTalentModel>
{
	public int ActivedCount
	{
		get
		{
			int num = 0;
			foreach (bool value in Model.ActivedInfoDic.Values)
			{
				if (value)
				{
					num++;
				}
			}
			return num;
		}
	}

	public List<List<int>> GetGroupList()
	{
		return Model.GroupList;
	}

	public int GetTalentStatus(int id)
	{
		return Model.GetTalentStatus(id);
	}

	public GameData_RogueTalent GetTalentData(int id)
	{
		return Singleton<DataHub>.Get().GetData<GameData_RogueTalent>(id);
	}

	public int GetLeftTalentPoint()
	{
		return Model.LeftTalentPoint;
	}

	public void ActiveTalent(int id)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, bool> item in Model.ActivedInfoDic)
		{
			if (item.Value)
			{
				list.Add(item.Key);
			}
		}
		list.Add(id);
		Singleton<RogueManager>.Get().Proto_Rogue_setTalent(list, (bool success) =>
		{
			if (success)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_RogueTalentActiveSuccess"));
				Model.RefreshTalentInfo();
				Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEvent_TalentStatusChanged>()();
				Singleton<RedManager>.Get().UpdateRogueTalentRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Rogue_TalentActiveRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
			}
		});
	}

	public void RefreshTalentInfo()
	{
		Model.RefreshTalentInfo();
	}

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}
}
