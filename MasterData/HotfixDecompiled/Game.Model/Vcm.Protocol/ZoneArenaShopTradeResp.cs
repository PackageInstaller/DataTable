namespace Vcm.Protocol
{
	public sealed class ZoneArenaShopTradeResp : IMessage<ZoneArenaShopTradeResp>, IMessage, IEquatable<ZoneArenaShopTradeResp>, IDeepCloneable<ZoneArenaShopTradeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaShopTradeResp> _parser = new MessageParser<ZoneArenaShopTradeResp>(() => new ZoneArenaShopTradeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ShopInfoFieldNumber = 2;

		private ChessCardShopInfo shopInfo_;

		public const int AwardNotifyFieldNumber = 3;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaShopTradeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[ExprUtility.Add((2138361805), (-2138361779))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaShopTradeResp.Descriptor;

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
		public ChessCardShopInfo ShopInfo
		{
			get
			{
				return shopInfo_;
			}
			set
			{
				shopInfo_ = value;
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
		public ZoneArenaShopTradeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopTradeResp(ZoneArenaShopTradeResp other)
		{
			int num = 8;
			ZoneArenaShopTradeResp zoneArenaShopTradeResp6 = default;
			ZoneArenaShopTradeResp zoneArenaShopTradeResp4 = default;
			object obj3 = default;
			ZoneArenaShopTradeResp zoneArenaShopTradeResp7 = default;
			ZoneArenaShopTradeResp zoneArenaShopTradeResp3 = default;
			ZoneArenaShopTradeResp zoneArenaShopTradeResp2 = default;
			object obj2 = default;
			ZoneArenaShopTradeResp zoneArenaShopTradeResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaShopTradeResp zoneArenaShopTradeResp9;
				object obj6;
				ZoneArenaShopTradeResp zoneArenaShopTradeResp5;
				object obj4;
				ZoneArenaShopTradeResp zoneArenaShopTradeResp8;
				object obj5;
				switch (num)
				{
				case 0:
					zoneArenaShopTradeResp9 = zoneArenaShopTradeResp6;
					obj6 = ((ChessCardShopInfo)(other.shopInfo_)).Clone();
					goto IL_0112;
				case 1:
					zoneArenaShopTradeResp4.retInfo_ = (RetInfo)obj3;
					if (other.shopInfo_ == null)
					{
						zoneArenaShopTradeResp6 = this;
						num = 5;
					}
					else
					{
						zoneArenaShopTradeResp6 = this;
						num = 0;
					}
					break;
				case 6:
					zoneArenaShopTradeResp5 = zoneArenaShopTradeResp7;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00eb;
				case 5:
					zoneArenaShopTradeResp9 = zoneArenaShopTradeResp6;
					obj6 = null;
					goto IL_0112;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaShopTradeResp7 = this;
						num = 7;
					}
					else
					{
						zoneArenaShopTradeResp7 = this;
						num = 6;
					}
					break;
				case 2:
					zoneArenaShopTradeResp8 = zoneArenaShopTradeResp3;
					obj5 = null;
					goto IL_013b;
				case 4:
					zoneArenaShopTradeResp8 = zoneArenaShopTradeResp3;
					obj5 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_013b;
				case 7:
					zoneArenaShopTradeResp5 = zoneArenaShopTradeResp7;
					obj4 = null;
					goto IL_00eb;
				case 9:
					zoneArenaShopTradeResp2.shopInfo_ = (ChessCardShopInfo)obj2;
					if (other.awardNotify_ == null)
					{
						zoneArenaShopTradeResp3 = this;
						num = 2;
					}
					else
					{
						zoneArenaShopTradeResp3 = this;
						num = 4;
					}
					break;
				case 3:
					{
						zoneArenaShopTradeResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00eb:
					obj3 = obj4;
					zoneArenaShopTradeResp4 = zoneArenaShopTradeResp5;
					num = 1;
					break;
					IL_013b:
					obj = obj5;
					zoneArenaShopTradeResp = zoneArenaShopTradeResp8;
					num = 3;
					break;
					IL_0112:
					obj2 = obj6;
					zoneArenaShopTradeResp2 = zoneArenaShopTradeResp9;
					num = 9;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopTradeResp Clone()
		{
			return new ZoneArenaShopTradeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaShopTradeResp)(this)).Equals((ZoneArenaShopTradeResp)(other as ZoneArenaShopTradeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaShopTradeResp other)
		{
			int num = ((other == null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((!object.Equals(((ZoneArenaShopTradeResp)(this)).ShopInfo, ((ZoneArenaShopTradeResp)(other)).ShopInfo)) ? 4 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = (object.Equals(((ZoneArenaShopTradeResp)(this)).RetInfo, ((ZoneArenaShopTradeResp)(other)).RetInfo) ? 9 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 0 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (object.Equals(((ZoneArenaShopTradeResp)(this)).AwardNotify, ((ZoneArenaShopTradeResp)(other)).AwardNotify) ? 1 : 8);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 ^= ((ZoneArenaShopTradeResp)(this)).ShopInfo.GetHashCode();
					goto IL_00ad;
				case 0:
					if (shopInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00ad;
				case 6:
					if (awardNotify_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaShopTradeResp)(this)).AwardNotify.GetHashCode()));
					goto IL_0031;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00e1;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneArenaShopTradeResp)(this)).RetInfo.GetHashCode()));
						goto IL_00e1;
					}
					IL_00e1:
					num = 0;
					continue;
					IL_00ad:
					num = 6;
					continue;
					IL_0031:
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
			int num = 2;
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
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopTradeResp)(this)).RetInfo));
					goto IL_004e;
				case 5:
					if (shopInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0056;
				case 6:
					if (awardNotify_ != null)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopTradeResp)(this)).ShopInfo));
					goto IL_0056;
				default:
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_004e;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopTradeResp)(this)).AwardNotify));
						break;
					}
					IL_004e:
					num = 5;
					continue;
					IL_0056:
					num = 6;
					continue;
				}
				num = 4;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_014b;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopTradeResp)(this)).RetInfo))));
					goto IL_014b;
				case 1:
					if (shopInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_005a;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopTradeResp)(this)).ShopInfo));
					goto IL_005a;
				case 4:
					if (awardNotify_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopTradeResp)(this)).AwardNotify));
						goto IL_0036;
					}
					IL_0036:
					num = 3;
					continue;
					IL_014b:
					num = 1;
					continue;
					IL_005a:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaShopTradeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_443_default;
			__obf_state_443_3:
				((ZoneArenaShopTradeResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_01ac;
			__obf_state_443_11:
				((ZoneArenaShopTradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0067;
			__obf_state_443_2:
				((ChessCardShopInfo)(((ZoneArenaShopTradeResp)(this)).ShopInfo)).MergeFrom((ChessCardShopInfo)(((ZoneArenaShopTradeResp)(other)).ShopInfo));
				goto IL_01c7;
			__obf_state_443_6:
				if (other.shopInfo_ != null)
				{
					goto __obf_state_443_10;
				}
				goto IL_01c7;
			__obf_state_443_12:
				if (awardNotify_ == null)
				{
					goto __obf_state_443_3;
				}
				goto IL_01ac;
			__obf_state_443_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_443_8;
				}
				goto IL_0181;
			__obf_state_443_8:
				if (retInfo_ == null)
				{
					goto __obf_state_443_11;
				}
				goto IL_0067;
			__obf_state_443_1:
				((AwardNotify)(((ZoneArenaShopTradeResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneArenaShopTradeResp)(other)).AwardNotify));
				goto IL_00c3;
			__obf_state_443_10:
				if (shopInfo_ == null)
				{
					goto __obf_state_443_4;
				}
				goto IL_00e6;
			__obf_state_443_0:
				((RetInfo)(((ZoneArenaShopTradeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaShopTradeResp)(other)).RetInfo));
				goto IL_0181;
			__obf_state_443_4:
				((ZoneArenaShopTradeResp)(this)).ShopInfo = (ChessCardShopInfo)(new ChessCardShopInfo());
				goto IL_00e6;
			__obf_state_443_9:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_443_12;
				}
				goto IL_00c3;
			__obf_state_443_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01c7:
				goto __obf_state_443_9;
			IL_00e6:
				goto __obf_state_443_2;
			IL_00c3:
				goto __obf_state_443_7;
			IL_0067:
				goto __obf_state_443_0;
			IL_0181:
				goto __obf_state_443_6;
			IL_01ac:
				goto __obf_state_443_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (shopInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_00d3;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneArenaShopTradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_018b;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 12);
						continue;
					case 9:
						num = ((num2 == (uint)(26)) ? 2 : 11);
						continue;
					case 12:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_018b;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopTradeResp)(this)).RetInfo));
						break;
					case 10:
						((ZoneArenaShopTradeResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_004b;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopTradeResp)(this)).AwardNotify));
						break;
					case 1:
						num = ((num2 != (uint)18) ? 9 : 4);
						continue;
					case 0:
						((ZoneArenaShopTradeResp)(this)).ShopInfo = (ChessCardShopInfo)(new ChessCardShopInfo());
						goto IL_00d3;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopTradeResp)(this)).ShopInfo));
						break;
					case 2:
						{
							if (awardNotify_ == null)
							{
								num = 10;
								continue;
							}
							goto IL_004b;
						}
						IL_004b:
						num = 8;
						continue;
						IL_00d3:
						num = 13;
						continue;
						IL_018b:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
