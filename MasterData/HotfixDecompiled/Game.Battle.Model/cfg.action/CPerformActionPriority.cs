namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPerformActionPriority : BeanBase
	{
		[fsSerializeAs("ownerID")]
		[LubanName("ownerID")]
		private int __ownerID;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private cfg.Perform.EPerformType __type;

		[fsSerializeAs("TypePriority")]
		[LubanName("TypePriority")]
		private int __TypePriority;

		[fsSerializeAs("bMustContinue")]
		[LubanName("bMustContinue")]
		private bool __bMustContinue;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("bCounter")]
		[LubanName("bCounter")]
		private bool __bCounter;

		[ExcelInLine(";")]
		[fsSerializeAs("AbortPerformList")]
		[LubanName("AbortPerformList")]
		private cfg.Perform.EPerformType[] __AbortPerformList;

		[fsSerializeAs("VaildConditions")]
		[LubanName("VaildConditions")]
		private List<cfg.script.CConditionTask> __VaildConditions;

		public const int __ID__ = 337187312;

		public int OwnerID
		{
			get
			{
				return __ownerID;
			}
			set
			{
				__ownerID = value;
			}
		}

		public cfg.Perform.EPerformType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public int TypePriority
		{
			get
			{
				return __TypePriority;
			}
			set
			{
				__TypePriority = value;
			}
		}

		public bool BMustContinue
		{
			get
			{
				return __bMustContinue;
			}
			set
			{
				__bMustContinue = value;
			}
		}

		public int Priority
		{
			get
			{
				return __Priority;
			}
			set
			{
				__Priority = value;
			}
		}

		public bool BCounter
		{
			get
			{
				return __bCounter;
			}
			set
			{
				__bCounter = value;
			}
		}

		public cfg.Perform.EPerformType[] AbortPerformList
		{
			get
			{
				return __AbortPerformList;
			}
			set
			{
				__AbortPerformList = value;
			}
		}

		public List<cfg.script.CConditionTask> VaildConditions
		{
			get
			{
				return __VaildConditions;
			}
			set
			{
				__VaildConditions = value;
			}
		}

		public CPerformActionPriority(ByteBuf _buf)
		{
			int num = 5;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CPerformActionPriority)(this)).VaildConditions.Add(item);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 0:
					if (num4 >= num5)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((CPerformActionPriority)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CPerformActionPriority)(this)).Type = (cfg.Perform.EPerformType)(((ByteBuf)(_buf)).ReadInt());
					((CPerformActionPriority)(this)).TypePriority = (((ByteBuf)(_buf)).ReadInt());
					((CPerformActionPriority)(this)).BMustContinue = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CPerformActionPriority)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					((CPerformActionPriority)(this)).BCounter = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformActionPriority)(this)).AbortPerformList = (new cfg.Perform.EPerformType[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01dc;
				case 2:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformActionPriority)(this)).VaildConditions = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num5));
					num4 = 0;
					break;
				case 4:
					num = ((num2 < num3) ? 3 : 2);
					continue;
				case 3:
					{
						cfg.Perform.EPerformType ePerformType = (cfg.Perform.EPerformType)((ByteBuf)(_buf)).ReadInt();
						((CPerformActionPriority)(this)).AbortPerformList[num2] = ePerformType;
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_01dc;
					}
					IL_01dc:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformActionPriority)(this)).VaildConditions = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num5));
					num4 = 0;
					goto IL_00c9;
				case 1:
					if (num4 >= num5)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					num = ((num3 < num2) ? 3 : 2);
					break;
				case 5:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CPerformActionPriority)(this)).VaildConditions.Add(item);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c9;
				}
				case 3:
				{
					cfg.Perform.EPerformType ePerformType = (cfg.Perform.EPerformType)((ByteBuf)(_buf)).ReadInt();
					((CPerformActionPriority)(this)).AbortPerformList[num3] = ePerformType;
					num3 += 1;
					goto IL_01c1;
				}
				default:
					{
						((CPerformActionPriority)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
						((CPerformActionPriority)(this)).Type = (cfg.Perform.EPerformType)(((ByteBuf)(_buf)).ReadInt());
						((CPerformActionPriority)(this)).TypePriority = (((ByteBuf)(_buf)).ReadInt());
						((CPerformActionPriority)(this)).BMustContinue = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CPerformActionPriority)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						((CPerformActionPriority)(this)).BCounter = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CPerformActionPriority)(this)).AbortPerformList = (new cfg.Perform.EPerformType[num2]);
						num3 = 0;
						goto IL_01c1;
					}
					IL_01c1:
					num = 4;
					break;
					IL_00c9:
					num = 1;
					break;
				}
			}
		}

		public static CPerformActionPriority DeserializeCPerformActionPriority(ByteBuf _buf)
		{
			return new CPerformActionPriority(_buf);
		}

		public override int GetTypeId()
		{
			return 337187312;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CPerformActionPriority)(this)).VaildConditions.GetEnumerator();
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
							case 3:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CPerformActionPriority)(this)).VaildConditions.GetEnumerator();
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
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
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

		public override string ToString()
		{
			string[] array = new string[17];
			array[0] = "{ OwnerID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CPerformActionPriority)(this)).OwnerID.ToString();
			array[2] = ",Type:";
			array[3] = ((CPerformActionPriority)(this)).Type.ToString();
			array[4] = ",TypePriority:";
			array[5] = ((CPerformActionPriority)(this)).TypePriority.ToString();
			array[6] = ",BMustContinue:";
			array[7] = ((CPerformActionPriority)(this)).BMustContinue.ToString();
			array[8] = ",Priority:";
			array[9] = ((CPerformActionPriority)(this)).Priority.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",BCounter:";
			array[11] = ((CPerformActionPriority)(this)).BCounter.ToString();
			array[12] = ",AbortPerformList:";
			array[13] = StringUtil.CollectionToString((IEnumerable<cfg.Perform.EPerformType>)(((CPerformActionPriority)(this)).AbortPerformList));
			array[14] = ",VaildConditions:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CPerformActionPriority)(this)).VaildConditions));
			array[16] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
