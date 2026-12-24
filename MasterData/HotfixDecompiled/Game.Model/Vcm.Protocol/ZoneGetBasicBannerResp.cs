namespace Vcm.Protocol
{
	public sealed class ZoneGetBasicBannerResp : IMessage<ZoneGetBasicBannerResp>, IMessage, IEquatable<ZoneGetBasicBannerResp>, IDeepCloneable<ZoneGetBasicBannerResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGetBasicBannerResp> _parser = new MessageParser<ZoneGetBasicBannerResp>(() => new ZoneGetBasicBannerResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int BannerListFieldNumber = 2;

		private static readonly FieldCodec<CBannerConfig> _repeated_bannerList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CBannerConfig>)(CBannerConfig.Parser));

		private readonly RepeatedField<CBannerConfig> bannerList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGetBasicBannerResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGetBasicBannerResp.Descriptor;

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
		public RepeatedField<CBannerConfig> BannerList => bannerList_;

		[DebuggerNonUserCode]
		public ZoneGetBasicBannerResp()
		{
			bannerList_ = new RepeatedField<CBannerConfig>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGetBasicBannerResp(ZoneGetBasicBannerResp other)
		{
			int num = 3;
			ZoneGetBasicBannerResp zoneGetBasicBannerResp3 = default;
			ZoneGetBasicBannerResp zoneGetBasicBannerResp = default;
			object obj = default;
			while (true)
			{
				ZoneGetBasicBannerResp zoneGetBasicBannerResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneGetBasicBannerResp2 = zoneGetBasicBannerResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneGetBasicBannerResp2 = zoneGetBasicBannerResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneGetBasicBannerResp.retInfo_ = (RetInfo)obj;
						bannerList_ = ((RepeatedField<CBannerConfig>)(other.bannerList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGetBasicBannerResp = zoneGetBasicBannerResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGetBasicBannerResp3 = this;
					num = 1;
				}
				else
				{
					zoneGetBasicBannerResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGetBasicBannerResp Clone()
		{
			return new ZoneGetBasicBannerResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGetBasicBannerResp)(this)).Equals((ZoneGetBasicBannerResp)(other as ZoneGetBasicBannerResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGetBasicBannerResp other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<CBannerConfig>)(bannerList_)).Equals((RepeatedField<CBannerConfig>)(other.bannerList_)) ? 2 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (object.Equals(((ZoneGetBasicBannerResp)(this)).RetInfo, ((ZoneGetBasicBannerResp)(other)).RetInfo) ? 6 : 7);
					break;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 3:
					num2 ^= bannerList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneGetBasicBannerResp)(this)).RetInfo.GetHashCode()));
					goto IL_0056;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0056;
					}
					IL_0056:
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
						goto __obf_state_581_default;
			__obf_state_581_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_581_3:
				((RepeatedField<CBannerConfig>)(bannerList_)).WriteTo(ref output, (FieldCodec<CBannerConfig>)(_repeated_bannerList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_581_1;
				}
				return;
			__obf_state_581_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGetBasicBannerResp)(this)).RetInfo));
				goto IL_0029;
			__obf_state_581_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_581_0;
					}
					goto IL_0029;
				}
			IL_0029:
				goto __obf_state_581_3;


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
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGetBasicBannerResp)(this)).RetInfo));
					goto IL_004c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_004c;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += ((RepeatedField<CBannerConfig>)(bannerList_)).CalculateSize((FieldCodec<CBannerConfig>)(_repeated_bannerList_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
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
		public void MergeFrom(ZoneGetBasicBannerResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_582_default;
			__obf_state_582_3:
				((ZoneGetBasicBannerResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0098;
			__obf_state_582_4:
				if (retInfo_ == null)
				{
					goto __obf_state_582_3;
				}
				goto IL_0098;
			__obf_state_582_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_582_4;
				}
				goto IL_0042;
			__obf_state_582_1:
				((RetInfo)(((ZoneGetBasicBannerResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGetBasicBannerResp)(other)).RetInfo));
				goto IL_0042;
			__obf_state_582_2:
				{
					((RepeatedField<CBannerConfig>)(bannerList_)).Add((IEnumerable<CBannerConfig>)(other.bannerList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_582_2;
			IL_0098:
				goto __obf_state_582_1;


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
					case 1:
						num = ((num2 != (uint)18) ? 3 : 5);
						continue;
					case 0:
						((ZoneGetBasicBannerResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_003e;
					case 5:
						((RepeatedField<CBannerConfig>)(bannerList_)).AddEntriesFrom(ref input, (FieldCodec<CBannerConfig>)(_repeated_bannerList_codec));
						break;
					case 6:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_003e;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 6 : 1);
						continue;
					case 2:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGetBasicBannerResp)(this)).RetInfo));
							break;
						}
						IL_003e:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
