using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("设置角色属性", 0)]
[Description("修改Entity的CharacterProperty")]
public class SetCharacterPropertyAction : EntityOneBaseAction
{
	public enum EPropertyType
	{
		[InspectorName("重力")]
		Gravity,
		[InspectorName("浮力")]
		Buoyancy
	}

	[Name("类型", 0)]
	public EPropertyType propertyType;

	[Name("是否开启", 0)]
	public bool isOpen = true;

	protected override bool OnPlay()
	{
		if (unitId != 0)
		{
			return true;
		}
		switch (propertyType)
		{
		case EPropertyType.Gravity:
			entity.GetEntity<AliveEntity>().data.characterControlProperty.applyGravity = isOpen;
			break;
		case EPropertyType.Buoyancy:
			entity.GetEntity<AliveEntity>().data.characterControlProperty.buoyancy = (isOpen ? 1f : 0f);
			break;
		}
		return true;
	}
}
