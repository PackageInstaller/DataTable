namespace Model;

public class ModelDerivativeInfoBase : ModelBase
{
	public uint FocusEntityId;

	protected override void OnReset()
	{
		FocusEntityId = 0u;
	}
}
