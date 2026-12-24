namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCompleteTxtBubbleResp : IMessage<ZoneCultivateCompleteTxtBubbleResp>, IMessage, IEquatable<ZoneCultivateCompleteTxtBubbleResp>, IDeepCloneable<ZoneCultivateCompleteTxtBubbleResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCompleteTxtBubbleResp> _parser = new MessageParser<ZoneCultivateCompleteTxtBubbleResp>(() => new ZoneCultivateCompleteTxtBubbleResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCompleteTxtBubbleResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[112];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCompleteTxtBubbleResp.Descriptor;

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
		public ZoneCultivateCompleteTxtBubbleResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompleteTxtBubbleResp(ZoneCultivateCompleteTxtBubbleResp other)
		{
			int num = 1;
			ZoneCultivateCompleteTxtBubbleResp zoneCultivateCompleteTxtBubbleResp3 = default;
			ZoneCultivateCompleteTxtBubbleResp zoneCultivateCompleteTxtBubbleResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCompleteTxtBubbleResp zoneCultivateCompleteTxtBubbleResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateCompleteTxtBubbleResp2 = zoneCultivateCompleteTxtBubbleResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneCultivateCompleteTxtBubbleResp2 = zoneCultivateCompleteTxtBubbleResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCultivateCompleteTxtBubbleResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCompleteTxtBubbleResp = zoneCultivateCompleteTxtBubbleResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateCompleteTxtBubbleResp3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateCompleteTxtBubbleResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompleteTxtBubbleResp Clone()
		{
			return new ZoneCultivateCompleteTxtBubbleResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCompleteTxtBubbleResp)(this)).Equals((ZoneCultivateCompleteTxtBubbleResp)(other as ZoneCultivateCompleteTxtBubbleResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCompleteTxtBubbleResp other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo, ((ZoneCultivateCompleteTxtBubbleResp)(other)).RetInfo)) ? 4 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo.GetHashCode();
					goto IL_0040;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0040;
					}
					IL_0040:
					num = 3;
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
						goto __obf_state_778_default;
			__obf_state_778_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_778_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo));
				goto IL_0041;
			__obf_state_778_3:
				if (_unknownFields != null)
				{
					goto __obf_state_778_0;
				}
				return;
			__obf_state_778_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_778_2;
					}
					goto IL_0041;
				}
			IL_0041:
				goto __obf_state_778_3;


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
						num = 0;
						continue;
					}
					goto IL_0086;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo))))));
					goto IL_0086;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0086:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCompleteTxtBubbleResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_779_default;
			__obf_state_779_2:
				((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0092;
			__obf_state_779_3:
				((RetInfo)(((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCompleteTxtBubbleResp)(other)).RetInfo));
				goto IL_0043;
			__obf_state_779_4:
				if (retInfo_ == null)
				{
					goto __obf_state_779_2;
				}
				goto IL_0092;
			__obf_state_779_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_779_4;
				}
				goto IL_0043;
			__obf_state_779_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0092:
				goto __obf_state_779_3;
			IL_0043:
				goto __obf_state_779_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0028;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCompleteTxtBubbleResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							if (retInfo_ == null)
							{
								num = 1;
								continue;
							}
							goto IL_0028;
						}
						IL_0028:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
