using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class InputShareData : IClass
{
	private EntityHandle m_playerEntity;

	private float m_preInputTime;

	public float curPreInputTime { get; private set; }

	public int preInputSlot { get; private set; }

	public EInputEventType preInputType { get; private set; }

	public EInputTriggerType inputTriggerType { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EntityHandle controllingHeroEntity
	{
		get
		{
			if (m_playerEntity?.GetEntity<PlayerEntity>() == null)
			{
				return null;
			}
			if (m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity == null)
			{
				return null;
			}
			if (m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.entity.data.entityType == EEntityType.Mount)
			{
				return m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<MountEntity>()?.data.rider;
			}
			return m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity;
		}
	}

	public void RecordPreInput(EInputEventType type, int slot, EInputTriggerType _inputTriggerType)
	{
		if ((type != EInputEventType.Skill1 || preInputType != EInputEventType.Attack) && (type != EInputEventType.Attack || preInputType == EInputEventType.None || preInputType == EInputEventType.Attack))
		{
			preInputSlot = slot;
			preInputType = type;
			curPreInputTime = ((type == EInputEventType.None) ? (-1f) : m_preInputTime);
			inputTriggerType = _inputTriggerType;
		}
	}

	public void ResetInput()
	{
		curPreInputTime = -1f;
		preInputType = EInputEventType.None;
	}

	public void OnReset()
	{
		m_playerEntity = null;
		curPreInputTime = 0f;
		preInputSlot = 0;
		preInputType = EInputEventType.None;
	}

	public void Init(EntityHandle playerEntity)
	{
		m_playerEntity = playerEntity;
		m_preInputTime = (float)BattleConfigManager.Data.preInputTime / 1000f;
		curPreInputTime = 0f;
		preInputSlot = 0;
		preInputType = EInputEventType.None;
	}

	public void Update()
	{
		if (!(curPreInputTime > 0f))
		{
			return;
		}
		Entity entity = controllingHeroEntity?.entity;
		if (entity == null || !entity.IsValid())
		{
			ResetInput();
			return;
		}
		BaseData data = entity.data;
		curPreInputTime -= data.deltaTime;
		if (curPreInputTime <= 0f)
		{
			ResetInput();
		}
	}

	public bool CheckCanPreInput()
	{
		return curPreInputTime > 0f;
	}
}
