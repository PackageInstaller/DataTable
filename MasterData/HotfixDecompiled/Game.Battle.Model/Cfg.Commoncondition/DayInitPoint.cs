namespace Cfg.Commoncondition
{
	public sealed class DayInitPoint : IMessage<DayInitPoint>, IMessage, IEquatable<DayInitPoint>, IDeepCloneable<DayInitPoint>, IBufferMessage
	{
		private static readonly MessageParser<DayInitPoint> _parser = new MessageParser<DayInitPoint>(() => new DayInitPoint());

		private UnknownFieldSet _unknownFields;

		public const int CompareTypeFieldNumber = 1;

		private int compareType_;

		public const int CountFieldNumber = 2;

		private int count_;

		public const int DayFieldNumber = 3;

		private int day_;

		public const int CountTypeFieldNumber = 4;

		private int countType_;

		[DebuggerNonUserCode]
		public static MessageParser<DayInitPoint> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[52];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.DayInitPoint.Descriptor;

		[DebuggerNonUserCode]
		public int CompareType
		{
			get
			{
				return compareType_;
			}
			set
			{
				compareType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Day
		{
			get
			{
				return day_;
			}
			set
			{
				day_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CountType
		{
			get
			{
				return countType_;
			}
			set
			{
				countType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DayInitPoint()
		{
		}

		[DebuggerNonUserCode]
		public DayInitPoint(DayInitPoint other)
			: this()
		{
			compareType_ = other.compareType_;
			count_ = other.count_;
			day_ = other.day_;
			countType_ = other.countType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DayInitPoint Clone()
		{
			return new DayInitPoint(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.DayInitPoint)(this)).Equals((Cfg.Commoncondition.DayInitPoint)(other as DayInitPoint));
		}

		[DebuggerNonUserCode]
		public bool Equals(DayInitPoint other)
		{
			int num = ((other != null) ? 11 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Commoncondition.DayInitPoint)(this)).Day != ((Cfg.Commoncondition.DayInitPoint)(other)).Day) ? 1 : 9);
					break;
				case 9:
					num = ((((Cfg.Commoncondition.DayInitPoint)(this)).CountType == ((Cfg.Commoncondition.DayInitPoint)(other)).CountType) ? 0 : 10);
					break;
				case 6:
					num = ((((Cfg.Commoncondition.DayInitPoint)(this)).CompareType == ((Cfg.Commoncondition.DayInitPoint)(other)).CompareType) ? 4 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				case 11:
					num = ((other == this) ? 8 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.DayInitPoint)(this)).Count == ((Cfg.Commoncondition.DayInitPoint)(other)).Count) ? 2 : 3);
					break;
				case 0:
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
				case 4:
					num2 ^= ((Cfg.Commoncondition.DayInitPoint)(this)).Day.GetHashCode();
					goto IL_00ff;
				case 7:
					if (((Cfg.Commoncondition.DayInitPoint)(this)).CountType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0054;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 ^= ((Cfg.Commoncondition.DayInitPoint)(this)).CountType.GetHashCode();
					goto IL_0054;
				case 2:
					if (((Cfg.Commoncondition.DayInitPoint)(this)).Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c6;
				case 5:
					num2 ^= ((Cfg.Commoncondition.DayInitPoint)(this)).CompareType.GetHashCode();
					goto IL_0122;
				case 3:
					num2 ^= ((Cfg.Commoncondition.DayInitPoint)(this)).Count.GetHashCode();
					goto IL_00c6;
				case 9:
					if (((Cfg.Commoncondition.DayInitPoint)(this)).Day != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ff;
				case 0:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoncondition.DayInitPoint)(this)).CompareType != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0122;
					}
					IL_00ff:
					num = 7;
					continue;
					IL_0054:
					num = 0;
					continue;
					IL_0122:
					num = 2;
					continue;
					IL_00c6:
					num = 9;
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
						goto __obf_state_1269_default;
			__obf_state_1269_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1269_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DayInitPoint)(this)).CompareType));
				goto IL_014a;
			__obf_state_1269_9:
				if (_unknownFields != null)
				{
					goto __obf_state_1269_7;
				}
				return;
			__obf_state_1269_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DayInitPoint)(this)).CountType));
				goto IL_005f;
			__obf_state_1269_default:
				if (((Cfg.Commoncondition.DayInitPoint)(this)).CompareType != 0)
				{
					goto __obf_state_1269_4;
				}
				goto IL_014a;
			__obf_state_1269_8:
				if (((Cfg.Commoncondition.DayInitPoint)(this)).CountType != 0)
				{
					goto __obf_state_1269_0;
				}
				goto IL_005f;
			__obf_state_1269_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DayInitPoint)(this)).Count));
				goto IL_0092;
			__obf_state_1269_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DayInitPoint)(this)).Day));
				goto IL_0114;
			__obf_state_1269_6:
				if (((Cfg.Commoncondition.DayInitPoint)(this)).Count != 0)
				{
					goto __obf_state_1269_3;
				}
				goto IL_0092;
			__obf_state_1269_2:
				{
					if (((Cfg.Commoncondition.DayInitPoint)(this)).Day != 0)
					{
						goto __obf_state_1269_5;
					}
					goto IL_0114;
				}
			IL_0114:
				goto __obf_state_1269_8;
			IL_0092:
				goto __obf_state_1269_2;
			IL_014a:
				goto __obf_state_1269_6;
			IL_005f:
				goto __obf_state_1269_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DayInitPoint)(this)).CountType))));
					goto IL_01bc;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.DayInitPoint)(this)).CompareType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 4:
					if (((Cfg.Commoncondition.DayInitPoint)(this)).CountType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01bc;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DayInitPoint)(this)).Day));
					goto IL_00ee;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DayInitPoint)(this)).CompareType))));
					goto IL_0036;
				case 8:
					if (((Cfg.Commoncondition.DayInitPoint)(this)).Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0170;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DayInitPoint)(this)).Count))));
					goto IL_0170;
				case 3:
					{
						if (((Cfg.Commoncondition.DayInitPoint)(this)).Day != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00ee;
					}
					IL_0170:
					num = 3;
					continue;
					IL_00ee:
					num = 4;
					continue;
					IL_01bc:
					num = 9;
					continue;
					IL_0036:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DayInitPoint other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1270_default;
			__obf_state_1270_6:
				if (((Cfg.Commoncondition.DayInitPoint)(other)).Day != 0)
				{
					goto __obf_state_1270_5;
				}
				goto IL_0119;
			__obf_state_1270_default:
				if (((Cfg.Commoncondition.DayInitPoint)(other)).CompareType != 0)
				{
					goto __obf_state_1270_7;
				}
				goto IL_0072;
			__obf_state_1270_7:
				((Cfg.Commoncondition.DayInitPoint)(this)).CompareType = (((Cfg.Commoncondition.DayInitPoint)(other)).CompareType);
				goto IL_0072;
			__obf_state_1270_4:
				if (((Cfg.Commoncondition.DayInitPoint)(other)).CountType != 0)
				{
					goto __obf_state_1270_8;
				}
				goto IL_0034;
			__obf_state_1270_0:
				if (((Cfg.Commoncondition.DayInitPoint)(other)).Count != 0)
				{
					goto __obf_state_1270_1;
				}
				goto IL_0054;
			__obf_state_1270_1:
				((Cfg.Commoncondition.DayInitPoint)(this)).Count = (((Cfg.Commoncondition.DayInitPoint)(other)).Count);
				goto IL_0054;
			__obf_state_1270_8:
				((Cfg.Commoncondition.DayInitPoint)(this)).CountType = (((Cfg.Commoncondition.DayInitPoint)(other)).CountType);
				goto IL_0034;
			__obf_state_1270_5:
				((Cfg.Commoncondition.DayInitPoint)(this)).Day = (((Cfg.Commoncondition.DayInitPoint)(other)).Day);
				goto IL_0119;
			__obf_state_1270_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0072:
				goto __obf_state_1270_0;
			IL_0054:
				goto __obf_state_1270_6;
			IL_0034:
				goto __obf_state_1270_2;
			IL_0119:
				goto __obf_state_1270_4;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 != (uint)8) ? 10 : 4);
						continue;
					case 3:
						((Cfg.Commoncondition.DayInitPoint)(this)).CountType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)(24)) ? 6 : 8);
						continue;
					case 9:
						((Cfg.Commoncondition.DayInitPoint)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Commoncondition.DayInitPoint)(this)).CompareType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_00ec;
						}
						num = 3;
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 10:
						if (num2 == (uint)16)
						{
							num = 9;
							continue;
						}
						goto IL_00ec;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)16) ? 1 : 0);
						continue;
					case 8:
						{
							((Cfg.Commoncondition.DayInitPoint)(this)).Day = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00ec:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
