namespace Cfg.Memorycard
{
	public sealed class CMemoryCardEffectVauleAdd : IMessage<CMemoryCardEffectVauleAdd>, IMessage, IEquatable<CMemoryCardEffectVauleAdd>, IDeepCloneable<CMemoryCardEffectVauleAdd>, IBufferMessage
	{
		private static readonly MessageParser<CMemoryCardEffectVauleAdd> _parser = new MessageParser<CMemoryCardEffectVauleAdd>(() => new CMemoryCardEffectVauleAdd());

		private UnknownFieldSet _unknownFields;

		public const int UpdateStateFieldNumber = 1;

		private StateEffectType updateState_;

		public const int EffectValueAddListFieldNumber = 2;

		private static readonly FieldCodec<EffectValueAddItem> _repeated_effectValueAddList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<EffectValueAddItem>)(EffectValueAddItem.Parser));

		private readonly RepeatedField<EffectValueAddItem> effectValueAddList_ = new RepeatedField<EffectValueAddItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CMemoryCardEffectVauleAdd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CMemoryCardEffectVauleAdd.Descriptor;

		[DebuggerNonUserCode]
		public StateEffectType UpdateState
		{
			get
			{
				return updateState_;
			}
			set
			{
				updateState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<EffectValueAddItem> EffectValueAddList => effectValueAddList_;

		[DebuggerNonUserCode]
		public CMemoryCardEffectVauleAdd()
		{
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffectVauleAdd(CMemoryCardEffectVauleAdd other)
			: this()
		{
			updateState_ = other.updateState_;
			effectValueAddList_ = ((RepeatedField<EffectValueAddItem>)(other.effectValueAddList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffectVauleAdd Clone()
		{
			return new CMemoryCardEffectVauleAdd(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CMemoryCardEffectVauleAdd)(this)).Equals((CMemoryCardEffectVauleAdd)(other as CMemoryCardEffectVauleAdd));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMemoryCardEffectVauleAdd other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((!((RepeatedField<EffectValueAddItem>)(effectValueAddList_)).Equals((RepeatedField<EffectValueAddItem>)(other.effectValueAddList_))) ? 4 : 1);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((CMemoryCardEffectVauleAdd)(this)).UpdateState == ((CMemoryCardEffectVauleAdd)(other)).UpdateState) ? 7 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 2 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((CMemoryCardEffectVauleAdd)(this)).UpdateState != StateEffectType.None)
					{
						num = 0;
						continue;
					}
					goto IL_005a;
				case 0:
					num2 ^= ((CMemoryCardEffectVauleAdd)(this)).UpdateState.GetHashCode();
					goto IL_005a;
				case 3:
					{
						num2 ^= effectValueAddList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_005a:
					num = 3;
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
						goto __obf_state_710_default;
			__obf_state_710_default:
				if (((CMemoryCardEffectVauleAdd)(this)).UpdateState != StateEffectType.None)
				{
					goto __obf_state_710_0;
				}
				goto IL_0035;
			__obf_state_710_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CMemoryCardEffectVauleAdd)(this)).UpdateState));
				goto IL_0035;
			__obf_state_710_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_710_3:
				{
					((RepeatedField<EffectValueAddItem>)(effectValueAddList_)).WriteTo(ref output, (FieldCodec<EffectValueAddItem>)(_repeated_effectValueAddList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_710_1;
					}
					return;
				}
			IL_0035:
				goto __obf_state_710_3;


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
				case 3:
					num2 += ((RepeatedField<EffectValueAddItem>)(effectValueAddList_)).CalculateSize((FieldCodec<EffectValueAddItem>)(_repeated_effectValueAddList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CMemoryCardEffectVauleAdd)(this)).UpdateState))));
					goto IL_0046;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((CMemoryCardEffectVauleAdd)(this)).UpdateState != StateEffectType.None)
						{
							num = 2;
							continue;
						}
						goto IL_0046;
					}
					IL_0046:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMemoryCardEffectVauleAdd other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_711_default;
			__obf_state_711_0:
				((CMemoryCardEffectVauleAdd)(this)).UpdateState = (Cfg.Memorycard.StateEffectType)((int)((CMemoryCardEffectVauleAdd)(other)).UpdateState);
				goto IL_001c;
			__obf_state_711_default:
				if (((CMemoryCardEffectVauleAdd)(other)).UpdateState != StateEffectType.None)
				{
					goto __obf_state_711_0;
				}
				goto IL_001c;
			__obf_state_711_1:
				{
					((RepeatedField<EffectValueAddItem>)(effectValueAddList_)).Add((IEnumerable<EffectValueAddItem>)(other.effectValueAddList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_711_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						((CMemoryCardEffectVauleAdd)(this)).UpdateState = (Cfg.Memorycard.StateEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<EffectValueAddItem>)(effectValueAddList_)).AddEntriesFrom(ref input, (FieldCodec<EffectValueAddItem>)(_repeated_effectValueAddList_codec));
						break;
					case 0:
						num = ((num2 == (uint)18) ? 2 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
