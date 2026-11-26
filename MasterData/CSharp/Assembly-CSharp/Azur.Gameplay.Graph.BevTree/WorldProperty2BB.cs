using System.Collections.Generic;
using Azur.Gameplay.World.Object;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取的关卡属性存在Blackboard属性中")]
[Name("获取关卡属性", 0)]
public class WorldProperty2BB : CommonOneBaseAction
{
	[SerializeField]
	public List<CommonPropertyData> m_dataList = new List<CommonPropertyData>();

	protected override string info => "获取保存到黑板值";

	protected override bool OnPlay()
	{
		if (m_dataList == null)
		{
			return true;
		}
		WorldProperty worldProperty = null;
		if (entity.entity is NpcEntity npcEntity)
		{
			worldProperty = npcEntity.data.worldProperty;
		}
		else if (entity.entity is MonsterEntity monsterEntity)
		{
			worldProperty = monsterEntity.data.worldProperty;
		}
		else if (entity.entity is PetEntity petEntity)
		{
			worldProperty = petEntity.data.worldProperty;
		}
		if (worldProperty != null)
		{
			for (int i = 0; i < m_dataList.Count; i++)
			{
				CommonPropertyData commonPropertyData = m_dataList.get_Item(i);
				switch (commonPropertyData.propertyValueType)
				{
				case EPropertyValueType.Int:
					blackboard.SetVariableValue(commonPropertyData.intBBValue.name, worldProperty.GetIntProperty(commonPropertyData.propertyName));
					break;
				case EPropertyValueType.Float:
					blackboard.SetVariableValue(commonPropertyData.floatBBValue.name, worldProperty.GetFloatProperty(commonPropertyData.propertyName));
					break;
				case EPropertyValueType.Bool:
					blackboard.SetVariableValue(commonPropertyData.boolBBValue.name, worldProperty.GetBoolProperty(commonPropertyData.propertyName));
					break;
				case EPropertyValueType.Vector2:
					blackboard.SetVariableValue(commonPropertyData.v2BBValue.name, worldProperty.GetV2Property(commonPropertyData.propertyName));
					break;
				case EPropertyValueType.Vector3:
					blackboard.SetVariableValue(commonPropertyData.v3BBValue.name, worldProperty.GetV3Property(commonPropertyData.propertyName));
					break;
				case EPropertyValueType.String:
					blackboard.SetVariableValue(commonPropertyData.strBBValue.name, worldProperty.GetStringProperty(commonPropertyData.propertyName));
					break;
				}
			}
		}
		return true;
	}
}
