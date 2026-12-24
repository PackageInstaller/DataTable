namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterInfoReq : IMessage<ZoneVtuberIPCharacterInfoReq>, IMessage, IEquatable<ZoneVtuberIPCharacterInfoReq>, IDeepCloneable<ZoneVtuberIPCharacterInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterInfoReq> _parser = new MessageParser<ZoneVtuberIPCharacterInfoReq>(() => new ZoneVtuberIPCharacterInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterInfoReq(ZoneVtuberIPCharacterInfoReq other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterInfoReq Clone()
		{
			return new ZoneVtuberIPCharacterInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterInfoReq)(this)).Equals((ZoneVtuberIPCharacterInfoReq)(other as ZoneVtuberIPCharacterInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterInfoReq other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 3 : 4);
					break;
				case 3:
					num = ((((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId != ((ZoneVtuberIPCharacterInfoReq)(other)).VtuberIpId) ? 2 : 0);
					break;
				case 0:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0037;
				case 0:
					num2 ^= ((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId.GetHashCode();
					goto IL_0037;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0037:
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
						goto __obf_state_1162_default;
			__obf_state_1162_default:
				if (((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1162_0;
				}
				goto IL_003d;
			__obf_state_1162_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1162_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId));
				goto IL_003d;
			__obf_state_1162_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1162_1;
					}
					return;
				}
			IL_003d:
				goto __obf_state_1162_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId));
					goto IL_0069;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1163_default;
			__obf_state_1163_default:
				if (((ZoneVtuberIPCharacterInfoReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1163_2;
				}
				goto IL_0041;
			__obf_state_1163_2:
				((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId = (((ZoneVtuberIPCharacterInfoReq)(other)).VtuberIpId);
				goto IL_0041;
			__obf_state_1163_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_1163_0;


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
					case 0:
						((ZoneVtuberIPCharacterInfoReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
