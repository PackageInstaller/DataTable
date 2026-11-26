using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.Service.BigWorld.AttributeService;

public class MainControlStrategyAttribute : IEntityControlStrategy_Attribute
{
	private EntityHandle m_EntityHandle;

	public MainControlStrategyAttribute(EntityHandle entityHandle)
	{
		m_EntityHandle = entityHandle;
	}

	public void OnAttributeSync_Int(EAttributeType key, int value)
	{
	}

	public void OnAttributeSync_Float(EAttributeType key, float value)
	{
	}

	public void OnAttributeSync_Bool(EAttributeType key, bool value)
	{
	}

	public void OnAttributeSync_String(EAttributeType key, string value)
	{
	}

	public void OnAttributeSync_Long(EAttributeType key, long value)
	{
	}
}
