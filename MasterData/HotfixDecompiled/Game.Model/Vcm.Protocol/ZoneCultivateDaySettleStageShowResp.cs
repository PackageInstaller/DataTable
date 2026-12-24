namespace Vcm.Protocol
{
	public sealed class ZoneCultivateDaySettleStageShowResp : IMessage<ZoneCultivateDaySettleStageShowResp>, IMessage, IEquatable<ZoneCultivateDaySettleStageShowResp>, IDeepCloneable<ZoneCultivateDaySettleStageShowResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateDaySettleStageShowResp> _parser = new MessageParser<ZoneCultivateDaySettleStageShowResp>(() => new ZoneCultivateDaySettleStageShowResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneCultivateDaySettleStageShowInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateDaySettleStageShowResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[64];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateDaySettleStageShowResp.Descriptor;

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
		public ZoneCultivateDaySettleStageShowInfo Info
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
		public ZoneCultivateDaySettleStageShowResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowResp(ZoneCultivateDaySettleStageShowResp other)
		{
			int num = 4;
			ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp6 = default;
			ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp4 = default;
			object obj3 = default;
			ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp3 = default;
			ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp5;
				object obj4;
				ZoneCultivateDaySettleStageShowResp zoneCultivateDaySettleStageShowResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCultivateDaySettleStageShowResp5 = zoneCultivateDaySettleStageShowResp6;
					obj4 = null;
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateDaySettleStageShowResp6 = this;
						num = 1;
					}
					else
					{
						zoneCultivateDaySettleStageShowResp6 = this;
						num = 5;
					}
					break;
				case 5:
					zoneCultivateDaySettleStageShowResp5 = zoneCultivateDaySettleStageShowResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 0:
					zoneCultivateDaySettleStageShowResp4.retInfo_ = (RetInfo)obj3;
					if (other.info_ == null)
					{
						zoneCultivateDaySettleStageShowResp3 = this;
						num = 2;
					}
					else
					{
						zoneCultivateDaySettleStageShowResp3 = this;
						num = 6;
					}
					break;
				case 2:
					zoneCultivateDaySettleStageShowResp2 = zoneCultivateDaySettleStageShowResp3;
					obj2 = null;
					goto IL_00c4;
				case 6:
					zoneCultivateDaySettleStageShowResp2 = zoneCultivateDaySettleStageShowResp3;
					obj2 = ((ZoneCultivateDaySettleStageShowInfo)(other.info_)).Clone();
					goto IL_00c4;
				case 3:
					{
						zoneCultivateDaySettleStageShowResp.info_ = (ZoneCultivateDaySettleStageShowInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj2;
					zoneCultivateDaySettleStageShowResp = zoneCultivateDaySettleStageShowResp2;
					num = 3;
					break;
					IL_009d:
					obj3 = obj4;
					zoneCultivateDaySettleStageShowResp4 = zoneCultivateDaySettleStageShowResp5;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowResp Clone()
		{
			return new ZoneCultivateDaySettleStageShowResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateDaySettleStageShowResp)(this)).Equals((ZoneCultivateDaySettleStageShowResp)(other as ZoneCultivateDaySettleStageShowResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateDaySettleStageShowResp other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				case 2:
					num = (object.Equals(((ZoneCultivateDaySettleStageShowResp)(this)).Info, ((ZoneCultivateDaySettleStageShowResp)(other)).Info) ? 3 : 0);
					break;
				case 4:
					num = (object.Equals(((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo, ((ZoneCultivateDaySettleStageShowResp)(other)).RetInfo) ? 2 : 1);
					break;
				case 7:
					num = ((other == this) ? 6 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00c8;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_008f;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo.GetHashCode()));
					goto IL_00c8;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDaySettleStageShowResp)(this)).Info.GetHashCode()));
					goto IL_008f;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008f:
					num = 5;
					continue;
					IL_00c8:
					num = 2;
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
						goto __obf_state_710_default;
			__obf_state_710_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo));
				goto IL_009d;
			__obf_state_710_4:
				if (_unknownFields != null)
				{
					goto __obf_state_710_0;
				}
				return;
			__obf_state_710_default:
				if (retInfo_ != null)
				{
					goto __obf_state_710_3;
				}
				goto IL_009d;
			__obf_state_710_5:
				if (info_ != null)
				{
					goto __obf_state_710_1;
				}
				goto IL_002e;
			__obf_state_710_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_710_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateDaySettleStageShowResp)(this)).Info));
					goto IL_002e;
				}
			IL_009d:
				goto __obf_state_710_5;
			IL_002e:
				goto __obf_state_710_4;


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
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 0:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0047;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateDaySettleStageShowResp)(this)).Info));
					goto IL_0047;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo));
					goto IL_0026;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0026:
					num = 0;
					continue;
					IL_0047:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateDaySettleStageShowResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_711_default;
			__obf_state_711_8:
				if (info_ == null)
				{
					goto __obf_state_711_0;
				}
				goto IL_009a;
			__obf_state_711_0:
				((ZoneCultivateDaySettleStageShowResp)(this)).Info = (ZoneCultivateDaySettleStageShowInfo)(new ZoneCultivateDaySettleStageShowInfo());
				goto IL_009a;
			__obf_state_711_1:
				if (retInfo_ == null)
				{
					goto __obf_state_711_7;
				}
				goto IL_012b;
			__obf_state_711_3:
				((RetInfo)(((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateDaySettleStageShowResp)(other)).RetInfo));
				goto IL_006f;
			__obf_state_711_2:
				((ZoneCultivateDaySettleStageShowInfo)(((ZoneCultivateDaySettleStageShowResp)(this)).Info)).MergeFrom((ZoneCultivateDaySettleStageShowInfo)(((ZoneCultivateDaySettleStageShowResp)(other)).Info));
				goto IL_0084;
			__obf_state_711_7:
				((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_012b;
			__obf_state_711_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_711_1;
				}
				goto IL_006f;
			__obf_state_711_6:
				if (other.info_ != null)
				{
					goto __obf_state_711_8;
				}
				goto IL_0084;
			__obf_state_711_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0084:
				goto __obf_state_711_4;
			IL_006f:
				goto __obf_state_711_6;
			IL_009a:
				goto __obf_state_711_2;
			IL_012b:
				goto __obf_state_711_3;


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
					case 6:
						((ZoneCultivateDaySettleStageShowResp)(this)).Info = (ZoneCultivateDaySettleStageShowInfo)(new ZoneCultivateDaySettleStageShowInfo());
						goto IL_006c;
					case 4:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00b1;
					case 1:
						((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00b1;
					case 9:
						num = ((num2 == (uint)18) ? 0 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateDaySettleStageShowResp)(this)).RetInfo));
						break;
					case 0:
						if (info_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_006c;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateDaySettleStageShowResp)(this)).Info));
						break;
					default:
						{
							num = ((num2 == (uint)(10)) ? 4 : 9);
							continue;
						}
						IL_006c:
						num = 7;
						continue;
						IL_00b1:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
