namespace Vcm.Protocol
{
	public sealed class ZoneFriendOperateResp : IMessage<ZoneFriendOperateResp>, IMessage, IEquatable<ZoneFriendOperateResp>, IDeepCloneable<ZoneFriendOperateResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFriendOperateResp> _parser = new MessageParser<ZoneFriendOperateResp>(() => new ZoneFriendOperateResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int GidFieldNumber = 2;

		private ulong gid_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendOperateResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleFriendReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendOperateResp.Descriptor;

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
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendOperateResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFriendOperateResp(ZoneFriendOperateResp other)
		{
			int num = 2;
			ZoneFriendOperateResp zoneFriendOperateResp3 = default;
			ZoneFriendOperateResp zoneFriendOperateResp = default;
			object obj = default;
			while (true)
			{
				ZoneFriendOperateResp zoneFriendOperateResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneFriendOperateResp2 = zoneFriendOperateResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneFriendOperateResp2 = zoneFriendOperateResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneFriendOperateResp.retInfo_ = (RetInfo)obj;
						gid_ = other.gid_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFriendOperateResp = zoneFriendOperateResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFriendOperateResp3 = this;
					num = 1;
				}
				else
				{
					zoneFriendOperateResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendOperateResp Clone()
		{
			return new ZoneFriendOperateResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendOperateResp)(this)).Equals((ZoneFriendOperateResp)(other as ZoneFriendOperateResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendOperateResp other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneFriendOperateResp)(this)).Gid != ((ZoneFriendOperateResp)(other)).Gid) ? 7 : 2);
					break;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneFriendOperateResp)(this)).RetInfo, ((ZoneFriendOperateResp)(other)).RetInfo) ? 1 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneFriendOperateResp)(this)).Gid.GetHashCode()));
					goto IL_007d;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneFriendOperateResp)(this)).RetInfo.GetHashCode()));
					goto IL_0085;
				case 4:
					if (((ZoneFriendOperateResp)(this)).Gid != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_007d;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0085;
					}
					IL_007d:
					num = 0;
					continue;
					IL_0085:
					num = 4;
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
						goto __obf_state_882_default;
			__obf_state_882_default:
				if (retInfo_ != null)
				{
					goto __obf_state_882_5;
				}
				goto IL_00c3;
			__obf_state_882_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_882_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneFriendOperateResp)(this)).Gid));
				goto IL_00ce;
			__obf_state_882_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFriendOperateResp)(this)).RetInfo));
				goto IL_00c3;
			__obf_state_882_1:
				if (_unknownFields != null)
				{
					goto __obf_state_882_0;
				}
				return;
			__obf_state_882_2:
				{
					if (((ZoneFriendOperateResp)(this)).Gid != 0L)
					{
						goto __obf_state_882_4;
					}
					goto IL_00ce;
				}
			IL_00c3:
				goto __obf_state_882_2;
			IL_00ce:
				goto __obf_state_882_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((ZoneFriendOperateResp)(this)).Gid))));
					goto IL_00d0;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFriendOperateResp)(this)).RetInfo));
					goto IL_00ac;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00ac;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						if (((ZoneFriendOperateResp)(this)).Gid != 0L)
						{
							num = 1;
							continue;
						}
						goto IL_00d0;
					}
					IL_00ac:
					num = 0;
					continue;
					IL_00d0:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendOperateResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_883_default;
			__obf_state_883_4:
				((ZoneFriendOperateResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00a4;
			__obf_state_883_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_883_1;
				}
				goto IL_007a;
			__obf_state_883_1:
				if (retInfo_ == null)
				{
					goto __obf_state_883_4;
				}
				goto IL_00a4;
			__obf_state_883_3:
				if (((ZoneFriendOperateResp)(other)).Gid != 0L)
				{
					goto __obf_state_883_0;
				}
				goto IL_002c;
			__obf_state_883_5:
				((RetInfo)(((ZoneFriendOperateResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFriendOperateResp)(other)).RetInfo));
				goto IL_007a;
			__obf_state_883_0:
				((ZoneFriendOperateResp)(this)).Gid = (((ZoneFriendOperateResp)(other)).Gid);
				goto IL_002c;
			__obf_state_883_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007a:
				goto __obf_state_883_3;
			IL_002c:
				goto __obf_state_883_6;
			IL_00a4:
				goto __obf_state_883_5;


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
					case 0:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_009f;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 4:
						((ZoneFriendOperateResp)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFriendOperateResp)(this)).RetInfo));
						break;
					case 6:
						((ZoneFriendOperateResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_009f;
					case 1:
						num = ((num2 != (uint)16) ? 3 : 4);
						continue;
					default:
						{
							num = ((num2 == (uint)(10)) ? 0 : 1);
							continue;
						}
						IL_009f:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
