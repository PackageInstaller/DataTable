namespace Vcm.Protocol
{
	public sealed class ZoneMailCollectResp : IMessage<ZoneMailCollectResp>, IMessage, IEquatable<ZoneMailCollectResp>, IDeepCloneable<ZoneMailCollectResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMailCollectResp> _parser = new MessageParser<ZoneMailCollectResp>(() => new ZoneMailCollectResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TypeFieldNumber = 2;

		private int type_;

		public const int MailIdFieldNumber = 3;

		private ulong mailId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailCollectResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailCollectResp.Descriptor;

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
		public ZoneMailCollectResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailCollectResp(ZoneMailCollectResp other)
		{
			int num = 2;
			ZoneMailCollectResp zoneMailCollectResp3 = default;
			ZoneMailCollectResp zoneMailCollectResp = default;
			object obj = default;
			while (true)
			{
				ZoneMailCollectResp zoneMailCollectResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneMailCollectResp2 = zoneMailCollectResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneMailCollectResp2 = zoneMailCollectResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneMailCollectResp.retInfo_ = (RetInfo)obj;
						type_ = other.type_;
						mailId_ = other.mailId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMailCollectResp = zoneMailCollectResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMailCollectResp3 = this;
					num = 3;
				}
				else
				{
					zoneMailCollectResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailCollectResp Clone()
		{
			return new ZoneMailCollectResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailCollectResp)(this)).Equals((ZoneMailCollectResp)(other as ZoneMailCollectResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailCollectResp other)
		{
			int num = ((other != null) ? 1 : 3);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneMailCollectResp)(this)).Type != ((ZoneMailCollectResp)(other)).Type) ? 5 : 0);
					break;
				case 7:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneMailCollectResp)(this)).MailId != ((ZoneMailCollectResp)(other)).MailId) ? 7 : 9);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					num = ((!object.Equals(((ZoneMailCollectResp)(this)).RetInfo, ((ZoneMailCollectResp)(other)).RetInfo)) ? 6 : 8);
					break;
				case 9:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneMailCollectResp)(this)).Type.GetHashCode()));
					goto IL_010f;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00bc;
				case 2:
					num2 ^= ((ZoneMailCollectResp)(this)).MailId.GetHashCode();
					goto IL_009b;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ZoneMailCollectResp)(this)).MailId != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_009b;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					if (((ZoneMailCollectResp)(this)).Type != 0)
					{
						num = 7;
						continue;
					}
					goto IL_010f;
				case 1:
					{
						num2 ^= ((ZoneMailCollectResp)(this)).RetInfo.GetHashCode();
						goto IL_00bc;
					}
					IL_010f:
					num = 5;
					continue;
					IL_00bc:
					num = 6;
					continue;
					IL_009b:
					num = 4;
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
						goto __obf_state_973_default;
			__obf_state_973_default:
				if (retInfo_ != null)
				{
					goto __obf_state_973_2;
				}
				goto IL_002e;
			__obf_state_973_6:
				if (((ZoneMailCollectResp)(this)).Type != 0)
				{
					goto __obf_state_973_7;
				}
				goto IL_00dd;
			__obf_state_973_1:
				if (_unknownFields != null)
				{
					goto __obf_state_973_3;
				}
				return;
			__obf_state_973_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneMailCollectResp)(this)).MailId));
				goto IL_011b;
			__obf_state_973_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailCollectResp)(this)).RetInfo));
				goto IL_002e;
			__obf_state_973_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailCollectResp)(this)).Type));
				goto IL_00dd;
			__obf_state_973_5:
				if (((ZoneMailCollectResp)(this)).MailId != 0L)
				{
					goto __obf_state_973_0;
				}
				goto IL_011b;
			__obf_state_973_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00dd:
				goto __obf_state_973_5;
			IL_011b:
				goto __obf_state_973_1;
			IL_002e:
				goto __obf_state_973_6;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0149;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailCollectResp)(this)).RetInfo));
					goto IL_0149;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ZoneMailCollectResp)(this)).MailId));
					goto IL_004f;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMailCollectResp)(this)).Type));
					goto IL_012c;
				case 1:
					if (((ZoneMailCollectResp)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012c;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					{
						if (((ZoneMailCollectResp)(this)).MailId != 0L)
						{
							num = 0;
							continue;
						}
						goto IL_004f;
					}
					IL_0149:
					num = 1;
					continue;
					IL_012c:
					num = 2;
					continue;
					IL_004f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailCollectResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_974_default;
			__obf_state_974_3:
				if (((ZoneMailCollectResp)(other)).Type != 0)
				{
					goto __obf_state_974_2;
				}
				goto IL_00aa;
			__obf_state_974_6:
				((ZoneMailCollectResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00e5;
			__obf_state_974_0:
				if (((ZoneMailCollectResp)(other)).MailId != 0L)
				{
					goto __obf_state_974_8;
				}
				goto IL_005c;
			__obf_state_974_4:
				if (retInfo_ == null)
				{
					goto __obf_state_974_6;
				}
				goto IL_00e5;
			__obf_state_974_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_974_4;
				}
				goto IL_003f;
			__obf_state_974_2:
				((ZoneMailCollectResp)(this)).Type = (((ZoneMailCollectResp)(other)).Type);
				goto IL_00aa;
			__obf_state_974_1:
				((RetInfo)(((ZoneMailCollectResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMailCollectResp)(other)).RetInfo));
				goto IL_003f;
			__obf_state_974_8:
				((ZoneMailCollectResp)(this)).MailId = (((ZoneMailCollectResp)(other)).MailId);
				goto IL_005c;
			__obf_state_974_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e5:
				goto __obf_state_974_1;
			IL_003f:
				goto __obf_state_974_3;
			IL_00aa:
				goto __obf_state_974_0;
			IL_005c:
				goto __obf_state_974_5;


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
					case 5:
						((ZoneMailCollectResp)(this)).MailId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 1:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0109;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneMailCollectResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0109;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 9);
						continue;
					case 9:
						num = ((num2 == (uint)16) ? 2 : 7);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 2:
						((ZoneMailCollectResp)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 5);
						continue;
					case 0:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailCollectResp)(this)).RetInfo));
							break;
						}
						IL_0109:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
