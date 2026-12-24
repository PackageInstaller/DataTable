namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBattleBubbleDialogue : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("BattleID")]
		[LubanName("BattleID")]
		private int __BattleID;

		[fsSerializeAs("Target")]
		[LubanName("Target")]
		private cfg.bubbleDialogue.battleTarget __Target;

		[fsSerializeAs("TargetValue")]
		[LubanName("TargetValue")]
		private int __TargetValue;

		[fsSerializeAs("StartCondition")]
		[LubanName("StartCondition")]
		private cfg.bubbleDialogue.bttleBubbleStartCondition __StartCondition;

		[fsSerializeAs("StartConditionParam")]
		[LubanName("StartConditionParam")]
		private int __StartConditionParam;

		[fsSerializeAs("Condition")]
		[LubanName("Condition")]
		private List<CBttleBubbleCondition> __Condition;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("RandWeight")]
		[LubanName("RandWeight")]
		private int __RandWeight;

		[fsSerializeAs("Text")]
		[LubanName("Text")]
		private int __Text;

		[fsSerializeAs("WwiseID")]
		[LubanName("WwiseID")]
		private string __WwiseID;

		[fsSerializeAs("DelayTime")]
		[LubanName("DelayTime")]
		private int __DelayTime;

		[fsSerializeAs("Time")]
		[LubanName("Time")]
		private int __Time;

		[fsSerializeAs("Memo")]
		[LubanName("Memo")]
		private string __Memo;

		[fsSerializeAs("NotInterrupted")]
		[LubanName("NotInterrupted")]
		private bool __NotInterrupted;

		public const int __ID__ = 1023525382;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int BattleID
		{
			get
			{
				return __BattleID;
			}
			set
			{
				__BattleID = value;
			}
		}

		public cfg.bubbleDialogue.battleTarget Target
		{
			get
			{
				return __Target;
			}
			set
			{
				__Target = value;
			}
		}

		public int TargetValue
		{
			get
			{
				return __TargetValue;
			}
			set
			{
				__TargetValue = value;
			}
		}

		public cfg.bubbleDialogue.bttleBubbleStartCondition StartCondition
		{
			get
			{
				return __StartCondition;
			}
			set
			{
				__StartCondition = value;
			}
		}

		public int StartConditionParam
		{
			get
			{
				return __StartConditionParam;
			}
			set
			{
				__StartConditionParam = value;
			}
		}

		public List<CBttleBubbleCondition> Condition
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

		public int Text
		{
			get
			{
				return __Text;
			}
			set
			{
				__Text = value;
			}
		}

		public string WwiseID
		{
			get
			{
				return __WwiseID;
			}
			set
			{
				__WwiseID = value;
			}
		}

		public int DelayTime
		{
			get
			{
				return __DelayTime;
			}
			set
			{
				__DelayTime = value;
			}
		}

		public int Time
		{
			get
			{
				return __Time;
			}
			set
			{
				__Time = value;
			}
		}

		public string Memo
		{
			get
			{
				return __Memo;
			}
			set
			{
				__Memo = value;
			}
		}

		public bool NotInterrupted
		{
			get
			{
				return __NotInterrupted;
			}
			set
			{
				__NotInterrupted = value;
			}
		}

		public CBattleBubbleDialogue(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CBttleBubbleCondition item = CBttleBubbleCondition.DeserializeCBttleBubbleCondition((ByteBuf)(_buf));
					((CBattleBubbleDialogue)(this)).Condition.Add(item);
					num2 += 1;
					goto IL_0126;
				}
				default:
					base..ctor();
					((CBattleBubbleDialogue)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).Target = (cfg.bubbleDialogue.battleTarget)(((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).TargetValue = (((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).StartCondition = (cfg.bubbleDialogue.bttleBubbleStartCondition)(((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).StartConditionParam = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattleBubbleDialogue)(this)).Condition = (List<CBttleBubbleCondition>)(new List<CBttleBubbleCondition>(num3));
					num2 = 0;
					goto IL_0126;
				case 1:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 3:
					{
						((CBattleBubbleDialogue)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).RandWeight = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).Text = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).WwiseID = (string)(((ByteBuf)(_buf)).ReadString());
						((CBattleBubbleDialogue)(this)).DelayTime = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
						((CBattleBubbleDialogue)(this)).NotInterrupted = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0126:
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
				default:
					((CBattleBubbleDialogue)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).Target = (cfg.bubbleDialogue.battleTarget)(((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).TargetValue = (((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).StartCondition = (cfg.bubbleDialogue.bttleBubbleStartCondition)(((ByteBuf)(_buf)).ReadInt());
					((CBattleBubbleDialogue)(this)).StartConditionParam = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattleBubbleDialogue)(this)).Condition = (List<CBttleBubbleCondition>)(new List<CBttleBubbleCondition>(num3));
					num2 = 0;
					goto IL_0126;
				case 2:
				{
					CBttleBubbleCondition item = CBttleBubbleCondition.DeserializeCBttleBubbleCondition((ByteBuf)(_buf));
					((CBattleBubbleDialogue)(this)).Condition.Add(item);
					num2 += 1;
					goto IL_0126;
				}
				case 0:
					num = ((num2 >= num3) ? 3 : 2);
					break;
				case 3:
					{
						((CBattleBubbleDialogue)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).RandWeight = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).Text = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).WwiseID = (string)(((ByteBuf)(_buf)).ReadString());
						((CBattleBubbleDialogue)(this)).DelayTime = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
						((CBattleBubbleDialogue)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
						((CBattleBubbleDialogue)(this)).NotInterrupted = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0126:
					num = 0;
					break;
				}
			}
		}

		public static CBattleBubbleDialogue DeserializeCBattleBubbleDialogue(ByteBuf _buf)
		{
			return new CBattleBubbleDialogue(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-151110983), (-872417089));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBttleBubbleCondition>.Enumerator enumerator = ((CBattleBubbleDialogue)(this)).Condition.GetEnumerator();
				try
				{
					CBttleBubbleCondition cBttleBubbleCondition = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 3:
								((CBttleBubbleCondition)(cBttleBubbleCondition)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CBttleBubbleCondition current = enumerator.Current;
								if (current == null)
								{
									cBttleBubbleCondition = current;
									num = 1;
								}
								else
								{
									cBttleBubbleCondition = current;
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
				List<CBttleBubbleCondition>.Enumerator enumerator = ((CBattleBubbleDialogue)(this)).Condition.GetEnumerator();
				try
				{
					CBttleBubbleCondition cBttleBubbleCondition = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								((CBttleBubbleCondition)(cBttleBubbleCondition)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
							{
								CBttleBubbleCondition current = enumerator.Current;
								if (current == null)
								{
									cBttleBubbleCondition = current;
									num = 1;
								}
								else
								{
									cBttleBubbleCondition = current;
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
			string[] array = new string[ExprUtility.Add((-883016648), (883016679))];
			array[0] = "{ ID:";
			array[1] = ((CBattleBubbleDialogue)(this)).ID.ToString();
			array[2] = ",BattleID:";
			array[3] = ((CBattleBubbleDialogue)(this)).BattleID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Target:";
			array[5] = ((CBattleBubbleDialogue)(this)).Target.ToString();
			array[6] = ",TargetValue:";
			array[7] = ((CBattleBubbleDialogue)(this)).TargetValue.ToString();
			array[8] = ",StartCondition:";
			array[9] = ((CBattleBubbleDialogue)(this)).StartCondition.ToString();
			array[10] = ",StartConditionParam:";
			array[11] = ((CBattleBubbleDialogue)(this)).StartConditionParam.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Condition:";
			array[13] = StringUtil.CollectionToString((IEnumerable<CBttleBubbleCondition>)(((CBattleBubbleDialogue)(this)).Condition));
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",Priority:";
			array[0x7FE0CA88 ^ 2145438343] = ((CBattleBubbleDialogue)(this)).Priority.ToString();
			array[16] = ",RandWeight:";
			array[17] = ((CBattleBubbleDialogue)(this)).RandWeight.ToString();
			array[18] = ",Text:";
			array[19] = ((CBattleBubbleDialogue)(this)).Text.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",WwiseID:";
			array[21] = ((CBattleBubbleDialogue)(this)).WwiseID;
			array[22] = ",DelayTime:";
			array[23] = ((CBattleBubbleDialogue)(this)).DelayTime.ToString();
			array[24] = ",Time:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((CBattleBubbleDialogue)(this)).Time.ToString();
			array[26] = ",Memo:";
			array[0x663CB294 ^ 1715253903] = ((CBattleBubbleDialogue)(this)).Memo;
			array[28] = ",NotInterrupted:";
			array[29] = ((CBattleBubbleDialogue)(this)).NotInterrupted.ToString();
			array[0x23965891 ^ 597055631] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
