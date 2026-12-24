namespace cfg.numeric
{
	[Serializable]
	public sealed class CConditionExpression : BeanBase
	{
		[fsSerializeAs("Expression")]
		[LubanName("Expression")]
		private string __Expression;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		public const int __ID__ = 1680979217;

		public string Expression
		{
			get
			{
				return __Expression;
			}
			set
			{
				__Expression = value;
			}
		}

		public List<cfg.script.CConditionTask> ConditionList
		{
			get
			{
				return __condition_list;
			}
			set
			{
				__condition_list = value;
			}
		}

		public CConditionExpression(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1592_default;
			__obf_state_1592_1:
				if (num3 < num2)
				{
					goto __obf_state_1592_0;
				}
				return;
			__obf_state_1592_0:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.numeric.CConditionExpression)(this)).ConditionList.Add(item);
					num3 += 1;
					goto IL_001a;
				}
			__obf_state_1592_default:
				{
					base..ctor();
					((cfg.numeric.CConditionExpression)(this)).Expression = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.numeric.CConditionExpression)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num2));
					num3 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1592_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 0;
					continue;
				default:
					((cfg.numeric.CConditionExpression)(this)).Expression = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.numeric.CConditionExpression)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
					num2 = 0;
					break;
				case 0:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.numeric.CConditionExpression)(this)).ConditionList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 1;
			}
		}

		public static CConditionExpression DeserializeCConditionExpression(ByteBuf _buf)
		{
			return new CConditionExpression(_buf);
		}

		public override int GetTypeId()
		{
			return 1680979217;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.numeric.CConditionExpression)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 0;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 0:
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							break;
						}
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
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.numeric.CConditionExpression)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 0;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							}
							break;
						}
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
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Expression:";
			array[1] = ((cfg.numeric.CConditionExpression)(this)).Expression;
			array[2] = ",ConditionList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((cfg.numeric.CConditionExpression)(this)).ConditionList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
