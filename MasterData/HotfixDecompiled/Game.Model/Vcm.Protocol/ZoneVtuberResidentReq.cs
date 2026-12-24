namespace Vcm.Protocol
{
	public sealed class ZoneVtuberResidentReq : IMessage<ZoneVtuberResidentReq>, IMessage, IEquatable<ZoneVtuberResidentReq>, IDeepCloneable<ZoneVtuberResidentReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberResidentReq> _parser = new MessageParser<ZoneVtuberResidentReq>(() => new ZoneVtuberResidentReq());

		private UnknownFieldSet _unknownFields;

		public const int ResidentIpIdFieldNumber = 1;

		private int residentIpId_;

		public const int IsSetFieldNumber = 2;

		private bool isSet_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberResidentReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberResidentReq.Descriptor;

		[DebuggerNonUserCode]
		public int ResidentIpId
		{
			get
			{
				return residentIpId_;
			}
			set
			{
				residentIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsSet
		{
			get
			{
				return isSet_;
			}
			set
			{
				isSet_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberResidentReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberResidentReq(ZoneVtuberResidentReq other)
			: this()
		{
			residentIpId_ = other.residentIpId_;
			isSet_ = other.isSet_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberResidentReq Clone()
		{
			return new ZoneVtuberResidentReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberResidentReq)(this)).Equals((ZoneVtuberResidentReq)(other as ZoneVtuberResidentReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberResidentReq other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneVtuberResidentReq)(this)).ResidentIpId == ((ZoneVtuberResidentReq)(other)).ResidentIpId) ? 0 : 1);
					break;
				case 0:
					num = ((((ZoneVtuberResidentReq)(this)).IsSet != ((ZoneVtuberResidentReq)(other)).IsSet) ? 7 : 5);
					break;
				case 2:
					num = ((other == this) ? 3 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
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
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberResidentReq)(this)).IsSet.GetHashCode()));
					goto IL_005c;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneVtuberResidentReq)(this)).ResidentIpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0088;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberResidentReq)(this)).ResidentIpId.GetHashCode()));
					goto IL_0088;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						if (((ZoneVtuberResidentReq)(this)).IsSet)
						{
							num = 1;
							continue;
						}
						goto IL_005c;
					}
					IL_005c:
					num = 3;
					continue;
					IL_0088:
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
						goto __obf_state_1140_default;
			__obf_state_1140_default:
				if (((ZoneVtuberResidentReq)(this)).ResidentIpId != 0)
				{
					goto __obf_state_1140_0;
				}
				goto IL_007a;
			__obf_state_1140_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1140_2;
				}
				return;
			__obf_state_1140_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberResidentReq)(this)).ResidentIpId));
				goto IL_007a;
			__obf_state_1140_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1140_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneVtuberResidentReq)(this)).IsSet ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00d3;
			__obf_state_1140_1:
				{
					if (((ZoneVtuberResidentReq)(this)).IsSet)
					{
						goto __obf_state_1140_5;
					}
					goto IL_00d3;
				}
			IL_00d3:
				goto __obf_state_1140_4;
			IL_007a:
				goto __obf_state_1140_1;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneVtuberResidentReq)(this)).ResidentIpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d0;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberResidentReq)(this)).ResidentIpId))));
					goto IL_00d0;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 += 2;
					goto IL_00bb;
				case 0:
					{
						if (((ZoneVtuberResidentReq)(this)).IsSet)
						{
							num = 1;
							continue;
						}
						goto IL_00bb;
					}
					IL_00bb:
					num = 4;
					continue;
					IL_00d0:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberResidentReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1141_default;
			__obf_state_1141_4:
				((ZoneVtuberResidentReq)(this)).ResidentIpId = (((ZoneVtuberResidentReq)(other)).ResidentIpId);
				goto IL_009b;
			__obf_state_1141_1:
				if (((ZoneVtuberResidentReq)(other)).IsSet)
				{
					goto __obf_state_1141_0;
				}
				goto IL_0068;
			__obf_state_1141_default:
				if (((ZoneVtuberResidentReq)(other)).ResidentIpId != 0)
				{
					goto __obf_state_1141_4;
				}
				goto IL_009b;
			__obf_state_1141_0:
				((ZoneVtuberResidentReq)(this)).IsSet = ((((ZoneVtuberResidentReq)(other)).IsSet ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0068;
			__obf_state_1141_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_1141_1;
			IL_0068:
				goto __obf_state_1141_2;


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
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					case 4:
						((ZoneVtuberResidentReq)(this)).ResidentIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneVtuberResidentReq)(this)).IsSet = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
