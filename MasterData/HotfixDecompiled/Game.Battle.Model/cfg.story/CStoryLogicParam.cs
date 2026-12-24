namespace cfg.story
{
	[Serializable]
	public sealed class CStoryLogicParam : BeanBase
	{
		[fsSerializeAs("StoryConditionList")]
		[LubanName("StoryConditionList")]
		private List<cfg.LogicCondition.ConditionBase> __StoryConditionList;

		[fsSerializeAs("RequireAllConditions")]
		[LubanName("RequireAllConditions")]
		private bool __RequireAllConditions;

		[fsSerializeAs("StoryType")]
		[LubanName("StoryType")]
		private type __StoryType;

		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("AfterStoryCommandTriggerType")]
		[LubanName("AfterStoryCommandTriggerType")]
		private afterStoryCommandTriggerType __AfterStoryCommandTriggerType;

		[fsSerializeAs("AfterStoryCommandParam")]
		[LubanName("AfterStoryCommandParam")]
		private AfterStoryCommandBase __AfterStoryCommandParam;

		[fsSerializeAs("StoryNameID")]
		[LubanName("StoryNameID")]
		private int __StoryNameID;

		[fsSerializeAs("SkipOne")]
		[LubanName("SkipOne")]
		private bool __SkipOne;

		[fsSerializeAs("SkipTwo")]
		[LubanName("SkipTwo")]
		private int __SkipTwo;

		[fsSerializeAs("SkipRewardID")]
		[LubanName("SkipRewardID")]
		private int __SkipRewardID;

		public const int __ID__ = 1187063738;

		public List<cfg.LogicCondition.ConditionBase> StoryConditionList
		{
			get
			{
				return __StoryConditionList;
			}
			set
			{
				__StoryConditionList = value;
			}
		}

		public bool RequireAllConditions
		{
			get
			{
				return __RequireAllConditions;
			}
			set
			{
				__RequireAllConditions = value;
			}
		}

		public type StoryType
		{
			get
			{
				return __StoryType;
			}
			set
			{
				__StoryType = value;
			}
		}

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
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

		public afterStoryCommandTriggerType AfterStoryCommandTriggerType
		{
			get
			{
				return __AfterStoryCommandTriggerType;
			}
			set
			{
				__AfterStoryCommandTriggerType = value;
			}
		}

		public AfterStoryCommandBase AfterStoryCommandParam
		{
			get
			{
				return __AfterStoryCommandParam;
			}
			set
			{
				__AfterStoryCommandParam = value;
			}
		}

		public int StoryNameID
		{
			get
			{
				return __StoryNameID;
			}
			set
			{
				__StoryNameID = value;
			}
		}

		public bool SkipOne
		{
			get
			{
				return __SkipOne;
			}
			set
			{
				__SkipOne = value;
			}
		}

		public int SkipTwo
		{
			get
			{
				return __SkipTwo;
			}
			set
			{
				__SkipTwo = value;
			}
		}

		public int SkipRewardID
		{
			get
			{
				return __SkipRewardID;
			}
			set
			{
				__SkipRewardID = value;
			}
		}

		public CStoryLogicParam(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					cfg.LogicCondition.ConditionBase item = cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf));
					((cfg.story.CStoryLogicParam)(this)).StoryConditionList.Add(item);
					num3 += 1;
					goto IL_0053;
				}
				case 1:
					num = ((num3 < num2) ? 3 : 0);
					break;
				default:
					base..ctor();
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.story.CStoryLogicParam)(this)).StoryConditionList = (List<cfg.LogicCondition.ConditionBase>)(new List<cfg.LogicCondition.ConditionBase>(num2));
					num3 = 0;
					goto IL_0053;
				case 0:
					{
						((cfg.story.CStoryLogicParam)(this)).RequireAllConditions = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.story.CStoryLogicParam)(this)).StoryType = (cfg.story.type)(((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType = (cfg.story.afterStoryCommandTriggerType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandParam = (cfg.story.AfterStoryCommandBase)(cfg.story.AfterStoryCommandBase.DeserializeAfterStoryCommandBase((ByteBuf)(_buf)));
						((cfg.story.CStoryLogicParam)(this)).StoryNameID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).SkipOne = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.story.CStoryLogicParam)(this)).SkipTwo = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).SkipRewardID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0053:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					cfg.LogicCondition.ConditionBase item = cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf));
					((cfg.story.CStoryLogicParam)(this)).StoryConditionList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0072;
				}
				case 2:
					num = ((num3 < num2) ? 3 : 0);
					break;
				default:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.story.CStoryLogicParam)(this)).StoryConditionList = (List<cfg.LogicCondition.ConditionBase>)(new List<cfg.LogicCondition.ConditionBase>(num2));
					num3 = 0;
					goto IL_0072;
				case 0:
					{
						((cfg.story.CStoryLogicParam)(this)).RequireAllConditions = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.story.CStoryLogicParam)(this)).StoryType = (cfg.story.type)(((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType = (cfg.story.afterStoryCommandTriggerType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandParam = (cfg.story.AfterStoryCommandBase)(cfg.story.AfterStoryCommandBase.DeserializeAfterStoryCommandBase((ByteBuf)(_buf)));
						((cfg.story.CStoryLogicParam)(this)).StoryNameID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).SkipOne = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.story.CStoryLogicParam)(this)).SkipTwo = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.CStoryLogicParam)(this)).SkipRewardID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0072:
					num = 2;
					break;
				}
			}
		}

		public static CStoryLogicParam DeserializeCStoryLogicParam(ByteBuf _buf)
		{
			return new CStoryLogicParam(_buf);
		}

		public override int GetTypeId()
		{
			return 1187063738;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.LogicCondition.ConditionBase>.Enumerator enumerator = ((cfg.story.CStoryLogicParam)(this)).StoryConditionList.GetEnumerator();
				int num;
				try
				{
					cfg.LogicCondition.ConditionBase conditionBase = default;
					while (true)
					{
						IL_0068:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							case 2:
								((cfg.LogicCondition.ConditionBase)(conditionBase)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								break;
							default:
							{
								cfg.LogicCondition.ConditionBase current = enumerator.Current;
								if (current == null)
								{
									conditionBase = current;
									num = 1;
								}
								else
								{
									conditionBase = current;
									num = 2;
								}
								continue;
							}
							}
							goto IL_0068;
							continue;
							end_IL_0033:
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
				num = 2;
				AfterStoryCommandBase afterStoryCommandBase = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						((cfg.story.AfterStoryCommandBase)(afterStoryCommandBase)).Resolve((Dictionary<string, object>)(_tables));
						return;
					}
					AfterStoryCommandBase afterStoryCommandBase2 = ((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandParam;
					if (afterStoryCommandBase2 == null)
					{
						afterStoryCommandBase = afterStoryCommandBase2;
						num = 0;
					}
					else
					{
						afterStoryCommandBase = afterStoryCommandBase2;
						num = 1;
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
				List<cfg.LogicCondition.ConditionBase>.Enumerator enumerator = ((cfg.story.CStoryLogicParam)(this)).StoryConditionList.GetEnumerator();
				int num;
				try
				{
					cfg.LogicCondition.ConditionBase conditionBase = default;
					while (true)
					{
						IL_0059:
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								cfg.LogicCondition.ConditionBase current = enumerator.Current;
								if (current == null)
								{
									conditionBase = current;
									num = 1;
								}
								else
								{
									conditionBase = current;
									num = 0;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								((cfg.LogicCondition.ConditionBase)(conditionBase)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0033;
							}
							goto IL_0059;
							continue;
							end_IL_0033:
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
				num = 2;
				AfterStoryCommandBase afterStoryCommandBase = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						((cfg.story.AfterStoryCommandBase)(afterStoryCommandBase)).TranslateText((Func<string, string, string>)(translator));
						return;
					}
					AfterStoryCommandBase afterStoryCommandBase2 = ((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandParam;
					if (afterStoryCommandBase2 == null)
					{
						afterStoryCommandBase = afterStoryCommandBase2;
						num = 0;
					}
					else
					{
						afterStoryCommandBase = afterStoryCommandBase2;
						num = 1;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			int num = 2;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			AfterStoryCommandBase afterStoryCommandBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_01cf;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = afterStoryCommandBase.ToString();
					goto IL_01cf;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[ExprUtility.Add((1343776737), (-1343776723))] = ",StoryNameID:";
						array[0x7FE0CA88 ^ 2145438343] = ((cfg.story.CStoryLogicParam)(this)).StoryNameID.ToString();
						array[16] = ",SkipOne:";
						array[17] = ((cfg.story.CStoryLogicParam)(this)).SkipOne.ToString();
						array[18] = ",SkipTwo:";
						array[19] = ((cfg.story.CStoryLogicParam)(this)).SkipTwo.ToString();
						array[ExprUtility.Multiply((-875938825), (1760768908))] = ",SkipRewardID:";
						array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.story.CStoryLogicParam)(this)).SkipRewardID.ToString();
						array[22] = ",}";
						return string.Concat(array);
					}
					IL_01cf:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[23];
				array8[ExprUtility.Multiply((-1691519837), (0))] = "{ StoryConditionList:";
				array8[1] = StringUtil.CollectionToString((IEnumerable<cfg.LogicCondition.ConditionBase>)(((cfg.story.CStoryLogicParam)(this)).StoryConditionList));
				array8[2] = ",RequireAllConditions:";
				array8[3] = ((cfg.story.CStoryLogicParam)(this)).RequireAllConditions.ToString();
				array8[4] = ",StoryType:";
				array8[5] = ((cfg.story.CStoryLogicParam)(this)).StoryType.ToString();
				array8[6] = ",StoryID:";
				array8[7] = ((cfg.story.CStoryLogicParam)(this)).StoryID.ToString();
				array8[8] = ",Priority:";
				array8[9] = ((cfg.story.CStoryLogicParam)(this)).Priority.ToString();
				array8[ExprUtility.Add((-201418147), (201418157))] = ",AfterStoryCommandTriggerType:";
				array8[11] = ((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType.ToString();
				array8[ExprUtility.Xor((-2121671537), (-2121671549))] = ",AfterStoryCommandParam:";
				int num5 = 13;
				AfterStoryCommandBase afterStoryCommandBase2 = ((cfg.story.CStoryLogicParam)(this)).AfterStoryCommandParam;
				if (afterStoryCommandBase2 == null)
				{
					afterStoryCommandBase = afterStoryCommandBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
				else
				{
					afterStoryCommandBase = afterStoryCommandBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
			}
		}

		public string DisplayName()
		{
			return ((cfg.story.CStoryLogicParam)(this)).StoryNameID.ToString();
		}
	}
}
