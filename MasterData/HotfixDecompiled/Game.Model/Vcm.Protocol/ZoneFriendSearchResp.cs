namespace Vcm.Protocol
{
	public sealed class ZoneFriendSearchResp : IMessage<ZoneFriendSearchResp>, IMessage, IEquatable<ZoneFriendSearchResp>, IDeepCloneable<ZoneFriendSearchResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFriendSearchResp> _parser = new MessageParser<ZoneFriendSearchResp>(() => new ZoneFriendSearchResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ListItemFieldNumber = 2;

		private ZoneFriendListItem listItem_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendSearchResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleFriendReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendSearchResp.Descriptor;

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
		public ZoneFriendListItem ListItem
		{
			get
			{
				return listItem_;
			}
			set
			{
				listItem_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendSearchResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFriendSearchResp(ZoneFriendSearchResp other)
		{
			int num = 2;
			ZoneFriendSearchResp zoneFriendSearchResp6 = default;
			ZoneFriendSearchResp zoneFriendSearchResp2 = default;
			ZoneFriendSearchResp zoneFriendSearchResp4 = default;
			object obj3 = default;
			ZoneFriendSearchResp zoneFriendSearchResp = default;
			object obj = default;
			while (true)
			{
				ZoneFriendSearchResp zoneFriendSearchResp5;
				object obj4;
				ZoneFriendSearchResp zoneFriendSearchResp3;
				object obj2;
				switch (num)
				{
				case 6:
					zoneFriendSearchResp5 = zoneFriendSearchResp6;
					obj4 = null;
					goto IL_00c7;
				case 1:
					zoneFriendSearchResp3 = zoneFriendSearchResp2;
					obj2 = null;
					goto IL_00a0;
				case 0:
					zoneFriendSearchResp4.retInfo_ = (RetInfo)obj3;
					if (other.listItem_ == null)
					{
						zoneFriendSearchResp6 = this;
						num = 6;
					}
					else
					{
						zoneFriendSearchResp6 = this;
						num = 3;
					}
					break;
				case 5:
					zoneFriendSearchResp3 = zoneFriendSearchResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 3:
					zoneFriendSearchResp5 = zoneFriendSearchResp6;
					obj4 = ((ZoneFriendListItem)(other.listItem_)).Clone();
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFriendSearchResp2 = this;
						num = 1;
					}
					else
					{
						zoneFriendSearchResp2 = this;
						num = 5;
					}
					break;
				case 4:
					{
						zoneFriendSearchResp.listItem_ = (ZoneFriendListItem)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj3 = obj2;
					zoneFriendSearchResp4 = zoneFriendSearchResp3;
					num = 0;
					break;
					IL_00c7:
					obj = obj4;
					zoneFriendSearchResp = zoneFriendSearchResp5;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendSearchResp Clone()
		{
			return new ZoneFriendSearchResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendSearchResp)(this)).Equals((ZoneFriendSearchResp)(other as ZoneFriendSearchResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendSearchResp other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!object.Equals(((ZoneFriendSearchResp)(this)).RetInfo, ((ZoneFriendSearchResp)(other)).RetInfo)) ? 6 : 2);
					break;
				case 2:
					num = ((!object.Equals(((ZoneFriendSearchResp)(this)).ListItem, ((ZoneFriendSearchResp)(other)).ListItem)) ? 0 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 5:
					num2 ^= ((ZoneFriendSearchResp)(this)).ListItem.GetHashCode();
					goto IL_0080;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0078;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneFriendSearchResp)(this)).RetInfo.GetHashCode();
					goto IL_0078;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					{
						if (listItem_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0080;
					}
					IL_0078:
					num = 4;
					continue;
					IL_0080:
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
						goto __obf_state_878_default;
			__obf_state_878_default:
				if (retInfo_ != null)
				{
					goto __obf_state_878_5;
				}
				goto IL_0075;
			__obf_state_878_1:
				if (listItem_ != null)
				{
					goto __obf_state_878_2;
				}
				goto IL_00b4;
			__obf_state_878_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFriendSearchResp)(this)).ListItem));
				goto IL_00b4;
			__obf_state_878_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFriendSearchResp)(this)).RetInfo));
				goto IL_0075;
			__obf_state_878_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_878_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_878_4;
					}
					return;
				}
			IL_0075:
				goto __obf_state_878_1;
			IL_00b4:
				goto __obf_state_878_0;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00af;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFriendSearchResp)(this)).ListItem));
					goto IL_00a4;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFriendSearchResp)(this)).RetInfo));
					goto IL_00af;
				case 1:
					if (listItem_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a4;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00af:
					num = 1;
					continue;
					IL_00a4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendSearchResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_879_default;
			__obf_state_879_3:
				((RetInfo)(((ZoneFriendSearchResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFriendSearchResp)(other)).RetInfo));
				goto IL_0037;
			__obf_state_879_7:
				((ZoneFriendSearchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_003f;
			__obf_state_879_1:
				if (retInfo_ == null)
				{
					goto __obf_state_879_7;
				}
				goto IL_003f;
			__obf_state_879_5:
				if (other.listItem_ != null)
				{
					goto __obf_state_879_6;
				}
				goto IL_0079;
			__obf_state_879_6:
				if (listItem_ == null)
				{
					goto __obf_state_879_2;
				}
				goto IL_0107;
			__obf_state_879_0:
				((ZoneFriendListItem)(((ZoneFriendSearchResp)(this)).ListItem)).MergeFrom((ZoneFriendListItem)(((ZoneFriendSearchResp)(other)).ListItem));
				goto IL_0079;
			__obf_state_879_2:
				((ZoneFriendSearchResp)(this)).ListItem = (ZoneFriendListItem)(new ZoneFriendListItem());
				goto IL_0107;
			__obf_state_879_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_879_1;
				}
				goto IL_0037;
			__obf_state_879_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_879_3;
			IL_0107:
				goto __obf_state_879_0;
			IL_0079:
				goto __obf_state_879_4;
			IL_0037:
				goto __obf_state_879_5;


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
					case 3:
						((ZoneFriendSearchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0139;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)18) ? 2 : 0);
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFriendSearchResp)(this)).ListItem));
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFriendSearchResp)(this)).RetInfo));
						break;
					case 7:
						((ZoneFriendSearchResp)(this)).ListItem = (ZoneFriendListItem)(new ZoneFriendListItem());
						goto IL_012e;
					default:
						num = ((num2 == (uint)(10)) ? 8 : 4);
						continue;
					case 2:
						if (listItem_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_012e;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 8:
						{
							if (retInfo_ == null)
							{
								num = 3;
								continue;
							}
							goto IL_0139;
						}
						IL_0139:
						num = 6;
						continue;
						IL_012e:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
