using Azur.Gameplay.Table;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.World;

namespace Gameplay.Modules.BigWorld;

public class UltimateSkillInputAction : PlayerSkillInputAction
{
	private SystemUnlockStore _systemUnlockStore;

	public override void UnRegisterInput()
	{
		base.UnRegisterInput();
		_systemUnlockStore = null;
	}

	private bool CanCast()
	{
		if (!CheckCanInput())
		{
			return false;
		}
		if (!SkillInputUtil.CheckCanAttack(Lens.Gameplay.World.ESkillType.UltraSkill))
		{
			return false;
		}
		if (!WorldAdapter.GetSystemUnlock(100))
		{
			return false;
		}
		if (AzurWorld.HomeMgr.isInHome || AzurWorld.HomeDormMgr.IsInDorm)
		{
			return false;
		}
		if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity != null)
		{
			PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
			if (entity != null && entity.data.controllingEntity.entity.data.entityType == EEntityType.Mount)
			{
				return false;
			}
		}
		if (_systemUnlockStore == null)
		{
			_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		}
		if (!_systemUnlockStore.GetSystemIsOpen(3003))
		{
			return false;
		}
		return true;
	}

	protected override void OnKeyDown()
	{
		base.OnKeyDown();
		if (TryGetPlayableAimWorldEffectId(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill3), out var _) || !CanCast())
		{
			return;
		}
		SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, 4);
		if (skill == null || skill.config.inputTriggerType != 0)
		{
			return;
		}
		if (skill.conditionType == ESkillConditionType.WaterCheck)
		{
			AliveData aliveData = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity.GetData<AliveData>();
			WorldSceneManager.GetPositionHeight(aliveData.transform.position, out var _, out var waterDepth);
			float num = aliveData.characterControlProperty.MinSwimmingDepth();
			if (waterDepth >= num)
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("puzzle_kibo_notice"));
			}
		}
		if (!skill.config.GetSkillTag().Contains(23))
		{
			OnSkill(EInputEventType.Skill3, GetSkillSlotType(EInputEventType.Skill3), EInputTriggerType.Down);
		}
	}

	protected override void OnKeyUp()
	{
		base.OnKeyUp();
		if (TryGetPlayableAimWorldEffectId(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill3), out var _))
		{
			if (CanCast())
			{
				SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill3));
				if (skill != null)
				{
					EInputTriggerType inputTriggerType = (EInputTriggerType)skill.config.inputTriggerType;
					OnSkill(EInputEventType.Skill3, GetSkillSlotType(EInputEventType.Skill3), inputTriggerType);
				}
			}
		}
		else if (CanCast())
		{
			SkillProperty.Skill skill2 = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, 4);
			if (skill2 != null && skill2.config.inputTriggerType == 2)
			{
				OnSkill(EInputEventType.Skill3, GetSkillSlotType(EInputEventType.Skill3), EInputTriggerType.Up);
			}
		}
	}

	protected override bool OnKeyPress(float pressedTime)
	{
		base.OnKeyPress(pressedTime);
		SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill3));
		if (skill == null || skill.config.inputTriggerType != 1 || (float)skill.config.holdTriggerTime > pressedTime * 1000f)
		{
			return false;
		}
		return OnSkill(EInputEventType.Skill3, GetSkillSlotType(EInputEventType.Skill3), EInputTriggerType.Press);
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);
		if (m_shareInputData.CheckCanPreInput() && m_shareInputData.preInputType == EInputEventType.Skill3)
		{
			switch (m_shareInputData.inputTriggerType)
			{
			case EInputTriggerType.Down:
				OnSkill(EInputEventType.Skill3, GetSkillSlotType(EInputEventType.Skill3), EInputTriggerType.Down, record: false);
				break;
			case EInputTriggerType.Up:
				OnSkill(EInputEventType.Skill3, GetSkillSlotType(EInputEventType.Skill3), EInputTriggerType.Up, record: false);
				break;
			case EInputTriggerType.None:
			case EInputTriggerType.Press:
				break;
			}
		}
	}
}
