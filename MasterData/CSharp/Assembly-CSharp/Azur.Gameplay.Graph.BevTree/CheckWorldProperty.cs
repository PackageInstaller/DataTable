using System;
using Azur.Gameplay.World.Object;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/Common")]
[Name("关卡属性判定", 0)]
[Description("比较单位的关卡属性")]
public class CheckWorldProperty : BaseConditionTask
{
	public EPropertyValueType PValueType;

	public string propertyName;

	public CompareMethod compareMethod;

	public BBParameter bbParameter;

	[SliderField(0f, 0.5f)]
	public float floatingPoint = 0.05f;

	protected override bool OnCondition()
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			return false;
		}
		if (entity.entity is NpcEntity)
		{
			WorldProperty worldProperty = (entity.GetEntity<AliveEntity>().data as NpcData).worldProperty;
			if (worldProperty != null)
			{
				switch (PValueType)
				{
				case EPropertyValueType.Int:
				{
					int intProperty = worldProperty.GetIntProperty(propertyName);
					BBParameter<int> bBParameter3 = bbParameter as BBParameter<int>;
					return OperationTools.Compare(intProperty, bBParameter3.value, compareMethod);
				}
				case EPropertyValueType.Float:
				{
					float floatProperty = worldProperty.GetFloatProperty(propertyName);
					BBParameter<float> bBParameter2 = bbParameter as BBParameter<float>;
					return OperationTools.Compare(floatProperty, bBParameter2.value, compareMethod, floatingPoint);
				}
				case EPropertyValueType.Bool:
				{
					BBParameter<bool> bBParameter = bbParameter as BBParameter<bool>;
					return worldProperty.GetBoolProperty(propertyName) == bBParameter.value;
				}
				case EPropertyValueType.Vector2:
				{
					float sqrMagnitude3 = worldProperty.GetV2Property(propertyName).sqrMagnitude;
					float sqrMagnitude4 = (bbParameter as BBParameter<Vector2>).value.sqrMagnitude;
					return OperationTools.Compare(sqrMagnitude3, sqrMagnitude4, compareMethod, floatingPoint);
				}
				case EPropertyValueType.Vector3:
				{
					float sqrMagnitude = worldProperty.GetV3Property(propertyName).sqrMagnitude;
					float sqrMagnitude2 = (bbParameter as BBParameter<Vector3>).value.sqrMagnitude;
					return OperationTools.Compare(sqrMagnitude, sqrMagnitude2, compareMethod, floatingPoint);
				}
				case EPropertyValueType.String:
					return (bbParameter as BBParameter<string>).value.Equals(worldProperty.GetStringProperty(propertyName), StringComparison.Ordinal);
				}
			}
		}
		return false;
	}
}
