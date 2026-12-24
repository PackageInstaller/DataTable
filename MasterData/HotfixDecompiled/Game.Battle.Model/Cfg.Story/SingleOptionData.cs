namespace Cfg.Story
{
	public sealed class SingleOptionData : IMessage<SingleOptionData>, IMessage, IEquatable<SingleOptionData>, IDeepCloneable<SingleOptionData>, IBufferMessage
	{
		private static readonly MessageParser<SingleOptionData> _parser = new MessageParser<SingleOptionData>(() => new SingleOptionData());

		private UnknownFieldSet _unknownFields;

		public const int OptionIDFieldNumber = 1;

		private int optionID_;

		public const int ContentFieldNumber = 2;

		private string content_ = "";

		public const int ProbabilityFieldNumber = 3;

		private int probability_;

		public const int IsAlwaysTriggerFieldNumber = 4;

		private bool isAlwaysTrigger_;

		public const int StoryConditionListFieldNumber = 5;

		private static readonly FieldCodec<global::Cfg.Logiccondition.ConditionBase> _repeated_storyConditionList_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Logiccondition.ConditionBase>)(Cfg.Logiccondition.ConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Logiccondition.ConditionBase> storyConditionList_ = new RepeatedField<global::Cfg.Logiccondition.ConditionBase>();

		public const int StoryVarIDFieldNumber = 6;

		private int storyVarID_;

		public const int IconFieldNumber = 7;

		private string icon_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<SingleOptionData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.SingleOptionData.Descriptor;

		[DebuggerNonUserCode]
		public int OptionID
		{
			get
			{
				return optionID_;
			}
			set
			{
				optionID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Content
		{
			get
			{
				return content_;
			}
			set
			{
				content_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Probability
		{
			get
			{
				return probability_;
			}
			set
			{
				probability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsAlwaysTrigger
		{
			get
			{
				return isAlwaysTrigger_;
			}
			set
			{
				isAlwaysTrigger_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Logiccondition.ConditionBase> StoryConditionList => storyConditionList_;

		[DebuggerNonUserCode]
		public int StoryVarID
		{
			get
			{
				return storyVarID_;
			}
			set
			{
				storyVarID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public SingleOptionData()
		{
		}

		[DebuggerNonUserCode]
		public SingleOptionData(SingleOptionData other)
			: this()
		{
			optionID_ = other.optionID_;
			content_ = other.content_;
			probability_ = other.probability_;
			isAlwaysTrigger_ = other.isAlwaysTrigger_;
			storyConditionList_ = ((RepeatedField<Cfg.Logiccondition.ConditionBase>)(other.storyConditionList_)).Clone();
			storyVarID_ = other.storyVarID_;
			icon_ = other.icon_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SingleOptionData Clone()
		{
			return new SingleOptionData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.SingleOptionData)(this)).Equals((Cfg.Story.SingleOptionData)(other as SingleOptionData));
		}

		[DebuggerNonUserCode]
		public bool Equals(SingleOptionData other)
		{
			int num = ((other != null) ? 0 : 11);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((!(((Cfg.Story.SingleOptionData)(this)).Icon != ((Cfg.Story.SingleOptionData)(other)).Icon)) ? 4 : 7);
					break;
				case 10:
					num = ((((Cfg.Story.SingleOptionData)(this)).Probability == ((Cfg.Story.SingleOptionData)(other)).Probability) ? 8 : 1);
					break;
				case 0:
					num = ((other != this) ? 6 : 9);
					break;
				case 13:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 16:
					num = ((((Cfg.Story.SingleOptionData)(this)).StoryVarID == ((Cfg.Story.SingleOptionData)(other)).StoryVarID) ? 5 : 13);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger != ((Cfg.Story.SingleOptionData)(other)).IsAlwaysTrigger) ? 2 : 15);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Story.SingleOptionData)(this)).OptionID == ((Cfg.Story.SingleOptionData)(other)).OptionID) ? 14 : 12);
					break;
				case 2:
					return (byte)(0) != 0;
				case 14:
					num = ((((Cfg.Story.SingleOptionData)(this)).Content != ((Cfg.Story.SingleOptionData)(other)).Content) ? 17 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 15:
					num = ((!((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).Equals((RepeatedField<Cfg.Logiccondition.ConditionBase>)(other.storyConditionList_))) ? 3 : 16);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.Story.SingleOptionData)(this)).Icon.GetHashCode();
					goto IL_00b2;
				case 11:
					if (((Cfg.Story.SingleOptionData)(this)).Icon.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b2;
				case 13:
					if (((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger)
					{
						num = 9;
						continue;
					}
					goto IL_0105;
				default:
					num2 = 1;
					if (((Cfg.Story.SingleOptionData)(this)).OptionID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bd;
				case 3:
					num2 ^= ((Cfg.Story.SingleOptionData)(this)).OptionID.GetHashCode();
					goto IL_00bd;
				case 6:
					if (((Cfg.Story.SingleOptionData)(this)).Probability != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01ca;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Story.SingleOptionData)(this)).StoryVarID.GetHashCode();
					goto IL_01b4;
				case 5:
					num2 ^= storyConditionList_.GetHashCode();
					if (((Cfg.Story.SingleOptionData)(this)).StoryVarID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01b4;
				case 9:
					num2 ^= ((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger.GetHashCode();
					goto IL_0105;
				case 12:
					num2 ^= ((Cfg.Story.SingleOptionData)(this)).Probability.GetHashCode();
					goto IL_01ca;
				case 10:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Story.SingleOptionData)(this)).Content.GetHashCode();
					goto IL_01f5;
				case 2:
					{
						if (((Cfg.Story.SingleOptionData)(this)).Content.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_01f5;
					}
					IL_01f5:
					num = 6;
					continue;
					IL_0105:
					num = 5;
					continue;
					IL_01b4:
					num = 11;
					continue;
					IL_01ca:
					num = 13;
					continue;
					IL_00b2:
					num = 10;
					continue;
					IL_00bd:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_436_default;
			__obf_state_436_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.SingleOptionData)(this)).Probability));
				goto IL_0245;
			__obf_state_436_11:
				if (((Cfg.Story.SingleOptionData)(this)).Content.Length != 0)
				{
					goto __obf_state_436_9;
				}
				goto IL_0129;
			__obf_state_436_2:
				if (((Cfg.Story.SingleOptionData)(this)).Probability != 0)
				{
					goto __obf_state_436_4;
				}
				goto IL_0245;
			__obf_state_436_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Story.SingleOptionData)(this)).Icon));
				goto IL_0250;
			__obf_state_436_12:
				if (((Cfg.Story.SingleOptionData)(this)).Icon.Length != 0)
				{
					goto __obf_state_436_6;
				}
				goto IL_0250;
			__obf_state_436_default:
				if (((Cfg.Story.SingleOptionData)(this)).OptionID != 0)
				{
					goto __obf_state_436_10;
				}
				goto IL_017b;
			__obf_state_436_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.SingleOptionData)(this)).StoryVarID));
				goto IL_00c7;
			__obf_state_436_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.SingleOptionData)(this)).OptionID));
				goto IL_017b;
			__obf_state_436_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_436_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01b9;
			__obf_state_436_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Story.SingleOptionData)(this)).Content));
				goto IL_0129;
			__obf_state_436_13:
				if (_unknownFields != null)
				{
					goto __obf_state_436_3;
				}
				return;
			__obf_state_436_7:
				if (((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger)
				{
					goto __obf_state_436_0;
				}
				goto IL_01b9;
			__obf_state_436_1:
				{
					((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_storyConditionList_codec));
					if (((Cfg.Story.SingleOptionData)(this)).StoryVarID != 0)
					{
						goto __obf_state_436_8;
					}
					goto IL_00c7;
				}
			IL_01b9:
				goto __obf_state_436_1;
			IL_00c7:
				goto __obf_state_436_12;
			IL_0245:
				goto __obf_state_436_7;
			IL_017b:
				goto __obf_state_436_11;
			IL_0129:
				goto __obf_state_436_2;
			IL_0250:
				goto __obf_state_436_13;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Story.SingleOptionData)(this)).OptionID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01ba;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.SingleOptionData)(this)).OptionID))));
					goto IL_01ba;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.SingleOptionData)(this)).StoryVarID))));
					goto IL_01a4;
				case 13:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 11:
					if (((Cfg.Story.SingleOptionData)(this)).Content.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0242;
				case 9:
					if (((Cfg.Story.SingleOptionData)(this)).Icon.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0237;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.SingleOptionData)(this)).Probability))))));
					goto IL_01f4;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Story.SingleOptionData)(this)).Icon))));
					goto IL_0237;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Story.SingleOptionData)(this)).Content))))));
					goto IL_0242;
				case 8:
					num2 += ((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).CalculateSize((FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_storyConditionList_codec));
					if (((Cfg.Story.SingleOptionData)(this)).StoryVarID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01a4;
				case 4:
					if (((Cfg.Story.SingleOptionData)(this)).Probability != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01f4;
				case 5:
					num2 += 2;
					goto IL_0258;
				case 1:
					{
						if (((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger)
						{
							num = 5;
							continue;
						}
						goto IL_0258;
					}
					IL_0258:
					num = 8;
					continue;
					IL_01a4:
					num = 9;
					continue;
					IL_01f4:
					num = 1;
					continue;
					IL_0237:
					num = 13;
					continue;
					IL_0242:
					num = 4;
					continue;
					IL_01ba:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SingleOptionData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_437_default;
			__obf_state_437_2:
				((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger = ((((Cfg.Story.SingleOptionData)(other)).IsAlwaysTrigger ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0137;
			__obf_state_437_1:
				if (((Cfg.Story.SingleOptionData)(other)).Content.Length != 0)
				{
					goto __obf_state_437_0;
				}
				goto IL_00ad;
			__obf_state_437_12:
				((Cfg.Story.SingleOptionData)(this)).Icon = (string)(((Cfg.Story.SingleOptionData)(other)).Icon);
				goto IL_0154;
			__obf_state_437_default:
				if (((Cfg.Story.SingleOptionData)(other)).OptionID != 0)
				{
					goto __obf_state_437_4;
				}
				goto IL_0121;
			__obf_state_437_0:
				((Cfg.Story.SingleOptionData)(this)).Content = (string)(((Cfg.Story.SingleOptionData)(other)).Content);
				goto IL_00ad;
			__obf_state_437_3:
				if (((Cfg.Story.SingleOptionData)(other)).Probability != 0)
				{
					goto __obf_state_437_9;
				}
				goto IL_0076;
			__obf_state_437_7:
				if (((Cfg.Story.SingleOptionData)(other)).Icon.Length != 0)
				{
					goto __obf_state_437_12;
				}
				goto IL_0154;
			__obf_state_437_6:
				if (((Cfg.Story.SingleOptionData)(other)).IsAlwaysTrigger)
				{
					goto __obf_state_437_2;
				}
				goto IL_0137;
			__obf_state_437_5:
				((Cfg.Story.SingleOptionData)(this)).StoryVarID = (((Cfg.Story.SingleOptionData)(other)).StoryVarID);
				goto IL_01dd;
			__obf_state_437_4:
				((Cfg.Story.SingleOptionData)(this)).OptionID = (((Cfg.Story.SingleOptionData)(other)).OptionID);
				goto IL_0121;
			__obf_state_437_9:
				((Cfg.Story.SingleOptionData)(this)).Probability = (((Cfg.Story.SingleOptionData)(other)).Probability);
				goto IL_0076;
			__obf_state_437_8:
				((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).Add((IEnumerable<Cfg.Logiccondition.ConditionBase>)(other.storyConditionList_));
				if (((Cfg.Story.SingleOptionData)(other)).StoryVarID != 0)
				{
					goto __obf_state_437_5;
				}
				goto IL_01dd;
			__obf_state_437_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0154:
				goto __obf_state_437_11;
			IL_01dd:
				goto __obf_state_437_7;
			IL_0137:
				goto __obf_state_437_8;
			IL_00ad:
				goto __obf_state_437_3;
			IL_0076:
				goto __obf_state_437_6;
			IL_0121:
				goto __obf_state_437_1;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 7:
						if (num2 == (uint)(58))
						{
							num = 11;
							continue;
						}
						goto IL_015a;
					case 13:
						((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_storyConditionList_codec));
						break;
					case 4:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 14;
							continue;
						}
						goto IL_015a;
					case 14:
						((Cfg.Story.SingleOptionData)(this)).Probability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)(42))
						{
							goto IL_015a;
						}
						num = 13;
						continue;
					case 10:
						num = ((num2 <= (uint)(42)) ? 16 : 8);
						continue;
					case 6:
						num = ((num2 != (uint)8) ? 12 : 5);
						continue;
					case 16:
						num = ((num2 == (uint)32) ? 9 : 15);
						continue;
					case 9:
						((Cfg.Story.SingleOptionData)(this)).IsAlwaysTrigger = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 17:
						((Cfg.Story.SingleOptionData)(this)).StoryVarID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 > (uint)(24)) ? 10 : 6);
						continue;
					case 8:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 7 : 17);
						continue;
					case 5:
						((Cfg.Story.SingleOptionData)(this)).OptionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Story.SingleOptionData)(this)).Content = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						num = ((num2 == (uint)18) ? 0 : 4);
						continue;
					case 11:
						{
							((Cfg.Story.SingleOptionData)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_015a:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
