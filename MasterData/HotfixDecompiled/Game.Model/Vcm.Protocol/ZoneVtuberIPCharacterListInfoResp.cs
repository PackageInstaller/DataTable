namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterListInfoResp : IMessage<ZoneVtuberIPCharacterListInfoResp>, IMessage, IEquatable<ZoneVtuberIPCharacterListInfoResp>, IDeepCloneable<ZoneVtuberIPCharacterListInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterListInfoResp> _parser = new MessageParser<ZoneVtuberIPCharacterListInfoResp>(() => new ZoneVtuberIPCharacterListInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int IpcharacterInfoListFieldNumber = 2;

		private static readonly FieldCodec<PlayerVtuberIpCharacterInfoMsg> _repeated_ipcharacterInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<PlayerVtuberIpCharacterInfoMsg>)(PlayerVtuberIpCharacterInfoMsg.Parser));

		private readonly RepeatedField<PlayerVtuberIpCharacterInfoMsg> ipcharacterInfoList_;

		public const int VideoKeyInfoFieldNumber = 3;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterListInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterListInfoResp.Descriptor;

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
		public RepeatedField<PlayerVtuberIpCharacterInfoMsg> IpcharacterInfoList => ipcharacterInfoList_;

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterListInfoResp()
		{
			ipcharacterInfoList_ = new RepeatedField<PlayerVtuberIpCharacterInfoMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterListInfoResp(ZoneVtuberIPCharacterListInfoResp other)
		{
			int num = 6;
			ZoneVtuberIPCharacterListInfoResp zoneVtuberIPCharacterListInfoResp6 = default;
			object obj4 = default;
			ZoneVtuberIPCharacterListInfoResp zoneVtuberIPCharacterListInfoResp5 = default;
			ZoneVtuberIPCharacterListInfoResp zoneVtuberIPCharacterListInfoResp3 = default;
			ZoneVtuberIPCharacterListInfoResp zoneVtuberIPCharacterListInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberIPCharacterListInfoResp zoneVtuberIPCharacterListInfoResp2;
				object obj2;
				ZoneVtuberIPCharacterListInfoResp zoneVtuberIPCharacterListInfoResp4;
				object obj3;
				switch (num)
				{
				case 1:
					zoneVtuberIPCharacterListInfoResp6.retInfo_ = (RetInfo)obj4;
					ipcharacterInfoList_ = ((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(other.ipcharacterInfoList_)).Clone();
					if (other.videoKeyInfo_ == null)
					{
						zoneVtuberIPCharacterListInfoResp5 = this;
						num = 0;
					}
					else
					{
						zoneVtuberIPCharacterListInfoResp5 = this;
						num = 3;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneVtuberIPCharacterListInfoResp3 = this;
						num = 2;
					}
					else
					{
						zoneVtuberIPCharacterListInfoResp3 = this;
						num = 5;
					}
					break;
				case 5:
					zoneVtuberIPCharacterListInfoResp2 = zoneVtuberIPCharacterListInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00b3;
				case 3:
					zoneVtuberIPCharacterListInfoResp4 = zoneVtuberIPCharacterListInfoResp5;
					obj3 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_00da;
				case 0:
					zoneVtuberIPCharacterListInfoResp4 = zoneVtuberIPCharacterListInfoResp5;
					obj3 = null;
					goto IL_00da;
				case 2:
					zoneVtuberIPCharacterListInfoResp2 = zoneVtuberIPCharacterListInfoResp3;
					obj2 = null;
					goto IL_00b3;
				case 4:
					{
						zoneVtuberIPCharacterListInfoResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00da:
					obj = obj3;
					zoneVtuberIPCharacterListInfoResp = zoneVtuberIPCharacterListInfoResp4;
					num = 4;
					break;
					IL_00b3:
					obj4 = obj2;
					zoneVtuberIPCharacterListInfoResp6 = zoneVtuberIPCharacterListInfoResp2;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterListInfoResp Clone()
		{
			return new ZoneVtuberIPCharacterListInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterListInfoResp)(this)).Equals((ZoneVtuberIPCharacterListInfoResp)(other as ZoneVtuberIPCharacterListInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterListInfoResp other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!object.Equals(((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo, ((ZoneVtuberIPCharacterListInfoResp)(other)).VideoKeyInfo)) ? 4 : 2);
					break;
				case 9:
					num = (((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(ipcharacterInfoList_)).Equals((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(other.ipcharacterInfoList_)) ? 7 : 3);
					break;
				case 8:
					num = ((!object.Equals(((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo, ((ZoneVtuberIPCharacterListInfoResp)(other)).RetInfo)) ? 0 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 6 : 8);
					break;
				default:
					return (byte)(0) != 0;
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
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (ipcharacterInfoList_.GetHashCode()));
					if (videoKeyInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_005a;
				case 4:
					num2 ^= ((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo.GetHashCode();
					goto IL_005a;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0077;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo.GetHashCode()));
						goto IL_0077;
					}
					IL_005a:
					num = 1;
					continue;
					IL_0077:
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
						goto __obf_state_1173_default;
			__obf_state_1173_3:
				((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(ipcharacterInfoList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberIpCharacterInfoMsg>)(_repeated_ipcharacterInfoList_codec));
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_1173_4;
				}
				goto IL_00a9;
			__obf_state_1173_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo));
				goto IL_0089;
			__obf_state_1173_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1173_0;
				}
				goto IL_0089;
			__obf_state_1173_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1173_5;
				}
				return;
			__obf_state_1173_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo));
				goto IL_00a9;
			__obf_state_1173_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a9:
				goto __obf_state_1173_1;
			IL_0089:
				goto __obf_state_1173_3;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo))))));
					goto IL_0026;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					num2 += ((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(ipcharacterInfoList_)).CalculateSize((FieldCodec<PlayerVtuberIpCharacterInfoMsg>)(_repeated_ipcharacterInfoList_codec));
					if (videoKeyInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo));
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterListInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1174_default;
			__obf_state_1174_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1174_2;
				}
				goto IL_008c;
			__obf_state_1174_3:
				((RetInfo)(((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberIPCharacterListInfoResp)(other)).RetInfo));
				goto IL_008c;
			__obf_state_1174_5:
				((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(ipcharacterInfoList_)).Add((IEnumerable<PlayerVtuberIpCharacterInfoMsg>)(other.ipcharacterInfoList_));
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1174_4;
				}
				goto IL_0081;
			__obf_state_1174_4:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1174_0;
				}
				goto IL_00d7;
			__obf_state_1174_0:
				((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_00d7;
			__obf_state_1174_8:
				((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterListInfoResp)(other)).VideoKeyInfo));
				goto IL_0081;
			__obf_state_1174_7:
				((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0119;
			__obf_state_1174_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1174_7;
				}
				goto IL_0119;
			__obf_state_1174_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0119:
				goto __obf_state_1174_3;
			IL_00d7:
				goto __obf_state_1174_8;
			IL_008c:
				goto __obf_state_1174_5;
			IL_0081:
				goto __obf_state_1174_1;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 6:
						num = ((num2 == (uint)(26)) ? 3 : 10);
						continue;
					case 7:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0075;
					case 3:
						if (videoKeyInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_006d;
					case 11:
						((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(ipcharacterInfoList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberIpCharacterInfoMsg>)(_repeated_ipcharacterInfoList_codec));
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo));
						break;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo));
						break;
					case 5:
						((ZoneVtuberIPCharacterListInfoResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_006d;
					case 1:
						num = ((num2 != (uint)18) ? 6 : 11);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 7 : 1);
						continue;
					case 0:
						{
							((ZoneVtuberIPCharacterListInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_0075;
						}
						IL_006d:
						num = 8;
						continue;
						IL_0075:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
