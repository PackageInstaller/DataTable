using Gameplay.Modules.BigWorld.Core.Enum;

namespace Gameplay.Modules.Service.BigWorld.AttributeService;

public interface IEntityControlStrategy_Attribute
{
	void OnAttributeSync_Int(EAttributeType key, int value);

	void OnAttributeSync_Float(EAttributeType key, float value);

	void OnAttributeSync_Bool(EAttributeType key, bool value);

	void OnAttributeSync_String(EAttributeType key, string value);

	void OnAttributeSync_Long(EAttributeType key, long value);
}
