namespace Vcm.Protocol
{
	public sealed class ZoneVtuberUpgradeAttributeReq : IMessage<ZoneVtuberUpgradeAttributeReq>, IMessage, IEquatable<ZoneVtuberUpgradeAttributeReq>, IDeepCloneable<ZoneVtuberUpgradeAttributeReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberUpgradeAttributeReq> _parser = new MessageParser<ZoneVtuberUpgradeAttributeReq>(() => new ZoneVtuberUpgradeAttributeReq());

		private UnknownFieldSet _unknownFields;

		public const int IpcharacterInfoFieldNumber = 1;

		private ZoneVtuberUpgradeAttributeInfoMsg ipcharacterInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberUpgradeAttributeReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberUpgradeAttributeReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeInfoMsg IpcharacterInfo
		{
			get
			{
				return ipcharacterInfo_;
			}
			set
			{
				ipcharacterInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeReq(ZoneVtuberUpgradeAttributeReq other)
		{
			int num = 1;
			ZoneVtuberUpgradeAttributeReq zoneVtuberUpgradeAttributeReq3 = default;
			ZoneVtuberUpgradeAttributeReq zoneVtuberUpgradeAttributeReq = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberUpgradeAttributeReq zoneVtuberUpgradeAttributeReq2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneVtuberUpgradeAttributeReq2 = zoneVtuberUpgradeAttributeReq3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneVtuberUpgradeAttributeReq2 = zoneVtuberUpgradeAttributeReq3;
					obj2 = ((ZoneVtuberUpgradeAttributeInfoMsg)(other.ipcharacterInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneVtuberUpgradeAttributeReq.ipcharacterInfo_ = (ZoneVtuberUpgradeAttributeInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneVtuberUpgradeAttributeReq = zoneVtuberUpgradeAttributeReq2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.ipcharacterInfo_ == null)
				{
					zoneVtuberUpgradeAttributeReq3 = this;
					num = 3;
				}
				else
				{
					zoneVtuberUpgradeAttributeReq3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeReq Clone()
		{
			return new ZoneVtuberUpgradeAttributeReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberUpgradeAttributeReq)(this)).Equals((ZoneVtuberUpgradeAttributeReq)(other as ZoneVtuberUpgradeAttributeReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberUpgradeAttributeReq other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo, ((ZoneVtuberUpgradeAttributeReq)(other)).IpcharacterInfo)) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 5 : 3);
					break;
				case 4:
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
					num2 ^= ((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (ipcharacterInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_001e:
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
						goto __obf_state_1158_default;
			__obf_state_1158_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1158_default:
				if (ipcharacterInfo_ != null)
				{
					goto __obf_state_1158_0;
				}
				goto IL_0039;
			__obf_state_1158_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo));
				goto IL_0039;
			__obf_state_1158_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1158_1;
					}
					return;
				}
			IL_0039:
				goto __obf_state_1158_3;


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
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo));
					goto IL_004c;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (ipcharacterInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_004c;
					}
					IL_004c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberUpgradeAttributeReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1159_default;
			__obf_state_1159_0:
				((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo = (ZoneVtuberUpgradeAttributeInfoMsg)(new ZoneVtuberUpgradeAttributeInfoMsg());
				goto IL_0066;
			__obf_state_1159_2:
				if (ipcharacterInfo_ == null)
				{
					goto __obf_state_1159_0;
				}
				goto IL_0066;
			__obf_state_1159_default:
				if (other.ipcharacterInfo_ != null)
				{
					goto __obf_state_1159_2;
				}
				goto IL_0024;
			__obf_state_1159_3:
				((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo)).MergeFrom((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeReq)(other)).IpcharacterInfo));
				goto IL_0024;
			__obf_state_1159_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1159_4;
			IL_0066:
				goto __obf_state_1159_3;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo));
						break;
					case 4:
						if (ipcharacterInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00bd;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 0);
						continue;
					case 2:
						{
							((ZoneVtuberUpgradeAttributeReq)(this)).IpcharacterInfo = (ZoneVtuberUpgradeAttributeInfoMsg)(new ZoneVtuberUpgradeAttributeInfoMsg());
							goto IL_00bd;
						}
						IL_00bd:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
