namespace CustomGamePlay;

public class CustomDisplacementCurveConfig : CustomMovementConfigData
{
	public CustomDisplacementCurveStruct config;

	public override void Reset()
	{
		base.Reset();
		config.Reset();
	}
}
