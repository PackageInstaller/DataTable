using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class KiBoSkillBarComponent3D : CommonBarComponent3D
{
	public LTextMeshProUGUI skillName;

	public LImage skillIcon;

	public Animation animation;

	public string skillAnimation = "anim_petduel_petskill";

	public float duration = 1.65f;

	private int m_skillId;

	private float m_curTime;

	private bool m_isPlaying;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		Refresh();
		AliveHandler obj = m_aliveEntity.entity.handler as AliveHandler;
		obj.skillEventHandler.RegisterSkillStartHandler(OnStartHandler);
		obj.SkillSyncEventHandler.RegisterSkillStartHandler(OnSyncStartSkill);
		TryReplayCurrentUltraSkill();
	}

	private void TryReplayCurrentUltraSkill()
	{
		if (m_skillId == 0)
		{
			return;
		}
		AliveData data = m_aliveEntity.GetData<AliveData>();
		if (data != null)
		{
			SkillSyncInfo skillSyncInfo = data.skillSyncInfo;
			if (skillSyncInfo.curSkillSlot == 206 && skillSyncInfo.curSkillId == m_skillId)
			{
				PlaySkill(stopBeforeRewind: true);
			}
		}
	}

	private void OnSyncStartSkill(SkillStartInfo obj)
	{
		if (!m_aliveEntity.GetData<AliveData>().isMainControl && obj.skillId == m_skillId)
		{
			PlaySkill(stopBeforeRewind: false);
		}
	}

	private void OnStartHandler(SkillStartInfo obj)
	{
		if (obj.skillId == m_skillId)
		{
			PlaySkill(stopBeforeRewind: true);
		}
	}

	private void PlaySkill(bool stopBeforeRewind)
	{
		if (m_isPlaying)
		{
			animation.Rewind(skillAnimation);
			if (stopBeforeRewind)
			{
				animation.Stop();
			}
		}
		m_isPlaying = true;
		gameObject.SetActive(value: true);
		animation.Play(skillAnimation);
		m_curTime = 0f;
		NotifyOtherComponentEvent(EBattleHeadInfoEventType.KiBoVersusUltraSkillStart);
	}

	private void Refresh()
	{
		m_isPlaying = false;
		SkillProperty.Skill skillBySlot = (m_aliveEntity.entity.data as AliveData).skillProperty.GetSkillBySlot(206);
		if (skillBySlot != null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.skillConfig.id);
			if (data.battleSkillIcon != null && data.battleSkillIcon.Length != 0)
			{
				skillIcon.LoadSprite(data.battleSkillIcon[0]);
			}
			skillName.text = data.name.value;
			m_skillId = data.id;
		}
		gameObject.SetActive(value: false);
	}

	public override void Release()
	{
		skillIcon.ClearBindings();
		if (m_isPlaying)
		{
			animation.Rewind(skillAnimation);
			animation.Stop();
		}
		m_isPlaying = false;
		gameObject.SetActive(value: false);
		if (m_aliveEntity != null && m_aliveEntity.IsValid() && m_aliveEntity.entity.handler != null)
		{
			AliveHandler obj = m_aliveEntity.entity.handler as AliveHandler;
			obj.skillEventHandler.RemoveSkillStartHandle(OnStartHandler);
			obj.SkillSyncEventHandler.RemoveSkillStartHandle(OnSyncStartSkill);
		}
		base.Release();
	}

	public override void MonoUpdate()
	{
		base.MonoUpdate();
		if (m_isPlaying)
		{
			m_curTime += Time.deltaTime;
			if (m_curTime >= duration)
			{
				m_isPlaying = false;
				NotifyOtherComponentEvent(EBattleHeadInfoEventType.KiBoVersusUltraSkillStop);
				gameObject.SetActive(value: false);
			}
		}
	}
}
