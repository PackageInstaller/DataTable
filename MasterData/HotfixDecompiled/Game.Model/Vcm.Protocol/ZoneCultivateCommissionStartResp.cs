namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionStartResp : IMessage<ZoneCultivateCommissionStartResp>, IMessage, IEquatable<ZoneCultivateCommissionStartResp>, IDeepCloneable<ZoneCultivateCommissionStartResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionStartResp> _parser = new MessageParser<ZoneCultivateCommissionStartResp>(() => new ZoneCultivateCommissionStartResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CommissionItemFieldNumber = 2;

		private ZoneCultivateCommissionItem commissionItem_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionStartResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[159];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionStartResp.Descriptor;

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
		public ZoneCultivateCommissionStartResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionStartResp(ZoneCultivateCommissionStartResp other)
		{
			int num = 6;
			ZoneCultivateCommissionStartResp zoneCultivateCommissionStartResp2 = default;
			ZoneCultivateCommissionStartResp zoneCultivateCommissionStartResp4 = default;
			ZoneCultivateCommissionStartResp zoneCultivateCommissionStartResp6 = default;
			object obj4 = default;
			ZoneCultivateCommissionStartResp zoneCultivateCommissionStartResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCommissionStartResp zoneCultivateCommissionStartResp5;
				object obj3;
				ZoneCultivateCommissionStartResp zoneCultivateCommissionStartResp3;
				object obj2;
				switch (num)
				{
				case 4:
					zoneCultivateCommissionStartResp5 = zoneCultivateCommissionStartResp2;
					obj3 = null;
					goto IL_00a0;
				case 1:
					zoneCultivateCommissionStartResp3 = zoneCultivateCommissionStartResp4;
					obj2 = null;
					goto IL_00c7;
				case 2:
					zoneCultivateCommissionStartResp6.retInfo_ = (RetInfo)obj4;
					if (other.commissionItem_ == null)
					{
						zoneCultivateCommissionStartResp4 = this;
						num = 1;
					}
					else
					{
						zoneCultivateCommissionStartResp4 = this;
						num = 3;
					}
					break;
				case 5:
					zoneCultivateCommissionStartResp5 = zoneCultivateCommissionStartResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 3:
					zoneCultivateCommissionStartResp3 = zoneCultivateCommissionStartResp4;
					obj2 = ((ZoneCultivateCommissionItem)(other.commissionItem_)).Clone();
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateCommissionStartResp2 = this;
						num = 4;
					}
					else
					{
						zoneCultivateCommissionStartResp2 = this;
						num = 5;
					}
					break;
				case 0:
					{
						zoneCultivateCommissionStartResp.commissionItem_ = (ZoneCultivateCommissionItem)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c7:
					obj = obj2;
					zoneCultivateCommissionStartResp = zoneCultivateCommissionStartResp3;
					num = 0;
					break;
					IL_00a0:
					obj4 = obj3;
					zoneCultivateCommissionStartResp6 = zoneCultivateCommissionStartResp5;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionStartResp Clone()
		{
			return new ZoneCultivateCommissionStartResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionStartResp)(this)).Equals((ZoneCultivateCommissionStartResp)(other as ZoneCultivateCommissionStartResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionStartResp other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((other != this) ? 2 : 6);
					break;
				case 2:
					num = (object.Equals(((ZoneCultivateCommissionStartResp)(this)).RetInfo, ((ZoneCultivateCommissionStartResp)(other)).RetInfo) ? 0 : 3);
					break;
				case 0:
					num = ((!object.Equals(((ZoneCultivateCommissionStartResp)(this)).CommissionItem, ((ZoneCultivateCommissionStartResp)(other)).CommissionItem)) ? 1 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneCultivateCommissionStartResp)(this)).CommissionItem.GetHashCode();
					goto IL_004e;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= ((ZoneCultivateCommissionStartResp)(this)).RetInfo.GetHashCode();
					goto IL_0046;
				case 1:
					if (commissionItem_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0046;
					}
					IL_004e:
					num = 0;
					continue;
					IL_0046:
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
						goto __obf_state_848_default;
			__obf_state_848_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_848_0:
				if (commissionItem_ != null)
				{
					goto __obf_state_848_5;
				}
				goto IL_00a7;
			__obf_state_848_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionStartResp)(this)).RetInfo));
				goto IL_0026;
			__obf_state_848_default:
				if (retInfo_ != null)
				{
					goto __obf_state_848_4;
				}
				goto IL_0026;
			__obf_state_848_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionStartResp)(this)).CommissionItem));
				goto IL_00a7;
			__obf_state_848_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_848_1;
					}
					return;
				}
			IL_00a7:
				goto __obf_state_848_2;
			IL_0026:
				goto __obf_state_848_0;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00e8;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionStartResp)(this)).CommissionItem))));
					goto IL_0108;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionStartResp)(this)).RetInfo))))));
					goto IL_00e8;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						if (commissionItem_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0108;
					}
					IL_00e8:
					num = 0;
					continue;
					IL_0108:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionStartResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_849_default;
			__obf_state_849_3:
				((RetInfo)(((ZoneCultivateCommissionStartResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCommissionStartResp)(other)).RetInfo));
				goto IL_008f;
			__obf_state_849_4:
				if (retInfo_ == null)
				{
					goto __obf_state_849_7;
				}
				goto IL_009a;
			__obf_state_849_5:
				((ZoneCultivateCommissionItem)(((ZoneCultivateCommissionStartResp)(this)).CommissionItem)).MergeFrom((ZoneCultivateCommissionItem)(((ZoneCultivateCommissionStartResp)(other)).CommissionItem));
				goto IL_0064;
			__obf_state_849_8:
				if (other.commissionItem_ != null)
				{
					goto __obf_state_849_1;
				}
				goto IL_0064;
			__obf_state_849_0:
				((ZoneCultivateCommissionStartResp)(this)).CommissionItem = (ZoneCultivateCommissionItem)(new ZoneCultivateCommissionItem());
				goto IL_0084;
			__obf_state_849_7:
				((ZoneCultivateCommissionStartResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_009a;
			__obf_state_849_1:
				if (commissionItem_ == null)
				{
					goto __obf_state_849_0;
				}
				goto IL_0084;
			__obf_state_849_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_849_4;
				}
				goto IL_008f;
			__obf_state_849_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008f:
				goto __obf_state_849_8;
			IL_009a:
				goto __obf_state_849_3;
			IL_0084:
				goto __obf_state_849_5;
			IL_0064:
				goto __obf_state_849_2;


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
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						if (commissionItem_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_005a;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 6);
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionStartResp)(this)).RetInfo));
						break;
					case 2:
						((ZoneCultivateCommissionStartResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_011f;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionStartResp)(this)).CommissionItem));
						break;
					case 6:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_011f;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ZoneCultivateCommissionStartResp)(this)).CommissionItem = (ZoneCultivateCommissionItem)(new ZoneCultivateCommissionItem());
						goto IL_005a;
					case 3:
						{
							num = ((num2 != (uint)18) ? 0 : 5);
							continue;
						}
						IL_005a:
						num = 9;
						continue;
						IL_011f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
