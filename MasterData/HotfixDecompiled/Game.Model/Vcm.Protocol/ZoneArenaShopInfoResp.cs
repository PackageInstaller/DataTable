namespace Vcm.Protocol
{
	public sealed class ZoneArenaShopInfoResp : IMessage<ZoneArenaShopInfoResp>, IMessage, IEquatable<ZoneArenaShopInfoResp>, IDeepCloneable<ZoneArenaShopInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaShopInfoResp> _parser = new MessageParser<ZoneArenaShopInfoResp>(() => new ZoneArenaShopInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ShopInfoFieldNumber = 2;

		private ChessCardShopInfo shopInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaShopInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1705688535), (-2088206810))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaShopInfoResp.Descriptor;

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
		public ZoneArenaShopInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopInfoResp(ZoneArenaShopInfoResp other)
		{
			int num = 2;
			ZoneArenaShopInfoResp zoneArenaShopInfoResp3 = default;
			ZoneArenaShopInfoResp zoneArenaShopInfoResp6 = default;
			object obj4 = default;
			ZoneArenaShopInfoResp zoneArenaShopInfoResp5 = default;
			ZoneArenaShopInfoResp zoneArenaShopInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaShopInfoResp zoneArenaShopInfoResp2;
				object obj2;
				ZoneArenaShopInfoResp zoneArenaShopInfoResp4;
				object obj3;
				switch (num)
				{
				case 4:
					zoneArenaShopInfoResp2 = zoneArenaShopInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 0:
					zoneArenaShopInfoResp6.retInfo_ = (RetInfo)obj4;
					if (other.shopInfo_ == null)
					{
						zoneArenaShopInfoResp5 = this;
						num = 6;
					}
					else
					{
						zoneArenaShopInfoResp5 = this;
						num = 3;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaShopInfoResp3 = this;
						num = 5;
					}
					else
					{
						zoneArenaShopInfoResp3 = this;
						num = 4;
					}
					break;
				case 3:
					zoneArenaShopInfoResp4 = zoneArenaShopInfoResp5;
					obj3 = ((ChessCardShopInfo)(other.shopInfo_)).Clone();
					goto IL_00c4;
				case 6:
					zoneArenaShopInfoResp4 = zoneArenaShopInfoResp5;
					obj3 = null;
					goto IL_00c4;
				case 5:
					zoneArenaShopInfoResp2 = zoneArenaShopInfoResp3;
					obj2 = null;
					goto IL_009d;
				case 1:
					{
						zoneArenaShopInfoResp.shopInfo_ = (ChessCardShopInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj3;
					zoneArenaShopInfoResp = zoneArenaShopInfoResp4;
					num = 1;
					break;
					IL_009d:
					obj4 = obj2;
					zoneArenaShopInfoResp6 = zoneArenaShopInfoResp2;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopInfoResp Clone()
		{
			return new ZoneArenaShopInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaShopInfoResp)(this)).Equals((ZoneArenaShopInfoResp)(other as ZoneArenaShopInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaShopInfoResp other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				case 4:
					num = (object.Equals(((ZoneArenaShopInfoResp)(this)).RetInfo, ((ZoneArenaShopInfoResp)(other)).RetInfo) ? 0 : 7);
					break;
				case 0:
					num = ((!object.Equals(((ZoneArenaShopInfoResp)(this)).ShopInfo, ((ZoneArenaShopInfoResp)(other)).ShopInfo)) ? 1 : 2);
					break;
				case 5:
					num = ((other == this) ? 6 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 4:
					num2 ^= ((ZoneArenaShopInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_00d3;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00d3;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaShopInfoResp)(this)).ShopInfo.GetHashCode()));
					goto IL_00a8;
				case 2:
					{
						if (shopInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00a8;
					}
					IL_00d3:
					num = 2;
					continue;
					IL_00a8:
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
						goto __obf_state_437_default;
			__obf_state_437_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopInfoResp)(this)).RetInfo));
				goto IL_00c1;
			__obf_state_437_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopInfoResp)(this)).ShopInfo));
				goto IL_0084;
			__obf_state_437_default:
				if (retInfo_ != null)
				{
					goto __obf_state_437_2;
				}
				goto IL_00c1;
			__obf_state_437_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_437_1:
				if (shopInfo_ != null)
				{
					goto __obf_state_437_3;
				}
				goto IL_0084;
			__obf_state_437_4:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_437_0;
					}
					return;
				}
			IL_0084:
				goto __obf_state_437_4;
			IL_00c1:
				goto __obf_state_437_1;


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
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (shopInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0057;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopInfoResp)(this)).ShopInfo));
					goto IL_0057;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopInfoResp)(this)).RetInfo))));
						goto IL_002e;
					}
					IL_0057:
					num = 5;
					continue;
					IL_002e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaShopInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_438_default;
			__obf_state_438_7:
				if (shopInfo_ == null)
				{
					goto __obf_state_438_8;
				}
				goto IL_0047;
			__obf_state_438_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_438_5;
				}
				goto IL_009b;
			__obf_state_438_0:
				((ChessCardShopInfo)(((ZoneArenaShopInfoResp)(this)).ShopInfo)).MergeFrom((ChessCardShopInfo)(((ZoneArenaShopInfoResp)(other)).ShopInfo));
				goto IL_0090;
			__obf_state_438_1:
				((RetInfo)(((ZoneArenaShopInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaShopInfoResp)(other)).RetInfo));
				goto IL_009b;
			__obf_state_438_5:
				if (retInfo_ == null)
				{
					goto __obf_state_438_6;
				}
				goto IL_0066;
			__obf_state_438_2:
				if (other.shopInfo_ != null)
				{
					goto __obf_state_438_7;
				}
				goto IL_0090;
			__obf_state_438_8:
				((ZoneArenaShopInfoResp)(this)).ShopInfo = (ChessCardShopInfo)(new ChessCardShopInfo());
				goto IL_0047;
			__obf_state_438_6:
				((ZoneArenaShopInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0066;
			__obf_state_438_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_438_2;
			IL_0066:
				goto __obf_state_438_1;
			IL_0090:
				goto __obf_state_438_4;
			IL_0047:
				goto __obf_state_438_0;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 == (uint)18) ? 4 : 7);
						continue;
					case 4:
						if (shopInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00b6;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0053;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopInfoResp)(this)).ShopInfo));
						break;
					case 1:
						((ZoneArenaShopInfoResp)(this)).ShopInfo = (ChessCardShopInfo)(new ChessCardShopInfo());
						goto IL_00b6;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopInfoResp)(this)).RetInfo));
						break;
					case 6:
						((ZoneArenaShopInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0053;
					default:
						{
							num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 0);
							continue;
						}
						IL_00b6:
						num = 3;
						continue;
						IL_0053:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
