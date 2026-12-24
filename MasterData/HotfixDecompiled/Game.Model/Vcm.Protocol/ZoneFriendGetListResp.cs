namespace Vcm.Protocol
{
	public sealed class ZoneFriendGetListResp : IMessage<ZoneFriendGetListResp>, IMessage, IEquatable<ZoneFriendGetListResp>, IDeepCloneable<ZoneFriendGetListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFriendGetListResp> _parser = new MessageParser<ZoneFriendGetListResp>(() => new ZoneFriendGetListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ListItemFieldNumber = 2;

		private static readonly FieldCodec<ZoneFriendListItem> _repeated_listItem_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneFriendListItem>)(ZoneFriendListItem.Parser));

		private readonly RepeatedField<ZoneFriendListItem> listItem_;

		public const int TotalCntFieldNumber = 3;

		private uint totalCnt_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendGetListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleFriendReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendGetListResp.Descriptor;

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
		public RepeatedField<ZoneFriendListItem> ListItem => listItem_;

		[DebuggerNonUserCode]
		public uint TotalCnt
		{
			get
			{
				return totalCnt_;
			}
			set
			{
				totalCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendGetListResp()
		{
			listItem_ = new RepeatedField<ZoneFriendListItem>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneFriendGetListResp(ZoneFriendGetListResp other)
		{
			int num = 3;
			ZoneFriendGetListResp zoneFriendGetListResp3 = default;
			ZoneFriendGetListResp zoneFriendGetListResp = default;
			object obj = default;
			while (true)
			{
				ZoneFriendGetListResp zoneFriendGetListResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneFriendGetListResp2 = zoneFriendGetListResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneFriendGetListResp2 = zoneFriendGetListResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneFriendGetListResp.retInfo_ = (RetInfo)obj;
						listItem_ = ((RepeatedField<ZoneFriendListItem>)(other.listItem_)).Clone();
						totalCnt_ = other.totalCnt_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFriendGetListResp = zoneFriendGetListResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFriendGetListResp3 = this;
					num = 1;
				}
				else
				{
					zoneFriendGetListResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendGetListResp Clone()
		{
			return new ZoneFriendGetListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendGetListResp)(this)).Equals((ZoneFriendGetListResp)(other as ZoneFriendGetListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendGetListResp other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!object.Equals(((ZoneFriendGetListResp)(this)).RetInfo, ((ZoneFriendGetListResp)(other)).RetInfo)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneFriendGetListResp)(this)).TotalCnt != ((ZoneFriendGetListResp)(other)).TotalCnt) ? 0 : 6);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 3 : 9);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((RepeatedField<ZoneFriendListItem>)(listItem_)).Equals((RepeatedField<ZoneFriendListItem>)(other.listItem_))) ? 7 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneFriendGetListResp)(this)).RetInfo.GetHashCode();
					goto IL_0083;
				case 2:
					num2 ^= listItem_.GetHashCode();
					if (((ZoneFriendGetListResp)(this)).TotalCnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c7;
				case 1:
					num2 ^= ((ZoneFriendGetListResp)(this)).TotalCnt.GetHashCode();
					goto IL_00c7;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0083;
					}
					IL_00c7:
					num = 0;
					continue;
					IL_0083:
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
						goto __obf_state_874_default;
			__obf_state_874_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_874_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFriendGetListResp)(this)).RetInfo));
				goto IL_0031;
			__obf_state_874_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ZoneFriendGetListResp)(this)).TotalCnt));
				goto IL_00ec;
			__obf_state_874_2:
				((RepeatedField<ZoneFriendListItem>)(listItem_)).WriteTo(ref output, (FieldCodec<ZoneFriendListItem>)(_repeated_listItem_codec));
				if (((ZoneFriendGetListResp)(this)).TotalCnt != 0)
				{
					goto __obf_state_874_5;
				}
				goto IL_00ec;
			__obf_state_874_4:
				if (_unknownFields != null)
				{
					goto __obf_state_874_1;
				}
				return;
			__obf_state_874_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_874_0;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_874_2;
			IL_00ec:
				goto __obf_state_874_4;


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
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt32Size((((ZoneFriendGetListResp)(this)).TotalCnt));
					goto IL_0060;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFriendGetListResp)(this)).RetInfo));
					goto IL_00cb;
				case 1:
					num2 += ((RepeatedField<ZoneFriendListItem>)(listItem_)).CalculateSize((FieldCodec<ZoneFriendListItem>)(_repeated_listItem_codec));
					if (((ZoneFriendGetListResp)(this)).TotalCnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0060;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_00cb;
					}
					IL_00cb:
					num = 1;
					continue;
					IL_0060:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendGetListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_875_default;
			__obf_state_875_4:
				((RepeatedField<ZoneFriendListItem>)(listItem_)).Add((IEnumerable<ZoneFriendListItem>)(other.listItem_));
				if (((ZoneFriendGetListResp)(other)).TotalCnt != 0)
				{
					goto __obf_state_875_5;
				}
				goto IL_00a9;
			__obf_state_875_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_875_1;
				}
				goto IL_0086;
			__obf_state_875_6:
				((RetInfo)(((ZoneFriendGetListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFriendGetListResp)(other)).RetInfo));
				goto IL_0086;
			__obf_state_875_5:
				((ZoneFriendGetListResp)(this)).TotalCnt = (((ZoneFriendGetListResp)(other)).TotalCnt);
				goto IL_00a9;
			__obf_state_875_2:
				((ZoneFriendGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00dd;
			__obf_state_875_1:
				if (retInfo_ == null)
				{
					goto __obf_state_875_2;
				}
				goto IL_00dd;
			__obf_state_875_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00dd:
				goto __obf_state_875_6;
			IL_00a9:
				goto __obf_state_875_0;
			IL_0086:
				goto __obf_state_875_4;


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
					case 1:
						num = ((num2 == (uint)(24)) ? 4 : 5);
						continue;
					case 7:
						((RepeatedField<ZoneFriendListItem>)(listItem_)).AddEntriesFrom(ref input, (FieldCodec<ZoneFriendListItem>)(_repeated_listItem_codec));
						break;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFriendGetListResp)(this)).RetInfo));
						break;
					case 8:
						num = ((num2 != (uint)18) ? 1 : 7);
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 8);
						continue;
					case 6:
						((ZoneFriendGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00f6;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_00f6;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							((ZoneFriendGetListResp)(this)).TotalCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
							break;
						}
						IL_00f6:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
