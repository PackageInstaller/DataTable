namespace cfg.action
{
	[Serializable]
	public sealed class CChapterCombo : BeanBase
	{
		[fsSerializeAs("MaxCombo")]
		[LubanName("MaxCombo")]
		private int __MaxCombo;

		[fsSerializeAs("RandWeight")]
		[LubanName("RandWeight")]
		private int __RandWeight;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		public const int __ID__ = -2028071060;

		public int MaxCombo
		{
			get
			{
				return __MaxCombo;
			}
			set
			{
				__MaxCombo = value;
			}
		}

		public int RandWeight
		{
			get
			{
				return __RandWeight;
			}
			set
			{
				__RandWeight = value;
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

		public CChapterCombo(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1880_default;
			__obf_state_1880_default:
				base..ctor();
				((CChapterCombo)(this)).MaxCombo = (((ByteBuf)(_buf)).ReadInt());
				((CChapterCombo)(this)).RandWeight = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CChapterCombo)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
				num2 = 0;
				goto IL_0022;
			__obf_state_1880_0:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1880_1;
			__obf_state_1880_1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CChapterCombo)(this)).ConditionList.Add(item);
					num2 += 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1880_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1881_default;
			__obf_state_1881_default:
				((CChapterCombo)(this)).MaxCombo = (((ByteBuf)(_buf)).ReadInt());
				((CChapterCombo)(this)).RandWeight = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CChapterCombo)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
				num2 = 0;
				goto IL_00bf;
			__obf_state_1881_1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CChapterCombo)(this)).ConditionList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00bf;
				}
			__obf_state_1881_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1881_1;
				}
			IL_00bf:
				goto __obf_state_1881_0;


		}

		public static CChapterCombo DeserializeCChapterCombo(ByteBuf _buf)
		{
			return new CChapterCombo(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-1035652369), (1163601283));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CChapterCombo)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 3:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 1;
								}
								else
								{
									cConditionTask = current;
									num = 3;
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CChapterCombo)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 1;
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
									num = 2;
								}
								else
								{
									cConditionTask = current;
									num = 3;
								}
								continue;
							}
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 2:
								break;
							case 3:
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
			array[0] = "{ MaxCombo:";
			array[1] = ((CChapterCombo)(this)).MaxCombo.ToString();
			array[2] = ",RandWeight:";
			array[3] = ((CChapterCombo)(this)).RandWeight.ToString();
			array[4] = ",ConditionList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CChapterCombo)(this)).ConditionList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
