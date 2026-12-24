namespace cfg.action
{
	[Serializable]
	public sealed class CComboCondition : BeanBase
	{
		[fsSerializeAs("priority")]
		[LubanName("priority")]
		private int __priority;

		[fsSerializeAs("randWeight")]
		[LubanName("randWeight")]
		private int __randWeight;

		[ExcelCellLength(10)]
		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		public const int __ID__ = 384435864;

		public int Priority
		{
			get
			{
				return __priority;
			}
			set
			{
				__priority = value;
			}
		}

		public int RandWeight
		{
			get
			{
				return __randWeight;
			}
			set
			{
				__randWeight = value;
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

		public CComboCondition()
		{
		}

		public CComboCondition(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1877_default;
			__obf_state_1877_default:
				base..ctor();
				((CComboCondition)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
				((CComboCondition)(this)).RandWeight = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CComboCondition)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c5;
			__obf_state_1877_1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CComboCondition)(this)).ConditionList.Add(item);
					num2 += 1;
					goto IL_00c5;
				}
			__obf_state_1877_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1877_1;
					}
					return;
				}
			IL_00c5:
				goto __obf_state_1877_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1878_default;
			__obf_state_1878_2:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CComboCondition)(this)).ConditionList.Add(item);
					num2 += 1;
					goto IL_00b6;
				}
			__obf_state_1878_default:
				((CComboCondition)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
				((CComboCondition)(this)).RandWeight = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CComboCondition)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
				num2 = 0;
				goto IL_00b6;
			__obf_state_1878_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1878_2;
					}
					return;
				}
			IL_00b6:
				goto __obf_state_1878_1;


		}

		public static CComboCondition DeserializeCComboCondition(ByteBuf _buf)
		{
			return new CComboCondition(_buf);
		}

		public override int GetTypeId()
		{
			return 384435864;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CComboCondition)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 2;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CComboCondition)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 2;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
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
			string[] array = new string[7];
			array[0] = "{ Priority:";
			array[1] = ((CComboCondition)(this)).Priority.ToString();
			array[2] = ",RandWeight:";
			array[3] = ((CComboCondition)(this)).RandWeight.ToString();
			array[4] = ",ConditionList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CComboCondition)(this)).ConditionList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
