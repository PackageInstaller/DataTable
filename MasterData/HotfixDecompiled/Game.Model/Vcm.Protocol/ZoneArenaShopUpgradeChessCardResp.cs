namespace Vcm.Protocol
{
	public sealed class ZoneArenaShopUpgradeChessCardResp : IMessage<ZoneArenaShopUpgradeChessCardResp>, IMessage, IEquatable<ZoneArenaShopUpgradeChessCardResp>, IDeepCloneable<ZoneArenaShopUpgradeChessCardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaShopUpgradeChessCardResp> _parser = new MessageParser<ZoneArenaShopUpgradeChessCardResp>(() => new ZoneArenaShopUpgradeChessCardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CardFieldNumber = 2;

		private ChessCardShopCardInfo card_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaShopUpgradeChessCardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaShopUpgradeChessCardResp.Descriptor;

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
		public ChessCardShopCardInfo Card
		{
			get
			{
				return card_;
			}
			set
			{
				card_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopUpgradeChessCardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopUpgradeChessCardResp(ZoneArenaShopUpgradeChessCardResp other)
		{
			int num = 5;
			ZoneArenaShopUpgradeChessCardResp zoneArenaShopUpgradeChessCardResp6 = default;
			ZoneArenaShopUpgradeChessCardResp zoneArenaShopUpgradeChessCardResp3 = default;
			ZoneArenaShopUpgradeChessCardResp zoneArenaShopUpgradeChessCardResp4 = default;
			object obj3 = default;
			ZoneArenaShopUpgradeChessCardResp zoneArenaShopUpgradeChessCardResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaShopUpgradeChessCardResp zoneArenaShopUpgradeChessCardResp5;
				object obj4;
				ZoneArenaShopUpgradeChessCardResp zoneArenaShopUpgradeChessCardResp2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaShopUpgradeChessCardResp6 = this;
						num = 1;
					}
					else
					{
						zoneArenaShopUpgradeChessCardResp6 = this;
						num = 3;
					}
					break;
				case 1:
					zoneArenaShopUpgradeChessCardResp5 = zoneArenaShopUpgradeChessCardResp6;
					obj4 = null;
					goto IL_009d;
				case 0:
					zoneArenaShopUpgradeChessCardResp2 = zoneArenaShopUpgradeChessCardResp3;
					obj2 = ((ChessCardShopCardInfo)(other.card_)).Clone();
					goto IL_00c4;
				case 3:
					zoneArenaShopUpgradeChessCardResp5 = zoneArenaShopUpgradeChessCardResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 2:
					zoneArenaShopUpgradeChessCardResp4.retInfo_ = (RetInfo)obj3;
					if (other.card_ == null)
					{
						zoneArenaShopUpgradeChessCardResp3 = this;
						num = 6;
					}
					else
					{
						zoneArenaShopUpgradeChessCardResp3 = this;
						num = 0;
					}
					break;
				case 6:
					zoneArenaShopUpgradeChessCardResp2 = zoneArenaShopUpgradeChessCardResp3;
					obj2 = null;
					goto IL_00c4;
				case 4:
					{
						zoneArenaShopUpgradeChessCardResp.card_ = (ChessCardShopCardInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj4;
					zoneArenaShopUpgradeChessCardResp4 = zoneArenaShopUpgradeChessCardResp5;
					num = 2;
					break;
					IL_00c4:
					obj = obj2;
					zoneArenaShopUpgradeChessCardResp = zoneArenaShopUpgradeChessCardResp2;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopUpgradeChessCardResp Clone()
		{
			return new ZoneArenaShopUpgradeChessCardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaShopUpgradeChessCardResp)(this)).Equals((ZoneArenaShopUpgradeChessCardResp)(other as ZoneArenaShopUpgradeChessCardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaShopUpgradeChessCardResp other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((ZoneArenaShopUpgradeChessCardResp)(this)).Card, ((ZoneArenaShopUpgradeChessCardResp)(other)).Card)) ? 5 : 4);
					break;
				case 1:
					num = (object.Equals(((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo, ((ZoneArenaShopUpgradeChessCardResp)(other)).RetInfo) ? 7 : 6);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 2 : 1);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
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
				case 5:
					if (card_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0072;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((ZoneArenaShopUpgradeChessCardResp)(this)).Card.GetHashCode();
					goto IL_0072;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00bb;
				case 2:
					{
						num2 ^= ((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo.GetHashCode();
						goto IL_00bb;
					}
					IL_00bb:
					num = 5;
					continue;
					IL_0072:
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
						goto __obf_state_445_default;
			__obf_state_445_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo));
				goto IL_00e1;
			__obf_state_445_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_445_3:
				if (_unknownFields != null)
				{
					goto __obf_state_445_0;
				}
				return;
			__obf_state_445_5:
				if (card_ != null)
				{
					goto __obf_state_445_4;
				}
				goto IL_002e;
			__obf_state_445_default:
				if (retInfo_ != null)
				{
					goto __obf_state_445_1;
				}
				goto IL_00e1;
			__obf_state_445_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaShopUpgradeChessCardResp)(this)).Card));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_445_3;
			IL_00e1:
				goto __obf_state_445_5;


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
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo))))));
					goto IL_00a1;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaShopUpgradeChessCardResp)(this)).Card))));
					goto IL_00ef;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00a1;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (card_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00ef;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00ef:
					num = 3;
					continue;
					IL_00a1:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaShopUpgradeChessCardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_446_default;
			__obf_state_446_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_446_2;
				}
				goto IL_00bc;
			__obf_state_446_6:
				((RetInfo)(((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaShopUpgradeChessCardResp)(other)).RetInfo));
				goto IL_00bc;
			__obf_state_446_8:
				((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00fb;
			__obf_state_446_0:
				if (card_ == null)
				{
					goto __obf_state_446_7;
				}
				goto IL_00d9;
			__obf_state_446_3:
				((ChessCardShopCardInfo)(((ZoneArenaShopUpgradeChessCardResp)(this)).Card)).MergeFrom((ChessCardShopCardInfo)(((ZoneArenaShopUpgradeChessCardResp)(other)).Card));
				goto IL_006b;
			__obf_state_446_7:
				((ZoneArenaShopUpgradeChessCardResp)(this)).Card = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
				goto IL_00d9;
			__obf_state_446_5:
				if (other.card_ != null)
				{
					goto __obf_state_446_0;
				}
				goto IL_006b;
			__obf_state_446_2:
				if (retInfo_ == null)
				{
					goto __obf_state_446_8;
				}
				goto IL_00fb;
			__obf_state_446_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006b:
				goto __obf_state_446_1;
			IL_00bc:
				goto __obf_state_446_5;
			IL_00d9:
				goto __obf_state_446_3;
			IL_00fb:
				goto __obf_state_446_6;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo));
						break;
					case 1:
						num = ((num2 == (uint)18) ? 7 : 5);
						continue;
					case 7:
						if (card_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00b1;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaShopUpgradeChessCardResp)(this)).Card));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 8);
						continue;
					case 9:
						((ZoneArenaShopUpgradeChessCardResp)(this)).Card = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
						goto IL_00b1;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						((ZoneArenaShopUpgradeChessCardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00a6;
					case 8:
						{
							if (retInfo_ == null)
							{
								num = 4;
								continue;
							}
							goto IL_00a6;
						}
						IL_00a6:
						num = 6;
						continue;
						IL_00b1:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
