namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpStartMatchResp : IMessage<ZoneFightPvpStartMatchResp>, IMessage, IEquatable<ZoneFightPvpStartMatchResp>, IDeepCloneable<ZoneFightPvpStartMatchResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpStartMatchResp> _parser = new MessageParser<ZoneFightPvpStartMatchResp>(() => new ZoneFightPvpStartMatchResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int StartTsFieldNumber = 2;

		private long startTs_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpStartMatchResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpStartMatchResp.Descriptor;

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
		public long StartTs
		{
			get
			{
				return startTs_;
			}
			set
			{
				startTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpStartMatchResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpStartMatchResp(ZoneFightPvpStartMatchResp other)
		{
			int num = 2;
			ZoneFightPvpStartMatchResp zoneFightPvpStartMatchResp3 = default;
			ZoneFightPvpStartMatchResp zoneFightPvpStartMatchResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpStartMatchResp zoneFightPvpStartMatchResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneFightPvpStartMatchResp2 = zoneFightPvpStartMatchResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneFightPvpStartMatchResp2 = zoneFightPvpStartMatchResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneFightPvpStartMatchResp.retInfo_ = (RetInfo)obj;
						startTs_ = other.startTs_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPvpStartMatchResp = zoneFightPvpStartMatchResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFightPvpStartMatchResp3 = this;
					num = 1;
				}
				else
				{
					zoneFightPvpStartMatchResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpStartMatchResp Clone()
		{
			return new ZoneFightPvpStartMatchResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpStartMatchResp)(this)).Equals((ZoneFightPvpStartMatchResp)(other as ZoneFightPvpStartMatchResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpStartMatchResp other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneFightPvpStartMatchResp)(this)).StartTs != ((ZoneFightPvpStartMatchResp)(other)).StartTs) ? 3 : 6);
					break;
				case 0:
					num = ((other != this) ? 2 : 7);
					break;
				case 2:
					num = (object.Equals(((ZoneFightPvpStartMatchResp)(this)).RetInfo, ((ZoneFightPvpStartMatchResp)(other)).RetInfo) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneFightPvpStartMatchResp)(this)).StartTs != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00a5;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b0;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneFightPvpStartMatchResp)(this)).RetInfo.GetHashCode();
					goto IL_00b0;
				case 1:
					{
						num2 ^= ((ZoneFightPvpStartMatchResp)(this)).StartTs.GetHashCode();
						goto IL_00a5;
					}
					IL_00a5:
					num = 2;
					continue;
					IL_00b0:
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
						goto __obf_state_1058_default;
			__obf_state_1058_1:
				if (((ZoneFightPvpStartMatchResp)(this)).StartTs != 0L)
				{
					goto __obf_state_1058_2;
				}
				goto IL_00c5;
			__obf_state_1058_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1058_3;
				}
				goto IL_0045;
			__obf_state_1058_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpStartMatchResp)(this)).RetInfo));
				goto IL_0045;
			__obf_state_1058_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1058_0;
				}
				return;
			__obf_state_1058_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneFightPvpStartMatchResp)(this)).StartTs));
				goto IL_00c5;
			__obf_state_1058_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00c5:
				goto __obf_state_1058_5;
			IL_0045:
				goto __obf_state_1058_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((ZoneFightPvpStartMatchResp)(this)).StartTs))));
					goto IL_00f1;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00e6;
				case 4:
					if (((ZoneFightPvpStartMatchResp)(this)).StartTs != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00f1;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpStartMatchResp)(this)).RetInfo));
						goto IL_00e6;
					}
					IL_00e6:
					num = 4;
					continue;
					IL_00f1:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpStartMatchResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1059_default;
			__obf_state_1059_6:
				((RetInfo)(((ZoneFightPvpStartMatchResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpStartMatchResp)(other)).RetInfo));
				goto IL_00c1;
			__obf_state_1059_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1059_5;
				}
				goto IL_00c1;
			__obf_state_1059_2:
				((ZoneFightPvpStartMatchResp)(this)).StartTs = (((ZoneFightPvpStartMatchResp)(other)).StartTs);
				goto IL_002f;
			__obf_state_1059_3:
				((ZoneFightPvpStartMatchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00a0;
			__obf_state_1059_5:
				if (retInfo_ == null)
				{
					goto __obf_state_1059_3;
				}
				goto IL_00a0;
			__obf_state_1059_0:
				if (((ZoneFightPvpStartMatchResp)(other)).StartTs != 0L)
				{
					goto __obf_state_1059_2;
				}
				goto IL_002f;
			__obf_state_1059_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c1:
				goto __obf_state_1059_0;
			IL_00a0:
				goto __obf_state_1059_6;
			IL_002f:
				goto __obf_state_1059_1;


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
					default:
						num = ((num2 != (uint)(10)) ? 3 : 0);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 5:
						((ZoneFightPvpStartMatchResp)(this)).StartTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)16) ? 4 : 5);
						continue;
					case 2:
						((ZoneFightPvpStartMatchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_004b;
					case 0:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_004b;
					case 1:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpStartMatchResp)(this)).RetInfo));
							break;
						}
						IL_004b:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
