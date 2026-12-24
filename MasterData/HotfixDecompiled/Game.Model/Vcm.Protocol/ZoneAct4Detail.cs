namespace Vcm.Protocol
{
	public sealed class ZoneAct4Detail : IMessage<ZoneAct4Detail>, IMessage, IEquatable<ZoneAct4Detail>, IDeepCloneable<ZoneAct4Detail>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct4Detail> _parser = new MessageParser<ZoneAct4Detail>(() => new ZoneAct4Detail());

		private UnknownFieldSet _unknownFields;

		public const int CurDayFieldNumber = 1;

		private int curDay_;

		public const int RedPointFlagFieldNumber = 2;

		private int redPointFlag_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct4Detail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct4Detail.Descriptor;

		[DebuggerNonUserCode]
		public int CurDay
		{
			get
			{
				return curDay_;
			}
			set
			{
				curDay_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RedPointFlag
		{
			get
			{
				return redPointFlag_;
			}
			set
			{
				redPointFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct4Detail()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct4Detail(ZoneAct4Detail other)
			: this()
		{
			curDay_ = other.curDay_;
			redPointFlag_ = other.redPointFlag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct4Detail Clone()
		{
			return new ZoneAct4Detail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct4Detail)(this)).Equals((ZoneAct4Detail)(other as ZoneAct4Detail));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct4Detail other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((ZoneAct4Detail)(this)).RedPointFlag == ((ZoneAct4Detail)(other)).RedPointFlag) ? 1 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneAct4Detail)(this)).CurDay == ((ZoneAct4Detail)(other)).CurDay) ? 0 : 3);
					break;
				case 5:
					num = ((other != this) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneAct4Detail)(this)).CurDay != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d3;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneAct4Detail)(this)).CurDay.GetHashCode()));
					goto IL_00d3;
				case 4:
					num2 ^= ((ZoneAct4Detail)(this)).RedPointFlag.GetHashCode();
					goto IL_00e9;
				case 1:
					{
						if (((ZoneAct4Detail)(this)).RedPointFlag != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00e9;
					}
					IL_00d3:
					num = 1;
					continue;
					IL_00e9:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct4Detail)(this)).CurDay));
					goto IL_004e;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				default:
					if (((ZoneAct4Detail)(this)).CurDay != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct4Detail)(this)).RedPointFlag));
					break;
				case 1:
					if (((ZoneAct4Detail)(this)).RedPointFlag != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_004e:
					num = 1;
					continue;
				}
				num = 0;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAct4Detail)(this)).CurDay))))));
					goto IL_0125;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct4Detail)(this)).RedPointFlag));
					goto IL_00cb;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAct4Detail)(this)).CurDay != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0125;
				case 5:
					{
						if (((ZoneAct4Detail)(this)).RedPointFlag != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00cb;
					}
					IL_00cb:
					num = 4;
					continue;
					IL_0125:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct4Detail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_389_default;
			__obf_state_389_default:
				if (((ZoneAct4Detail)(other)).CurDay != 0)
				{
					goto __obf_state_389_1;
				}
				goto IL_0092;
			__obf_state_389_2:
				((ZoneAct4Detail)(this)).RedPointFlag = (((ZoneAct4Detail)(other)).RedPointFlag);
				goto IL_007f;
			__obf_state_389_0:
				if (((ZoneAct4Detail)(other)).RedPointFlag != 0)
				{
					goto __obf_state_389_2;
				}
				goto IL_007f;
			__obf_state_389_1:
				((ZoneAct4Detail)(this)).CurDay = (((ZoneAct4Detail)(other)).CurDay);
				goto IL_0092;
			__obf_state_389_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0092:
				goto __obf_state_389_0;
			IL_007f:
				goto __obf_state_389_3;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						((ZoneAct4Detail)(this)).CurDay = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					case 2:
						((ZoneAct4Detail)(this)).RedPointFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
