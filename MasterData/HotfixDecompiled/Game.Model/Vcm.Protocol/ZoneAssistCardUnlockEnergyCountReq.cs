namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardUnlockEnergyCountReq : IMessage<ZoneAssistCardUnlockEnergyCountReq>, IMessage, IEquatable<ZoneAssistCardUnlockEnergyCountReq>, IDeepCloneable<ZoneAssistCardUnlockEnergyCountReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardUnlockEnergyCountReq> _parser = new MessageParser<ZoneAssistCardUnlockEnergyCountReq>(() => new ZoneAssistCardUnlockEnergyCountReq());

		private UnknownFieldSet _unknownFields;

		public const int TargetEnergyCountFieldNumber = 1;

		private int targetEnergyCount_;

		public const int ReqTypeFieldNumber = 2;

		private int reqType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardUnlockEnergyCountReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardUnlockEnergyCountReq.Descriptor;

		[DebuggerNonUserCode]
		public int TargetEnergyCount
		{
			get
			{
				return targetEnergyCount_;
			}
			set
			{
				targetEnergyCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ReqType
		{
			get
			{
				return reqType_;
			}
			set
			{
				reqType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlockEnergyCountReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlockEnergyCountReq(ZoneAssistCardUnlockEnergyCountReq other)
			: this()
		{
			targetEnergyCount_ = other.targetEnergyCount_;
			reqType_ = other.reqType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlockEnergyCountReq Clone()
		{
			return new ZoneAssistCardUnlockEnergyCountReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardUnlockEnergyCountReq)(this)).Equals((ZoneAssistCardUnlockEnergyCountReq)(other as ZoneAssistCardUnlockEnergyCountReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardUnlockEnergyCountReq other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType != ((ZoneAssistCardUnlockEnergyCountReq)(other)).ReqType) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 6 : 7);
					break;
				case 6:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount == ((ZoneAssistCardUnlockEnergyCountReq)(other)).TargetEnergyCount) ? 2 : 0);
					break;
				case 3:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007d;
				default:
					num2 = 1;
					if (((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b6;
				case 2:
					num2 ^= ((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType.GetHashCode();
					goto IL_007d;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount.GetHashCode();
						goto IL_00b6;
					}
					IL_007d:
					num = 1;
					continue;
					IL_00b6:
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
						goto __obf_state_473_default;
			__obf_state_473_3:
				if (((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType != 0)
				{
					goto __obf_state_473_5;
				}
				goto IL_00c0;
			__obf_state_473_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_473_default:
				if (((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount != 0)
				{
					goto __obf_state_473_0;
				}
				goto IL_0056;
			__obf_state_473_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType));
				goto IL_00c0;
			__obf_state_473_2:
				if (_unknownFields != null)
				{
					goto __obf_state_473_4;
				}
				return;
			__obf_state_473_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount));
					goto IL_0056;
				}
			IL_00c0:
				goto __obf_state_473_2;
			IL_0056:
				goto __obf_state_473_3;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount));
					goto IL_006c;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_006c;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0098;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType));
						goto IL_0098;
					}
					IL_0098:
					num = 2;
					continue;
					IL_006c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardUnlockEnergyCountReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_474_default;
			__obf_state_474_3:
				((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType = (((ZoneAssistCardUnlockEnergyCountReq)(other)).ReqType);
				goto IL_0061;
			__obf_state_474_0:
				((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount = (((ZoneAssistCardUnlockEnergyCountReq)(other)).TargetEnergyCount);
				goto IL_0059;
			__obf_state_474_2:
				if (((ZoneAssistCardUnlockEnergyCountReq)(other)).ReqType != 0)
				{
					goto __obf_state_474_3;
				}
				goto IL_0061;
			__obf_state_474_default:
				if (((ZoneAssistCardUnlockEnergyCountReq)(other)).TargetEnergyCount != 0)
				{
					goto __obf_state_474_0;
				}
				goto IL_0059;
			__obf_state_474_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0061:
				goto __obf_state_474_4;
			IL_0059:
				goto __obf_state_474_2;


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
					case 1:
						((ZoneAssistCardUnlockEnergyCountReq)(this)).ReqType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 1);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((ZoneAssistCardUnlockEnergyCountReq)(this)).TargetEnergyCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
