namespace Vcm.Protocol
{
	public sealed class ZoneMyidolStreamerStatusResp : IMessage<ZoneMyidolStreamerStatusResp>, IMessage, IEquatable<ZoneMyidolStreamerStatusResp>, IDeepCloneable<ZoneMyidolStreamerStatusResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMyidolStreamerStatusResp> _parser = new MessageParser<ZoneMyidolStreamerStatusResp>(() => new ZoneMyidolStreamerStatusResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int StreamerListFieldNumber = 2;

		private static readonly FieldCodec<StreamerStatus> _repeated_streamerList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<StreamerStatus>)(StreamerStatus.Parser));

		private readonly RepeatedField<StreamerStatus> streamerList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolStreamerStatusResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolStreamerStatusResp.Descriptor;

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
		public RepeatedField<StreamerStatus> StreamerList => streamerList_;

		[DebuggerNonUserCode]
		public ZoneMyidolStreamerStatusResp()
		{
			streamerList_ = new RepeatedField<StreamerStatus>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMyidolStreamerStatusResp(ZoneMyidolStreamerStatusResp other)
		{
			int num = 1;
			ZoneMyidolStreamerStatusResp zoneMyidolStreamerStatusResp3 = default;
			ZoneMyidolStreamerStatusResp zoneMyidolStreamerStatusResp = default;
			object obj = default;
			while (true)
			{
				ZoneMyidolStreamerStatusResp zoneMyidolStreamerStatusResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneMyidolStreamerStatusResp2 = zoneMyidolStreamerStatusResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneMyidolStreamerStatusResp2 = zoneMyidolStreamerStatusResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneMyidolStreamerStatusResp.retInfo_ = (RetInfo)obj;
						streamerList_ = ((RepeatedField<StreamerStatus>)(other.streamerList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMyidolStreamerStatusResp = zoneMyidolStreamerStatusResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMyidolStreamerStatusResp3 = this;
					num = 0;
				}
				else
				{
					zoneMyidolStreamerStatusResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolStreamerStatusResp Clone()
		{
			return new ZoneMyidolStreamerStatusResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolStreamerStatusResp)(this)).Equals((ZoneMyidolStreamerStatusResp)(other as ZoneMyidolStreamerStatusResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolStreamerStatusResp other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (object.Equals(((ZoneMyidolStreamerStatusResp)(this)).RetInfo, ((ZoneMyidolStreamerStatusResp)(other)).RetInfo) ? 6 : 1);
					break;
				case 7:
					num = ((other != this) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<StreamerStatus>)(streamerList_)).Equals((RepeatedField<StreamerStatus>)(other.streamerList_)) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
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
				case 0:
					num2 ^= streamerList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0054;
				case 1:
					num2 ^= ((ZoneMyidolStreamerStatusResp)(this)).RetInfo.GetHashCode();
					goto IL_0054;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0054:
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
						goto __obf_state_1019_default;
			__obf_state_1019_2:
				((RepeatedField<StreamerStatus>)(streamerList_)).WriteTo(ref output, (FieldCodec<StreamerStatus>)(_repeated_streamerList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1019_3;
				}
				return;
			__obf_state_1019_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1019_1;
				}
				goto IL_003e;
			__obf_state_1019_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolStreamerStatusResp)(this)).RetInfo));
				goto IL_003e;
			__obf_state_1019_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003e:
				goto __obf_state_1019_2;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolStreamerStatusResp)(this)).RetInfo))));
					goto IL_009a;
				case 1:
					num2 += ((RepeatedField<StreamerStatus>)(streamerList_)).CalculateSize((FieldCodec<StreamerStatus>)(_repeated_streamerList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_009a;
					}
					IL_009a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolStreamerStatusResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1020_default;
			__obf_state_1020_0:
				((RetInfo)(((ZoneMyidolStreamerStatusResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMyidolStreamerStatusResp)(other)).RetInfo));
				goto IL_0034;
			__obf_state_1020_1:
				((ZoneMyidolStreamerStatusResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0024;
			__obf_state_1020_4:
				if (retInfo_ == null)
				{
					goto __obf_state_1020_1;
				}
				goto IL_0024;
			__obf_state_1020_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1020_4;
				}
				goto IL_0034;
			__obf_state_1020_3:
				{
					((RepeatedField<StreamerStatus>)(streamerList_)).Add((IEnumerable<StreamerStatus>)(other.streamerList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1020_3;
			IL_0024:
				goto __obf_state_1020_0;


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
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolStreamerStatusResp)(this)).RetInfo));
						break;
					case 7:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_008c;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 7 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<StreamerStatus>)(streamerList_)).AddEntriesFrom(ref input, (FieldCodec<StreamerStatus>)(_repeated_streamerList_codec));
						break;
					case 3:
						num = ((num2 == (uint)18) ? 4 : 0);
						continue;
					case 6:
						{
							((ZoneMyidolStreamerStatusResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_008c;
						}
						IL_008c:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
