namespace IQIGame.Onigao.Logic;

public class EntityPropCheckPoint : IEntityDynamicProperty
{
	public bool isActive;

	public EntityDynamicPropertyType type => EntityDynamicPropertyType.CheckPoint;
}
