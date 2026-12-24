namespace RedSaw.CommandLineInterface
{
	public class StackBool : StackValue
	{
		public readonly bool boolValue;

		public static StackBool True => new StackBool((byte)(1) != 0);

		public static StackBool False => new StackBool((byte)(0) != 0);

		public override System.Type ValueType => typeof(bool);

		public StackBool(bool value)
			: base(value)
		{
			boolValue = value;
		}
	}
}
