namespace cfg.Cultivation
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("", 0)]
	public sealed class BubbleStory : BeanBase, IMemoryPackable<BubbleStory>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BubbleStoryFormatter : MemoryPackFormatter<BubbleStory>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BubbleStory value)
			{
				BubbleStory.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BubbleStory value)
			{
				cfg.Cultivation.BubbleStory.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("RowID")]
		[LubanName("RowID")]
		private int __RowID;

		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("Condition")]
		[LubanName("Condition")]
		private cfg.bubbleDialogue.Condition __Condition;

		[fsSerializeAs("ConditionParam")]
		[LubanName("ConditionParam")]
		private string __ConditionParam;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("PositionID")]
		[LubanName("PositionID")]
		private int __PositionID;

		[fsSerializeAs("CharacterID")]
		[LubanName("CharacterID")]
		private cfg.ip_character.IPCharacterEnum __CharacterID;

		[fsSerializeAs("Description")]
		[LubanName("Description")]
		private int __Description;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("Emoji")]
		[LubanName("Emoji")]
		private int __Emoji;

		[fsSerializeAs("BubbleType")]
		[LubanName("BubbleType")]
		private EBubbleType __BubbleType;

		[fsSerializeAs("Probability")]
		[LubanName("Probability")]
		private int __Probability;

		[fsSerializeAs("CntLimit")]
		[LubanName("CntLimit")]
		private int __CntLimit;

		[fsSerializeAs("TriggerType")]
		[LubanName("TriggerType")]
		private EBubbleTriggerType __TriggerType;

		[fsSerializeAs("ConditionList")]
		[LubanName("ConditionList")]
		private List<cfg.CommonCondition.CultivationStatusConditionBase> __ConditionList;

		[fsSerializeAs("CancelTriggerType")]
		[LubanName("CancelTriggerType")]
		private EBubbleTriggerType __CancelTriggerType;

		[fsSerializeAs("CancelConditionList")]
		[LubanName("CancelConditionList")]
		private List<cfg.CommonCondition.CultivationStatusConditionBase> __CancelConditionList;

		public const int __ID__ = 572296393;

		public int RowID
		{
			get
			{
				return __RowID;
			}
			set
			{
				__RowID = value;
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

		public cfg.bubbleDialogue.Condition Condition
		{
			get
			{
				return __Condition;
			}
			set
			{
				__Condition = value;
			}
		}

		public string ConditionParam
		{
			get
			{
				return __ConditionParam;
			}
			set
			{
				__ConditionParam = value;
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

		public int PositionID
		{
			get
			{
				return __PositionID;
			}
			set
			{
				__PositionID = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum CharacterID
		{
			get
			{
				return __CharacterID;
			}
			set
			{
				__CharacterID = value;
			}
		}

		public int Description
		{
			get
			{
				return __Description;
			}
			set
			{
				__Description = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public int Emoji
		{
			get
			{
				return __Emoji;
			}
			set
			{
				__Emoji = value;
			}
		}

		public EBubbleType BubbleType
		{
			get
			{
				return __BubbleType;
			}
			set
			{
				__BubbleType = value;
			}
		}

		public int Probability
		{
			get
			{
				return __Probability;
			}
			set
			{
				__Probability = value;
			}
		}

		public int CntLimit
		{
			get
			{
				return __CntLimit;
			}
			set
			{
				__CntLimit = value;
			}
		}

		public EBubbleTriggerType TriggerType
		{
			get
			{
				return __TriggerType;
			}
			set
			{
				__TriggerType = value;
			}
		}

		public List<cfg.CommonCondition.CultivationStatusConditionBase> ConditionList
		{
			get
			{
				return __ConditionList;
			}
			set
			{
				__ConditionList = value;
			}
		}

		public EBubbleTriggerType CancelTriggerType
		{
			get
			{
				return __CancelTriggerType;
			}
			set
			{
				__CancelTriggerType = value;
			}
		}

		public List<cfg.CommonCondition.CultivationStatusConditionBase> CancelConditionList
		{
			get
			{
				return __CancelConditionList;
			}
			set
			{
				__CancelConditionList = value;
			}
		}

		[MemoryPackConstructor]
		public BubbleStory()
		{
		}

		public BubbleStory(ByteBuf _buf)
		{
			int num = 2;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					cfg.CommonCondition.CultivationStatusConditionBase item2 = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
					((cfg.Cultivation.BubbleStory)(this)).CancelConditionList.Add(item2);
					num4 += 1;
					goto IL_0031;
				}
				default:
					base..ctor();
					((cfg.Cultivation.BubbleStory)(this)).RowID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Condition = (cfg.bubbleDialogue.Condition)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).ConditionParam = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.BubbleStory)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).PositionID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).CharacterID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Description = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.BubbleStory)(this)).Emoji = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).BubbleType = (cfg.Cultivation.EBubbleType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).CntLimit = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).TriggerType = (cfg.Cultivation.EBubbleTriggerType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.BubbleStory)(this)).ConditionList = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num5));
					num2 = 0;
					goto IL_020a;
				case 3:
					num = ((num2 >= num5) ? 5 : 0);
					break;
				case 1:
					if (num4 < num3)
					{
						num = 4;
						break;
					}
					return;
				case 5:
					((cfg.Cultivation.BubbleStory)(this)).CancelTriggerType = (cfg.Cultivation.EBubbleTriggerType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.BubbleStory)(this)).CancelConditionList = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num3));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0031;
				case 0:
					{
						cfg.CommonCondition.CultivationStatusConditionBase item = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
						((cfg.Cultivation.BubbleStory)(this)).ConditionList.Add(item);
						num2 += 1;
						goto IL_020a;
					}
					IL_020a:
					num = 3;
					break;
					IL_0031:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					cfg.CommonCondition.CultivationStatusConditionBase item2 = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
					((cfg.Cultivation.BubbleStory)(this)).ConditionList.Add(item2);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0034;
				}
				case 3:
					num = ((num5 >= num4) ? 2 : 0);
					break;
				case 2:
					((cfg.Cultivation.BubbleStory)(this)).CancelTriggerType = (cfg.Cultivation.EBubbleTriggerType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.BubbleStory)(this)).CancelConditionList = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num3));
					num2 = 0;
					goto IL_0073;
				default:
					((cfg.Cultivation.BubbleStory)(this)).RowID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Condition = (cfg.bubbleDialogue.Condition)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).ConditionParam = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.BubbleStory)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).PositionID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).CharacterID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Description = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.BubbleStory)(this)).Emoji = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).BubbleType = (cfg.Cultivation.EBubbleType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).CntLimit = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.BubbleStory)(this)).TriggerType = (cfg.Cultivation.EBubbleTriggerType)(((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.BubbleStory)(this)).ConditionList = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num4));
					num5 = 0;
					goto IL_0034;
				case 4:
				{
					cfg.CommonCondition.CultivationStatusConditionBase item = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
					((cfg.Cultivation.BubbleStory)(this)).CancelConditionList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0073;
				}
				case 5:
					{
						if (num2 < num3)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0034:
					num = 3;
					break;
					IL_0073:
					num = 5;
					break;
				}
			}
		}

		public static BubbleStory DeserializeBubbleStory(ByteBuf _buf)
		{
			return new BubbleStory(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((902039667), (-1838640429));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.CommonCondition.CultivationStatusConditionBase>.Enumerator enumerator = ((cfg.Cultivation.BubbleStory)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase = default;
					while (true)
					{
						IL_0068:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 2;
								continue;
							default:
							{
								cfg.CommonCondition.CultivationStatusConditionBase current = enumerator.Current;
								if (current == null)
								{
									cultivationStatusConditionBase = current;
									num = 3;
								}
								else
								{
									cultivationStatusConditionBase = current;
									num = 1;
								}
								continue;
							}
							case 3:
								break;
							case 1:
								((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase)).Resolve((Dictionary<string, object>)(_tables));
								break;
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
				switch (0)
				{
				default:
					enumerator = ((cfg.Cultivation.BubbleStory)(this)).CancelConditionList.GetEnumerator();
					try
					{
						cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase2 = default;
						while (true)
						{
							int num = 3;
							while (true)
							{
								switch (num)
								{
								default:
								{
									cfg.CommonCondition.CultivationStatusConditionBase current2 = enumerator.Current;
									if (current2 == null)
									{
										cultivationStatusConditionBase2 = current2;
										num = 2;
									}
									else
									{
										cultivationStatusConditionBase2 = current2;
										num = 0;
									}
									continue;
								}
								case 2:
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 0:
									((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase2)).Resolve((Dictionary<string, object>)(_tables));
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
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<cfg.CommonCondition.CultivationStatusConditionBase>.Enumerator enumerator = ((cfg.Cultivation.BubbleStory)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase = default;
					while (true)
					{
						IL_005f:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 2;
								continue;
							default:
							{
								cfg.CommonCondition.CultivationStatusConditionBase current = enumerator.Current;
								if (current == null)
								{
									cultivationStatusConditionBase = current;
									num = 3;
								}
								else
								{
									cultivationStatusConditionBase = current;
									num = 1;
								}
								continue;
							}
							}
							goto IL_005f;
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
				switch (0)
				{
				default:
					enumerator = ((cfg.Cultivation.BubbleStory)(this)).CancelConditionList.GetEnumerator();
					try
					{
						cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase2 = default;
						while (true)
						{
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 0:
									break;
								case 1:
									((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase2)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									cfg.CommonCondition.CultivationStatusConditionBase current2 = enumerator.Current;
									if (current2 == null)
									{
										cultivationStatusConditionBase2 = current2;
										num = 0;
									}
									else
									{
										cultivationStatusConditionBase2 = current2;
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
		}

		public override string ToString()
		{
			string[] array = new string[35];
			array[0] = "{ RowID:";
			array[1] = ((cfg.Cultivation.BubbleStory)(this)).RowID.ToString();
			array[2] = ",StoryID:";
			array[3] = ((cfg.Cultivation.BubbleStory)(this)).StoryID.ToString();
			array[4] = ",Condition:";
			array[5] = ((cfg.Cultivation.BubbleStory)(this)).Condition.ToString();
			array[6] = ",ConditionParam:";
			array[7] = ((cfg.Cultivation.BubbleStory)(this)).ConditionParam;
			array[8] = ",Priority:";
			array[9] = ((cfg.Cultivation.BubbleStory)(this)).Priority.ToString();
			array[10] = ",PositionID:";
			array[11] = ((cfg.Cultivation.BubbleStory)(this)).PositionID.ToString();
			array[12] = ",CharacterID:";
			array[13] = ((cfg.Cultivation.BubbleStory)(this)).CharacterID.ToString();
			array[14] = ",Description:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.Cultivation.BubbleStory)(this)).Description.ToString();
			array[16] = ",Icon:";
			array[17] = ((cfg.Cultivation.BubbleStory)(this)).Icon;
			array[18] = ",Emoji:";
			array[19] = ((cfg.Cultivation.BubbleStory)(this)).Emoji.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",BubbleType:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.Cultivation.BubbleStory)(this)).BubbleType.ToString();
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",Probability:";
			array[23] = ((cfg.Cultivation.BubbleStory)(this)).Probability.ToString();
			array[24] = ",CntLimit:";
			array[25] = ((cfg.Cultivation.BubbleStory)(this)).CntLimit.ToString();
			array[ExprUtility.Add((2138361805), (-2138361779))] = ",TriggerType:";
			array[0x663CB294 ^ 1715253903] = ((cfg.Cultivation.BubbleStory)(this)).TriggerType.ToString();
			array[28] = ",ConditionList:";
			array[29] = StringUtil.CollectionToString((IEnumerable<cfg.CommonCondition.CultivationStatusConditionBase>)(((cfg.Cultivation.BubbleStory)(this)).ConditionList));
			array[ExprUtility.Xor((597055633), (597055631))] = ",CancelTriggerType:";
			array[31] = ((cfg.Cultivation.BubbleStory)(this)).CancelTriggerType.ToString();
			array[32] = ",CancelConditionList:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = StringUtil.CollectionToString((IEnumerable<cfg.CommonCondition.CultivationStatusConditionBase>)(((cfg.Cultivation.BubbleStory)(this)).CancelConditionList));
			array[34] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.BubbleStory)(this)).Description.ToString();
		}

		static BubbleStory()
		{
			cfg.Cultivation.BubbleStory.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1842_default;
			__obf_state_1842_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.BubbleStory>())
				{
					goto __obf_state_1842_1;
				}
				goto IL_006c;
			__obf_state_1842_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.BubbleStory>)(new BubbleStoryFormatter()));
				goto IL_006c;
			__obf_state_1842_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.BubbleStory[]>())
				{
					goto __obf_state_1842_3;
				}
				return;
			__obf_state_1842_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.BubbleStory[]>)(new ArrayFormatter<BubbleStory>()));
					return;
				}
			IL_006c:
				goto __obf_state_1842_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BubbleStory? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BubbleStory? value)
		{
			int num = 1;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					if (value == null)
					{
						goto IL_0084;
					}
					return;
				case 2:
					num2 = 0;
					goto IL_0148;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 10);
					break;
				case 0:
					if (value == null)
					{
						goto IL_0084;
					}
					return;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BubbleStory)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 4 : 2);
					}
					else
					{
						num = 6;
					}
					break;
				case 10:
					num = ((b > b2) ? 3 : 8);
					break;
				case 8:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 6:
					value = null;
					return;
				case 5:
					value = new BubbleStory();
					_ = MemoryPackSerializer.release;
					return;
				case 4:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0148;
					}
					IL_0148:
					num3 = num2;
					num = 9;
					break;
					IL_0084:
					num = 5;
					break;
				}
			}
		}
	}
}
