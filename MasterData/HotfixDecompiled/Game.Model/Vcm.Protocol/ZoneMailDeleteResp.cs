namespace Vcm.Protocol
{
	public sealed class ZoneMailDeleteResp : IMessage<ZoneMailDeleteResp>, IMessage, IEquatable<ZoneMailDeleteResp>, IDeepCloneable<ZoneMailDeleteResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMailDeleteResp> _parser = new MessageParser<ZoneMailDeleteResp>(() => new ZoneMailDeleteResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MailIdListFieldNumber = 2;

		private static readonly FieldCodec<ulong> _repeated_mailIdList_codec = FieldCodec.ForUInt64(((uint)18));

		private readonly RepeatedField<ulong> mailIdList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailDeleteResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailDeleteResp.Descriptor;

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
		public RepeatedField<ulong> MailIdList => mailIdList_;

		[DebuggerNonUserCode]
		public ZoneMailDeleteResp()
		{
			mailIdList_ = new RepeatedField<ulong>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMailDeleteResp(ZoneMailDeleteResp other)
		{
			int num = 2;
			ZoneMailDeleteResp zoneMailDeleteResp3 = default;
			ZoneMailDeleteResp zoneMailDeleteResp = default;
			object obj = default;
			while (true)
			{
				ZoneMailDeleteResp zoneMailDeleteResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneMailDeleteResp2 = zoneMailDeleteResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneMailDeleteResp2 = zoneMailDeleteResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneMailDeleteResp.retInfo_ = (RetInfo)obj;
						mailIdList_ = ((RepeatedField<ulong>)(other.mailIdList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMailDeleteResp = zoneMailDeleteResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMailDeleteResp3 = this;
					num = 0;
				}
				else
				{
					zoneMailDeleteResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailDeleteResp Clone()
		{
			return new ZoneMailDeleteResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailDeleteResp)(this)).Equals((ZoneMailDeleteResp)(other as ZoneMailDeleteResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailDeleteResp other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((!((RepeatedField<ulong>)(mailIdList_)).Equals((RepeatedField<ulong>)(other.mailIdList_))) ? 5 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 2 : 1);
					break;
				case 2:
					num = ((!object.Equals(((ZoneMailDeleteResp)(this)).RetInfo, ((ZoneMailDeleteResp)(other)).RetInfo)) ? 6 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (mailIdList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((ZoneMailDeleteResp)(this)).RetInfo.GetHashCode();
					goto IL_001e;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_001e;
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
						goto __obf_state_967_default;
			__obf_state_967_3:
				((RepeatedField<ulong>)(mailIdList_)).WriteTo(ref output, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_967_0;
				}
				return;
			__obf_state_967_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailDeleteResp)(this)).RetInfo));
				goto IL_0029;
			__obf_state_967_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_967_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_967_2;
					}
					goto IL_0029;
				}
			IL_0029:
				goto __obf_state_967_3;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailDeleteResp)(this)).RetInfo))));
					goto IL_002e;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<ulong>)(mailIdList_)).CalculateSize((FieldCodec<ulong>)(_repeated_mailIdList_codec))));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_002e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailDeleteResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_968_default;
			__obf_state_968_3:
				if (retInfo_ == null)
				{
					goto __obf_state_968_2;
				}
				goto IL_0054;
			__obf_state_968_2:
				((ZoneMailDeleteResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0054;
			__obf_state_968_4:
				((RetInfo)(((ZoneMailDeleteResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMailDeleteResp)(other)).RetInfo));
				goto IL_0025;
			__obf_state_968_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_968_3;
				}
				goto IL_0025;
			__obf_state_968_0:
				{
					((RepeatedField<ulong>)(mailIdList_)).Add((IEnumerable<ulong>)(other.mailIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_968_4;
			IL_0025:
				goto __obf_state_968_0;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailDeleteResp)(this)).RetInfo));
						break;
					case 5:
						if (num2 != (uint)18)
						{
							num = 3;
							continue;
						}
						goto IL_0129;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00cc;
					case 2:
						if (num2 != (uint)16)
						{
							num = 5;
							continue;
						}
						goto IL_0129;
					case 1:
						((ZoneMailDeleteResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00cc;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 2);
						continue;
					case 6:
						((RepeatedField<ulong>)(mailIdList_)).AddEntriesFrom(ref input, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
						break;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0129:
						num = 6;
						continue;
						IL_00cc:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
