namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInquiryStoryRewardResp : IMessage<ZoneCultivateInquiryStoryRewardResp>, IMessage, IEquatable<ZoneCultivateInquiryStoryRewardResp>, IDeepCloneable<ZoneCultivateInquiryStoryRewardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInquiryStoryRewardResp> _parser = new MessageParser<ZoneCultivateInquiryStoryRewardResp>(() => new ZoneCultivateInquiryStoryRewardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InquiryInfoFieldNumber = 2;

		private ZoneCultivateInquiryInfo inquiryInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInquiryStoryRewardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[154];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInquiryStoryRewardResp.Descriptor;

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
		public ZoneCultivateInquiryInfo InquiryInfo
		{
			get
			{
				return inquiryInfo_;
			}
			set
			{
				inquiryInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryStoryRewardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryStoryRewardResp(ZoneCultivateInquiryStoryRewardResp other)
		{
			int num = 4;
			ZoneCultivateInquiryStoryRewardResp zoneCultivateInquiryStoryRewardResp2 = default;
			ZoneCultivateInquiryStoryRewardResp zoneCultivateInquiryStoryRewardResp4 = default;
			ZoneCultivateInquiryStoryRewardResp zoneCultivateInquiryStoryRewardResp5 = default;
			object obj3 = default;
			ZoneCultivateInquiryStoryRewardResp zoneCultivateInquiryStoryRewardResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateInquiryStoryRewardResp zoneCultivateInquiryStoryRewardResp6;
				object obj4;
				ZoneCultivateInquiryStoryRewardResp zoneCultivateInquiryStoryRewardResp3;
				object obj2;
				switch (num)
				{
				case 5:
					zoneCultivateInquiryStoryRewardResp6 = zoneCultivateInquiryStoryRewardResp2;
					obj4 = null;
					goto IL_00a0;
				case 6:
					zoneCultivateInquiryStoryRewardResp3 = zoneCultivateInquiryStoryRewardResp4;
					obj2 = ((ZoneCultivateInquiryInfo)(other.inquiryInfo_)).Clone();
					goto IL_00c7;
				case 1:
					zoneCultivateInquiryStoryRewardResp6 = zoneCultivateInquiryStoryRewardResp2;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 2:
					zoneCultivateInquiryStoryRewardResp3 = zoneCultivateInquiryStoryRewardResp4;
					obj2 = null;
					goto IL_00c7;
				case 0:
					zoneCultivateInquiryStoryRewardResp5.retInfo_ = (RetInfo)obj3;
					if (other.inquiryInfo_ == null)
					{
						zoneCultivateInquiryStoryRewardResp4 = this;
						num = 2;
					}
					else
					{
						zoneCultivateInquiryStoryRewardResp4 = this;
						num = 6;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateInquiryStoryRewardResp2 = this;
						num = 5;
					}
					else
					{
						zoneCultivateInquiryStoryRewardResp2 = this;
						num = 1;
					}
					break;
				case 3:
					{
						zoneCultivateInquiryStoryRewardResp.inquiryInfo_ = (ZoneCultivateInquiryInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c7:
					obj = obj2;
					zoneCultivateInquiryStoryRewardResp = zoneCultivateInquiryStoryRewardResp3;
					num = 3;
					break;
					IL_00a0:
					obj3 = obj4;
					zoneCultivateInquiryStoryRewardResp5 = zoneCultivateInquiryStoryRewardResp6;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryStoryRewardResp Clone()
		{
			return new ZoneCultivateInquiryStoryRewardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInquiryStoryRewardResp)(this)).Equals((ZoneCultivateInquiryStoryRewardResp)(other as ZoneCultivateInquiryStoryRewardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInquiryStoryRewardResp other)
		{
			int num = ((other == null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo, ((ZoneCultivateInquiryStoryRewardResp)(other)).RetInfo)) ? 7 : 2);
					break;
				case 2:
					num = (object.Equals(((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo, ((ZoneCultivateInquiryStoryRewardResp)(other)).InquiryInfo) ? 1 : 5);
					break;
				case 1:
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
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (inquiryInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0050;
				case 5:
					num2 ^= ((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo.GetHashCode();
					goto IL_0050;
				case 2:
					num2 ^= ((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo.GetHashCode();
					goto IL_0048;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0048;
					}
					IL_0050:
					num = 4;
					continue;
					IL_0048:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					if (inquiryInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo));
					goto IL_0061;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo));
					break;
				default:
					{
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0061:
					num = 0;
					continue;
				}
				num = 1;
			}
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo))));
					goto IL_00e3;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo))))));
					goto IL_0029;
				case 1:
					if (inquiryInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0029;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00e3;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00e3:
					num = 1;
					continue;
					IL_0029:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInquiryStoryRewardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_839_default;
			__obf_state_839_0:
				((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00ed;
			__obf_state_839_1:
				((ZoneCultivateInquiryInfo)(((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo)).MergeFrom((ZoneCultivateInquiryInfo)(((ZoneCultivateInquiryStoryRewardResp)(other)).InquiryInfo));
				goto IL_009c;
			__obf_state_839_3:
				((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
				goto IL_00cb;
			__obf_state_839_4:
				if (other.inquiryInfo_ != null)
				{
					goto __obf_state_839_7;
				}
				goto IL_009c;
			__obf_state_839_7:
				if (inquiryInfo_ == null)
				{
					goto __obf_state_839_3;
				}
				goto IL_00cb;
			__obf_state_839_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_839_2;
				}
				goto IL_0057;
			__obf_state_839_2:
				if (retInfo_ == null)
				{
					goto __obf_state_839_0;
				}
				goto IL_00ed;
			__obf_state_839_5:
				((RetInfo)(((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateInquiryStoryRewardResp)(other)).RetInfo));
				goto IL_0057;
			__obf_state_839_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009c:
				goto __obf_state_839_8;
			IL_0057:
				goto __obf_state_839_4;
			IL_00ed:
				goto __obf_state_839_5;
			IL_00cb:
				goto __obf_state_839_1;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_00f5;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo));
						break;
					case 7:
						((ZoneCultivateInquiryStoryRewardResp)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
						goto IL_0043;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 5);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 8:
						((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00f5;
					case 4:
						if (inquiryInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0043;
					case 3:
						num = ((num2 == (uint)18) ? 4 : 0);
						continue;
					case 2:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInquiryStoryRewardResp)(this)).RetInfo));
							break;
						}
						IL_0043:
						num = 1;
						continue;
						IL_00f5:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
