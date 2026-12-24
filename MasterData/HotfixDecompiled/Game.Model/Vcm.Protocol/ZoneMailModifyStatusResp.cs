namespace Vcm.Protocol
{
	public sealed class ZoneMailModifyStatusResp : IMessage<ZoneMailModifyStatusResp>, IMessage, IEquatable<ZoneMailModifyStatusResp>, IDeepCloneable<ZoneMailModifyStatusResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMailModifyStatusResp> _parser = new MessageParser<ZoneMailModifyStatusResp>(() => new ZoneMailModifyStatusResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TypeFieldNumber = 2;

		private int type_;

		public const int MailIdFieldNumber = 3;

		private ulong mailId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailModifyStatusResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailModifyStatusResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong MailId
		{
			get
			{
				return mailId_;
			}
			set
			{
				mailId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailModifyStatusResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailModifyStatusResp(ZoneMailModifyStatusResp other)
		{
			int num = 2;
			ZoneMailModifyStatusResp zoneMailModifyStatusResp3 = default;
			ZoneMailModifyStatusResp zoneMailModifyStatusResp = default;
			object obj = default;
			while (true)
			{
				ZoneMailModifyStatusResp zoneMailModifyStatusResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneMailModifyStatusResp2 = zoneMailModifyStatusResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneMailModifyStatusResp2 = zoneMailModifyStatusResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneMailModifyStatusResp.retInfo_ = (RetInfo)obj;
						type_ = other.type_;
						mailId_ = other.mailId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMailModifyStatusResp = zoneMailModifyStatusResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMailModifyStatusResp3 = this;
					num = 3;
				}
				else
				{
					zoneMailModifyStatusResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailModifyStatusResp Clone()
		{
			return new ZoneMailModifyStatusResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailModifyStatusResp)(this)).Equals((ZoneMailModifyStatusResp)(other as ZoneMailModifyStatusResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailModifyStatusResp other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 6 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((!object.Equals(((ZoneMailModifyStatusResp)(this)).RetInfo, ((ZoneMailModifyStatusResp)(other)).RetInfo)) ? 2 : 7);
					break;
				case 7:
					num = ((((ZoneMailModifyStatusResp)(this)).Type != ((ZoneMailModifyStatusResp)(other)).Type) ? 5 : 0);
					break;
				case 0:
					num = ((((ZoneMailModifyStatusResp)(this)).MailId == ((ZoneMailModifyStatusResp)(other)).MailId) ? 4 : 8);
					break;
				case 4:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneMailModifyStatusResp)(this)).Type.GetHashCode()));
					goto IL_0041;
				case 5:
					if (((ZoneMailModifyStatusResp)(this)).MailId != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_00b3;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00a8;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((ZoneMailModifyStatusResp)(this)).Type != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0041;
				case 0:
					num2 ^= ((ZoneMailModifyStatusResp)(this)).MailId.GetHashCode();
					goto IL_00b3;
				case 7:
					{
						num2 ^= ((ZoneMailModifyStatusResp)(this)).RetInfo.GetHashCode();
						goto IL_00a8;
					}
					IL_00b3:
					num = 1;
					continue;
					IL_0041:
					num = 5;
					continue;
					IL_00a8:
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
						goto __obf_state_960_default;
			__obf_state_960_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailModifyStatusResp)(this)).Type));
				goto IL_00dc;
			__obf_state_960_default:
				if (retInfo_ != null)
				{
					goto __obf_state_960_7;
				}
				goto IL_013a;
			__obf_state_960_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailModifyStatusResp)(this)).RetInfo));
				goto IL_013a;
			__obf_state_960_2:
				if (((ZoneMailModifyStatusResp)(this)).MailId != 0L)
				{
					goto __obf_state_960_6;
				}
				goto IL_00e7;
			__obf_state_960_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_960_0:
				if (_unknownFields != null)
				{
					goto __obf_state_960_3;
				}
				return;
			__obf_state_960_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneMailModifyStatusResp)(this)).MailId));
				goto IL_00e7;
			__obf_state_960_4:
				{
					if (((ZoneMailModifyStatusResp)(this)).Type != 0)
					{
						goto __obf_state_960_1;
					}
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_960_2;
			IL_013a:
				goto __obf_state_960_4;
			IL_00e7:
				goto __obf_state_960_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((ZoneMailModifyStatusResp)(this)).Type != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0086;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMailModifyStatusResp)(this)).Type));
					goto IL_0086;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailModifyStatusResp)(this)).RetInfo));
					goto IL_00ec;
				case 1:
					if (((ZoneMailModifyStatusResp)(this)).MailId != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_00f7;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ZoneMailModifyStatusResp)(this)).MailId));
					goto IL_00f7;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00ec;
					}
					IL_00f7:
					num = 0;
					continue;
					IL_00ec:
					num = 5;
					continue;
					IL_0086:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailModifyStatusResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_961_default;
			__obf_state_961_3:
				if (retInfo_ == null)
				{
					goto __obf_state_961_4;
				}
				goto IL_0049;
			__obf_state_961_1:
				((RetInfo)(((ZoneMailModifyStatusResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMailModifyStatusResp)(other)).RetInfo));
				goto IL_00c7;
			__obf_state_961_5:
				((ZoneMailModifyStatusResp)(this)).MailId = (((ZoneMailModifyStatusResp)(other)).MailId);
				goto IL_00e3;
			__obf_state_961_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_961_3;
				}
				goto IL_00c7;
			__obf_state_961_2:
				if (((ZoneMailModifyStatusResp)(other)).MailId != 0L)
				{
					goto __obf_state_961_5;
				}
				goto IL_00e3;
			__obf_state_961_8:
				if (((ZoneMailModifyStatusResp)(other)).Type != 0)
				{
					goto __obf_state_961_6;
				}
				goto IL_0041;
			__obf_state_961_4:
				((ZoneMailModifyStatusResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0049;
			__obf_state_961_6:
				((ZoneMailModifyStatusResp)(this)).Type = (((ZoneMailModifyStatusResp)(other)).Type);
				goto IL_0041;
			__obf_state_961_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c7:
				goto __obf_state_961_8;
			IL_0041:
				goto __obf_state_961_2;
			IL_0049:
				goto __obf_state_961_1;
			IL_00e3:
				goto __obf_state_961_0;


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
					case 6:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_004f;
					case 1:
						num = ((num2 != (uint)16) ? 5 : 9);
						continue;
					case 3:
						((ZoneMailModifyStatusResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_004f;
					case 7:
						((ZoneMailModifyStatusResp)(this)).MailId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					default:
						num = ((num2 == (uint)(10)) ? 6 : 1);
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailModifyStatusResp)(this)).RetInfo));
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 2 : 7);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 9:
						{
							((ZoneMailModifyStatusResp)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_004f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
