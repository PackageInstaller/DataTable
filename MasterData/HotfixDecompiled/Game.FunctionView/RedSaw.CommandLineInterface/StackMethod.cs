namespace RedSaw.CommandLineInterface
{
	public class StackMethod : StackCallable
	{
		public readonly object instance;

		public readonly MethodInfo methodInfo;

		public readonly ParameterInfo[] parameters;

		public override string Name => methodInfo.Name;

		public override int ParameterCount => parameters.Length;

		public override System.Type ReturnType => methodInfo.ReturnType;

		public override object Instance => methodInfo;

		public string ParameterInfo
		{
			get
			{
				int num = 2;
				string text2 = default;
				ParameterInfo[] array = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						text2 = string.Empty;
						array = parameters;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0051;
					default:
						if (parameters.Length != 0)
						{
							num = 3;
							break;
						}
						return "()";
					case 4:
						num = ((num2 < array.Length) ? 0 : 1);
						break;
					case 0:
					{
						ParameterInfo parameterInfo = array[num2];
						string[] array2 = new string[5];
						array2[0] = text2;
						array2[ExprUtility.Xor((-2097817526), (-2097817525))] = parameterInfo.ParameterType.Name;
						array2[2] = " ";
						array2[3] = parameterInfo.Name;
						array2[4] = ", ";
						text2 = string.Concat(array2);
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0051;
					}
					case 1:
						{
							string text = text2;
							return "(" + text.Substring(0, text.Length - 2) + ")";
						}
						IL_0051:
						num = 4;
						break;
					}
				}
			}
		}

		public StackMethod(object instance, MethodInfo methodInfo)
		{
			this.instance = instance;
			this.methodInfo = methodInfo;
			parameters = methodInfo.GetParameters();
		}

		public StackMethod(MethodInfo methodInfo)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new CommandExecuteException($"require static method but get instance method \"{methodInfo.Name}\" in \"{methodInfo.DeclaringType}\"");
				case 2:
					parameters = methodInfo.GetParameters();
					return;
				}
				base..ctor();
				this.methodInfo = methodInfo;
				num = (methodInfo.IsStatic ? 2 : 0);
			}
		}

		public override ParameterInfo GetParameter(int idx)
		{
			return parameters[idx];
		}

		public override bool TryGetParameterDefaultValue(int index, out object defaultValue)
		{
						goto __obf_state_15_default;
			__obf_state_15_0:
				if (index < parameters.Length)
				{
					goto __obf_state_15_1;
				}
				goto IL_003a;
			__obf_state_15_3:
				defaultValue = null;
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_15_default:
				if (index >= 0)
				{
					goto __obf_state_15_0;
				}
				goto IL_003a;
			__obf_state_15_1:
				if (parameters[index].HasDefaultValue)
				{
					goto __obf_state_15_4;
				}
				goto IL_003a;
			__obf_state_15_4:
				{
					defaultValue = parameters[index].DefaultValue;
					return (byte)(1) != 0;
				}
			IL_003a:
				goto __obf_state_15_3;


		}

		public override object Invoke(object[] args)
		{
			return methodInfo.Invoke(instance, args);
		}
	}
}
