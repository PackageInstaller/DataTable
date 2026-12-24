namespace Vcm.Protocol
{
	public sealed class ZoneFcmInfoMsg : IMessage<ZoneFcmInfoMsg>, IMessage, IEquatable<ZoneFcmInfoMsg>, IDeepCloneable<ZoneFcmInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFcmInfoMsg> _parser = new MessageParser<ZoneFcmInfoMsg>(() => new ZoneFcmInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int InstructionTypeFieldNumber = 1;

		private int instructionType_;

		public const int TipsInfoFieldNumber = 2;

		private ZoneFcmNotifyTipsInfo tipsInfo_;

		public const int LogoutInfoFieldNumber = 3;

		private ZoneFcmNotifyLogoutInfo logoutInfo_;

		public const int OpenUrlInfoFieldNumber = 4;

		private ZoneFcmNotifyOpenUrlInfo openUrlInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFcmInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFcmInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int InstructionType
		{
			get
			{
				return instructionType_;
			}
			set
			{
				instructionType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyTipsInfo TipsInfo
		{
			get
			{
				return tipsInfo_;
			}
			set
			{
				tipsInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyLogoutInfo LogoutInfo
		{
			get
			{
				return logoutInfo_;
			}
			set
			{
				logoutInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyOpenUrlInfo OpenUrlInfo
		{
			get
			{
				return openUrlInfo_;
			}
			set
			{
				openUrlInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFcmInfoMsg(ZoneFcmInfoMsg other)
		{
			int num = 9;
			ZoneFcmInfoMsg zoneFcmInfoMsg9 = default;
			ZoneFcmInfoMsg zoneFcmInfoMsg4 = default;
			ZoneFcmInfoMsg zoneFcmInfoMsg6 = default;
			object obj5 = default;
			ZoneFcmInfoMsg zoneFcmInfoMsg8 = default;
			ZoneFcmInfoMsg zoneFcmInfoMsg5 = default;
			object obj4 = default;
			ZoneFcmInfoMsg zoneFcmInfoMsg = default;
			object obj = default;
			while (true)
			{
				ZoneFcmInfoMsg zoneFcmInfoMsg2;
				object obj2;
				ZoneFcmInfoMsg zoneFcmInfoMsg3;
				object obj3;
				ZoneFcmInfoMsg zoneFcmInfoMsg7;
				object obj6;
				switch (num)
				{
				case 3:
					zoneFcmInfoMsg2 = zoneFcmInfoMsg9;
					obj2 = null;
					goto IL_0147;
				case 7:
					zoneFcmInfoMsg3 = zoneFcmInfoMsg4;
					obj3 = ((ZoneFcmNotifyLogoutInfo)(other.logoutInfo_)).Clone();
					goto IL_011e;
				case 1:
					zoneFcmInfoMsg3 = zoneFcmInfoMsg4;
					obj3 = null;
					goto IL_011e;
				case 6:
					zoneFcmInfoMsg6.logoutInfo_ = (ZoneFcmNotifyLogoutInfo)obj5;
					if (other.openUrlInfo_ == null)
					{
						zoneFcmInfoMsg9 = this;
						num = 3;
					}
					else
					{
						zoneFcmInfoMsg9 = this;
						num = 4;
					}
					continue;
				case 2:
					zoneFcmInfoMsg7 = zoneFcmInfoMsg8;
					obj6 = null;
					goto IL_00f7;
				case 4:
					zoneFcmInfoMsg2 = zoneFcmInfoMsg9;
					obj2 = ((ZoneFcmNotifyOpenUrlInfo)(other.openUrlInfo_)).Clone();
					goto IL_0147;
				case 5:
					zoneFcmInfoMsg7 = zoneFcmInfoMsg8;
					obj6 = ((ZoneFcmNotifyTipsInfo)(other.tipsInfo_)).Clone();
					goto IL_00f7;
				case 8:
					zoneFcmInfoMsg5.tipsInfo_ = (ZoneFcmNotifyTipsInfo)obj4;
					if (other.logoutInfo_ == null)
					{
						zoneFcmInfoMsg4 = this;
						num = 1;
					}
					else
					{
						zoneFcmInfoMsg4 = this;
						num = 7;
					}
					continue;
				case 0:
					{
						zoneFcmInfoMsg.openUrlInfo_ = (ZoneFcmNotifyOpenUrlInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0147:
					obj = obj2;
					zoneFcmInfoMsg = zoneFcmInfoMsg2;
					num = 0;
					continue;
					IL_011e:
					obj5 = obj3;
					zoneFcmInfoMsg6 = zoneFcmInfoMsg3;
					num = 6;
					continue;
					IL_00f7:
					obj4 = obj6;
					zoneFcmInfoMsg5 = zoneFcmInfoMsg7;
					num = 8;
					continue;
				}
				this..ctor();
				instructionType_ = other.instructionType_;
				if (other.tipsInfo_ == null)
				{
					zoneFcmInfoMsg8 = this;
					num = 2;
				}
				else
				{
					zoneFcmInfoMsg8 = this;
					num = 5;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmInfoMsg Clone()
		{
			return new ZoneFcmInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFcmInfoMsg)(this)).Equals((ZoneFcmInfoMsg)(other as ZoneFcmInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFcmInfoMsg other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((ZoneFcmInfoMsg)(this)).TipsInfo, ((ZoneFcmInfoMsg)(other)).TipsInfo)) ? 0 : 10);
					break;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((ZoneFcmInfoMsg)(this)).LogoutInfo, ((ZoneFcmInfoMsg)(other)).LogoutInfo)) ? 3 : 2);
					break;
				case 6:
					num = ((((ZoneFcmInfoMsg)(this)).InstructionType != ((ZoneFcmInfoMsg)(other)).InstructionType) ? 8 : 5);
					break;
				case 7:
					num = ((other == this) ? 4 : 6);
					break;
				case 2:
					num = ((!object.Equals(((ZoneFcmInfoMsg)(this)).OpenUrlInfo, ((ZoneFcmInfoMsg)(other)).OpenUrlInfo)) ? 1 : 9);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 9:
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
				case 7:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					if (logoutInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00aa;
				case 2:
					if (tipsInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_008a;
				case 4:
					num2 ^= ((ZoneFcmInfoMsg)(this)).TipsInfo.GetHashCode();
					goto IL_008a;
				case 6:
					num2 ^= ((ZoneFcmInfoMsg)(this)).OpenUrlInfo.GetHashCode();
					goto IL_0046;
				default:
					num2 = 1;
					if (((ZoneFcmInfoMsg)(this)).InstructionType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0126;
				case 9:
					num2 ^= ((ZoneFcmInfoMsg)(this)).InstructionType.GetHashCode();
					goto IL_0126;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (openUrlInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 0:
					{
						num2 ^= ((ZoneFcmInfoMsg)(this)).LogoutInfo.GetHashCode();
						goto IL_00aa;
					}
					IL_0126:
					num = 2;
					continue;
					IL_0046:
					num = 7;
					continue;
					IL_00aa:
					num = 1;
					continue;
					IL_008a:
					num = 5;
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
						goto __obf_state_508_default;
			__obf_state_508_default:
				if (((ZoneFcmInfoMsg)(this)).InstructionType != 0)
				{
					goto __obf_state_508_9;
				}
				goto IL_0048;
			__obf_state_508_4:
				if (tipsInfo_ != null)
				{
					goto __obf_state_508_0;
				}
				goto IL_01a1;
			__obf_state_508_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_508_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFcmInfoMsg)(this)).TipsInfo));
				goto IL_01a1;
			__obf_state_508_5:
				if (logoutInfo_ != null)
				{
					goto __obf_state_508_1;
				}
				goto IL_00b1;
			__obf_state_508_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFcmInfoMsg)(this)).OpenUrlInfo));
				goto IL_015c;
			__obf_state_508_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFcmInfoMsg)(this)).InstructionType));
				goto IL_0048;
			__obf_state_508_8:
				if (openUrlInfo_ != null)
				{
					goto __obf_state_508_2;
				}
				goto IL_015c;
			__obf_state_508_6:
				if (_unknownFields != null)
				{
					goto __obf_state_508_7;
				}
				return;
			__obf_state_508_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFcmInfoMsg)(this)).LogoutInfo));
					goto IL_00b1;
				}
			IL_0048:
				goto __obf_state_508_4;
			IL_01a1:
				goto __obf_state_508_5;
			IL_015c:
				goto __obf_state_508_6;
			IL_00b1:
				goto __obf_state_508_8;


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
					if (tipsInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_01e3;
				case 5:
					if (openUrlInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_01ae;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 8:
					if (logoutInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0059;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFcmInfoMsg)(this)).OpenUrlInfo));
					goto IL_01ae;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFcmInfoMsg)(this)).LogoutInfo))));
					goto IL_0059;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneFcmInfoMsg)(this)).InstructionType))));
					goto IL_008f;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFcmInfoMsg)(this)).TipsInfo))));
					goto IL_01e3;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneFcmInfoMsg)(this)).InstructionType != 0)
						{
							num = 1;
							continue;
						}
						goto IL_008f;
					}
					IL_01e3:
					num = 8;
					continue;
					IL_008f:
					num = 4;
					continue;
					IL_01ae:
					num = 6;
					continue;
					IL_0059:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFcmInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_509_default;
			__obf_state_509_1:
				((ZoneFcmNotifyOpenUrlInfo)(((ZoneFcmInfoMsg)(this)).OpenUrlInfo)).MergeFrom((ZoneFcmNotifyOpenUrlInfo)(((ZoneFcmInfoMsg)(other)).OpenUrlInfo));
				goto IL_01bf;
			__obf_state_509_10:
				((ZoneFcmInfoMsg)(this)).InstructionType = (((ZoneFcmInfoMsg)(other)).InstructionType);
				goto IL_01ca;
			__obf_state_509_9:
				((ZoneFcmInfoMsg)(this)).LogoutInfo = (ZoneFcmNotifyLogoutInfo)(new ZoneFcmNotifyLogoutInfo());
				goto IL_011d;
			__obf_state_509_default:
				if (((ZoneFcmInfoMsg)(other)).InstructionType != 0)
				{
					goto __obf_state_509_10;
				}
				goto IL_01ca;
			__obf_state_509_8:
				if (logoutInfo_ == null)
				{
					goto __obf_state_509_9;
				}
				goto IL_011d;
			__obf_state_509_11:
				((ZoneFcmInfoMsg)(this)).TipsInfo = (ZoneFcmNotifyTipsInfo)(new ZoneFcmNotifyTipsInfo());
				goto IL_0086;
			__obf_state_509_13:
				((ZoneFcmNotifyTipsInfo)(((ZoneFcmInfoMsg)(this)).TipsInfo)).MergeFrom((ZoneFcmNotifyTipsInfo)(((ZoneFcmInfoMsg)(other)).TipsInfo));
				goto IL_00d1;
			__obf_state_509_7:
				((ZoneFcmNotifyLogoutInfo)(((ZoneFcmInfoMsg)(this)).LogoutInfo)).MergeFrom((ZoneFcmNotifyLogoutInfo)(((ZoneFcmInfoMsg)(other)).LogoutInfo));
				goto IL_0107;
			__obf_state_509_14:
				((ZoneFcmInfoMsg)(this)).OpenUrlInfo = (ZoneFcmNotifyOpenUrlInfo)(new ZoneFcmNotifyOpenUrlInfo());
				goto IL_0112;
			__obf_state_509_2:
				if (other.logoutInfo_ != null)
				{
					goto __obf_state_509_8;
				}
				goto IL_0107;
			__obf_state_509_0:
				if (other.openUrlInfo_ != null)
				{
					goto __obf_state_509_12;
				}
				goto IL_01bf;
			__obf_state_509_12:
				if (openUrlInfo_ == null)
				{
					goto __obf_state_509_14;
				}
				goto IL_0112;
			__obf_state_509_5:
				if (tipsInfo_ == null)
				{
					goto __obf_state_509_11;
				}
				goto IL_0086;
			__obf_state_509_6:
				if (other.tipsInfo_ != null)
				{
					goto __obf_state_509_5;
				}
				goto IL_00d1;
			__obf_state_509_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01bf:
				goto __obf_state_509_4;
			IL_011d:
				goto __obf_state_509_7;
			IL_01ca:
				goto __obf_state_509_6;
			IL_0112:
				goto __obf_state_509_1;
			IL_0107:
				goto __obf_state_509_0;
			IL_00d1:
				goto __obf_state_509_2;
			IL_0086:
				goto __obf_state_509_13;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						((ZoneFcmInfoMsg)(this)).TipsInfo = (ZoneFcmNotifyTipsInfo)(new ZoneFcmNotifyTipsInfo());
						goto IL_020c;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFcmInfoMsg)(this)).OpenUrlInfo));
						break;
					case 5:
						num = ((num2 != (uint)(26)) ? 7 : 12);
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFcmInfoMsg)(this)).TipsInfo));
						break;
					case 8:
						if (num2 == (uint)18)
						{
							num = 14;
							continue;
						}
						goto IL_0100;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 15;
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFcmInfoMsg)(this)).LogoutInfo));
						break;
					case 12:
						if (logoutInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00f5;
					case 16:
						((ZoneFcmInfoMsg)(this)).InstructionType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ZoneFcmInfoMsg)(this)).LogoutInfo = (ZoneFcmNotifyLogoutInfo)(new ZoneFcmNotifyLogoutInfo());
						goto IL_00f5;
					case 2:
						num = ((num2 == (uint)8) ? 16 : 8);
						continue;
					case 3:
						if (openUrlInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_00c4;
					case 7:
						if (num2 == (uint)34)
						{
							num = 3;
							continue;
						}
						goto IL_0100;
					case 11:
						((ZoneFcmInfoMsg)(this)).OpenUrlInfo = (ZoneFcmNotifyOpenUrlInfo)(new ZoneFcmNotifyOpenUrlInfo());
						goto IL_00c4;
					case 14:
						if (tipsInfo_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_020c;
					default:
						{
							num = ((num2 <= (uint)18) ? 2 : 5);
							continue;
						}
						IL_0100:
						num = 1;
						continue;
						IL_00c4:
						num = 6;
						continue;
						IL_020c:
						num = 4;
						continue;
						IL_00f5:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
