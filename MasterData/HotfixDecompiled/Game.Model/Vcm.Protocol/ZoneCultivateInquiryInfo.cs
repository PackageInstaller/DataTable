namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInquiryInfo : IMessage<ZoneCultivateInquiryInfo>, IMessage, IEquatable<ZoneCultivateInquiryInfo>, IDeepCloneable<ZoneCultivateInquiryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInquiryInfo> _parser = new MessageParser<ZoneCultivateInquiryInfo>(() => new ZoneCultivateInquiryInfo());

		private UnknownFieldSet _unknownFields;

		public const int InquiryTaskListFieldNumber = 1;

		private ZoneCultivateTaskInfo inquiryTaskList_;

		public const int InquiryStoryListFieldNumber = 2;

		private CultivateInquiryStoryInfo inquiryStoryList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInquiryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInquiryInfo.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateTaskInfo InquiryTaskList
		{
			get
			{
				return inquiryTaskList_;
			}
			set
			{
				inquiryTaskList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateInquiryStoryInfo InquiryStoryList
		{
			get
			{
				return inquiryStoryList_;
			}
			set
			{
				inquiryStoryList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryInfo(ZoneCultivateInquiryInfo other)
		{
			int num = 3;
			ZoneCultivateInquiryInfo zoneCultivateInquiryInfo3 = default;
			ZoneCultivateInquiryInfo zoneCultivateInquiryInfo4 = default;
			object obj3 = default;
			ZoneCultivateInquiryInfo zoneCultivateInquiryInfo6 = default;
			ZoneCultivateInquiryInfo zoneCultivateInquiryInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateInquiryInfo zoneCultivateInquiryInfo2;
				object obj2;
				ZoneCultivateInquiryInfo zoneCultivateInquiryInfo5;
				object obj4;
				switch (num)
				{
				case 1:
					zoneCultivateInquiryInfo2 = zoneCultivateInquiryInfo3;
					obj2 = null;
					goto IL_009d;
				case 0:
					zoneCultivateInquiryInfo4.inquiryTaskList_ = (ZoneCultivateTaskInfo)obj3;
					if (other.inquiryStoryList_ == null)
					{
						zoneCultivateInquiryInfo6 = this;
						num = 6;
					}
					else
					{
						zoneCultivateInquiryInfo6 = this;
						num = 2;
					}
					break;
				case 6:
					zoneCultivateInquiryInfo5 = zoneCultivateInquiryInfo6;
					obj4 = null;
					goto IL_00c4;
				case 2:
					zoneCultivateInquiryInfo5 = zoneCultivateInquiryInfo6;
					obj4 = ((CultivateInquiryStoryInfo)(other.inquiryStoryList_)).Clone();
					goto IL_00c4;
				default:
					this..ctor();
					if (other.inquiryTaskList_ == null)
					{
						zoneCultivateInquiryInfo3 = this;
						num = 1;
					}
					else
					{
						zoneCultivateInquiryInfo3 = this;
						num = 4;
					}
					break;
				case 4:
					zoneCultivateInquiryInfo2 = zoneCultivateInquiryInfo3;
					obj2 = ((ZoneCultivateTaskInfo)(other.inquiryTaskList_)).Clone();
					goto IL_009d;
				case 5:
					{
						zoneCultivateInquiryInfo.inquiryStoryList_ = (CultivateInquiryStoryInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj2;
					zoneCultivateInquiryInfo4 = zoneCultivateInquiryInfo2;
					num = 0;
					break;
					IL_00c4:
					obj = obj4;
					zoneCultivateInquiryInfo = zoneCultivateInquiryInfo5;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryInfo Clone()
		{
			return new ZoneCultivateInquiryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInquiryInfo)(this)).Equals((ZoneCultivateInquiryInfo)(other as ZoneCultivateInquiryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInquiryInfo other)
		{
			int num = ((other != null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((ZoneCultivateInquiryInfo)(this)).InquiryTaskList, ((ZoneCultivateInquiryInfo)(other)).InquiryTaskList) ? 2 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
					num = ((!object.Equals(((ZoneCultivateInquiryInfo)(this)).InquiryStoryList, ((ZoneCultivateInquiryInfo)(other)).InquiryStoryList)) ? 4 : 7);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInquiryInfo)(this)).InquiryStoryList.GetHashCode()));
					goto IL_006c;
				case 2:
					if (inquiryStoryList_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_006c;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInquiryInfo)(this)).InquiryTaskList.GetHashCode()));
					goto IL_0074;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (inquiryTaskList_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0074;
					}
					IL_006c:
					num = 3;
					continue;
					IL_0074:
					num = 2;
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
						goto __obf_state_641_default;
			__obf_state_641_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInquiryInfo)(this)).InquiryStoryList));
				goto IL_00a7;
			__obf_state_641_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_641_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInquiryInfo)(this)).InquiryTaskList));
				goto IL_00b2;
			__obf_state_641_2:
				if (inquiryStoryList_ != null)
				{
					goto __obf_state_641_5;
				}
				goto IL_00a7;
			__obf_state_641_default:
				if (inquiryTaskList_ != null)
				{
					goto __obf_state_641_4;
				}
				goto IL_00b2;
			__obf_state_641_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_641_1;
					}
					return;
				}
			IL_00a7:
				goto __obf_state_641_0;
			IL_00b2:
				goto __obf_state_641_2;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInquiryInfo)(this)).InquiryTaskList))));
					goto IL_00d0;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInquiryInfo)(this)).InquiryStoryList));
					goto IL_004a;
				case 2:
					if (inquiryStoryList_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_004a;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (inquiryTaskList_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_00d0;
					}
					IL_00d0:
					num = 2;
					continue;
					IL_004a:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInquiryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_642_default;
			__obf_state_642_8:
				((ZoneCultivateInquiryInfo)(this)).InquiryStoryList = (CultivateInquiryStoryInfo)(new CultivateInquiryStoryInfo());
				goto IL_00f3;
			__obf_state_642_2:
				((CultivateInquiryStoryInfo)(((ZoneCultivateInquiryInfo)(this)).InquiryStoryList)).MergeFrom((CultivateInquiryStoryInfo)(((ZoneCultivateInquiryInfo)(other)).InquiryStoryList));
				goto IL_0131;
			__obf_state_642_5:
				((ZoneCultivateInquiryInfo)(this)).InquiryTaskList = (ZoneCultivateTaskInfo)(new ZoneCultivateTaskInfo());
				goto IL_0089;
			__obf_state_642_4:
				((ZoneCultivateTaskInfo)(((ZoneCultivateInquiryInfo)(this)).InquiryTaskList)).MergeFrom((ZoneCultivateTaskInfo)(((ZoneCultivateInquiryInfo)(other)).InquiryTaskList));
				goto IL_0054;
			__obf_state_642_1:
				if (other.inquiryStoryList_ != null)
				{
					goto __obf_state_642_0;
				}
				goto IL_0131;
			__obf_state_642_6:
				if (inquiryTaskList_ == null)
				{
					goto __obf_state_642_5;
				}
				goto IL_0089;
			__obf_state_642_default:
				if (other.inquiryTaskList_ != null)
				{
					goto __obf_state_642_6;
				}
				goto IL_0054;
			__obf_state_642_0:
				if (inquiryStoryList_ == null)
				{
					goto __obf_state_642_8;
				}
				goto IL_00f3;
			__obf_state_642_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0131:
				goto __obf_state_642_3;
			IL_00f3:
				goto __obf_state_642_2;
			IL_0054:
				goto __obf_state_642_1;
			IL_0089:
				goto __obf_state_642_4;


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
					case 5:
						if (inquiryTaskList_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0090;
					case 6:
						num = ((num2 == (uint)18) ? 4 : 2);
						continue;
					case 4:
						if (inquiryStoryList_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0146;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 6);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInquiryInfo)(this)).InquiryTaskList));
						break;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInquiryInfo)(this)).InquiryStoryList));
						break;
					case 3:
						((ZoneCultivateInquiryInfo)(this)).InquiryTaskList = (ZoneCultivateTaskInfo)(new ZoneCultivateTaskInfo());
						goto IL_0090;
					case 7:
						{
							((ZoneCultivateInquiryInfo)(this)).InquiryStoryList = (CultivateInquiryStoryInfo)(new CultivateInquiryStoryInfo());
							goto IL_0146;
						}
						IL_0146:
						num = 9;
						continue;
						IL_0090:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
