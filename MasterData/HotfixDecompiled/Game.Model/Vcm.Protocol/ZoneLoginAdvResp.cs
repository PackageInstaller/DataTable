namespace Vcm.Protocol
{
	public sealed class ZoneLoginAdvResp : IMessage<ZoneLoginAdvResp>, IMessage, IEquatable<ZoneLoginAdvResp>, IDeepCloneable<ZoneLoginAdvResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneLoginAdvResp> _parser = new MessageParser<ZoneLoginAdvResp>(() => new ZoneLoginAdvResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AdvListFieldNumber = 2;

		private static readonly FieldCodec<CSvrLoginAdvConf> _repeated_advList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CSvrLoginAdvConf>)(CSvrLoginAdvConf.Parser));

		private readonly RepeatedField<CSvrLoginAdvConf> advList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneLoginAdvResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[31];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneLoginAdvResp.Descriptor;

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
		public RepeatedField<CSvrLoginAdvConf> AdvList => advList_;

		[DebuggerNonUserCode]
		public ZoneLoginAdvResp()
		{
			advList_ = new RepeatedField<CSvrLoginAdvConf>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneLoginAdvResp(ZoneLoginAdvResp other)
		{
			int num = 2;
			ZoneLoginAdvResp zoneLoginAdvResp3 = default;
			ZoneLoginAdvResp zoneLoginAdvResp = default;
			object obj = default;
			while (true)
			{
				ZoneLoginAdvResp zoneLoginAdvResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneLoginAdvResp2 = zoneLoginAdvResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneLoginAdvResp2 = zoneLoginAdvResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneLoginAdvResp.retInfo_ = (RetInfo)obj;
						advList_ = ((RepeatedField<CSvrLoginAdvConf>)(other.advList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneLoginAdvResp = zoneLoginAdvResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneLoginAdvResp3 = this;
					num = 1;
				}
				else
				{
					zoneLoginAdvResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginAdvResp Clone()
		{
			return new ZoneLoginAdvResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneLoginAdvResp)(this)).Equals((ZoneLoginAdvResp)(other as ZoneLoginAdvResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneLoginAdvResp other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 2:
					num = ((!((RepeatedField<CSvrLoginAdvConf>)(advList_)).Equals((RepeatedField<CSvrLoginAdvConf>)(other.advList_))) ? 7 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (object.Equals(((ZoneLoginAdvResp)(this)).RetInfo, ((ZoneLoginAdvResp)(other)).RetInfo) ? 2 : 0);
					break;
				case 4:
					num = ((other == this) ? 3 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0044;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= advList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((ZoneLoginAdvResp)(this)).RetInfo.GetHashCode();
						goto IL_0044;
					}
					IL_0044:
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
						goto __obf_state_535_default;
			__obf_state_535_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_535_default:
				if (retInfo_ != null)
				{
					goto __obf_state_535_0;
				}
				goto IL_002e;
			__obf_state_535_1:
				((RepeatedField<CSvrLoginAdvConf>)(advList_)).WriteTo(ref output, (FieldCodec<CSvrLoginAdvConf>)(_repeated_advList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_535_2;
				}
				return;
			__obf_state_535_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginAdvResp)(this)).RetInfo));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_535_1;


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
				case 1:
					num2 += ((RepeatedField<CSvrLoginAdvConf>)(advList_)).CalculateSize((FieldCodec<CSvrLoginAdvConf>)(_repeated_advList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0058;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginAdvResp)(this)).RetInfo));
					goto IL_0058;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0058:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneLoginAdvResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_536_default;
			__obf_state_536_4:
				((ZoneLoginAdvResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0029;
			__obf_state_536_2:
				if (retInfo_ == null)
				{
					goto __obf_state_536_4;
				}
				goto IL_0029;
			__obf_state_536_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_536_2;
				}
				goto IL_0043;
			__obf_state_536_0:
				((RetInfo)(((ZoneLoginAdvResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneLoginAdvResp)(other)).RetInfo));
				goto IL_0043;
			__obf_state_536_1:
				{
					((RepeatedField<CSvrLoginAdvConf>)(advList_)).Add((IEnumerable<CSvrLoginAdvConf>)(other.advList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0043:
				goto __obf_state_536_1;
			IL_0029:
				goto __obf_state_536_0;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 7:
						((RepeatedField<CSvrLoginAdvConf>)(advList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrLoginAdvConf>)(_repeated_advList_codec));
						break;
					case 5:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_010a;
					case 4:
						((ZoneLoginAdvResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_010a;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)18) ? 2 : 7);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginAdvResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 5);
						continue;
					case 6:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 3;
								continue;
							}
							return;
						}
						IL_010a:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
