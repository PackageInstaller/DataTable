namespace Cfg.Cultivation
{
	public sealed class NormalStroy : IMessage<NormalStroy>, IMessage, IEquatable<NormalStroy>, IDeepCloneable<NormalStroy>, IBufferMessage
	{
		private static readonly MessageParser<NormalStroy> _parser = new MessageParser<NormalStroy>(() => new NormalStroy());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int UnorderFieldNumber = 2;

		private bool unorder_;

		public const int ProbabilityFieldNumber = 3;

		private int probability_;

		public const int CntLimitFieldNumber = 4;

		private int cntLimit_;

		public const int ConditionListFieldNumber = 5;

		private static readonly FieldCodec<global::Cfg.Logiccondition.ConditionBase> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Logiccondition.ConditionBase>)(Cfg.Logiccondition.ConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Logiccondition.ConditionBase> conditionList_ = new RepeatedField<global::Cfg.Logiccondition.ConditionBase>();

		[DebuggerNonUserCode]
		public static MessageParser<NormalStroy> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => NormalStroy.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool Unorder
		{
			get
			{
				return unorder_;
			}
			set
			{
				unorder_ = value;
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
		public int CntLimit
		{
			get
			{
				return cntLimit_;
			}
			set
			{
				cntLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Logiccondition.ConditionBase> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public NormalStroy()
		{
		}

		[DebuggerNonUserCode]
		public NormalStroy(NormalStroy other)
			: this()
		{
			storyID_ = other.storyID_;
			unorder_ = other.unorder_;
			probability_ = other.probability_;
			cntLimit_ = other.cntLimit_;
			conditionList_ = ((RepeatedField<Cfg.Logiccondition.ConditionBase>)(other.conditionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public NormalStroy Clone()
		{
			return new NormalStroy(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((NormalStroy)(this)).Equals((NormalStroy)(other as NormalStroy));
		}

		[DebuggerNonUserCode]
		public bool Equals(NormalStroy other)
		{
			int num = ((other != null) ? 1 : 11);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 9:
					num = ((((NormalStroy)(this)).CntLimit == ((NormalStroy)(other)).CntLimit) ? 12 : 8);
					break;
				case 6:
					num = ((((NormalStroy)(this)).Unorder == ((NormalStroy)(other)).Unorder) ? 2 : 13);
					break;
				case 12:
					num = (((RepeatedField<Cfg.Logiccondition.ConditionBase>)(conditionList_)).Equals((RepeatedField<Cfg.Logiccondition.ConditionBase>)(other.conditionList_)) ? 4 : 7);
					break;
				case 3:
					num = ((((NormalStroy)(this)).StoryID != ((NormalStroy)(other)).StoryID) ? 0 : 6);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 13:
					return (byte)(0) != 0;
				case 2:
					num = ((((NormalStroy)(this)).Probability == ((NormalStroy)(other)).Probability) ? 9 : 10);
					break;
				case 10:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((NormalStroy)(this)).Probability.GetHashCode();
					goto IL_0069;
				case 8:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					if (((NormalStroy)(this)).Probability != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0069;
				case 0:
					num2 ^= ((NormalStroy)(this)).CntLimit.GetHashCode();
					goto IL_0039;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((NormalStroy)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008d;
				case 6:
					if (((NormalStroy)(this)).Unorder)
					{
						num = 2;
						continue;
					}
					goto IL_00c2;
				case 4:
					if (((NormalStroy)(this)).CntLimit != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 7:
					num2 ^= conditionList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 3:
					num2 ^= ((NormalStroy)(this)).StoryID.GetHashCode();
					goto IL_008d;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((NormalStroy)(this)).Unorder.GetHashCode()));
						goto IL_00c2;
					}
					IL_0069:
					num = 4;
					continue;
					IL_00c2:
					num = 9;
					continue;
					IL_008d:
					num = 6;
					continue;
					IL_0039:
					num = 7;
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
						goto __obf_state_1009_default;
			__obf_state_1009_0:
				if (((NormalStroy)(this)).Unorder)
				{
					goto __obf_state_1009_5;
				}
				goto IL_013e;
			__obf_state_1009_9:
				((RepeatedField<Cfg.Logiccondition.ConditionBase>)(conditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_conditionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1009_2;
				}
				return;
			__obf_state_1009_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NormalStroy)(this)).CntLimit));
				goto IL_009c;
			__obf_state_1009_3:
				if (((NormalStroy)(this)).CntLimit != 0)
				{
					goto __obf_state_1009_6;
				}
				goto IL_009c;
			__obf_state_1009_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NormalStroy)(this)).StoryID));
				goto IL_00b2;
			__obf_state_1009_7:
				if (((NormalStroy)(this)).Probability != 0)
				{
					goto __obf_state_1009_8;
				}
				goto IL_00a7;
			__obf_state_1009_default:
				if (((NormalStroy)(this)).StoryID != 0)
				{
					goto __obf_state_1009_4;
				}
				goto IL_00b2;
			__obf_state_1009_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1009_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NormalStroy)(this)).Probability));
				goto IL_00a7;
			__obf_state_1009_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((NormalStroy)(this)).Unorder ? ((byte)1) : ((byte)0))) != 0);
					goto IL_013e;
				}
			IL_013e:
				goto __obf_state_1009_7;
			IL_00a7:
				goto __obf_state_1009_3;
			IL_00b2:
				goto __obf_state_1009_0;
			IL_009c:
				goto __obf_state_1009_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					if (((NormalStroy)(this)).CntLimit != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b3;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((NormalStroy)(this)).Probability))));
					goto IL_00c9;
				case 4:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0145;
				case 8:
					if (((NormalStroy)(this)).Unorder)
					{
						num = 4;
						continue;
					}
					goto IL_0145;
				case 0:
					if (((NormalStroy)(this)).Probability != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c9;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((NormalStroy)(this)).CntLimit))));
					goto IL_00b3;
				case 9:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Logiccondition.ConditionBase>)(conditionList_)).CalculateSize((FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_conditionList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((NormalStroy)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00be;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((NormalStroy)(this)).StoryID));
						goto IL_00be;
					}
					IL_00c9:
					num = 6;
					continue;
					IL_00be:
					num = 8;
					continue;
					IL_00b3:
					num = 9;
					continue;
					IL_0145:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(NormalStroy other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1010_default;
			__obf_state_1010_8:
				if (((NormalStroy)(other)).CntLimit != 0)
				{
					goto __obf_state_1010_4;
				}
				goto IL_00eb;
			__obf_state_1010_4:
				((NormalStroy)(this)).CntLimit = (((NormalStroy)(other)).CntLimit);
				goto IL_00eb;
			__obf_state_1010_6:
				if (((NormalStroy)(other)).Probability != 0)
				{
					goto __obf_state_1010_0;
				}
				goto IL_00f6;
			__obf_state_1010_5:
				((NormalStroy)(this)).StoryID = (((NormalStroy)(other)).StoryID);
				goto IL_0080;
			__obf_state_1010_3:
				if (((NormalStroy)(other)).Unorder)
				{
					goto __obf_state_1010_7;
				}
				goto IL_0119;
			__obf_state_1010_default:
				if (((NormalStroy)(other)).StoryID != 0)
				{
					goto __obf_state_1010_5;
				}
				goto IL_0080;
			__obf_state_1010_0:
				((NormalStroy)(this)).Probability = (((NormalStroy)(other)).Probability);
				goto IL_00f6;
			__obf_state_1010_7:
				((NormalStroy)(this)).Unorder = ((((NormalStroy)(other)).Unorder ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0119;
			__obf_state_1010_1:
				{
					((RepeatedField<Cfg.Logiccondition.ConditionBase>)(conditionList_)).Add((IEnumerable<Cfg.Logiccondition.ConditionBase>)(other.conditionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0119:
				goto __obf_state_1010_6;
			IL_0080:
				goto __obf_state_1010_3;
			IL_00eb:
				goto __obf_state_1010_1;
			IL_00f6:
				goto __obf_state_1010_8;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 12:
						((RepeatedField<Cfg.Logiccondition.ConditionBase>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_conditionList_codec));
						break;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 3:
						((NormalStroy)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)(24)) ? 1 : 4);
						continue;
					case 8:
						((NormalStroy)(this)).Unorder = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_0171;
						}
						num = 8;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 5 : 7);
						continue;
					case 5:
						num = ((num2 == (uint)8) ? 3 : 6);
						continue;
					case 9:
						((NormalStroy)(this)).CntLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((NormalStroy)(this)).Probability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)32) ? 9 : 2);
						continue;
					case 2:
						{
							if (num2 == (uint)(42))
							{
								num = 12;
								continue;
							}
							goto IL_0171;
						}
						IL_0171:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
