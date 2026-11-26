using System;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class CellTipKiboUp : UIModule
{
	protected const string IMG_BEFORE = "img_before";

	protected const string IMG_AFTER = "img_after";

	protected const string GO_SKILL = "go_skill";

	protected const string GO_LEVEL = "go_level";

	protected const string IMG_SKILL = "img_skill";

	protected LImageBinderWrap<string> m_imgBefore;

	protected LImageBinderWrap<string> m_imgAfter;

	protected GameObjectBinderWrapBool m_goSkill;

	protected GameObjectBinderWrapBool m_goLevel;

	protected LImageBinderWrap<string> m_imgSkill;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	public Action<CellTipKiboUp> onCloseCallback;

	private string animOut;

	private TimerComponent timer;

	public float time = 2f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_imgBefore = new LImageBinderWrap<string>("img_before", bind);
		m_imgAfter = new LImageBinderWrap<string>("img_after", bind);
		m_goSkill = new GameObjectBinderWrapBool("go_skill", bind);
		m_goLevel = new GameObjectBinderWrapBool("go_level", bind);
		m_imgSkill = new LImageBinderWrap<string>("img_skill", bind);
	}

	public override void Created()
	{
		timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		timer.AddTimerOnce(OnTimerOut, time);
	}

	private void OnTimerOut(float t)
	{
		AnimationClip clip = m_anim.GetClip(animOut);
		if (clip != null)
		{
			m_anim.Play(animOut);
			timer.AddTimerOnce(OnTimerClose, clip.length);
		}
		else
		{
			OnTimerClose(0f);
		}
	}

	private void OnTimerClose(float t)
	{
		onCloseCallback?.Invoke(this);
	}

	public void SetAssistID(int assistID)
	{
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value))
		{
			m_imgBefore.Value = GetIcon(assistID, value.level - 1);
			m_imgAfter.Value = GetIcon(assistID, value.level);
			m_goSkill.Value = false;
			m_goLevel.Value = true;
			m_anim.Play("anim_ScenarioTips_TipNameDesc_Level_in");
			animOut = "anim_ScenarioTips_TipNameDesc_Level_out";
		}
	}

	public void SetSkillID(int skillID)
	{
		m_goSkill.Value = true;
		m_goLevel.Value = false;
		TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(skillID);
		if (data.icon.Length != 0)
		{
			m_imgSkill.Value = data.icon[0];
		}
		m_anim.Play("anim_ScenarioTips_TipNameDesc_Skill_in");
		animOut = "anim_ScenarioTips_TipNameDesc_Skill_out";
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Buff");
	}

	private string GetIcon(int id, int level)
	{
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(id, level);
		if (data == null)
		{
			return string.Empty;
		}
		if (data.assistoriginid > 0)
		{
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.assistoriginid);
			if (data2 != null && data2.petIcon.Length != 0)
			{
				return data2.petIcon[0];
			}
		}
		return data.icon[0];
	}
}
