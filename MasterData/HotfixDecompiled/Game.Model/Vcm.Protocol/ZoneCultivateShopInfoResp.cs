namespace Vcm.Protocol
{
	public sealed class ZoneCultivateShopInfoResp : IMessage<ZoneCultivateShopInfoResp>, IMessage, IEquatable<ZoneCultivateShopInfoResp>, IDeepCloneable<ZoneCultivateShopInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateShopInfoResp> _parser = new MessageParser<ZoneCultivateShopInfoResp>(() => new ZoneCultivateShopInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ChessCardShopInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateShopInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[78];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateShopInfoResp.Descriptor;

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
		public ZoneCultivateShopInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopInfoResp(ZoneCultivateShopInfoResp other)
		{
			int num = 6;
			ZoneCultivateShopInfoResp zoneCultivateShopInfoResp6 = default;
			ZoneCultivateShopInfoResp zoneCultivateShopInfoResp3 = default;
			ZoneCultivateShopInfoResp zoneCultivateShopInfoResp4 = default;
			object obj3 = default;
			ZoneCultivateShopInfoResp zoneCultivateShopInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateShopInfoResp zoneCultivateShopInfoResp5;
				object obj4;
				ZoneCultivateShopInfoResp zoneCultivateShopInfoResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateShopInfoResp5 = zoneCultivateShopInfoResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateShopInfoResp6 = this;
						num = 5;
					}
					else
					{
						zoneCultivateShopInfoResp6 = this;
						num = 2;
					}
					break;
				case 4:
					zoneCultivateShopInfoResp2 = zoneCultivateShopInfoResp3;
					obj2 = ((ChessCardShopInfo)(other.info_)).Clone();
					goto IL_00c4;
				case 5:
					zoneCultivateShopInfoResp5 = zoneCultivateShopInfoResp6;
					obj4 = null;
					goto IL_009d;
				case 3:
					zoneCultivateShopInfoResp4.retInfo_ = (RetInfo)obj3;
					if (other.info_ == null)
					{
						zoneCultivateShopInfoResp3 = this;
						num = 0;
					}
					else
					{
						zoneCultivateShopInfoResp3 = this;
						num = 4;
					}
					break;
				case 0:
					zoneCultivateShopInfoResp2 = zoneCultivateShopInfoResp3;
					obj2 = null;
					goto IL_00c4;
				case 1:
					{
						zoneCultivateShopInfoResp.info_ = (ChessCardShopInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj4;
					zoneCultivateShopInfoResp4 = zoneCultivateShopInfoResp5;
					num = 3;
					break;
					IL_00c4:
					obj = obj2;
					zoneCultivateShopInfoResp = zoneCultivateShopInfoResp2;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopInfoResp Clone()
		{
			return new ZoneCultivateShopInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateShopInfoResp)(this)).Equals((ZoneCultivateShopInfoResp)(other as ZoneCultivateShopInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateShopInfoResp other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneCultivateShopInfoResp)(this)).RetInfo, ((ZoneCultivateShopInfoResp)(other)).RetInfo) ? 2 : 3);
					break;
				case 2:
					num = (object.Equals(((ZoneCultivateShopInfoResp)(this)).Info, ((ZoneCultivateShopInfoResp)(other)).Info) ? 1 : 7);
					break;
				case 4:
					return (byte)(1) != 0;
				case 1:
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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0097;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((ZoneCultivateShopInfoResp)(this)).Info.GetHashCode();
					goto IL_00cd;
				case 1:
					num2 ^= ((ZoneCultivateShopInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0097;
				case 2:
					{
						if (info_ != null)
						{
							num = 4;
							continue;
						}
						goto IL_00cd;
					}
					IL_0097:
					num = 2;
					continue;
					IL_00cd:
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
						goto __obf_state_724_default;
			__obf_state_724_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_724_default:
				if (retInfo_ != null)
				{
					goto __obf_state_724_4;
				}
				goto IL_003c;
			__obf_state_724_5:
				if (_unknownFields != null)
				{
					goto __obf_state_724_2;
				}
				return;
			__obf_state_724_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateShopInfoResp)(this)).RetInfo));
				goto IL_003c;
			__obf_state_724_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateShopInfoResp)(this)).Info));
				goto IL_00c8;
			__obf_state_724_1:
				{
					if (info_ != null)
					{
						goto __obf_state_724_3;
					}
					goto IL_00c8;
				}
			IL_00c8:
				goto __obf_state_724_5;
			IL_003c:
				goto __obf_state_724_1;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateShopInfoResp)(this)).RetInfo))))));
					goto IL_0118;
				case 1:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0118;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateShopInfoResp)(this)).Info))));
					goto IL_002e;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0118:
					num = 1;
					continue;
					IL_002e:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateShopInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_725_default;
			__obf_state_725_5:
				((ZoneCultivateShopInfoResp)(this)).Info = (ChessCardShopInfo)(new ChessCardShopInfo());
				goto IL_0096;
			__obf_state_725_7:
				((ChessCardShopInfo)(((ZoneCultivateShopInfoResp)(this)).Info)).MergeFrom((ChessCardShopInfo)(((ZoneCultivateShopInfoResp)(other)).Info));
				goto IL_0077;
			__obf_state_725_6:
				if (retInfo_ == null)
				{
					goto __obf_state_725_3;
				}
				goto IL_00e3;
			__obf_state_725_4:
				if (info_ == null)
				{
					goto __obf_state_725_5;
				}
				goto IL_0096;
			__obf_state_725_8:
				if (other.info_ != null)
				{
					goto __obf_state_725_4;
				}
				goto IL_0077;
			__obf_state_725_1:
				((RetInfo)(((ZoneCultivateShopInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateShopInfoResp)(other)).RetInfo));
				goto IL_0103;
			__obf_state_725_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_725_6;
				}
				goto IL_0103;
			__obf_state_725_3:
				((ZoneCultivateShopInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00e3;
			__obf_state_725_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0103:
				goto __obf_state_725_8;
			IL_0077:
				goto __obf_state_725_0;
			IL_0096:
				goto __obf_state_725_7;
			IL_00e3:
				goto __obf_state_725_1;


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
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)18) ? 4 : 7);
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateShopInfoResp)(this)).Info));
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 8:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0068;
					default:
						num = ((num2 == (uint)(10)) ? 8 : 1);
						continue;
					case 2:
						((ZoneCultivateShopInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0068;
					case 0:
						((ZoneCultivateShopInfoResp)(this)).Info = (ChessCardShopInfo)(new ChessCardShopInfo());
						goto IL_0070;
					case 4:
						if (info_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0070;
					case 3:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateShopInfoResp)(this)).RetInfo));
							break;
						}
						IL_0070:
						num = 6;
						continue;
						IL_0068:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
