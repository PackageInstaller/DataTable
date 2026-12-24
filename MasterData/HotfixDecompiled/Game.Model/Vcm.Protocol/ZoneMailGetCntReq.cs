namespace Vcm.Protocol
{
	public sealed class ZoneMailGetCntReq : IMessage<ZoneMailGetCntReq>, IMessage, IEquatable<ZoneMailGetCntReq>, IDeepCloneable<ZoneMailGetCntReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMailGetCntReq> _parser = new MessageParser<ZoneMailGetCntReq>(() => new ZoneMailGetCntReq());

		private UnknownFieldSet _unknownFields;

		public const int CheckRedPointFieldNumber = 1;

		private bool checkRedPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailGetCntReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailGetCntReq.Descriptor;

		[DebuggerNonUserCode]
		public bool CheckRedPoint
		{
			get
			{
				return checkRedPoint_;
			}
			set
			{
				checkRedPoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailGetCntReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailGetCntReq(ZoneMailGetCntReq other)
			: this()
		{
			checkRedPoint_ = other.checkRedPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMailGetCntReq Clone()
		{
			return new ZoneMailGetCntReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailGetCntReq)(this)).Equals((ZoneMailGetCntReq)(other as ZoneMailGetCntReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailGetCntReq other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 4 : 2);
					break;
				case 2:
					num = ((((ZoneMailGetCntReq)(this)).CheckRedPoint != ((ZoneMailGetCntReq)(other)).CheckRedPoint) ? 1 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				case 1:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneMailGetCntReq)(this)).CheckRedPoint.GetHashCode()));
					goto IL_0038;
				default:
					num2 = 1;
					if (((ZoneMailGetCntReq)(this)).CheckRedPoint)
					{
						num = 0;
						continue;
					}
					goto IL_0038;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0038:
					num = 2;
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
						goto __obf_state_969_default;
			__obf_state_969_default:
				if (((ZoneMailGetCntReq)(this)).CheckRedPoint)
				{
					goto __obf_state_969_0;
				}
				goto IL_0047;
			__obf_state_969_1:
				if (_unknownFields != null)
				{
					goto __obf_state_969_2;
				}
				return;
			__obf_state_969_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneMailGetCntReq)(this)).CheckRedPoint ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0047;
			__obf_state_969_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0047:
				goto __obf_state_969_1;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneMailGetCntReq)(this)).CheckRedPoint)
					{
						num = 2;
						continue;
					}
					goto IL_004a;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += 2;
						goto IL_004a;
					}
					IL_004a:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailGetCntReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_970_default;
			__obf_state_970_default:
				if (((ZoneMailGetCntReq)(other)).CheckRedPoint)
				{
					goto __obf_state_970_1;
				}
				goto IL_002b;
			__obf_state_970_1:
				((ZoneMailGetCntReq)(this)).CheckRedPoint = ((((ZoneMailGetCntReq)(other)).CheckRedPoint ? ((byte)1) : ((byte)0))) != 0;
				goto IL_002b;
			__obf_state_970_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_970_0;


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
						((ZoneMailGetCntReq)(this)).CheckRedPoint = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
