namespace Vcm.Protocol
{
	public sealed class ZoneFcmJudgePayResp : IMessage<ZoneFcmJudgePayResp>, IMessage, IEquatable<ZoneFcmJudgePayResp>, IDeepCloneable<ZoneFcmJudgePayResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFcmJudgePayResp> _parser = new MessageParser<ZoneFcmJudgePayResp>(() => new ZoneFcmJudgePayResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ForbidPayFieldNumber = 2;

		private bool forbidPay_;

		public const int TitleFieldNumber = 3;

		private string title_;

		public const int MsgFieldNumber = 4;

		private string msg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFcmJudgePayResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[50];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFcmJudgePayResp.Descriptor;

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
		public bool ForbidPay
		{
			get
			{
				return forbidPay_;
			}
			set
			{
				forbidPay_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Title
		{
			get
			{
				return title_;
			}
			set
			{
				title_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Msg
		{
			get
			{
				return msg_;
			}
			set
			{
				msg_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmJudgePayResp()
		{
			title_ = "";
			msg_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneFcmJudgePayResp(ZoneFcmJudgePayResp other)
		{
			int num = 1;
			ZoneFcmJudgePayResp zoneFcmJudgePayResp3 = default;
			ZoneFcmJudgePayResp zoneFcmJudgePayResp = default;
			object obj = default;
			while (true)
			{
				ZoneFcmJudgePayResp zoneFcmJudgePayResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneFcmJudgePayResp2 = zoneFcmJudgePayResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneFcmJudgePayResp2 = zoneFcmJudgePayResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneFcmJudgePayResp.retInfo_ = (RetInfo)obj;
						forbidPay_ = other.forbidPay_;
						title_ = other.title_;
						msg_ = other.msg_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFcmJudgePayResp = zoneFcmJudgePayResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFcmJudgePayResp3 = this;
					num = 3;
				}
				else
				{
					zoneFcmJudgePayResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmJudgePayResp Clone()
		{
			return new ZoneFcmJudgePayResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFcmJudgePayResp)(this)).Equals((ZoneFcmJudgePayResp)(other as ZoneFcmJudgePayResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFcmJudgePayResp other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneFcmJudgePayResp)(this)).ForbidPay == ((ZoneFcmJudgePayResp)(other)).ForbidPay) ? 4 : 6);
					break;
				case 0:
					num = ((!(((ZoneFcmJudgePayResp)(this)).Msg != ((ZoneFcmJudgePayResp)(other)).Msg)) ? 10 : 11);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneFcmJudgePayResp)(this)).Title != ((ZoneFcmJudgePayResp)(other)).Title) ? 7 : 0);
					break;
				case 8:
					num = ((!object.Equals(((ZoneFcmJudgePayResp)(this)).RetInfo, ((ZoneFcmJudgePayResp)(other)).RetInfo)) ? 9 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 8 : 2);
					break;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((ZoneFcmJudgePayResp)(this)).Msg.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0088;
				case 8:
					num2 ^= ((ZoneFcmJudgePayResp)(this)).ForbidPay.GetHashCode();
					goto IL_014b;
				case 9:
					num2 ^= ((ZoneFcmJudgePayResp)(this)).Msg.GetHashCode();
					goto IL_0088;
				case 0:
					if (((ZoneFcmJudgePayResp)(this)).Title.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0046;
				case 5:
					if (((ZoneFcmJudgePayResp)(this)).ForbidPay)
					{
						num = 8;
						continue;
					}
					goto IL_014b;
				case 3:
					num2 ^= ((ZoneFcmJudgePayResp)(this)).Title.GetHashCode();
					goto IL_0046;
				case 1:
					num2 ^= ((ZoneFcmJudgePayResp)(this)).RetInfo.GetHashCode();
					goto IL_006d;
				case 7:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0088:
					num = 7;
					continue;
					IL_0046:
					num = 2;
					continue;
					IL_014b:
					num = 0;
					continue;
					IL_006d:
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
						goto __obf_state_567_default;
			__obf_state_567_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneFcmJudgePayResp)(this)).ForbidPay ? ((byte)1) : ((byte)0))) != 0);
				goto IL_009d;
			__obf_state_567_5:
				if (((ZoneFcmJudgePayResp)(this)).Msg.Length != 0)
				{
					goto __obf_state_567_4;
				}
				goto IL_0199;
			__obf_state_567_default:
				if (retInfo_ != null)
				{
					goto __obf_state_567_8;
				}
				goto IL_00fd;
			__obf_state_567_6:
				if (((ZoneFcmJudgePayResp)(this)).ForbidPay)
				{
					goto __obf_state_567_7;
				}
				goto IL_009d;
			__obf_state_567_1:
				if (_unknownFields != null)
				{
					goto __obf_state_567_9;
				}
				return;
			__obf_state_567_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFcmJudgePayResp)(this)).RetInfo));
				goto IL_00fd;
			__obf_state_567_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmJudgePayResp)(this)).Msg));
				goto IL_0199;
			__obf_state_567_0:
				if (((ZoneFcmJudgePayResp)(this)).Title.Length != 0)
				{
					goto __obf_state_567_3;
				}
				goto IL_01a4;
			__obf_state_567_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmJudgePayResp)(this)).Title));
				goto IL_01a4;
			__obf_state_567_9:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01a4:
				goto __obf_state_567_5;
			IL_009d:
				goto __obf_state_567_0;
			IL_0199:
				goto __obf_state_567_1;
			IL_00fd:
				goto __obf_state_567_6;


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
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmJudgePayResp)(this)).Title))));
					goto IL_0085;
				case 9:
					num2 += 2;
					goto IL_018b;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFcmJudgePayResp)(this)).RetInfo));
					goto IL_0118;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					if (((ZoneFcmJudgePayResp)(this)).ForbidPay)
					{
						num = 9;
						continue;
					}
					goto IL_018b;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0118;
				case 4:
					if (((ZoneFcmJudgePayResp)(this)).Title.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0085;
				case 5:
					if (((ZoneFcmJudgePayResp)(this)).Msg.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00e2;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmJudgePayResp)(this)).Msg))));
					goto IL_00e2;
				case 8:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0118:
					num = 6;
					continue;
					IL_00e2:
					num = 8;
					continue;
					IL_018b:
					num = 4;
					continue;
					IL_0085:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFcmJudgePayResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_568_default;
			__obf_state_568_6:
				if (retInfo_ == null)
				{
					goto __obf_state_568_8;
				}
				goto IL_0123;
			__obf_state_568_9:
				((ZoneFcmJudgePayResp)(this)).Msg = (string)(((ZoneFcmJudgePayResp)(other)).Msg);
				goto IL_0083;
			__obf_state_568_10:
				if (((ZoneFcmJudgePayResp)(other)).Title.Length != 0)
				{
					goto __obf_state_568_0;
				}
				goto IL_00ec;
			__obf_state_568_0:
				((ZoneFcmJudgePayResp)(this)).Title = (string)(((ZoneFcmJudgePayResp)(other)).Title);
				goto IL_00ec;
			__obf_state_568_4:
				((ZoneFcmJudgePayResp)(this)).ForbidPay = ((((ZoneFcmJudgePayResp)(other)).ForbidPay ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e1;
			__obf_state_568_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_568_6;
				}
				goto IL_007a;
			__obf_state_568_7:
				((RetInfo)(((ZoneFcmJudgePayResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFcmJudgePayResp)(other)).RetInfo));
				goto IL_007a;
			__obf_state_568_5:
				if (((ZoneFcmJudgePayResp)(other)).Msg.Length != 0)
				{
					goto __obf_state_568_9;
				}
				goto IL_0083;
			__obf_state_568_3:
				if (((ZoneFcmJudgePayResp)(other)).ForbidPay)
				{
					goto __obf_state_568_4;
				}
				goto IL_00e1;
			__obf_state_568_8:
				((ZoneFcmJudgePayResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0123;
			__obf_state_568_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0083:
				goto __obf_state_568_1;
			IL_007a:
				goto __obf_state_568_3;
			IL_00e1:
				goto __obf_state_568_10;
			IL_0123:
				goto __obf_state_568_7;
			IL_00ec:
				goto __obf_state_568_5;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 12 : 10);
						continue;
					case 10:
						((ZoneFcmJudgePayResp)(this)).Title = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFcmJudgePayResp)(this)).RetInfo));
						break;
					case 4:
						((ZoneFcmJudgePayResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01d8;
					default:
						num = ((num2 <= (uint)16) ? 9 : 1);
						continue;
					case 9:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 7);
						continue;
					case 7:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_01d8;
					case 0:
						((ZoneFcmJudgePayResp)(this)).Msg = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_00db;
						}
						num = 11;
						continue;
					case 12:
						if (num2 == (uint)34)
						{
							num = 0;
							continue;
						}
						goto IL_00db;
					case 11:
						((ZoneFcmJudgePayResp)(this)).ForbidPay = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						IL_00db:
						num = 6;
						continue;
						IL_01d8:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
