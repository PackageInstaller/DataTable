using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public abstract class PageScenarioSkillTreeBase : Page
{
	protected List<List<int>> m_SkillLocationTree = new List<List<int>>();

	protected const char UnlockStateSeparator = '|';

	protected readonly HashSet<int> m_playedUnlockBefore = new HashSet<int>();

	protected HashSet<int> m_playedCurrent = new HashSet<int>();

	protected string m_unlockStateKey;

	protected string m_scenarioUUID;

	protected int _saveId;

	protected int _activityId;

	protected abstract Animation InfoAnimation { get; }

	protected virtual bool SkillsPrepared => false;

	public override void Created()
	{
		if (options is PageScenarioSkillTreeOptions pageScenarioSkillTreeOptions)
		{
			_saveId = pageScenarioSkillTreeOptions.SaveId;
			_activityId = pageScenarioSkillTreeOptions.ActivityId;
		}
		else
		{
			_activityId = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		}
		InitialRowHead();
		InitialColHead();
	}

	protected virtual void InitSkills()
	{
		InitSkillsUnderSkillRoot("skillRoot");
	}

	protected void InitSkillsUnderSkillRoot(string rootName)
	{
		RectTransform component = bind.GetComponent<RectTransform>(rootName);
		if (component == null)
		{
			return;
		}
		m_playedCurrent.Clear();
		m_playedCurrent.AddRange(m_playedUnlockBefore);
		foreach (KeyValuePair<int, TDGameEventsCulSkillTree> item in TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance())
		{
			if (item.Value.systemId != _activityId)
			{
				continue;
			}
			int skillnode = item.Value.skillnode;
			int num = item.Value.pos - 1;
			if (component.childCount > num)
			{
				GameObject go = component.GetChild(num).gameObject;
				CellScenarioSkillNodeBase cellScenarioSkillNodeBase = SpawnSkillNode(rootName, go);
				cellScenarioSkillNodeBase.SetSkill(skillnode, _activityId, _saveId);
				cellScenarioSkillNodeBase.onSelection = OnSkillSelection;
				int skillLocation = GetSkillLocation(_activityId, _saveId, skillnode);
				bool hasPlay = m_playedCurrent.Contains(skillnode);
				if (cellScenarioSkillNodeBase.RefreshUnlock(skillLocation, hasPlay))
				{
					m_playedCurrent.Add(skillnode);
				}
			}
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (!SkillsPrepared)
		{
			InitUnlockState();
			InitSkills();
		}
		SaveUnlockState();
	}

	public override void OnClose()
	{
		m_playedUnlockBefore.Clear();
		m_playedCurrent.Clear();
		m_unlockStateKey = null;
		m_scenarioUUID = null;
		base.OnClose();
	}

	protected abstract CellScenarioSkillNodeBase SpawnSkillNode(string rootName, GameObject go);

	protected abstract void OnSkillSelection(CellScenarioSkillNodeBase cell);

	protected void PlayInfoChangeAnimation()
	{
		if (InfoAnimation != null)
		{
			InfoAnimation.Stop();
			InfoAnimation.Play("anim_scenario_skilltree_info_change");
		}
	}

	protected int GetSkillLocation(int activityId, int saveID, int skillID)
	{
		if (saveID > 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < m_SkillLocationTree.Count; i++)
		{
			for (int j = 0; j < m_SkillLocationTree.get_Item(i).Count; j++)
			{
				if (skillID == m_SkillLocationTree.get_Item(i).get_Item(j))
				{
					return num;
				}
				if (IsSkillUnlockCurrent(activityId, saveID, skillID))
				{
					num++;
				}
			}
		}
		return num;
	}

	private bool IsSkillUnlockCurrent(int activityId, int saveId, int skillID)
	{
		bool result = false;
		TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(skillID);
		if (data != null)
		{
			bool flag = false;
			flag = ((saveId <= 0) ? AzurWorld.scenarioManager.ConditionChecker.Check(data.condition) : AzurWorld.scenarioManager.ConditionChecker.CheckWithSaveData(activityId, saveId, data.condition));
			bool flag2 = m_playedCurrent.Contains(skillID);
			if (flag && !flag2)
			{
				result = true;
			}
		}
		return result;
	}

	protected void InitUnlockState()
	{
		m_playedUnlockBefore.Clear();
		int myPlayerId = (int)AzurWorld.playerMgr.myPlayerId;
		m_scenarioUUID = AzurWorld.scenarioManager.RuntimeData.ScenarioUUID;
		m_unlockStateKey = $"{myPlayerId}_Scenario_Skill_Unlock_{_activityId}";
		string text = PlayerPrefsUtility.GetString(m_unlockStateKey);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(m_scenarioUUID))
		{
			return;
		}
		string[] array = text.Split('|');
		if (array.Length != 2 || array[0] != m_scenarioUUID)
		{
			return;
		}
		string[] array2 = array[1].Split(',');
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.TryParse(array2[i], out var result))
			{
				m_playedUnlockBefore.Add(result);
			}
		}
	}

	protected abstract void InitialRowHead();

	protected abstract void InitialColHead();

	private void SaveUnlockState()
	{
		if (!string.IsNullOrEmpty(m_unlockStateKey) && !string.IsNullOrEmpty(m_scenarioUUID))
		{
			string value = m_scenarioUUID + "|" + string.Join(",", m_playedCurrent);
			PlayerPrefsUtility.SetString(m_unlockStateKey, value);
		}
	}
}
