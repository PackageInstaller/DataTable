namespace Vcm.Protocol
{
	public sealed class ZoneArenaShopRefreshItemResp : IMessage<ZoneArenaShopRefreshItemResp>, IMessage, IEquatable<ZoneArenaShopRefreshItemResp>, IDeepCloneable<ZoneArenaShopRefreshItemResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaShopRefreshItemResp> _parser = new MessageParser<ZoneArenaShopRefreshItemResp>(() => new ZoneArenaShopRefreshItemResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CardInfoFieldNumber = 2;

		private ChessCardShopCardInfo cardInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaShopRefreshItemResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaShopRefreshItemResp.Descriptor;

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
		public ChessCardShopCardInfo CardInfo
		{
			get
			{
				return cardInfo_;
			}
			set
			{
				cardInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopRefreshItemResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopRefreshItemResp(ZoneArenaShopRefreshItemResp other)
		{
			int num = 1;
			ZoneArenaShopRefreshItemResp zoneArenaShopRefreshItemResp3 = default;
			ZoneArenaShopRefreshItemResp zoneArenaShopRefreshItemResp6 = default;
			ZoneArenaShopRefreshItemResp zoneArenaShopRefreshItemResp2 = default;
			object obj2 = default;
			ZoneArenaShopRefreshItemResp zoneArenaShopRefreshItemResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaShopRefreshItemResp zoneArenaShopRefreshItemResp4;
				object obj3;
				ZoneArenaShopRefreshItemResp zoneArenaShopRefreshItemResp5;
				object obj4;
				switch (num)
				{
				case 0:
					zoneArenaShopRefreshItemResp4 = zoneArenaShopRefreshItemResp3;
					obj3 = null;
					goto IL_00ca;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaShopRefreshItemResp6 = this;
						num = 5;
					}
					else
					{
						zoneArenaShopRefreshItemResp6 = this;
						num = 4;
					}
					break;
				case 4:
					zoneArenaShopRefreshItemResp5 = zoneArenaShopRefreshItemResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a3;
				case 5:
					zoneArenaShopRefreshItemResp5 = zoneArenaShopRefreshItemResp6;
					obj4 = null;
					goto IL_00a3;
				case 2:
					zoneArenaShopRefreshItemResp4 = zoneArenaShopRefreshItemResp3;
					obj3 = ((ChessCardShopCardInfo)(other.cardInfo_)).Clone();
					goto IL_00ca;
				case 6:
					zoneArenaShopRefreshItemResp2.retInfo_ = (RetInfo)obj2;
					if (other.cardInfo_ == null)
					{
						zoneArenaShopRefreshItemResp3 = this;
						num = 0;
					}
					else
					{
						zoneArenaShopRefreshItemResp3 = this;
						num = 2;
					}
					break;
				case 3:
					{
						zoneArenaShopRefreshItemResp.cardInfo_ = (ChessCardShopCardInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00ca:
					obj = obj3;
					zoneArenaShopRefreshItemResp = zoneArenaShopRefreshItemResp4;
					num = 3;
					break;
					IL_00a3:
					obj2 = obj4;
					zoneArenaShopRefreshItemResp2 = zoneArenaShopRefreshItemResp5;
					num = 6;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopRefreshItemResp Clone()
		{
			return new ZoneArenaShopRefreshItemResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaShopRefreshItemResp)(this)).Equals((ZoneArenaShopRefreshItemResp)(other as ZoneArenaShopRefreshItemResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaShopRefreshItemResp other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (object.Equals(((ZoneArenaShopRefreshItemResp)(this)).CardInfo, ((ZoneArenaShopRefreshItemResp)(other)).CardInfo) ? 3 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneArenaShopRefreshItemResp)(this)).RetInfo, ((ZoneArenaShopRefreshItemResp)(other)).RetInfo) ? 6 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 2 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 3:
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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b2;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((ZoneArenaShopRefreshItemResp)(this)).CardInfo.GetHashCode();
					goto IL_004c;
				case 5:
					if (cardInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_004c;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneArenaShopRefreshItemResp)(this)).RetInfo.GetHashCode()));
						goto IL_00b2;
					}
					IL_00b2:
					num = 5;
					continue;
					IL_004c:
					num = 4;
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
						goto __obf_state_441_default;
			__obf_state_441_3:
				if (_unknownFields != null)
				{
					goto __obf_state_441_0;
				}
				return;
			__obf_state_441_default:
				if (retInfo_ != null)
				{
					goto __obf_state_441_4;
				}
				goto IL_004d;
			__obf_state_441_5:
				if (cardInfo_ != null)
				{
					goto __obf_state_441_1;
				}
				goto IL_00a8;
			__obf_state_441_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopRefreshItemResp)(this)).RetInfo));
				goto IL_004d;
			__obf_state_441_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_441_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopRefreshItemResp)(this)).CardInfo));
					goto IL_00a8;
				}
			IL_004d:
				goto __obf_state_441_5;
			IL_00a8:
				goto __obf_state_441_3;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopRefreshItemResp)(this)).RetInfo))));
					goto IL_005a;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopRefreshItemResp)(this)).CardInfo));
					goto IL_00d9;
				case 0:
					if (cardInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00d9;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_005a;
					}
					IL_00d9:
					num = 5;
					continue;
					IL_005a:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaShopRefreshItemResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_442_default;
			__obf_state_442_6:
				((ChessCardShopCardInfo)(((ZoneArenaShopRefreshItemResp)(this)).CardInfo)).MergeFrom((ChessCardShopCardInfo)(((ZoneArenaShopRefreshItemResp)(other)).CardInfo));
				goto IL_008b;
			__obf_state_442_4:
				((ZoneArenaShopRefreshItemResp)(this)).CardInfo = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
				goto IL_00bd;
			__obf_state_442_5:
				if (cardInfo_ == null)
				{
					goto __obf_state_442_4;
				}
				goto IL_00bd;
			__obf_state_442_2:
				if (retInfo_ == null)
				{
					goto __obf_state_442_3;
				}
				goto IL_012b;
			__obf_state_442_3:
				((ZoneArenaShopRefreshItemResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_012b;
			__obf_state_442_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_442_2;
				}
				goto IL_0115;
			__obf_state_442_8:
				((RetInfo)(((ZoneArenaShopRefreshItemResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaShopRefreshItemResp)(other)).RetInfo));
				goto IL_0115;
			__obf_state_442_0:
				if (other.cardInfo_ != null)
				{
					goto __obf_state_442_5;
				}
				goto IL_008b;
			__obf_state_442_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bd:
				goto __obf_state_442_6;
			IL_0115:
				goto __obf_state_442_0;
			IL_012b:
				goto __obf_state_442_8;
			IL_008b:
				goto __obf_state_442_7;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 == (uint)18) ? 4 : 6);
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 9);
						continue;
					case 4:
						if (cardInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_003b;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopRefreshItemResp)(this)).RetInfo));
						break;
					case 8:
						((ZoneArenaShopRefreshItemResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00df;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 9:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_00df;
					case 5:
						((ZoneArenaShopRefreshItemResp)(this)).CardInfo = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
						goto IL_003b;
					case 7:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopRefreshItemResp)(this)).CardInfo));
							break;
						}
						IL_003b:
						num = 7;
						continue;
						IL_00df:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
