namespace CustomGamePlay;

public struct FAbilityActiveReasonParam
{
	public uint PredictionKey;

	public EAbilityActiveReason AbilityActiveReason;

	public uint TriggerEntity;

	public EAbilitySlotType AbilitySlotType;

	public bool IsIgnoreCd;

	public EAbilityInputAction InputAction;

	public bool FromPreInput;

	public int IntParam;
}
