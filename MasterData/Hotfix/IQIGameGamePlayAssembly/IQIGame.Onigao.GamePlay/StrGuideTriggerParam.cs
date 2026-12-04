namespace IQIGame.Onigao.GamePlay;

public class StrGuideTriggerParam : BaseGuideTriggerParam
{
	private string value;

	public StrGuideTriggerParam Init(string value)
	{
		this.value = value;
		return this;
	}

	public override bool Equals(object otherObj)
	{
		return ((StrGuideTriggerParam)otherObj).value == value;
	}

	public override int GetHashCode()
	{
		return value?.GetHashCode() ?? 0;
	}

	public override void OnReset()
	{
		value = null;
	}
}
