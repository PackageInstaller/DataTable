namespace RedSaw.CommandLineInterface
{
	public interface IValueSetter
	{
		string Name { get; }

		System.Type ValueType { get; }

		void SetValue(object value);
	}
}
