namespace IQIGame.Onigao.Logic;

public class EntityPropEntityBindEffect : IEntityDynamicProperty
{
	public int effectResCid;

	public int bindPoint;

	public EntityDynamicPropertyType type => EntityDynamicPropertyType.EntityBindEffect;
}
