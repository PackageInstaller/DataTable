using Azur.Gameplay.Config;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取Entity数据")]
[Name("获取Entity数据设置至黑板", 0)]
public class GetEntityRuntimeData : CommonOneBaseAction
{
	[Name("entity类型值", 0)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> entityData;

	[Name("int类型值", 0)]
	[BlackboardOnly]
	public BBParameter<int> intData;

	[Name("float类型值", 0)]
	[BlackboardOnly]
	public BBParameter<float> floatData;

	[Name("string类型值", 0)]
	[BlackboardOnly]
	public BBParameter<string> stringData;

	[Name("bool类型值", 0)]
	[BlackboardOnly]
	public BBParameter<bool> boolData;

	protected override bool OnPlay()
	{
		IPropertyVariable propertyVariable = (entity.entity as WorldEntity)?.worldData?.PropertyVariable;
		if (propertyVariable == null)
		{
			return false;
		}
		bool flag = true;
		bool flag2 = false;
		if (entityData != null && !string.IsNullOrEmpty(entityData.name))
		{
			if (!propertyVariable.GetRuntimeValue<int>(entityData.name, out var value))
			{
				flag = false;
			}
			else
			{
				EntityHandle entityHandle = EntityManager.GetEntity(value);
				entityData.value = new EntityWrap
				{
					entity = entityHandle
				};
				flag2 = true;
			}
		}
		if (intData != null && !string.IsNullOrEmpty(intData.name))
		{
			if (!propertyVariable.GetRuntimeValue<int>(intData.name, out var value2))
			{
				flag = false;
			}
			else
			{
				intData.value = value2;
				flag2 = true;
			}
		}
		if (floatData != null && !string.IsNullOrEmpty(floatData.name))
		{
			if (!propertyVariable.GetRuntimeValue<float>(floatData.name, out var value3))
			{
				flag = false;
			}
			else
			{
				floatData.value = value3;
				flag2 = true;
			}
		}
		if (stringData != null && !string.IsNullOrEmpty(stringData.name))
		{
			if (!propertyVariable.GetRuntimeValue<string>(stringData.name, out var value4))
			{
				flag = false;
			}
			else
			{
				stringData.value = value4;
				flag2 = true;
			}
		}
		if (boolData != null && !string.IsNullOrEmpty(boolData.name))
		{
			if (!propertyVariable.GetRuntimeValue<bool>(boolData.name, out var value5))
			{
				flag = false;
			}
			else
			{
				boolData.value = value5;
				flag2 = true;
			}
		}
		return flag2 & flag;
	}
}
