namespace RedSaw.CommandLineInterface
{
	public interface IValueGetter
	{
		System.Type ValueType { get; }

		object GetValue();
	}
}
