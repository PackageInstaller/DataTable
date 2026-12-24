namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardEffectState : IMessage<ZoneMemoryCardEffectState>, IMessage, IEquatable<ZoneMemoryCardEffectState>, IDeepCloneable<ZoneMemoryCardEffectState>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardEffectState> _parser = new MessageParser<ZoneMemoryCardEffectState>(() => new ZoneMemoryCardEffectState());

		private UnknownFieldSet _unknownFields;

		public const int EffectListFieldNumber = 1;

		private static readonly FieldCodec<IntKV> _repeated_effectList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> effectList_ = new RepeatedField<IntKV>();

		public const int IndexFieldNumber = 11;

		private int index_;

		public const int GradeFieldNumber = 12;

		private int grade_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardEffectState> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[121];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardEffectState.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> EffectList => effectList_;

		[DebuggerNonUserCode]
		public int Index
		{
			get
			{
				return index_;
			}
			set
			{
				index_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Grade
		{
			get
			{
				return grade_;
			}
			set
			{
				grade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardEffectState()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardEffectState(ZoneMemoryCardEffectState other)
			: this()
		{
			effectList_ = ((RepeatedField<IntKV>)(other.effectList_)).Clone();
			index_ = other.index_;
			grade_ = other.grade_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardEffectState Clone()
		{
			return new ZoneMemoryCardEffectState(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardEffectState)(this)).Equals((ZoneMemoryCardEffectState)(other as ZoneMemoryCardEffectState));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardEffectState other)
		{
			int num = ((other != null) ? 1 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 0 : 8);
					break;
				case 0:
					num = ((!((RepeatedField<IntKV>)(effectList_)).Equals((RepeatedField<IntKV>)(other.effectList_))) ? 5 : 9);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneMemoryCardEffectState)(this)).Grade != ((ZoneMemoryCardEffectState)(other)).Grade) ? 4 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 9:
					num = ((((ZoneMemoryCardEffectState)(this)).Index != ((ZoneMemoryCardEffectState)(other)).Index) ? 6 : 2);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneMemoryCardEffectState)(this)).Index.GetHashCode();
					goto IL_008c;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (((ZoneMemoryCardEffectState)(this)).Grade != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardEffectState)(this)).Grade.GetHashCode()));
					goto IL_0039;
				default:
					{
						num2 = 1;
						num2 = ExprUtility.Xor((num2), (effectList_.GetHashCode()));
						if (((ZoneMemoryCardEffectState)(this)).Index != 0)
						{
							num = 3;
							continue;
						}
						goto IL_008c;
					}
					IL_008c:
					num = 2;
					continue;
					IL_0039:
					num = 5;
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
						goto __obf_state_241_default;
			__obf_state_241_2:
				if (((ZoneMemoryCardEffectState)(this)).Grade != 0)
				{
					goto __obf_state_241_1;
				}
				goto IL_0026;
			__obf_state_241_5:
				if (_unknownFields != null)
				{
					goto __obf_state_241_4;
				}
				return;
			__obf_state_241_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardEffectState)(this)).Index));
				goto IL_003d;
			__obf_state_241_default:
				((RepeatedField<IntKV>)(effectList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_effectList_codec));
				if (((ZoneMemoryCardEffectState)(this)).Index != 0)
				{
					goto __obf_state_241_3;
				}
				goto IL_003d;
			__obf_state_241_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardEffectState)(this)).Grade));
				goto IL_0026;
			__obf_state_241_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003d:
				goto __obf_state_241_2;
			IL_0026:
				goto __obf_state_241_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardEffectState)(this)).Grade))));
					goto IL_003e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<IntKV>)(effectList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_effectList_codec));
					if (((ZoneMemoryCardEffectState)(this)).Index != 0)
					{
						num = 3;
						continue;
					}
					goto IL_011b;
				case 5:
					if (((ZoneMemoryCardEffectState)(this)).Grade != 0)
					{
						num = 1;
						continue;
					}
					goto IL_003e;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardEffectState)(this)).Index))));
					goto IL_011b;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_003e:
					num = 2;
					continue;
					IL_011b:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardEffectState other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_242_default;
			__obf_state_242_3:
				((ZoneMemoryCardEffectState)(this)).Grade = (((ZoneMemoryCardEffectState)(other)).Grade);
				goto IL_006a;
			__obf_state_242_default:
				((RepeatedField<IntKV>)(effectList_)).Add((IEnumerable<IntKV>)(other.effectList_));
				if (((ZoneMemoryCardEffectState)(other)).Index != 0)
				{
					goto __obf_state_242_0;
				}
				goto IL_0097;
			__obf_state_242_0:
				((ZoneMemoryCardEffectState)(this)).Index = (((ZoneMemoryCardEffectState)(other)).Index);
				goto IL_0097;
			__obf_state_242_1:
				if (((ZoneMemoryCardEffectState)(other)).Grade != 0)
				{
					goto __obf_state_242_3;
				}
				goto IL_006a;
			__obf_state_242_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006a:
				goto __obf_state_242_4;
			IL_0097:
				goto __obf_state_242_1;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						((ZoneMemoryCardEffectState)(this)).Grade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RepeatedField<IntKV>)(effectList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_effectList_codec));
						break;
					case 1:
						((ZoneMemoryCardEffectState)(this)).Index = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Xor((537900291), (537900387))) ? 3 : 0);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 6);
						continue;
					case 6:
						num = ((num2 == (uint)(88)) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
