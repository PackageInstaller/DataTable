using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.HomeDorm;

public class DormFurnitureBase
{
	protected EntityHandle m_entity;

	private int m_entityId;

	public int FurnitureId { get; private set; }

	public EDormFurnitureType FurnitureType { get; private set; }

	public virtual void OnInit(int furnitureId)
	{
		FurnitureId = furnitureId;
		CreateEntity();
	}

	protected virtual void CreateEntity()
	{
		if (FurnitureId > 0)
		{
			_ = m_entityId;
			_ = 0;
		}
	}
}
