namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpHisotryDetailResp : IMessage<ZoneFightPvpHisotryDetailResp>, IMessage, IEquatable<ZoneFightPvpHisotryDetailResp>, IDeepCloneable<ZoneFightPvpHisotryDetailResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpHisotryDetailResp> _parser = new MessageParser<ZoneFightPvpHisotryDetailResp>(() => new ZoneFightPvpHisotryDetailResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int DetailInfoFieldNumber = 2;

		private PvpHistoryDetailInfo detailInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpHisotryDetailResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpHisotryDetailResp.Descriptor;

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
		public PvpHistoryDetailInfo DetailInfo
		{
			get
			{
				return detailInfo_;
			}
			set
			{
				detailInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHisotryDetailResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHisotryDetailResp(ZoneFightPvpHisotryDetailResp other)
		{
			int num = 4;
			ZoneFightPvpHisotryDetailResp zoneFightPvpHisotryDetailResp4 = default;
			ZoneFightPvpHisotryDetailResp zoneFightPvpHisotryDetailResp6 = default;
			object obj4 = default;
			ZoneFightPvpHisotryDetailResp zoneFightPvpHisotryDetailResp2 = default;
			ZoneFightPvpHisotryDetailResp zoneFightPvpHisotryDetailResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpHisotryDetailResp zoneFightPvpHisotryDetailResp3;
				object obj2;
				ZoneFightPvpHisotryDetailResp zoneFightPvpHisotryDetailResp5;
				object obj3;
				switch (num)
				{
				case 0:
					zoneFightPvpHisotryDetailResp3 = zoneFightPvpHisotryDetailResp4;
					obj2 = ((PvpHistoryDetailInfo)(other.detailInfo_)).Clone();
					goto IL_00c4;
				case 6:
					zoneFightPvpHisotryDetailResp6.retInfo_ = (RetInfo)obj4;
					if (other.detailInfo_ == null)
					{
						zoneFightPvpHisotryDetailResp4 = this;
						num = 2;
					}
					else
					{
						zoneFightPvpHisotryDetailResp4 = this;
						num = 0;
					}
					break;
				case 2:
					zoneFightPvpHisotryDetailResp3 = zoneFightPvpHisotryDetailResp4;
					obj2 = null;
					goto IL_00c4;
				case 1:
					zoneFightPvpHisotryDetailResp5 = zoneFightPvpHisotryDetailResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 5:
					zoneFightPvpHisotryDetailResp5 = zoneFightPvpHisotryDetailResp2;
					obj3 = null;
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPvpHisotryDetailResp2 = this;
						num = 5;
					}
					else
					{
						zoneFightPvpHisotryDetailResp2 = this;
						num = 1;
					}
					break;
				case 3:
					{
						zoneFightPvpHisotryDetailResp.detailInfo_ = (PvpHistoryDetailInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj2;
					zoneFightPvpHisotryDetailResp = zoneFightPvpHisotryDetailResp3;
					num = 3;
					break;
					IL_009d:
					obj4 = obj3;
					zoneFightPvpHisotryDetailResp6 = zoneFightPvpHisotryDetailResp5;
					num = 6;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHisotryDetailResp Clone()
		{
			return new ZoneFightPvpHisotryDetailResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpHisotryDetailResp)(this)).Equals((ZoneFightPvpHisotryDetailResp)(other as ZoneFightPvpHisotryDetailResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpHisotryDetailResp other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 1 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = (object.Equals(((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo, ((ZoneFightPvpHisotryDetailResp)(other)).DetailInfo) ? 6 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!object.Equals(((ZoneFightPvpHisotryDetailResp)(this)).RetInfo, ((ZoneFightPvpHisotryDetailResp)(other)).RetInfo)) ? 3 : 0);
					break;
				case 7:
					return (byte)(1) != 0;
				case 6:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_005f;
				case 1:
					if (detailInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0057;
				case 3:
					num2 ^= ((ZoneFightPvpHisotryDetailResp)(this)).RetInfo.GetHashCode();
					goto IL_005f;
				case 2:
					num2 ^= ((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo.GetHashCode();
					goto IL_0057;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_005f:
					num = 1;
					continue;
					IL_0057:
					num = 5;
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
						goto __obf_state_1074_default;
			__obf_state_1074_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpHisotryDetailResp)(this)).RetInfo));
				goto IL_006b;
			__obf_state_1074_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1074_3;
				}
				goto IL_006b;
			__obf_state_1074_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1074_2;
				}
				return;
			__obf_state_1074_1:
				if (detailInfo_ != null)
				{
					goto __obf_state_1074_4;
				}
				goto IL_0073;
			__obf_state_1074_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo));
				goto IL_0073;
			__obf_state_1074_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_006b:
				goto __obf_state_1074_1;
			IL_0073:
				goto __obf_state_1074_5;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo));
					goto IL_008e;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00dd;
				case 0:
					if (detailInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_008e;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpHisotryDetailResp)(this)).RetInfo));
					goto IL_00dd;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00dd:
					num = 0;
					continue;
					IL_008e:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpHisotryDetailResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1075_default;
			__obf_state_1075_8:
				((ZoneFightPvpHisotryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0136;
			__obf_state_1075_6:
				if (retInfo_ == null)
				{
					goto __obf_state_1075_8;
				}
				goto IL_0136;
			__obf_state_1075_5:
				if (detailInfo_ == null)
				{
					goto __obf_state_1075_0;
				}
				goto IL_0077;
			__obf_state_1075_2:
				((PvpHistoryDetailInfo)(((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo)).MergeFrom((PvpHistoryDetailInfo)(((ZoneFightPvpHisotryDetailResp)(other)).DetailInfo));
				goto IL_00c6;
			__obf_state_1075_3:
				if (other.detailInfo_ != null)
				{
					goto __obf_state_1075_5;
				}
				goto IL_00c6;
			__obf_state_1075_7:
				((RetInfo)(((ZoneFightPvpHisotryDetailResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpHisotryDetailResp)(other)).RetInfo));
				goto IL_003a;
			__obf_state_1075_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1075_6;
				}
				goto IL_003a;
			__obf_state_1075_0:
				((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo = (PvpHistoryDetailInfo)(new PvpHistoryDetailInfo());
				goto IL_0077;
			__obf_state_1075_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003a:
				goto __obf_state_1075_3;
			IL_0136:
				goto __obf_state_1075_7;
			IL_00c6:
				goto __obf_state_1075_4;
			IL_0077:
				goto __obf_state_1075_2;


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
					case 8:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0087;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpHisotryDetailResp)(this)).RetInfo));
						break;
					case 2:
						if (detailInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00c2;
					case 3:
						((ZoneFightPvpHisotryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0087;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 1:
						num = ((num2 != (uint)18) ? 4 : 2);
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 8 : 1);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo));
						break;
					case 5:
						{
							((ZoneFightPvpHisotryDetailResp)(this)).DetailInfo = (PvpHistoryDetailInfo)(new PvpHistoryDetailInfo());
							goto IL_00c2;
						}
						IL_0087:
						num = 9;
						continue;
						IL_00c2:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
