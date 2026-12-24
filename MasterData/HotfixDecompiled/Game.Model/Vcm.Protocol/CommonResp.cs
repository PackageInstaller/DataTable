namespace Vcm.Protocol
{
	public sealed class CommonResp : IMessage<CommonResp>, IMessage, IEquatable<CommonResp>, IDeepCloneable<CommonResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<CommonResp> _parser = new MessageParser<CommonResp>(() => new CommonResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<CommonResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CommonResp.Descriptor;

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
		public CommonResp()
		{
		}

		[DebuggerNonUserCode]
		public CommonResp(CommonResp other)
		{
			int num = 3;
			CommonResp commonResp3 = default;
			CommonResp commonResp = default;
			object obj = default;
			while (true)
			{
				CommonResp commonResp2;
				object obj2;
				switch (num)
				{
				case 0:
					commonResp2 = commonResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					commonResp2 = commonResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						commonResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					commonResp = commonResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					commonResp3 = this;
					num = 1;
				}
				else
				{
					commonResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public CommonResp Clone()
		{
			return new CommonResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CommonResp)(this)).Equals((CommonResp)(other as CommonResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(CommonResp other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((CommonResp)(this)).RetInfo, ((CommonResp)(other)).RetInfo)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 4 : 2);
					break;
				case 0:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CommonResp)(this)).RetInfo.GetHashCode()));
					goto IL_0084;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0084:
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
						goto __obf_state_39_default;
			__obf_state_39_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CommonResp)(this)).RetInfo));
				goto IL_008e;
			__obf_state_39_0:
				if (_unknownFields != null)
				{
					goto __obf_state_39_1;
				}
				return;
			__obf_state_39_default:
				if (retInfo_ != null)
				{
					goto __obf_state_39_3;
				}
				goto IL_008e;
			__obf_state_39_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008e:
				goto __obf_state_39_0;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_002b;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((CommonResp)(this)).RetInfo));
						goto IL_002b;
					}
					IL_002b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CommonResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_40_default;
			__obf_state_40_3:
				((CommonResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0039;
			__obf_state_40_0:
				((RetInfo)(((CommonResp)(this)).RetInfo)).MergeFrom((RetInfo)(((CommonResp)(other)).RetInfo));
				goto IL_0049;
			__obf_state_40_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_40_1;
				}
				goto IL_0049;
			__obf_state_40_1:
				if (retInfo_ == null)
				{
					goto __obf_state_40_3;
				}
				goto IL_0039;
			__obf_state_40_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_40_0;
			IL_0049:
				goto __obf_state_40_4;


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
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CommonResp)(this)).RetInfo));
						break;
					case 1:
						((CommonResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0044;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						{
							if (retInfo_ == null)
							{
								num = 1;
								continue;
							}
							goto IL_0044;
						}
						IL_0044:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
