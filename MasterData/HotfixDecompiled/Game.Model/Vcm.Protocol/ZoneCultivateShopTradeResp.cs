namespace Vcm.Protocol
{
	public sealed class ZoneCultivateShopTradeResp : IMessage<ZoneCultivateShopTradeResp>, IMessage, IEquatable<ZoneCultivateShopTradeResp>, IDeepCloneable<ZoneCultivateShopTradeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateShopTradeResp> _parser = new MessageParser<ZoneCultivateShopTradeResp>(() => new ZoneCultivateShopTradeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ChessCardShopInfo info_;

		public const int AwardNotifyFieldNumber = 3;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateShopTradeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[82];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateShopTradeResp.Descriptor;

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
		public ChessCardShopInfo Info
		{
			get
			{
				return info_;
			}
			set
			{
				info_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AwardNotify AwardNotify
		{
			get
			{
				return awardNotify_;
			}
			set
			{
				awardNotify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopTradeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopTradeResp(ZoneCultivateShopTradeResp other)
		{
			int num = 3;
			ZoneCultivateShopTradeResp zoneCultivateShopTradeResp2 = default;
			ZoneCultivateShopTradeResp zoneCultivateShopTradeResp6 = default;
			ZoneCultivateShopTradeResp zoneCultivateShopTradeResp3 = default;
			object obj2 = default;
			ZoneCultivateShopTradeResp zoneCultivateShopTradeResp8 = default;
			ZoneCultivateShopTradeResp zoneCultivateShopTradeResp9 = default;
			object obj6 = default;
			ZoneCultivateShopTradeResp zoneCultivateShopTradeResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateShopTradeResp zoneCultivateShopTradeResp4;
				object obj3;
				ZoneCultivateShopTradeResp zoneCultivateShopTradeResp5;
				object obj4;
				ZoneCultivateShopTradeResp zoneCultivateShopTradeResp7;
				object obj5;
				switch (num)
				{
				case 9:
					zoneCultivateShopTradeResp4 = zoneCultivateShopTradeResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00eb;
				case 2:
					zoneCultivateShopTradeResp5 = zoneCultivateShopTradeResp6;
					obj4 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_013b;
				case 0:
					zoneCultivateShopTradeResp5 = zoneCultivateShopTradeResp6;
					obj4 = null;
					goto IL_013b;
				case 7:
					zoneCultivateShopTradeResp3.retInfo_ = (RetInfo)obj2;
					if (other.info_ == null)
					{
						zoneCultivateShopTradeResp8 = this;
						num = 8;
					}
					else
					{
						zoneCultivateShopTradeResp8 = this;
						num = 6;
					}
					break;
				case 1:
					zoneCultivateShopTradeResp4 = zoneCultivateShopTradeResp2;
					obj3 = null;
					goto IL_00eb;
				case 4:
					zoneCultivateShopTradeResp9.info_ = (ChessCardShopInfo)obj6;
					if (other.awardNotify_ == null)
					{
						zoneCultivateShopTradeResp6 = this;
						num = 0;
					}
					else
					{
						zoneCultivateShopTradeResp6 = this;
						num = 2;
					}
					break;
				case 8:
					zoneCultivateShopTradeResp7 = zoneCultivateShopTradeResp8;
					obj5 = null;
					goto IL_0112;
				case 6:
					zoneCultivateShopTradeResp7 = zoneCultivateShopTradeResp8;
					obj5 = ((ChessCardShopInfo)(other.info_)).Clone();
					goto IL_0112;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateShopTradeResp2 = this;
						num = 1;
					}
					else
					{
						zoneCultivateShopTradeResp2 = this;
						num = 9;
					}
					break;
				case 5:
					{
						zoneCultivateShopTradeResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00eb:
					obj2 = obj3;
					zoneCultivateShopTradeResp3 = zoneCultivateShopTradeResp4;
					num = 7;
					break;
					IL_0112:
					obj6 = obj5;
					zoneCultivateShopTradeResp9 = zoneCultivateShopTradeResp7;
					num = 4;
					break;
					IL_013b:
					obj = obj4;
					zoneCultivateShopTradeResp = zoneCultivateShopTradeResp5;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopTradeResp Clone()
		{
			return new ZoneCultivateShopTradeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateShopTradeResp)(this)).Equals((ZoneCultivateShopTradeResp)(other as ZoneCultivateShopTradeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateShopTradeResp other)
		{
			int num = ((other == null) ? 3 : 9);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((other != this) ? 4 : 5);
					break;
				case 7:
					num = (object.Equals(((ZoneCultivateShopTradeResp)(this)).Info, ((ZoneCultivateShopTradeResp)(other)).Info) ? 6 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneCultivateShopTradeResp)(this)).AwardNotify, ((ZoneCultivateShopTradeResp)(other)).AwardNotify) ? 1 : 0);
					break;
				case 8:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((!object.Equals(((ZoneCultivateShopTradeResp)(this)).RetInfo, ((ZoneCultivateShopTradeResp)(other)).RetInfo)) ? 2 : 7);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 ^= ((ZoneCultivateShopTradeResp)(this)).Info.GetHashCode();
					goto IL_0107;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((ZoneCultivateShopTradeResp)(this)).RetInfo.GetHashCode();
					goto IL_0090;
				case 0:
					if (awardNotify_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a6;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0090;
				case 5:
					if (info_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0107;
				case 2:
					{
						num2 ^= ((ZoneCultivateShopTradeResp)(this)).AwardNotify.GetHashCode();
						goto IL_00a6;
					}
					IL_0107:
					num = 0;
					continue;
					IL_00a6:
					num = 4;
					continue;
					IL_0090:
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
						goto __obf_state_729_default;
			__obf_state_729_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateShopTradeResp)(this)).AwardNotify));
				goto IL_0031;
			__obf_state_729_3:
				if (awardNotify_ != null)
				{
					goto __obf_state_729_2;
				}
				goto IL_0031;
			__obf_state_729_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateShopTradeResp)(this)).Info));
				goto IL_0149;
			__obf_state_729_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateShopTradeResp)(this)).RetInfo));
				goto IL_0079;
			__obf_state_729_default:
				if (retInfo_ != null)
				{
					goto __obf_state_729_1;
				}
				goto IL_0079;
			__obf_state_729_6:
				if (info_ != null)
				{
					goto __obf_state_729_7;
				}
				goto IL_0149;
			__obf_state_729_0:
				if (_unknownFields != null)
				{
					goto __obf_state_729_4;
				}
				return;
			__obf_state_729_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0031:
				goto __obf_state_729_0;
			IL_0079:
				goto __obf_state_729_6;
			IL_0149:
				goto __obf_state_729_3;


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
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateShopTradeResp)(this)).Info));
					goto IL_00f5;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateShopTradeResp)(this)).AwardNotify))));
					goto IL_014e;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateShopTradeResp)(this)).RetInfo));
					goto IL_008c;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00f5;
				case 6:
					if (awardNotify_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_014e;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_008c;
					}
					IL_014e:
					num = 4;
					continue;
					IL_008c:
					num = 5;
					continue;
					IL_00f5:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateShopTradeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_730_default;
			__obf_state_730_4:
				((ChessCardShopInfo)(((ZoneCultivateShopTradeResp)(this)).Info)).MergeFrom((ChessCardShopInfo)(((ZoneCultivateShopTradeResp)(other)).Info));
				goto IL_014d;
			__obf_state_730_11:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_730_6;
				}
				goto IL_0081;
			__obf_state_730_8:
				((ZoneCultivateShopTradeResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_00be;
			__obf_state_730_5:
				if (other.info_ != null)
				{
					goto __obf_state_730_0;
				}
				goto IL_014d;
			__obf_state_730_10:
				((RetInfo)(((ZoneCultivateShopTradeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateShopTradeResp)(other)).RetInfo));
				goto IL_00fc;
			__obf_state_730_3:
				((ZoneCultivateShopTradeResp)(this)).Info = (ChessCardShopInfo)(new ChessCardShopInfo());
				goto IL_012b;
			__obf_state_730_9:
				((ZoneCultivateShopTradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_016d;
			__obf_state_730_6:
				if (awardNotify_ == null)
				{
					goto __obf_state_730_8;
				}
				goto IL_00be;
			__obf_state_730_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_730_1;
				}
				goto IL_00fc;
			__obf_state_730_1:
				if (retInfo_ == null)
				{
					goto __obf_state_730_9;
				}
				goto IL_016d;
			__obf_state_730_0:
				if (info_ == null)
				{
					goto __obf_state_730_3;
				}
				goto IL_012b;
			__obf_state_730_12:
				((AwardNotify)(((ZoneCultivateShopTradeResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneCultivateShopTradeResp)(other)).AwardNotify));
				goto IL_0081;
			__obf_state_730_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00be:
				goto __obf_state_730_12;
			IL_014d:
				goto __obf_state_730_11;
			IL_0081:
				goto __obf_state_730_7;
			IL_016d:
				goto __obf_state_730_10;
			IL_012b:
				goto __obf_state_730_4;
			IL_00fc:
				goto __obf_state_730_5;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0116;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 1);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateShopTradeResp)(this)).RetInfo));
						break;
					case 1:
						num = ((num2 == (uint)18) ? 13 : 10);
						continue;
					case 3:
						if (awardNotify_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0068;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateShopTradeResp)(this)).Info));
						break;
					case 13:
						if (info_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_004b;
					case 8:
						((ZoneCultivateShopTradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0116;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateShopTradeResp)(this)).AwardNotify));
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 6:
						((ZoneCultivateShopTradeResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0068;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCultivateShopTradeResp)(this)).Info = (ChessCardShopInfo)(new ChessCardShopInfo());
						goto IL_004b;
					case 10:
						{
							num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 11 : 3);
							continue;
						}
						IL_0116:
						num = 0;
						continue;
						IL_004b:
						num = 7;
						continue;
						IL_0068:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
