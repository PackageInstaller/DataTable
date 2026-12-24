namespace RedSaw.CommandLineInterface
{
	public class StackPropertyCustom : StackProperty
	{
		private object value;

		public override System.Type ValueType
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return typeof(void);
					case 2:
						return value.GetType();
					}
					num = ((value == null) ? 1 : 2);
				}
			}
		}

		public StackPropertyCustom(string name)
			: base(name)
		{
			value = null;
		}

		public StackPropertyCustom(string name, object initValue)
			: base(name)
		{
			value = initValue;
		}

		public override object GetValue()
		{
			return value;
		}

		public override void SetValue(object value)
		{
			this.value = value;
		}
	}
}
