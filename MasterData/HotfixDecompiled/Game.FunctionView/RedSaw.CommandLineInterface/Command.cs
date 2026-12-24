namespace RedSaw.CommandLineInterface
{
	public class Command : StackMethod
	{
		public readonly string name;

		public readonly string description;

		public readonly string tag;

		public int ConfigGroup;

		public int Privoty;

		public override string Name => name;

		public Command(string name, string description, string tag, MethodInfo method, int configGroup, int privoty = 0)
		{
			ConfigGroup = 1;
			base..ctor(null, method);
			this.name = name;
			this.description = description;
			this.tag = tag;
			ConfigGroup = configGroup;
			Privoty = privoty;
		}

		public Command(string name, string description, string tag, object instance, MethodInfo method)
		{
			ConfigGroup = ExprUtility.Xor((-2097817526), (-2097817525));
			base..ctor(instance, method);
			this.name = name;
			this.description = description;
			this.tag = tag;
		}

		public bool CompareTag(string tag)
		{
			int num;
			if (tag != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return this.tag == tag;
				}
				if (tag.Length != 0)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_001c;
		}

		public override string ToString()
		{
			return name + " : " + description;
		}
	}
}
