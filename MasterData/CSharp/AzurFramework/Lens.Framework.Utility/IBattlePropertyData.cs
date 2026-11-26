namespace Lens.Framework.Utility;

public interface IBattlePropertyData
{
	float externalBaseProperty { get; }

	float externalExtraValue { get; }

	float externalPercentValue { get; }

	float baseValue { get; }

	float GetDynamicExtraChangeValue();

	float GetDynamicChangePercentValue();
}
