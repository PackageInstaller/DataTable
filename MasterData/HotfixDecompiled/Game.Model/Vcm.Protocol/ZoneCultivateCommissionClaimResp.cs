namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionClaimResp : IMessage<ZoneCultivateCommissionClaimResp>, IMessage, IEquatable<ZoneCultivateCommissionClaimResp>, IDeepCloneable<ZoneCultivateCommissionClaimResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionClaimResp> _parser = new MessageParser<ZoneCultivateCommissionClaimResp>(() => new ZoneCultivateCommissionClaimResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CommissionItemFieldNumber = 2;

		private ZoneCultivateCommissionItem commissionItem_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionClaimResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[163];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionClaimResp.Descriptor;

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
		public ZoneCultivateCommissionItem CommissionItem
		{
			get
			{
				return commissionItem_;
			}
			set
			{
				commissionItem_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionClaimResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionClaimResp(ZoneCultivateCommissionClaimResp other)
		{
			int num = 5;
			ZoneCultivateCommissionClaimResp zoneCultivateCommissionClaimResp6 = default;
			ZoneCultivateCommissionClaimResp zoneCultivateCommissionClaimResp3 = default;
			ZoneCultivateCommissionClaimResp zoneCultivateCommissionClaimResp4 = default;
			object obj3 = default;
			ZoneCultivateCommissionClaimResp zoneCultivateCommissionClaimResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCommissionClaimResp zoneCultivateCommissionClaimResp5;
				object obj4;
				ZoneCultivateCommissionClaimResp zoneCultivateCommissionClaimResp2;
				object obj2;
				switch (num)
				{
				case 6:
					zoneCultivateCommissionClaimResp5 = zoneCultivateCommissionClaimResp6;
					obj4 = null;
					goto IL_00c7;
				case 1:
					zoneCultivateCommissionClaimResp2 = zoneCultivateCommissionClaimResp3;
					obj2 = null;
					goto IL_00a0;
				case 0:
					zoneCultivateCommissionClaimResp4.retInfo_ = (RetInfo)obj3;
					if (other.commissionItem_ == null)
					{
						zoneCultivateCommissionClaimResp6 = this;
						num = 6;
					}
					else
					{
						zoneCultivateCommissionClaimResp6 = this;
						num = 4;
					}
					break;
				case 4:
					zoneCultivateCommissionClaimResp5 = zoneCultivateCommissionClaimResp6;
					obj4 = ((ZoneCultivateCommissionItem)(other.commissionItem_)).Clone();
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateCommissionClaimResp3 = this;
						num = 1;
					}
					else
					{
						zoneCultivateCommissionClaimResp3 = this;
						num = 3;
					}
					break;
				case 3:
					zoneCultivateCommissionClaimResp2 = zoneCultivateCommissionClaimResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 2:
					{
						zoneCultivateCommissionClaimResp.commissionItem_ = (ZoneCultivateCommissionItem)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj3 = obj2;
					zoneCultivateCommissionClaimResp4 = zoneCultivateCommissionClaimResp2;
					num = 0;
					break;
					IL_00c7:
					obj = obj4;
					zoneCultivateCommissionClaimResp = zoneCultivateCommissionClaimResp5;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionClaimResp Clone()
		{
			return new ZoneCultivateCommissionClaimResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionClaimResp)(this)).Equals((ZoneCultivateCommissionClaimResp)(other as ZoneCultivateCommissionClaimResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionClaimResp other)
		{
			int num = ((other != null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (object.Equals(((ZoneCultivateCommissionClaimResp)(this)).RetInfo, ((ZoneCultivateCommissionClaimResp)(other)).RetInfo) ? 7 : 5);
					break;
				case 7:
					num = (object.Equals(((ZoneCultivateCommissionClaimResp)(this)).CommissionItem, ((ZoneCultivateCommissionClaimResp)(other)).CommissionItem) ? 4 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneCultivateCommissionClaimResp)(this)).RetInfo.GetHashCode();
					goto IL_0078;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				case 1:
					num2 ^= ((ZoneCultivateCommissionClaimResp)(this)).CommissionItem.GetHashCode();
					goto IL_0060;
				case 0:
					{
						if (commissionItem_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0060;
					}
					IL_0060:
					num = 2;
					continue;
					IL_0078:
					num = 0;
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
						goto __obf_state_854_default;
			__obf_state_854_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionClaimResp)(this)).CommissionItem));
				goto IL_00a4;
			__obf_state_854_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionClaimResp)(this)).RetInfo));
				goto IL_00af;
			__obf_state_854_1:
				if (commissionItem_ != null)
				{
					goto __obf_state_854_2;
				}
				goto IL_00a4;
			__obf_state_854_default:
				if (retInfo_ != null)
				{
					goto __obf_state_854_5;
				}
				goto IL_00af;
			__obf_state_854_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_854_4:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_854_0;
					}
					return;
				}
			IL_00af:
				goto __obf_state_854_1;
			IL_00a4:
				goto __obf_state_854_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionClaimResp)(this)).RetInfo))));
					goto IL_0036;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionClaimResp)(this)).CommissionItem));
					goto IL_002e;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						if (commissionItem_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_002e;
					}
					IL_0036:
					num = 1;
					continue;
					IL_002e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionClaimResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_855_default;
			__obf_state_855_3:
				((ZoneCultivateCommissionItem)(((ZoneCultivateCommissionClaimResp)(this)).CommissionItem)).MergeFrom((ZoneCultivateCommissionItem)(((ZoneCultivateCommissionClaimResp)(other)).CommissionItem));
				goto IL_0079;
			__obf_state_855_7:
				((ZoneCultivateCommissionClaimResp)(this)).CommissionItem = (ZoneCultivateCommissionItem)(new ZoneCultivateCommissionItem());
				goto IL_011c;
			__obf_state_855_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_855_1;
				}
				goto IL_0037;
			__obf_state_855_8:
				if (commissionItem_ == null)
				{
					goto __obf_state_855_7;
				}
				goto IL_011c;
			__obf_state_855_5:
				((ZoneCultivateCommissionClaimResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0069;
			__obf_state_855_2:
				if (other.commissionItem_ != null)
				{
					goto __obf_state_855_8;
				}
				goto IL_0079;
			__obf_state_855_6:
				((RetInfo)(((ZoneCultivateCommissionClaimResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCommissionClaimResp)(other)).RetInfo));
				goto IL_0037;
			__obf_state_855_1:
				if (retInfo_ == null)
				{
					goto __obf_state_855_5;
				}
				goto IL_0069;
			__obf_state_855_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011c:
				goto __obf_state_855_3;
			IL_0069:
				goto __obf_state_855_6;
			IL_0079:
				goto __obf_state_855_4;
			IL_0037:
				goto __obf_state_855_2;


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
					default:
						num = ((num2 != (uint)(10)) ? 3 : 7);
						continue;
					case 2:
						if (commissionItem_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0075;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 7:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0063;
					case 9:
						((ZoneCultivateCommissionClaimResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0063;
					case 5:
						((ZoneCultivateCommissionClaimResp)(this)).CommissionItem = (ZoneCultivateCommissionItem)(new ZoneCultivateCommissionItem());
						goto IL_0075;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionClaimResp)(this)).RetInfo));
						break;
					case 3:
						num = ((num2 != (uint)18) ? 0 : 2);
						continue;
					case 1:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionClaimResp)(this)).CommissionItem));
							break;
						}
						IL_0063:
						num = 4;
						continue;
						IL_0075:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
