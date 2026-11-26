namespace Lens.Gameplay.Modules.BigWorld;

public class TransmitTriggerParams : BaseTriggerParams
{
	protected EntityHandle m_entity;

	public int entityID;

	public ulong UUID;

	public ITransmitArgs args;

	public EntityHandle entity
	{
		get
		{
			return m_entity;
		}
		set
		{
			m_entity = value;
			entityID = (m_entity?.entity.data?.entityId).GetValueOrDefault();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
		entityID = 0;
		UUID = 0uL;
		args = null;
	}
}
