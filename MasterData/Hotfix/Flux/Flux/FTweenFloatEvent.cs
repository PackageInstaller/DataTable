namespace Flux;

public class FTweenFloatEvent : FTweenVariableEvent<FTweenFloat>
{
	protected override void SetDefaultValues()
	{
		_tween = new FTweenFloat(0f, 1f);
	}

	protected override object GetValueAt(float t)
	{
		return _tween.GetValue(t);
	}
}
