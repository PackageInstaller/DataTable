namespace RedSaw.CommandLineInterface
{
	public class StackString : StackValue
	{
		public readonly string strValue;

		public override System.Type ValueType => typeof(string);

		public StackString(string value)
			: base(value)
		{
			strValue = value;
		}
	}
}
