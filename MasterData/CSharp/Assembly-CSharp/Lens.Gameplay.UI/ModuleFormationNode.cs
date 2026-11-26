using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleFormationNode : UIModule
{
	private const string TEXT_INDEX = "text_index";

	private const string JOIN_SKILL_CD = "joinSkillCD";

	private const string PRE_SWITCH_HERO_CD_DOWN = "pre_SwitchHero_CD_down";

	private const string PRE_SWITCH_HERO_CD_LOOP = "pre_SwitchHero_CD_loop";

	private const string PRE_SWITCH_HERO_CD_UP = "pre_SwitchHero_CD_up";

	protected BinderWrap<string> p_textIndex;

	protected BinderWrap<float> p_joinSkillCd;

	protected BinderWrap<bool> p_switchHeroCdDownActive;

	protected BinderWrap<bool> p_switchHeroCdLoopActive;

	protected BinderWrap<bool> p_switchHeroCdUpActive;

	protected ulong p_heroId;

	protected int p_index;

	protected SkillProperty.Skill p_joinOrExitSkill;

	private Tween m_cdTween;

	private TimerComponent _timer;

	private bool _bShowingJoinSkillCD;

	public override void BindComponent()
	{
		p_textIndex = new BinderWrap<string>("text_index", bind);
		p_joinSkillCd = new BinderWrap<float>("joinSkillCD", bind);
		p_switchHeroCdDownActive = new BinderWrap<bool>("pre_SwitchHero_CD_down", bind);
		p_switchHeroCdLoopActive = new BinderWrap<bool>("pre_SwitchHero_CD_loop", bind);
		p_switchHeroCdUpActive = new BinderWrap<bool>("pre_SwitchHero_CD_up", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		ExternalManager.AddEvent(EExternalEventType.OnCastSwitchSkill, OnCastSwitchSkill);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		_timer.AddTimer("FormationNodeCd", UpdateJoinSkillCd, 0.1f);
		RefreshFormationIndex();
	}

	public override void OnClose()
	{
		ClearTween();
		_timer.RemoveTimer("FormationNodeCd");
		ExternalManager.RemoveEvent(EExternalEventType.OnCastSwitchSkill, OnCastSwitchSkill);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshFormationIndex();
	}

	private void RefreshFormationIndex()
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (myPlayerData == null)
		{
			return;
		}
		p_index = myPlayerData.formationMainControlIndex;
		p_textIndex.value = (p_index + 1).ToString();
		p_heroId = myPlayerData.GetFormationHero(p_index)?.createData.heroGuid ?? 0;
		if (p_heroId == 0L)
		{
			ClearTween();
			p_joinSkillCd.value = 1f;
			ShowEndSkillCdEffect();
			return;
		}
		EntityHandle heroEntity = myPlayerData.GetHeroEntity(p_index);
		if (heroEntity == null || !heroEntity.IsValid())
		{
			ClearTween();
			p_joinSkillCd.value = 1f;
			ShowEndSkillCdEffect();
		}
		else
		{
			SkillProperty skillProperty = heroEntity.GetEntity<HeroEntity>().data.skillProperty;
			p_joinOrExitSkill = skillProperty.GetSkillBySlot(203) ?? skillProperty.GetSkillBySlot(201);
			RefreshSkillCd();
		}
	}

	private void OnCastSwitchSkill(BaseEventArgs args)
	{
		CastSkillArgs castSkillArgs = args as CastSkillArgs;
		int castConfigId = castSkillArgs.castConfigId;
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(p_heroId);
		if (hero != null && castConfigId == hero.configId)
		{
			int type = castSkillArgs.type;
			EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(p_index);
			if (type == 203)
			{
				p_joinOrExitSkill = heroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(203);
				RefreshSkillCd();
			}
			else
			{
				p_joinOrExitSkill = heroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(201);
				RefreshSkillCd();
			}
		}
	}

	private void RefreshSkillCd()
	{
		ClearTween();
		float num = 0f;
		float num2 = 0f;
		if (p_joinOrExitSkill != null)
		{
			num = MyFloatUtility.GetFloat(p_joinOrExitSkill.coolDown.coolDown);
			num2 = MyFloatUtility.GetFloat(p_joinOrExitSkill.coolDown.coolTime);
		}
		if (num2 <= 0f)
		{
			p_joinSkillCd.value = 1f;
			ShowEndSkillCdEffect();
			_bShowingJoinSkillCD = false;
		}
		else
		{
			ShowStartSkillCdEffect();
			_bShowingJoinSkillCD = true;
			p_joinSkillCd.value = (num - num2) / (num + 1E-05f);
		}
	}

	private void UpdateJoinSkillCd(float deltaTime)
	{
		if (p_joinOrExitSkill == null || p_heroId == 0)
		{
			return;
		}
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(p_index);
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return;
		}
		SkillProperty skillProperty = heroEntity.GetEntity<HeroEntity>().data.skillProperty;
		SkillProperty.Skill skill = skillProperty.GetSkillBySlot(203) ?? skillProperty.GetSkillBySlot(201);
		if (skill == null)
		{
			return;
		}
		p_joinOrExitSkill = skill;
		CoolDown coolDown = skill.coolDown;
		float num = MyFloatUtility.GetFloat(coolDown.coolTime);
		float num2 = MyFloatUtility.GetFloat(coolDown.coolDown);
		if (num <= 0f || num2 <= 0f)
		{
			if (_bShowingJoinSkillCD)
			{
				p_joinSkillCd.value = 1f;
				ShowEndSkillCdEffect();
				_bShowingJoinSkillCD = false;
			}
			return;
		}
		float num3 = 1f - num / num2;
		if (Mathf.Abs(num3 - p_joinSkillCd.value) > 0.001f)
		{
			p_joinSkillCd.value = num3;
		}
		if (num3 >= 1f)
		{
			ShowEndSkillCdEffect();
			_bShowingJoinSkillCD = false;
		}
		else if (!_bShowingJoinSkillCD)
		{
			ShowStartSkillCdEffect();
			_bShowingJoinSkillCD = true;
		}
	}

	private void ShowStartSkillCdEffect()
	{
		p_switchHeroCdUpActive.value = false;
		p_switchHeroCdLoopActive.value = false;
		p_switchHeroCdDownActive.value = true;
	}

	private void ShowEndSkillCdEffect()
	{
		p_switchHeroCdUpActive.value = true;
		p_switchHeroCdLoopActive.value = true;
		p_switchHeroCdDownActive.value = false;
	}

	private void ClearTween()
	{
		if (m_cdTween != null)
		{
			m_cdTween.Kill();
			m_cdTween = null;
		}
	}
}
