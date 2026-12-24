namespace Vcm.Protocol
{
	public sealed class ZoneAct4Input : IMessage<ZoneAct4Input>, IMessage, IEquatable<ZoneAct4Input>, IDeepCloneable<ZoneAct4Input>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct4Input> _parser = new MessageParser<ZoneAct4Input>(() => new ZoneAct4Input());

		private UnknownFieldSet _unknownFields;

		public const int DayFieldNumber = 1;

		private int day_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct4Input> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[35];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct4Input.Descriptor;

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
		public ZoneAct4Input()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct4Input(ZoneAct4Input other)
			: this()
		{
			day_ = other.day_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct4Input Clone()
		{
			return new ZoneAct4Input(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct4Input)(this)).Equals((ZoneAct4Input)(other as ZoneAct4Input));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct4Input other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneAct4Input)(this)).Day == ((ZoneAct4Input)(other)).Day) ? 0 : 4);
					break;
				case 5:
					num = ((other == this) ? 3 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneAct4Input)(this)).Day != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					{
						num2 ^= ((ZoneAct4Input)(this)).Day.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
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
						goto __obf_state_390_default;
			__obf_state_390_default:
				if (((ZoneAct4Input)(this)).Day != 0)
				{
					goto __obf_state_390_0;
				}
				goto IL_0037;
			__obf_state_390_2:
				if (_unknownFields != null)
				{
					goto __obf_state_390_1;
				}
				return;
			__obf_state_390_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_390_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct4Input)(this)).Day));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_390_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAct4Input)(this)).Day))));
					goto IL_005e;
				default:
					num2 = 0;
					if (((ZoneAct4Input)(this)).Day != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_005e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct4Input other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_391_default;
			__obf_state_391_default:
				if (((ZoneAct4Input)(other)).Day != 0)
				{
					goto __obf_state_391_2;
				}
				goto IL_002b;
			__obf_state_391_2:
				((ZoneAct4Input)(this)).Day = (((ZoneAct4Input)(other)).Day);
				goto IL_002b;
			__obf_state_391_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_391_1;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneAct4Input)(this)).Day = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
