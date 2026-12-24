namespace Animancer
{
	public interface IParameter : IComparable<IParameter>
	{
		StringReference Key { get; }

		object Value { get; set; }

		Type ValueType { get; }

		Delegate GetOnValueChanged();
	}
}
