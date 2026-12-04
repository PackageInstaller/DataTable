namespace IQIGame.Onigao.GamePlay;

public class IntGuideTriggerParam : BaseGuideTriggerParam
{
	private int value;

	public IntGuideTriggerParam Init(int value)
	{
		this.value = value;
		return this;
	}

	public override bool Equals(object otherObj)
	{
		return ((IntGuideTriggerParam)otherObj).value == value;
	}

	public override int GetHashCode()
	{
		return value.GetHashCode();
	}

	public override void OnReset()
	{
		value = 0;
	}
}
