namespace VGame.FunctionView
{
	public class ItemTagLogicLoader
	{
		public static void Init()
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ETagId> dictionary = new Dictionary<string, ETagId>();
				List<Tag>.Enumerator enumerator = ((TbTag)(((Tables)(CfgManager.tables)).TbTag)).DataList.GetEnumerator();
				int num;
				try
				{
					Tag current = default;
					while (true)
					{
						IL_0065:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								dictionary[((Tag)(current)).Logic] = ((Tag)(current)).Id;
								break;
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(((Tag)(current)).Logic))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0050;
								}
								num = 1;
								continue;
							}
							goto IL_0065;
							continue;
							end_IL_0050:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 0;
				FieldInfo fieldInfo = default;
				FieldInfo[] fields = default;
				int num2 = default;
				TagLogicAttribute customAttribute = default;
				ETagId value = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						fieldInfo = fields[num2];
						customAttribute = fieldInfo.GetCustomAttribute<TagLogicAttribute>();
						if (customAttribute != null)
						{
							num = 1;
							break;
						}
						goto IL_018d;
					default:
						fields = typeof(ItemTagLogic).GetFields((BindingFlags)(24));
						num2 = 0;
						goto IL_0235;
					case 1:
						num = (dictionary.TryGetValue(customAttribute.LogicName, out value) ? 2 : 3);
						break;
					case 2:
						fieldInfo.SetValue(null, new TagDefinition((byte)(1) != 0, value));
						goto IL_018d;
					case 3:
						fieldInfo.SetValue(null, new TagDefinition((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (ETagId)(0)));
						goto IL_018d;
					case 6:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0235;
					case 5:
						{
							if (num2 < fields.Length)
							{
								num = 4;
								break;
							}
							return;
						}
						IL_0235:
						num = 5;
						break;
						IL_018d:
						num = 6;
						break;
					}
				}
			}
			}
		}
	}
}
