using System;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.Scenario;

public abstract class CellScenarioSkillNodeBase : UIModule
{
	public Action<CellScenarioSkillNodeBase> onSelection;

	private TimerComponent m_timer;

	public int SkillID { get; private set; }

	public int ActivityId { get; private set; }

	public int SaveId { get; private set; }

	public abstract bool Select { get; set; }

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public abstract void SetToggleInteractable(bool isInteractable = true);

	public abstract void RefreshSkillVisual(bool obtained, bool unlocked);

	public abstract void CopyFrom(CellScenarioSkillNodeBase other);

	public void SetSkill(int skillID, int activityId = 0, int saveId = 0)
	{
		ActivityId = activityId;
		SaveId = saveId;
		SkillID = skillID;
		bool isObtained = GetIsObtained();
		bool isUnlocked = GetIsUnlocked();
		bool flag = PlayerPrefsUtility.GetBool(AzurWorld.playerMgr.myPlayerId + "ScenarioSkillUnlock" + SkillID);
		RefreshSkillVisual(isObtained & flag, isUnlocked);
	}

	public virtual bool IsReadyForAnim()
	{
		return true;
	}

	public bool RefreshUnlock(int index, bool hasPlay)
	{
		if (!PrepareUnlockVisual(hasPlay))
		{
			return false;
		}
		PlayUnlockAnimation(index);
		return true;
	}

	public bool PrepareUnlockVisual(bool hasPlay)
	{
		if (TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(SkillID) == null || !GetIsUnlocked())
		{
			return false;
		}
		if (GetIsObtained() && !hasPlay)
		{
			RefreshSkillVisual(obtained: false, unlocked: true);
			return true;
		}
		return false;
	}

	public void PlayUnlockAnimation(int index)
	{
		PlayerPrefsUtility.SetBool(AzurWorld.playerMgr.myPlayerId + "ScenarioSkillUnlock" + SkillID, state: true);
		m_timer.AddTimerOnce(SkillID.ToString(), (float t) =>
		{
			StopAnimation("anim_scenario_skilltree_cell_unlock");
			PlayAnimation("anim_scenario_skilltree_cell_unlock");
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Skill_Unlock");
			m_timer.AddTimerOnce(SkillID + "_unlock_done", (float _) =>
			{
				RefreshSkillVisual(obtained: true, unlocked: true);
				if (Select)
				{
					onSelection?.Invoke(this);
				}
			}, 0.5f);
		}, 0.1f + (float)index * 0.03f);
	}

	private bool GetIsObtained()
	{
		bool result = false;
		TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(SkillID);
		if (data != null)
		{
			result = ((ActivityId <= 0 || SaveId <= 0) ? AzurWorld.scenarioManager.ConditionChecker.Check(data.condition) : AzurWorld.scenarioManager.ConditionChecker.CheckWithSaveData(ActivityId, SaveId, data.condition));
		}
		return result;
	}

	private bool GetIsUnlocked()
	{
		bool result = false;
		TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(SkillID);
		if (data == null)
		{
			return false;
		}
		bool flag = data.unlockcondition.Contains("|");
		string[] array = new string[3];
		if (flag)
		{
			array = data.unlockcondition.Split("|");
		}
		if (ActivityId > 0 && SaveId > 0)
		{
			if (!flag)
			{
				result = string.IsNullOrEmpty(data.unlockcondition) || AzurWorld.scenarioManager.ConditionChecker.CheckWithSaveData(ActivityId, SaveId, data.unlockcondition);
			}
			else
			{
				string[] array2 = array;
				foreach (string condition in array2)
				{
					if (AzurWorld.scenarioManager.ConditionChecker.CheckWithSaveData(ActivityId, SaveId, condition))
					{
						result = true;
						break;
					}
				}
			}
		}
		else if (flag)
		{
			string[] array2 = array;
			foreach (string condition2 in array2)
			{
				if (AzurWorld.scenarioManager.ConditionChecker.Check(condition2))
				{
					result = true;
					break;
				}
			}
		}
		else
		{
			result = AzurWorld.scenarioManager.ConditionChecker.Check(data.unlockcondition);
		}
		return result;
	}
}
