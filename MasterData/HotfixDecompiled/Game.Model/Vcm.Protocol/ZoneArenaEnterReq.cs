namespace Vcm.Protocol
{
	public sealed class ZoneArenaEnterReq : IMessage<ZoneArenaEnterReq>, IMessage, IEquatable<ZoneArenaEnterReq>, IDeepCloneable<ZoneArenaEnterReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaEnterReq> _parser = new MessageParser<ZoneArenaEnterReq>(() => new ZoneArenaEnterReq());

		private UnknownFieldSet _unknownFields;

		public const int IsNoRewardFieldNumber = 1;

		private bool isNoReward_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaEnterReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaEnterReq.Descriptor;

		[DebuggerNonUserCode]
		public bool IsNoReward
		{
			get
			{
				return isNoReward_;
			}
			set
			{
				isNoReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaEnterReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaEnterReq(ZoneArenaEnterReq other)
			: this()
		{
			isNoReward_ = other.isNoReward_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaEnterReq Clone()
		{
			return new ZoneArenaEnterReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaEnterReq)(this)).Equals((ZoneArenaEnterReq)(other as ZoneArenaEnterReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaEnterReq other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneArenaEnterReq)(this)).IsNoReward == ((ZoneArenaEnterReq)(other)).IsNoReward) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((ZoneArenaEnterReq)(this)).IsNoReward.GetHashCode();
					goto IL_0060;
				default:
					{
						num2 = 1;
						if (((ZoneArenaEnterReq)(this)).IsNoReward)
						{
							num = 3;
							continue;
						}
						goto IL_0060;
					}
					IL_0060:
					num = 1;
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
						goto __obf_state_417_default;
			__obf_state_417_2:
				if (_unknownFields != null)
				{
					goto __obf_state_417_1;
				}
				return;
			__obf_state_417_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneArenaEnterReq)(this)).IsNoReward ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0058;
			__obf_state_417_default:
				if (((ZoneArenaEnterReq)(this)).IsNoReward)
				{
					goto __obf_state_417_3;
				}
				goto IL_0058;
			__obf_state_417_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0058:
				goto __obf_state_417_2;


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
				case 3:
					num2 += 2;
					goto IL_007a;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((ZoneArenaEnterReq)(this)).IsNoReward)
						{
							num = 3;
							continue;
						}
						goto IL_007a;
					}
					IL_007a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaEnterReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_418_default;
			__obf_state_418_default:
				if (((ZoneArenaEnterReq)(other)).IsNoReward)
				{
					goto __obf_state_418_2;
				}
				goto IL_0058;
			__obf_state_418_2:
				((ZoneArenaEnterReq)(this)).IsNoReward = ((((ZoneArenaEnterReq)(other)).IsNoReward ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0058;
			__obf_state_418_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_418_0;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 1:
						((ZoneArenaEnterReq)(this)).IsNoReward = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
