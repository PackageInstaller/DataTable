namespace Vcm.Protocol
{
	public sealed class ZoneFightPveFightInfoReq : IMessage<ZoneFightPveFightInfoReq>, IMessage, IEquatable<ZoneFightPveFightInfoReq>, IDeepCloneable<ZoneFightPveFightInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPveFightInfoReq> _parser = new MessageParser<ZoneFightPveFightInfoReq>(() => new ZoneFightPveFightInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int IsRestartFieldNumber = 1;

		private bool isRestart_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveFightInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveFightInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public bool IsRestart
		{
			get
			{
				return isRestart_;
			}
			set
			{
				isRestart_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightInfoReq(ZoneFightPveFightInfoReq other)
			: this()
		{
			isRestart_ = other.isRestart_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightInfoReq Clone()
		{
			return new ZoneFightPveFightInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveFightInfoReq)(this)).Equals((ZoneFightPveFightInfoReq)(other as ZoneFightPveFightInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveFightInfoReq other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 4 : 1);
					break;
				case 4:
					num = ((((ZoneFightPveFightInfoReq)(this)).IsRestart != ((ZoneFightPveFightInfoReq)(other)).IsRestart) ? 5 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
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
				case 3:
					num2 ^= ((ZoneFightPveFightInfoReq)(this)).IsRestart.GetHashCode();
					goto IL_0083;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneFightPveFightInfoReq)(this)).IsRestart)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0083:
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
						goto __obf_state_1045_default;
			__obf_state_1045_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneFightPveFightInfoReq)(this)).IsRestart ? ((byte)1) : ((byte)0))) != 0);
				goto IL_008a;
			__obf_state_1045_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1045_2;
				}
				return;
			__obf_state_1045_default:
				if (((ZoneFightPveFightInfoReq)(this)).IsRestart)
				{
					goto __obf_state_1045_3;
				}
				goto IL_008a;
			__obf_state_1045_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008a:
				goto __obf_state_1045_1;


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
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += 2;
					goto IL_0073;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneFightPveFightInfoReq)(this)).IsRestart)
						{
							num = 3;
							continue;
						}
						goto IL_0073;
					}
					IL_0073:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveFightInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1046_default;
			__obf_state_1046_default:
				if (((ZoneFightPveFightInfoReq)(other)).IsRestart)
				{
					goto __obf_state_1046_0;
				}
				goto IL_0033;
			__obf_state_1046_0:
				((ZoneFightPveFightInfoReq)(this)).IsRestart = ((((ZoneFightPveFightInfoReq)(other)).IsRestart ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0033;
			__obf_state_1046_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_1046_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneFightPveFightInfoReq)(this)).IsRestart = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
