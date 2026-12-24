namespace RedSaw.CommandLineInterface
{
	public abstract class StackProperty : StackObject, IValueGetter, IValueSetter
	{
		public readonly string name;

		public readonly string description;

		public readonly string tag;

		public virtual string Name => name;

		public abstract System.Type ValueType { get; }

		public StackProperty(string name, string description, string tag)
			: base((StackObjectType)2)
		{
			this.name = name;
			this.description = description;
			this.tag = tag;
		}

		public StackProperty(string name)
			: base((StackObjectType)2)
		{
			this.name = name;
			description = string.Empty;
			tag = null;
		}

		public abstract object GetValue();

		public abstract void SetValue(object value);

		public bool CompareTag(string tag)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return this.tag == tag;
				}
				num = ((this.tag == null) ? 2 : 1);
			}
		}
	}
}
