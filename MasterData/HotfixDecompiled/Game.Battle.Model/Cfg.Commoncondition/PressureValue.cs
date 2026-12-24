namespace Cfg.Commoncondition
{
	public sealed class PressureValue : IMessage<PressureValue>, IMessage, IEquatable<PressureValue>, IDeepCloneable<PressureValue>, IBufferMessage
	{
		private static readonly MessageParser<PressureValue> _parser = new MessageParser<PressureValue>(() => new PressureValue());

		private UnknownFieldSet _unknownFields;

		public const int MinFieldNumber = 1;

		private int min_;

		public const int MaxFieldNumber = 2;

		private int max_;

		[DebuggerNonUserCode]
		public static MessageParser<PressureValue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((982239153), (-982239091))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.PressureValue.Descriptor;

		[DebuggerNonUserCode]
		public int Min
		{
			get
			{
				return min_;
			}
			set
			{
				min_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PressureValue()
		{
		}

		[DebuggerNonUserCode]
		public PressureValue(PressureValue other)
			: this()
		{
			min_ = other.min_;
			max_ = other.max_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PressureValue Clone()
		{
			return new PressureValue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.PressureValue)(this)).Equals((Cfg.Commoncondition.PressureValue)(other as PressureValue));
		}

		[DebuggerNonUserCode]
		public bool Equals(PressureValue other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Commoncondition.PressureValue)(this)).Max == ((Cfg.Commoncondition.PressureValue)(other)).Max) ? 3 : 1);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.PressureValue)(this)).Min == ((Cfg.Commoncondition.PressureValue)(other)).Min) ? 0 : 6);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((other != this) ? 2 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Commoncondition.PressureValue)(this)).Max.GetHashCode();
					goto IL_0082;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Commoncondition.PressureValue)(this)).Max != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0082;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.PressureValue)(this)).Min != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b3;
				case 0:
					{
						num2 ^= ((Cfg.Commoncondition.PressureValue)(this)).Min.GetHashCode();
						goto IL_00b3;
					}
					IL_00b3:
					num = 4;
					continue;
					IL_0082:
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
						goto __obf_state_1279_default;
			__obf_state_1279_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1279_4;
				}
				return;
			__obf_state_1279_default:
				if (((Cfg.Commoncondition.PressureValue)(this)).Min != 0)
				{
					goto __obf_state_1279_2;
				}
				goto IL_0052;
			__obf_state_1279_3:
				if (((Cfg.Commoncondition.PressureValue)(this)).Max != 0)
				{
					goto __obf_state_1279_5;
				}
				goto IL_0033;
			__obf_state_1279_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.PressureValue)(this)).Min));
				goto IL_0052;
			__obf_state_1279_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.PressureValue)(this)).Max));
				goto IL_0033;
			__obf_state_1279_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0052:
				goto __obf_state_1279_3;
			IL_0033:
				goto __obf_state_1279_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Commoncondition.PressureValue)(this)).Max != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009a;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.PressureValue)(this)).Max))));
					goto IL_009a;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.PressureValue)(this)).Min != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a5;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.PressureValue)(this)).Min));
					goto IL_00a5;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_009a:
					num = 2;
					continue;
					IL_00a5:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PressureValue other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1280_default;
			__obf_state_1280_3:
				((Cfg.Commoncondition.PressureValue)(this)).Min = (((Cfg.Commoncondition.PressureValue)(other)).Min);
				goto IL_004c;
			__obf_state_1280_default:
				if (((Cfg.Commoncondition.PressureValue)(other)).Min != 0)
				{
					goto __obf_state_1280_3;
				}
				goto IL_004c;
			__obf_state_1280_0:
				((Cfg.Commoncondition.PressureValue)(this)).Max = (((Cfg.Commoncondition.PressureValue)(other)).Max);
				goto IL_008c;
			__obf_state_1280_4:
				if (((Cfg.Commoncondition.PressureValue)(other)).Max != 0)
				{
					goto __obf_state_1280_0;
				}
				goto IL_008c;
			__obf_state_1280_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008c:
				goto __obf_state_1280_1;
			IL_004c:
				goto __obf_state_1280_4;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)16) ? 4 : 3);
						continue;
					case 4:
						((Cfg.Commoncondition.PressureValue)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 1:
						((Cfg.Commoncondition.PressureValue)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
