namespace Vcm.Protocol
{
	public sealed class ZoneClientPhoneStoryResp : IMessage<ZoneClientPhoneStoryResp>, IMessage, IEquatable<ZoneClientPhoneStoryResp>, IDeepCloneable<ZoneClientPhoneStoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneClientPhoneStoryResp> _parser = new MessageParser<ZoneClientPhoneStoryResp>(() => new ZoneClientPhoneStoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int PhoneTxtInfoFieldNumber = 2;

		private ByteString phoneTxtInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneClientPhoneStoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[44];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneClientPhoneStoryResp.Descriptor;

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
		public ByteString PhoneTxtInfo
		{
			get
			{
				return phoneTxtInfo_;
			}
			set
			{
				phoneTxtInfo_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneClientPhoneStoryResp()
		{
			phoneTxtInfo_ = ByteString.Empty;
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneClientPhoneStoryResp(ZoneClientPhoneStoryResp other)
		{
			int num = 2;
			ZoneClientPhoneStoryResp zoneClientPhoneStoryResp3 = default;
			ZoneClientPhoneStoryResp zoneClientPhoneStoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneClientPhoneStoryResp zoneClientPhoneStoryResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneClientPhoneStoryResp2 = zoneClientPhoneStoryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneClientPhoneStoryResp2 = zoneClientPhoneStoryResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneClientPhoneStoryResp.retInfo_ = (RetInfo)obj;
						phoneTxtInfo_ = other.phoneTxtInfo_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneClientPhoneStoryResp = zoneClientPhoneStoryResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneClientPhoneStoryResp3 = this;
					num = 1;
				}
				else
				{
					zoneClientPhoneStoryResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneClientPhoneStoryResp Clone()
		{
			return new ZoneClientPhoneStoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneClientPhoneStoryResp)(this)).Equals((ZoneClientPhoneStoryResp)(other as ZoneClientPhoneStoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneClientPhoneStoryResp other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 7 : 0);
					break;
				case 0:
					num = (object.Equals(((ZoneClientPhoneStoryResp)(this)).RetInfo, ((ZoneClientPhoneStoryResp)(other)).RetInfo) ? 2 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((!(ByteString)(((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo) != (ByteString)(((ZoneClientPhoneStoryResp)(other)).PhoneTxtInfo)) ? 3 : 4);
					break;
				case 3:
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
				case 3:
					if (((ByteString)(((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo)).Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0047;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_004f;
				case 0:
					num2 ^= ((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo.GetHashCode();
					goto IL_0047;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					{
						num2 ^= ((ZoneClientPhoneStoryResp)(this)).RetInfo.GetHashCode();
						goto IL_004f;
					}
					IL_0047:
					num = 2;
					continue;
					IL_004f:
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
						goto __obf_state_557_default;
			__obf_state_557_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneClientPhoneStoryResp)(this)).RetInfo));
				goto IL_005d;
			__obf_state_557_default:
				if (retInfo_ != null)
				{
					goto __obf_state_557_0;
				}
				goto IL_005d;
			__obf_state_557_4:
				if (_unknownFields != null)
				{
					goto __obf_state_557_1;
				}
				return;
			__obf_state_557_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_557_3:
				if (((ByteString)(((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo)).Length != 0)
				{
					goto __obf_state_557_5;
				}
				goto IL_00d1;
			__obf_state_557_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo));
					goto IL_00d1;
				}
			IL_005d:
				goto __obf_state_557_3;
			IL_00d1:
				goto __obf_state_557_4;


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
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0072;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneClientPhoneStoryResp)(this)).RetInfo));
					goto IL_0072;
				case 3:
					if (((ByteString)(((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo)).Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo))));
						goto IL_0026;
					}
					IL_0072:
					num = 3;
					continue;
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneClientPhoneStoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_558_default;
			__obf_state_558_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_558_1;
				}
				goto IL_00b1;
			__obf_state_558_3:
				if (((ByteString)(((ZoneClientPhoneStoryResp)(other)).PhoneTxtInfo)).Length != 0)
				{
					goto __obf_state_558_5;
				}
				goto IL_0060;
			__obf_state_558_4:
				((ZoneClientPhoneStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_003c;
			__obf_state_558_6:
				((RetInfo)(((ZoneClientPhoneStoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneClientPhoneStoryResp)(other)).RetInfo));
				goto IL_00b1;
			__obf_state_558_1:
				if (retInfo_ == null)
				{
					goto __obf_state_558_4;
				}
				goto IL_003c;
			__obf_state_558_5:
				((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo = (ByteString)(((ZoneClientPhoneStoryResp)(other)).PhoneTxtInfo);
				goto IL_0060;
			__obf_state_558_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_558_6;
			IL_00b1:
				goto __obf_state_558_3;
			IL_0060:
				goto __obf_state_558_2;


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
					case 0:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00fa;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 6);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneClientPhoneStoryResp)(this)).RetInfo));
						break;
					case 4:
						((ZoneClientPhoneStoryResp)(this)).PhoneTxtInfo = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 2:
						((ZoneClientPhoneStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00fa;
					case 6:
						{
							num = ((num2 != (uint)18) ? 7 : 4);
							continue;
						}
						IL_00fa:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
