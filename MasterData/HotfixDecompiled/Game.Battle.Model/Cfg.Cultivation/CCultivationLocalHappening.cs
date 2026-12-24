namespace Cfg.Cultivation
{
	public sealed class CCultivationLocalHappening : IMessage<CCultivationLocalHappening>, IMessage, IEquatable<CCultivationLocalHappening>, IDeepCloneable<CCultivationLocalHappening>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationLocalHappening> _parser = new MessageParser<CCultivationLocalHappening>(() => new CCultivationLocalHappening());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ScheduleIdListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_scheduleIdList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> scheduleIdList_ = new RepeatedField<int>();

		public const int FirstLogicIDFieldNumber = 3;

		private int firstLogicID_;

		public const int SecondLogicIDFieldNumber = 4;

		private int secondLogicID_;

		public const int SecondLogicStageFieldNumber = 5;

		private EScheduleStageType secondLogicStage_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationLocalHappening> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationLocalHappening.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ScheduleIdList => scheduleIdList_;

		[DebuggerNonUserCode]
		public int FirstLogicID
		{
			get
			{
				return firstLogicID_;
			}
			set
			{
				firstLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SecondLogicID
		{
			get
			{
				return secondLogicID_;
			}
			set
			{
				secondLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EScheduleStageType SecondLogicStage
		{
			get
			{
				return secondLogicStage_;
			}
			set
			{
				secondLogicStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationLocalHappening()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationLocalHappening(CCultivationLocalHappening other)
			: this()
		{
			scriptID_ = other.scriptID_;
			scheduleIdList_ = ((RepeatedField<int>)(other.scheduleIdList_)).Clone();
			firstLogicID_ = other.firstLogicID_;
			secondLogicID_ = other.secondLogicID_;
			secondLogicStage_ = other.secondLogicStage_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationLocalHappening Clone()
		{
			return new CCultivationLocalHappening(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationLocalHappening)(this)).Equals((CCultivationLocalHappening)(other as CCultivationLocalHappening));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationLocalHappening other)
		{
			int num = ((other != null) ? 13 : 1);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!((RepeatedField<int>)(scheduleIdList_)).Equals((RepeatedField<int>)(other.scheduleIdList_))) ? 8 : 12);
					break;
				case 13:
					num = ((other == this) ? 9 : 5);
					break;
				case 10:
					num = ((((CCultivationLocalHappening)(this)).SecondLogicID != ((CCultivationLocalHappening)(other)).SecondLogicID) ? 3 : 7);
					break;
				case 7:
					num = ((((CCultivationLocalHappening)(this)).SecondLogicStage == ((CCultivationLocalHappening)(other)).SecondLogicStage) ? 11 : 2);
					break;
				case 9:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 12:
					num = ((((CCultivationLocalHappening)(this)).FirstLogicID != ((CCultivationLocalHappening)(other)).FirstLogicID) ? 6 : 10);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((CCultivationLocalHappening)(this)).ScriptID == ((CCultivationLocalHappening)(other)).ScriptID) ? 4 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 11:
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
				case 9:
					if (((CCultivationLocalHappening)(this)).SecondLogicID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f4;
				case 2:
					num2 ^= ((CCultivationLocalHappening)(this)).FirstLogicID.GetHashCode();
					goto IL_0122;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					if (((CCultivationLocalHappening)(this)).SecondLogicStage != EScheduleStageType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_0063;
				default:
					num2 = 1;
					if (((CCultivationLocalHappening)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bc;
				case 5:
					num2 ^= ((CCultivationLocalHappening)(this)).ScriptID.GetHashCode();
					goto IL_00bc;
				case 8:
					num2 ^= scheduleIdList_.GetHashCode();
					if (((CCultivationLocalHappening)(this)).FirstLogicID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0122;
				case 3:
					num2 ^= ((CCultivationLocalHappening)(this)).SecondLogicID.GetHashCode();
					goto IL_00f4;
				case 4:
					{
						num2 ^= ((CCultivationLocalHappening)(this)).SecondLogicStage.GetHashCode();
						goto IL_0063;
					}
					IL_0122:
					num = 9;
					continue;
					IL_00bc:
					num = 8;
					continue;
					IL_0063:
					num = 6;
					continue;
					IL_00f4:
					num = 0;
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
						goto __obf_state_937_default;
			__obf_state_937_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLocalHappening)(this)).SecondLogicID));
				goto IL_0041;
			__obf_state_937_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_937_7:
				if (((CCultivationLocalHappening)(this)).SecondLogicID != 0)
				{
					goto __obf_state_937_8;
				}
				goto IL_0041;
			__obf_state_937_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationLocalHappening)(this)).SecondLogicStage));
				goto IL_0151;
			__obf_state_937_4:
				if (((CCultivationLocalHappening)(this)).SecondLogicStage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_937_3;
				}
				goto IL_0151;
			__obf_state_937_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLocalHappening)(this)).ScriptID));
				goto IL_00da;
			__obf_state_937_2:
				((RepeatedField<int>)(scheduleIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scheduleIdList_codec));
				if (((CCultivationLocalHappening)(this)).FirstLogicID != 0)
				{
					goto __obf_state_937_0;
				}
				goto IL_0172;
			__obf_state_937_6:
				if (_unknownFields != null)
				{
					goto __obf_state_937_1;
				}
				return;
			__obf_state_937_default:
				if (((CCultivationLocalHappening)(this)).ScriptID != 0)
				{
					goto __obf_state_937_5;
				}
				goto IL_00da;
			__obf_state_937_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLocalHappening)(this)).FirstLogicID));
					goto IL_0172;
				}
			IL_0041:
				goto __obf_state_937_4;
			IL_0172:
				goto __obf_state_937_7;
			IL_00da:
				goto __obf_state_937_2;
			IL_0151:
				goto __obf_state_937_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(scheduleIdList_)).CalculateSize((FieldCodec<int>)(_repeated_scheduleIdList_codec))));
					if (((CCultivationLocalHappening)(this)).FirstLogicID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f2;
				case 8:
					if (((CCultivationLocalHappening)(this)).SecondLogicID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012c;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationLocalHappening)(this)).ScriptID));
					goto IL_00dc;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CCultivationLocalHappening)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00dc;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationLocalHappening)(this)).SecondLogicStage))));
					goto IL_00ab;
				case 1:
					if (((CCultivationLocalHappening)(this)).SecondLogicStage != EScheduleStageType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_00ab;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationLocalHappening)(this)).SecondLogicID));
					goto IL_012c;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationLocalHappening)(this)).FirstLogicID))));
						goto IL_00f2;
					}
					IL_00ab:
					num = 6;
					continue;
					IL_00f2:
					num = 8;
					continue;
					IL_00dc:
					num = 0;
					continue;
					IL_012c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationLocalHappening other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_938_default;
			__obf_state_938_3:
				((CCultivationLocalHappening)(this)).ScriptID = (((CCultivationLocalHappening)(other)).ScriptID);
				goto IL_00c2;
			__obf_state_938_7:
				if (((CCultivationLocalHappening)(other)).SecondLogicID != 0)
				{
					goto __obf_state_938_4;
				}
				goto IL_00cd;
			__obf_state_938_4:
				((CCultivationLocalHappening)(this)).SecondLogicID = (((CCultivationLocalHappening)(other)).SecondLogicID);
				goto IL_00cd;
			__obf_state_938_default:
				if (((CCultivationLocalHappening)(other)).ScriptID != 0)
				{
					goto __obf_state_938_3;
				}
				goto IL_00c2;
			__obf_state_938_1:
				((CCultivationLocalHappening)(this)).FirstLogicID = (((CCultivationLocalHappening)(other)).FirstLogicID);
				goto IL_00d8;
			__obf_state_938_6:
				((RepeatedField<int>)(scheduleIdList_)).Add((IEnumerable<int>)(other.scheduleIdList_));
				if (((CCultivationLocalHappening)(other)).FirstLogicID != 0)
				{
					goto __obf_state_938_1;
				}
				goto IL_00d8;
			__obf_state_938_8:
				((CCultivationLocalHappening)(this)).SecondLogicStage = (Cfg.Cultivation.EScheduleStageType)((int)((CCultivationLocalHappening)(other)).SecondLogicStage);
				goto IL_0057;
			__obf_state_938_0:
				if (((CCultivationLocalHappening)(other)).SecondLogicStage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_938_8;
				}
				goto IL_0057;
			__obf_state_938_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c2:
				goto __obf_state_938_6;
			IL_0057:
				goto __obf_state_938_2;
			IL_00cd:
				goto __obf_state_938_0;
			IL_00d8:
				goto __obf_state_938_7;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)18) ? 3 : 0);
						continue;
					case 13:
						((CCultivationLocalHappening)(this)).FirstLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((RepeatedField<int>)(scheduleIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scheduleIdList_codec));
						break;
					case 5:
						if (num2 != (uint)(40))
						{
							goto IL_011d;
						}
						num = 1;
						continue;
					case 7:
						if (num2 != (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_007e;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((CCultivationLocalHappening)(this)).SecondLogicStage = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						((CCultivationLocalHappening)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)32) ? 5 : 11);
						continue;
					case 0:
						num = ((num2 == (uint)8) ? 9 : 7);
						continue;
					case 4:
						if (num2 == (uint)18)
						{
							goto IL_007e;
						}
						goto IL_011d;
					case 3:
						num = ((num2 == (uint)(24)) ? 13 : 6);
						continue;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 11:
						{
							((CCultivationLocalHappening)(this)).SecondLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_007e:
						num = 10;
						continue;
						IL_011d:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
