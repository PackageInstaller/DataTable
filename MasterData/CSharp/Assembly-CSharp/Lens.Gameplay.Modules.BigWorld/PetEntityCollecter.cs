using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class PetEntityCollecter(int initialCapacity = 30) : EntityCollecter<EntityHandle>(initialCapacity)
{
	private Dictionary<ulong, EntityHandle> m_tempBuffer = new Dictionary<ulong, EntityHandle>();

	protected override void OnlyAddByUUID(ulong uuid, EntityHandle entity)
	{
		if (!(entity.entity is PetEntity petEntity) || petEntity.data.PetType != 3)
		{
			if (entity.entity is MountEntity mountEntity && mountEntity.data.rider != null && m_entityUUIDDic.TryGetValue(uuid, out var value))
			{
				m_tempBuffer.set_Item(uuid, value);
			}
			base.OnlyAddByUUID(uuid, entity);
		}
	}

	public override bool OnlyRemoveByUUID(ulong uuid)
	{
		bool result = base.OnlyRemoveByUUID(uuid);
		if (m_tempBuffer.TryGetValue(uuid, out var value))
		{
			m_entityUUIDDic.set_Item(uuid, value);
			m_tempBuffer.Remove(uuid);
		}
		return result;
	}

	public override void Clear()
	{
		base.Clear();
		m_tempBuffer.Clear();
	}
}
