namespace Vcm.Protocol
{
	public sealed class ZoneItemListResp : IMessage<ZoneItemListResp>, IMessage, IEquatable<ZoneItemListResp>, IDeepCloneable<ZoneItemListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneItemListResp> _parser = new MessageParser<ZoneItemListResp>(() => new ZoneItemListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int VirtualItemListFieldNumber = 2;

		private static readonly FieldCodec<ItemMsg> _repeated_virtualItemList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> virtualItemList_;

		public const int ItemListFieldNumber = 3;

		private static readonly FieldCodec<ItemMsg> _repeated_itemList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> itemList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneItemListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleItemReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneItemListResp.Descriptor;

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
		public RepeatedField<ItemMsg> VirtualItemList => virtualItemList_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> ItemList => itemList_;

		[DebuggerNonUserCode]
		public ZoneItemListResp()
		{
			virtualItemList_ = new RepeatedField<ItemMsg>();
			itemList_ = new RepeatedField<ItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneItemListResp(ZoneItemListResp other)
		{
			int num = 0;
			ZoneItemListResp zoneItemListResp3 = default;
			ZoneItemListResp zoneItemListResp = default;
			object obj = default;
			while (true)
			{
				ZoneItemListResp zoneItemListResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneItemListResp2 = zoneItemListResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneItemListResp2 = zoneItemListResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					{
						zoneItemListResp.retInfo_ = (RetInfo)obj;
						virtualItemList_ = ((RepeatedField<ItemMsg>)(other.virtualItemList_)).Clone();
						itemList_ = ((RepeatedField<ItemMsg>)(other.itemList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneItemListResp = zoneItemListResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneItemListResp3 = this;
					num = 2;
				}
				else
				{
					zoneItemListResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneItemListResp Clone()
		{
			return new ZoneItemListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneItemListResp)(this)).Equals((ZoneItemListResp)(other as ZoneItemListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneItemListResp other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (((RepeatedField<ItemMsg>)(itemList_)).Equals((RepeatedField<ItemMsg>)(other.itemList_)) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((ZoneItemListResp)(this)).RetInfo, ((ZoneItemListResp)(other)).RetInfo)) ? 7 : 0);
					break;
				case 0:
					num = (((RepeatedField<ItemMsg>)(virtualItemList_)).Equals((RepeatedField<ItemMsg>)(other.virtualItemList_)) ? 6 : 9);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 8 : 5);
					break;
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneItemListResp)(this)).RetInfo.GetHashCode()));
					goto IL_00b5;
				case 1:
					num2 ^= virtualItemList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (itemList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00b5;
					}
					IL_00b5:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((RepeatedField<ItemMsg>)(virtualItemList_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_virtualItemList_codec));
					((RepeatedField<ItemMsg>)(itemList_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_itemList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneItemListResp)(this)).RetInfo));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneItemListResp)(this)).RetInfo))));
					goto IL_00d0;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(virtualItemList_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_virtualItemList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(itemList_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_itemList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00d0;
					}
					IL_00d0:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneItemListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_949_default;
			__obf_state_949_4:
				((ZoneItemListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_008d;
			__obf_state_949_0:
				((RetInfo)(((ZoneItemListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneItemListResp)(other)).RetInfo));
				goto IL_0098;
			__obf_state_949_2:
				if (retInfo_ == null)
				{
					goto __obf_state_949_4;
				}
				goto IL_008d;
			__obf_state_949_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_949_2;
				}
				goto IL_0098;
			__obf_state_949_1:
				{
					((RepeatedField<ItemMsg>)(virtualItemList_)).Add((IEnumerable<ItemMsg>)(other.virtualItemList_));
					((RepeatedField<ItemMsg>)(itemList_)).Add((IEnumerable<ItemMsg>)(other.itemList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008d:
				goto __obf_state_949_0;
			IL_0098:
				goto __obf_state_949_1;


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
					default:
						num = ((num2 != (uint)(10)) ? 1 : 5);
						continue;
					case 6:
						((RepeatedField<ItemMsg>)(itemList_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_itemList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneItemListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0088;
					case 1:
						num = ((num2 == (uint)18) ? 9 : 8);
						continue;
					case 9:
						((RepeatedField<ItemMsg>)(virtualItemList_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_virtualItemList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 5:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0088;
					case 8:
						num = ((num2 != (uint)(26)) ? 0 : 6);
						continue;
					case 7:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneItemListResp)(this)).RetInfo));
							break;
						}
						IL_0088:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
