namespace Azur.Gameplay.World.VATAnimator;

internal sealed class VATAnimatorParameterRuntime
{
	public VATAnimatorParameterConfig Config { get; }

	public int IntValue { get; set; }

	public float FloatValue { get; set; }

	public bool BoolValue { get; set; }

	public VATAnimatorParameterRuntime(VATAnimatorParameterConfig config)
	{
		Config = config;
		IntValue = config.defaultInt;
		FloatValue = config.defaultFloat;
		BoolValue = config.defaultBool;
	}
}
