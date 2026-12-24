namespace RedSaw.CommandLineInterface
{
	public abstract class StackCallable : StackObject
	{
		public abstract string Name { get; }

		public abstract System.Type ReturnType { get; }

		public abstract int ParameterCount { get; }

		public bool HasReturnValue => ((StackCallable)(this)).ReturnType != typeof(void);

		public abstract object Instance { get; }

		public StackCallable()
			: base((StackObjectType)3)
		{
		}

		public abstract ParameterInfo GetParameter(int index);

		public abstract bool TryGetParameterDefaultValue(int index, out object defaultValue);

		public abstract object Invoke(object[] args);

		public virtual string GetKey()
		{
			return ((StackCallable)(this)).Name;
		}

		public virtual string TransInputTxt(string input)
		{
			return input;
		}
	}
}
