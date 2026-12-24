namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterPressureByShowOrder : IMessage<ConditionCharacterPressureByShowOrder>, IMessage, IEquatable<ConditionCharacterPressureByShowOrder>, IDeepCloneable<ConditionCharacterPressureByShowOrder>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterPressureByShowOrder> _parser = new MessageParser<ConditionCharacterPressureByShowOrder>(() => new ConditionCharacterPressureByShowOrder());

		private UnknownFieldSet _unknownFields;

		public const int ShowOrderFieldNumber = 1;

		private int showOrder_;

		public const int MinValueFieldNumber = 2;

		private int minValue_;

		public const int MaxValueFieldNumber = 3;

		private int maxValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterPressureByShowOrder> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterPressureByShowOrder.Descriptor;

		[DebuggerNonUserCode]
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MinValue
		{
			get
			{
				return minValue_;
			}
			set
			{
				minValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxValue
		{
			get
			{
				return maxValue_;
			}
			set
			{
				maxValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByShowOrder()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByShowOrder(ConditionCharacterPressureByShowOrder other)
			: this()
		{
			showOrder_ = other.showOrder_;
			minValue_ = other.minValue_;
			maxValue_ = other.maxValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByShowOrder Clone()
		{
			return new ConditionCharacterPressureByShowOrder(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).Equals((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other as ConditionCharacterPressureByShowOrder));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterPressureByShowOrder other)
		{
			int num = ((other != null) ? 8 : 9);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue == ((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).MinValue) ? 2 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder != ((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).ShowOrder) ? 7 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((other != this) ? 5 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue != ((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).MaxValue) ? 6 : 1);
					break;
				case 1:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue.GetHashCode()));
					goto IL_0090;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder.GetHashCode()));
					goto IL_0085;
				case 7:
					if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0090;
				case 5:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue.GetHashCode();
					goto IL_00ef;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0085;
				case 4:
					if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ef;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0085:
					num = 7;
					continue;
					IL_00ef:
					num = 0;
					continue;
					IL_0090:
					num = 4;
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
						goto __obf_state_752_default;
			__obf_state_752_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue));
				goto IL_009f;
			__obf_state_752_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder));
				goto IL_0094;
			__obf_state_752_7:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue != 0)
				{
					goto __obf_state_752_2;
				}
				goto IL_009f;
			__obf_state_752_default:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder != 0)
				{
					goto __obf_state_752_6;
				}
				goto IL_0094;
			__obf_state_752_3:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue != 0)
				{
					goto __obf_state_752_0;
				}
				goto IL_00c8;
			__obf_state_752_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue));
				goto IL_00c8;
			__obf_state_752_5:
				if (_unknownFields != null)
				{
					goto __obf_state_752_4;
				}
				return;
			__obf_state_752_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0094:
				goto __obf_state_752_7;
			IL_00c8:
				goto __obf_state_752_5;
			IL_009f:
				goto __obf_state_752_3;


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
					if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0106;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d5;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue));
					goto IL_00bd;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue));
					goto IL_0106;
				case 4:
					if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00bd;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder));
						goto IL_00d5;
					}
					IL_00bd:
					num = 3;
					continue;
					IL_0106:
					num = 7;
					continue;
					IL_00d5:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterPressureByShowOrder other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_753_default;
			__obf_state_753_default:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).ShowOrder != 0)
				{
					goto __obf_state_753_6;
				}
				goto IL_002c;
			__obf_state_753_1:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).MaxValue != 0)
				{
					goto __obf_state_753_5;
				}
				goto IL_0034;
			__obf_state_753_5:
				((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue = (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).MaxValue);
				goto IL_0034;
			__obf_state_753_0:
				((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue = (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).MinValue);
				goto IL_00d1;
			__obf_state_753_6:
				((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder = (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).ShowOrder);
				goto IL_002c;
			__obf_state_753_3:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(other)).MinValue != 0)
				{
					goto __obf_state_753_0;
				}
				goto IL_00d1;
			__obf_state_753_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d1:
				goto __obf_state_753_1;
			IL_002c:
				goto __obf_state_753_3;
			IL_0034:
				goto __obf_state_753_4;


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
					case 6:
						num = ((num2 == (uint)16) ? 0 : 7);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 6);
						continue;
					case 3:
						((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MinValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 5 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
