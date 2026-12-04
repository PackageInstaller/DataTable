namespace IQIGame.Onigao.Logic;

public class EntityPropElevator : IEntityDynamicProperty
{
	public bool[] floorActiveList;

	public int curFloor;

	public EntityDynamicPropertyType type => EntityDynamicPropertyType.Elevator;
}
