namespace Vcm.Protocol
{
	public sealed class DirCSFriendListResp : IMessage<DirCSFriendListResp>, IMessage, IEquatable<DirCSFriendListResp>, IDeepCloneable<DirCSFriendListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSFriendListResp> _parser = new MessageParser<DirCSFriendListResp>(() => new DirCSFriendListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FriendListFieldNumber = 2;

		private static readonly FieldCodec<DirFriendInfo> _repeated_friendList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<DirFriendInfo>)(DirFriendInfo.Parser));

		private readonly RepeatedField<DirFriendInfo> friendList_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSFriendListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSFriendListResp.Descriptor;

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
		public RepeatedField<DirFriendInfo> FriendList => friendList_;

		[DebuggerNonUserCode]
		public DirCSFriendListResp()
		{
			friendList_ = new RepeatedField<DirFriendInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public DirCSFriendListResp(DirCSFriendListResp other)
		{
			int num = 2;
			DirCSFriendListResp dirCSFriendListResp3 = default;
			DirCSFriendListResp dirCSFriendListResp = default;
			object obj = default;
			while (true)
			{
				DirCSFriendListResp dirCSFriendListResp2;
				object obj2;
				switch (num)
				{
				case 3:
					dirCSFriendListResp2 = dirCSFriendListResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					dirCSFriendListResp2 = dirCSFriendListResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						dirCSFriendListResp.retInfo_ = (RetInfo)obj;
						friendList_ = ((RepeatedField<DirFriendInfo>)(other.friendList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					dirCSFriendListResp = dirCSFriendListResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					dirCSFriendListResp3 = this;
					num = 3;
				}
				else
				{
					dirCSFriendListResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSFriendListResp Clone()
		{
			return new DirCSFriendListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSFriendListResp)(this)).Equals((DirCSFriendListResp)(other as DirCSFriendListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSFriendListResp other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (object.Equals(((DirCSFriendListResp)(this)).RetInfo, ((DirCSFriendListResp)(other)).RetInfo) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<DirFriendInfo>)(friendList_)).Equals((RepeatedField<DirFriendInfo>)(other.friendList_))) ? 5 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 6 : 3);
					break;
				case 7:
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
						num = 2;
						continue;
					}
					goto IL_007a;
				case 1:
					num2 ^= friendList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((DirCSFriendListResp)(this)).RetInfo.GetHashCode()));
					goto IL_007a;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007a:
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
						goto __obf_state_324_default;
			__obf_state_324_0:
				((RepeatedField<DirFriendInfo>)(friendList_)).WriteTo(ref output, (FieldCodec<DirFriendInfo>)(_repeated_friendList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_324_3;
				}
				return;
			__obf_state_324_default:
				if (retInfo_ != null)
				{
					goto __obf_state_324_1;
				}
				goto IL_0050;
			__obf_state_324_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSFriendListResp)(this)).RetInfo));
				goto IL_0050;
			__obf_state_324_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0050:
				goto __obf_state_324_0;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSFriendListResp)(this)).RetInfo));
					goto IL_001e;
				case 0:
					num2 += ((RepeatedField<DirFriendInfo>)(friendList_)).CalculateSize((FieldCodec<DirFriendInfo>)(_repeated_friendList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSFriendListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_325_default;
			__obf_state_325_4:
				((DirCSFriendListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0052;
			__obf_state_325_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_325_0;
				}
				goto IL_006e;
			__obf_state_325_0:
				if (retInfo_ == null)
				{
					goto __obf_state_325_4;
				}
				goto IL_0052;
			__obf_state_325_3:
				((RetInfo)(((DirCSFriendListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSFriendListResp)(other)).RetInfo));
				goto IL_006e;
			__obf_state_325_2:
				{
					((RepeatedField<DirFriendInfo>)(friendList_)).Add((IEnumerable<DirFriendInfo>)(other.friendList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0052:
				goto __obf_state_325_3;
			IL_006e:
				goto __obf_state_325_2;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 1:
						((RepeatedField<DirFriendInfo>)(friendList_)).AddEntriesFrom(ref input, (FieldCodec<DirFriendInfo>)(_repeated_friendList_codec));
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSFriendListResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 3);
						continue;
					case 4:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_00b3;
					case 0:
						((DirCSFriendListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00b3;
					case 3:
						num = ((num2 != (uint)18) ? 5 : 1);
						continue;
					case 5:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00b3:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
