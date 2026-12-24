namespace VGame.FunctionView
{
	public sealed class ConditionDescContext
	{
		public const string DefaultMissingDesc = "暂无描述";

		public string ConditionType { get; private set; }

		public CultivationConditionBase SourceCondition { get; private set; }

		public static ConditionDescContext Normalize(CultivationConditionBase condition)
		{
			int num = 0;
			ConditionDescContext conditionDescContext4 = default;
			ConditionDescContext conditionDescContext6 = default;
			ConditionDescContext conditionDescContext = default;
			ConditionDescContext conditionDescContext2 = default;
			object obj = default;
			while (true)
			{
				ConditionDescContext conditionDescContext3;
				ConditionDescContext conditionDescContext5;
				string text;
				switch (num)
				{
				case 1:
					conditionDescContext3 = conditionDescContext4;
					conditionDescContext5 = conditionDescContext6;
					text = condition.GetType().Name;
					goto IL_0069;
				case 3:
					conditionDescContext3 = conditionDescContext4;
					conditionDescContext5 = conditionDescContext6;
					text = string.Empty;
					goto IL_0069;
				case 2:
					{
						ConditionDescContext result = conditionDescContext;
						((ConditionDescContext)(conditionDescContext2)).ConditionType = (string)(obj);
						return result;
					}
					IL_0069:
					obj = text;
					conditionDescContext2 = conditionDescContext5;
					conditionDescContext = conditionDescContext3;
					num = 2;
					continue;
				}
				ConditionDescContext conditionDescContext7 = new ConditionDescContext();
				((ConditionDescContext)(conditionDescContext7)).SourceCondition = (CultivationConditionBase)(condition);
				if (condition != null)
				{
					conditionDescContext6 = conditionDescContext7;
					conditionDescContext4 = conditionDescContext7;
					num = 1;
				}
				else
				{
					conditionDescContext6 = conditionDescContext7;
					conditionDescContext4 = conditionDescContext7;
					num = 3;
				}
			}
		}

		public object ResolvePath(string path)
		{
						goto __obf_state_369_default;
			__obf_state_369_1:
				if (!path.StartsWith("condition.", (StringComparison)(4)))
				{
					goto IL_0046;
				}
				goto __obf_state_369_2;
			__obf_state_369_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_369_1;
				}
				goto IL_0046;
			__obf_state_369_2:
				{
					return ConditionDescContext.ResolveMemberPath((((ConditionDescContext)(this)).SourceCondition), (string)(path.Substring("condition.".Length)));
				}
			IL_0046:
				return null;


		}

		private static object ResolveMemberPath(object root, string path)
		{
			if (root != null)
			{
				int num = 1;
				int num2 = default;
				string[] array = default;
				object obj = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 < array.Length)
						{
							num = 4;
							continue;
						}
						return obj;
					case 0:
						obj = root;
						array = path.Split((char)ExprUtility.Xor((-1358065151), (-1358065105)), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
						num2 = 0;
						goto IL_009b;
					case 4:
					{
						string text = array[num2];
						obj = ConditionDescContext.GetMemberValue((obj), (string)(text));
						if (obj == null)
						{
							return null;
						}
						num = 2;
						continue;
					}
					case 2:
						{
							num2 += 1;
							goto IL_009b;
						}
						IL_009b:
						num = 3;
						continue;
					}
					if (!string.IsNullOrEmpty(path))
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private static object GetMemberValue(object target, string memberName)
		{
			if (target != null)
			{
				int num = 4;
				System.Type type2 = default;
				PropertyInfo property = default;
				FieldInfo fieldInfo = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						type2 = target.GetType();
						property = type2.GetProperty(memberName, (BindingFlags)(20));
						num = ((!(property != null)) ? 1 : 2);
						continue;
					case 5:
						return null;
					case 1:
					{
						FieldInfo field = type2.GetField(memberName, (BindingFlags)(20));
						if ((object)field == null)
						{
							fieldInfo = field;
							num = 5;
						}
						else
						{
							fieldInfo = field;
							num = 3;
						}
						continue;
					}
					case 2:
						return property.GetValue(target);
					case 3:
						return fieldInfo.GetValue(target);
					}
					if (string.IsNullOrEmpty(memberName))
					{
						break;
					}
					num = 0;
				}
			}
			return null;
		}
	}
}
