namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpHisotryDetailReq : IMessage<ZoneFightPvpHisotryDetailReq>, IMessage, IEquatable<ZoneFightPvpHisotryDetailReq>, IDeepCloneable<ZoneFightPvpHisotryDetailReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpHisotryDetailReq> _parser = new MessageParser<ZoneFightPvpHisotryDetailReq>(() => new ZoneFightPvpHisotryDetailReq());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private long id_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpHisotryDetailReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpHisotryDetailReq.Descriptor;

		[DebuggerNonUserCode]
		public long Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHisotryDetailReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHisotryDetailReq(ZoneFightPvpHisotryDetailReq other)
			: this()
		{
			id_ = other.id_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHisotryDetailReq Clone()
		{
			return new ZoneFightPvpHisotryDetailReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpHisotryDetailReq)(this)).Equals((ZoneFightPvpHisotryDetailReq)(other as ZoneFightPvpHisotryDetailReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpHisotryDetailReq other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((((ZoneFightPvpHisotryDetailReq)(this)).Id != ((ZoneFightPvpHisotryDetailReq)(other)).Id) ? 4 : 0);
					break;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneFightPvpHisotryDetailReq)(this)).Id != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 3:
					num2 ^= ((ZoneFightPvpHisotryDetailReq)(this)).Id.GetHashCode();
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
						goto __obf_state_1072_default;
			__obf_state_1072_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneFightPvpHisotryDetailReq)(this)).Id));
				goto IL_008a;
			__obf_state_1072_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1072_1;
				}
				return;
			__obf_state_1072_default:
				if (((ZoneFightPvpHisotryDetailReq)(this)).Id != 0L)
				{
					goto __obf_state_1072_3;
				}
				goto IL_008a;
			__obf_state_1072_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008a:
				goto __obf_state_1072_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneFightPvpHisotryDetailReq)(this)).Id));
					goto IL_006f;
				default:
					num2 = 0;
					if (((ZoneFightPvpHisotryDetailReq)(this)).Id != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_006f;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_006f:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpHisotryDetailReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1073_default;
			__obf_state_1073_1:
				((ZoneFightPvpHisotryDetailReq)(this)).Id = (((ZoneFightPvpHisotryDetailReq)(other)).Id);
				goto IL_001c;
			__obf_state_1073_default:
				if (((ZoneFightPvpHisotryDetailReq)(other)).Id != 0L)
				{
					goto __obf_state_1073_1;
				}
				goto IL_001c;
			__obf_state_1073_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1073_0;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						((ZoneFightPvpHisotryDetailReq)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
