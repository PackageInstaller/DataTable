namespace Lens.Gameplay.UI;

public sealed class ObservableObject<T> : ObservableBase<T>
{
	public ObservableObject(T initialValue = default(T))
		: base(initialValue)
	{
	}

	public override void ResetValue()
	{
		_value = default;
	}
}
