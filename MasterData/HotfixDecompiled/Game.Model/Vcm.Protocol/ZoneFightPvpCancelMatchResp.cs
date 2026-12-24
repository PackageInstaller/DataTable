namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpCancelMatchResp : IMessage<ZoneFightPvpCancelMatchResp>, IMessage, IEquatable<ZoneFightPvpCancelMatchResp>, IDeepCloneable<ZoneFightPvpCancelMatchResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpCancelMatchResp> _parser = new MessageParser<ZoneFightPvpCancelMatchResp>(() => new ZoneFightPvpCancelMatchResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpCancelMatchResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpCancelMatchResp.Descriptor;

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
		public ZoneFightPvpCancelMatchResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpCancelMatchResp(ZoneFightPvpCancelMatchResp other)
		{
			int num = 2;
			ZoneFightPvpCancelMatchResp zoneFightPvpCancelMatchResp3 = default;
			ZoneFightPvpCancelMatchResp zoneFightPvpCancelMatchResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpCancelMatchResp zoneFightPvpCancelMatchResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneFightPvpCancelMatchResp2 = zoneFightPvpCancelMatchResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneFightPvpCancelMatchResp2 = zoneFightPvpCancelMatchResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneFightPvpCancelMatchResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPvpCancelMatchResp = zoneFightPvpCancelMatchResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFightPvpCancelMatchResp3 = this;
					num = 0;
				}
				else
				{
					zoneFightPvpCancelMatchResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpCancelMatchResp Clone()
		{
			return new ZoneFightPvpCancelMatchResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpCancelMatchResp)(this)).Equals((ZoneFightPvpCancelMatchResp)(other as ZoneFightPvpCancelMatchResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpCancelMatchResp other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZoneFightPvpCancelMatchResp)(this)).RetInfo, ((ZoneFightPvpCancelMatchResp)(other)).RetInfo) ? 2 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneFightPvpCancelMatchResp)(this)).RetInfo.GetHashCode();
					goto IL_0045;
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
						goto IL_0045;
					}
					IL_0045:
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
						goto __obf_state_1060_default;
			__obf_state_1060_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpCancelMatchResp)(this)).RetInfo));
				goto IL_0083;
			__obf_state_1060_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1060_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1060_1;
				}
				return;
			__obf_state_1060_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_1060_3;
					}
					goto IL_0083;
				}
			IL_0083:
				goto __obf_state_1060_0;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a6;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpCancelMatchResp)(this)).RetInfo))));
						goto IL_00a6;
					}
					IL_00a6:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpCancelMatchResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1061_default;
			__obf_state_1061_0:
				((ZoneFightPvpCancelMatchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0025;
			__obf_state_1061_2:
				((RetInfo)(((ZoneFightPvpCancelMatchResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpCancelMatchResp)(other)).RetInfo));
				goto IL_0054;
			__obf_state_1061_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1061_4;
				}
				goto IL_0054;
			__obf_state_1061_4:
				if (retInfo_ == null)
				{
					goto __obf_state_1061_0;
				}
				goto IL_0025;
			__obf_state_1061_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_1061_2;
			IL_0054:
				goto __obf_state_1061_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0055;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 4);
						continue;
					case 1:
						((ZoneFightPvpCancelMatchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0055;
					case 3:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpCancelMatchResp)(this)).RetInfo));
							break;
						}
						IL_0055:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
