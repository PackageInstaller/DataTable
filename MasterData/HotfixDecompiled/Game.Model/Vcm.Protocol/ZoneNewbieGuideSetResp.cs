namespace Vcm.Protocol
{
	public sealed class ZoneNewbieGuideSetResp : IMessage<ZoneNewbieGuideSetResp>, IMessage, IEquatable<ZoneNewbieGuideSetResp>, IDeepCloneable<ZoneNewbieGuideSetResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneNewbieGuideSetResp> _parser = new MessageParser<ZoneNewbieGuideSetResp>(() => new ZoneNewbieGuideSetResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int NewbieGuideCompeteFlagFieldNumber = 2;

		private ByteString newbieGuideCompeteFlag_;

		public const int NewbieGuideListFieldNumber = 3;

		private static readonly FieldCodec<NewbieGuideMsg> _repeated_newbieGuideList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<NewbieGuideMsg>)(NewbieGuideMsg.Parser));

		private readonly RepeatedField<NewbieGuideMsg> newbieGuideList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneNewbieGuideSetResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneNewbieGuideSetResp.Descriptor;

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
		public ByteString NewbieGuideCompeteFlag
		{
			get
			{
				return newbieGuideCompeteFlag_;
			}
			set
			{
				newbieGuideCompeteFlag_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<NewbieGuideMsg> NewbieGuideList => newbieGuideList_;

		[DebuggerNonUserCode]
		public ZoneNewbieGuideSetResp()
		{
			newbieGuideCompeteFlag_ = ByteString.Empty;
			newbieGuideList_ = new RepeatedField<NewbieGuideMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneNewbieGuideSetResp(ZoneNewbieGuideSetResp other)
		{
			int num = 3;
			ZoneNewbieGuideSetResp zoneNewbieGuideSetResp3 = default;
			ZoneNewbieGuideSetResp zoneNewbieGuideSetResp = default;
			object obj = default;
			while (true)
			{
				ZoneNewbieGuideSetResp zoneNewbieGuideSetResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneNewbieGuideSetResp2 = zoneNewbieGuideSetResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneNewbieGuideSetResp2 = zoneNewbieGuideSetResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneNewbieGuideSetResp.retInfo_ = (RetInfo)obj;
						newbieGuideCompeteFlag_ = other.newbieGuideCompeteFlag_;
						newbieGuideList_ = ((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneNewbieGuideSetResp = zoneNewbieGuideSetResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneNewbieGuideSetResp3 = this;
					num = 2;
				}
				else
				{
					zoneNewbieGuideSetResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneNewbieGuideSetResp Clone()
		{
			return new ZoneNewbieGuideSetResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneNewbieGuideSetResp)(this)).Equals((ZoneNewbieGuideSetResp)(other as ZoneNewbieGuideSetResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneNewbieGuideSetResp other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (object.Equals(((ZoneNewbieGuideSetResp)(this)).RetInfo, ((ZoneNewbieGuideSetResp)(other)).RetInfo) ? 0 : 4);
					break;
				case 6:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 6 : 3);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Equals((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_))) ? 7 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((ByteString)(((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag) != (ByteString)(((ZoneNewbieGuideSetResp)(other)).NewbieGuideCompeteFlag) ? 9 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 8:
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
					num2 ^= newbieGuideList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag.GetHashCode();
					goto IL_0029;
				case 4:
					if (((ByteString)(((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag)).Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0029;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00a5;
				case 0:
					{
						num2 ^= ((ZoneNewbieGuideSetResp)(this)).RetInfo.GetHashCode();
						goto IL_00a5;
					}
					IL_00a5:
					num = 4;
					continue;
					IL_0029:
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
						goto __obf_state_531_default;
			__obf_state_531_1:
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).WriteTo(ref output, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_531_0;
				}
				return;
			__obf_state_531_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneNewbieGuideSetResp)(this)).RetInfo));
				goto IL_0029;
			__obf_state_531_3:
				if (((ByteString)(((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag)).Length != 0)
				{
					goto __obf_state_531_4;
				}
				goto IL_0031;
			__obf_state_531_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag));
				goto IL_0031;
			__obf_state_531_default:
				if (retInfo_ != null)
				{
					goto __obf_state_531_5;
				}
				goto IL_0029;
			__obf_state_531_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0029:
				goto __obf_state_531_3;
			IL_0031:
				goto __obf_state_531_1;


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
					num2 += ((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).CalculateSize((FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((ByteString)(((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag)).Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0107;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0096;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag))));
					goto IL_0107;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneNewbieGuideSetResp)(this)).RetInfo));
						goto IL_0096;
					}
					IL_0107:
					num = 2;
					continue;
					IL_0096:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneNewbieGuideSetResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_532_default;
			__obf_state_532_3:
				if (((ByteString)(((ZoneNewbieGuideSetResp)(other)).NewbieGuideCompeteFlag)).Length != 0)
				{
					goto __obf_state_532_0;
				}
				goto IL_0055;
			__obf_state_532_2:
				if (retInfo_ == null)
				{
					goto __obf_state_532_1;
				}
				goto IL_00b5;
			__obf_state_532_5:
				((RetInfo)(((ZoneNewbieGuideSetResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneNewbieGuideSetResp)(other)).RetInfo));
				goto IL_0045;
			__obf_state_532_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_532_2;
				}
				goto IL_0045;
			__obf_state_532_1:
				((ZoneNewbieGuideSetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00b5;
			__obf_state_532_0:
				((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag = (ByteString)(((ZoneNewbieGuideSetResp)(other)).NewbieGuideCompeteFlag);
				goto IL_0055;
			__obf_state_532_4:
				{
					((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Add((IEnumerable<NewbieGuideMsg>)(other.newbieGuideList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0045:
				goto __obf_state_532_3;
			IL_0055:
				goto __obf_state_532_4;
			IL_00b5:
				goto __obf_state_532_5;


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
					case 9:
						if (retInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_00a6;
					case 6:
						((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).AddEntriesFrom(ref input, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
						break;
					case 7:
						((ZoneNewbieGuideSetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00a6;
					default:
						num = ((num2 != (uint)(10)) ? 5 : 9);
						continue;
					case 0:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 6 : 8);
						continue;
					case 5:
						num = ((num2 == (uint)18) ? 4 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneNewbieGuideSetResp)(this)).RetInfo));
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							((ZoneNewbieGuideSetResp)(this)).NewbieGuideCompeteFlag = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
							break;
						}
						IL_00a6:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
