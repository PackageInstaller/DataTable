namespace Vcm.Protocol
{
	public sealed class ZoneCultivateShopRefreshItemResp : IMessage<ZoneCultivateShopRefreshItemResp>, IMessage, IEquatable<ZoneCultivateShopRefreshItemResp>, IDeepCloneable<ZoneCultivateShopRefreshItemResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateShopRefreshItemResp> _parser = new MessageParser<ZoneCultivateShopRefreshItemResp>(() => new ZoneCultivateShopRefreshItemResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CardFieldNumber = 2;

		private ChessCardShopCardInfo card_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateShopRefreshItemResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[80];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateShopRefreshItemResp.Descriptor;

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
		public ZoneCultivateShopRefreshItemResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopRefreshItemResp(ZoneCultivateShopRefreshItemResp other)
		{
			int num = 5;
			ZoneCultivateShopRefreshItemResp zoneCultivateShopRefreshItemResp5 = default;
			ZoneCultivateShopRefreshItemResp zoneCultivateShopRefreshItemResp6 = default;
			object obj4 = default;
			ZoneCultivateShopRefreshItemResp zoneCultivateShopRefreshItemResp3 = default;
			ZoneCultivateShopRefreshItemResp zoneCultivateShopRefreshItemResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateShopRefreshItemResp zoneCultivateShopRefreshItemResp4;
				object obj3;
				ZoneCultivateShopRefreshItemResp zoneCultivateShopRefreshItemResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateShopRefreshItemResp4 = zoneCultivateShopRefreshItemResp5;
					obj3 = null;
					goto IL_009d;
				case 0:
					zoneCultivateShopRefreshItemResp6.retInfo_ = (RetInfo)obj4;
					if (other.card_ == null)
					{
						zoneCultivateShopRefreshItemResp3 = this;
						num = 3;
					}
					else
					{
						zoneCultivateShopRefreshItemResp3 = this;
						num = 6;
					}
					break;
				case 6:
					zoneCultivateShopRefreshItemResp2 = zoneCultivateShopRefreshItemResp3;
					obj2 = ((ChessCardShopCardInfo)(other.card_)).Clone();
					goto IL_00c4;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateShopRefreshItemResp5 = this;
						num = 2;
					}
					else
					{
						zoneCultivateShopRefreshItemResp5 = this;
						num = 1;
					}
					break;
				case 1:
					zoneCultivateShopRefreshItemResp4 = zoneCultivateShopRefreshItemResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 3:
					zoneCultivateShopRefreshItemResp2 = zoneCultivateShopRefreshItemResp3;
					obj2 = null;
					goto IL_00c4;
				case 4:
					{
						zoneCultivateShopRefreshItemResp.card_ = (ChessCardShopCardInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj4 = obj3;
					zoneCultivateShopRefreshItemResp6 = zoneCultivateShopRefreshItemResp4;
					num = 0;
					break;
					IL_00c4:
					obj = obj2;
					zoneCultivateShopRefreshItemResp = zoneCultivateShopRefreshItemResp2;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopRefreshItemResp Clone()
		{
			return new ZoneCultivateShopRefreshItemResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateShopRefreshItemResp)(this)).Equals((ZoneCultivateShopRefreshItemResp)(other as ZoneCultivateShopRefreshItemResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateShopRefreshItemResp other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 5 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = (object.Equals(((ZoneCultivateShopRefreshItemResp)(this)).RetInfo, ((ZoneCultivateShopRefreshItemResp)(other)).RetInfo) ? 4 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!object.Equals(((ZoneCultivateShopRefreshItemResp)(this)).Card, ((ZoneCultivateShopRefreshItemResp)(other)).Card)) ? 6 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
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
					goto IL_00a1;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneCultivateShopRefreshItemResp)(this)).RetInfo.GetHashCode();
					goto IL_00a1;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (card_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateShopRefreshItemResp)(this)).Card.GetHashCode()));
						goto IL_0026;
					}
					IL_0026:
					num = 0;
					continue;
					IL_00a1:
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
						goto __obf_state_727_default;
			__obf_state_727_5:
				if (card_ != null)
				{
					goto __obf_state_727_1;
				}
				goto IL_0033;
			__obf_state_727_default:
				if (retInfo_ != null)
				{
					goto __obf_state_727_4;
				}
				goto IL_00e2;
			__obf_state_727_3:
				if (_unknownFields != null)
				{
					goto __obf_state_727_0;
				}
				return;
			__obf_state_727_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateShopRefreshItemResp)(this)).RetInfo));
				goto IL_00e2;
			__obf_state_727_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateShopRefreshItemResp)(this)).Card));
				goto IL_0033;
			__obf_state_727_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0033:
				goto __obf_state_727_3;
			IL_00e2:
				goto __obf_state_727_5;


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
				case 2:
					if (card_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00f2;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateShopRefreshItemResp)(this)).Card))))));
					goto IL_00f2;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0043;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateShopRefreshItemResp)(this)).RetInfo));
					goto IL_0043;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0043:
					num = 2;
					continue;
					IL_00f2:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateShopRefreshItemResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_728_default;
			__obf_state_728_2:
				((RetInfo)(((ZoneCultivateShopRefreshItemResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateShopRefreshItemResp)(other)).RetInfo));
				goto IL_0034;
			__obf_state_728_5:
				((ZoneCultivateShopRefreshItemResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00ae;
			__obf_state_728_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_728_6;
				}
				goto IL_0034;
			__obf_state_728_6:
				if (retInfo_ == null)
				{
					goto __obf_state_728_5;
				}
				goto IL_00ae;
			__obf_state_728_1:
				if (card_ == null)
				{
					goto __obf_state_728_3;
				}
				goto IL_00e4;
			__obf_state_728_7:
				if (other.card_ != null)
				{
					goto __obf_state_728_1;
				}
				goto IL_006e;
			__obf_state_728_4:
				((ChessCardShopCardInfo)(((ZoneCultivateShopRefreshItemResp)(this)).Card)).MergeFrom((ChessCardShopCardInfo)(((ZoneCultivateShopRefreshItemResp)(other)).Card));
				goto IL_006e;
			__obf_state_728_3:
				((ZoneCultivateShopRefreshItemResp)(this)).Card = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
				goto IL_00e4;
			__obf_state_728_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006e:
				goto __obf_state_728_8;
			IL_00ae:
				goto __obf_state_728_2;
			IL_00e4:
				goto __obf_state_728_4;
			IL_0034:
				goto __obf_state_728_7;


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
					case 4:
						if (card_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0087;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateShopRefreshItemResp)(this)).Card));
						break;
					case 5:
						((ZoneCultivateShopRefreshItemResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00e1;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateShopRefreshItemResp)(this)).RetInfo));
						break;
					case 1:
						num = ((num2 == (uint)18) ? 4 : 8);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 1);
						continue;
					case 0:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00e1;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 6:
						{
							((ZoneCultivateShopRefreshItemResp)(this)).Card = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
							goto IL_0087;
						}
						IL_00e1:
						num = 9;
						continue;
						IL_0087:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
