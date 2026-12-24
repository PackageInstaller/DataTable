namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInquiryTaskInfoResp : IMessage<ZoneCultivateInquiryTaskInfoResp>, IMessage, IEquatable<ZoneCultivateInquiryTaskInfoResp>, IDeepCloneable<ZoneCultivateInquiryTaskInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInquiryTaskInfoResp> _parser = new MessageParser<ZoneCultivateInquiryTaskInfoResp>(() => new ZoneCultivateInquiryTaskInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TaskInfoFieldNumber = 2;

		private ZoneCultivateTaskInfo taskInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInquiryTaskInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1087374253), (-2037998273))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInquiryTaskInfoResp.Descriptor;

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
		public ZoneCultivateTaskInfo TaskInfo
		{
			get
			{
				return taskInfo_;
			}
			set
			{
				taskInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryTaskInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryTaskInfoResp(ZoneCultivateInquiryTaskInfoResp other)
		{
			int num = 1;
			ZoneCultivateInquiryTaskInfoResp zoneCultivateInquiryTaskInfoResp5 = default;
			ZoneCultivateInquiryTaskInfoResp zoneCultivateInquiryTaskInfoResp3 = default;
			ZoneCultivateInquiryTaskInfoResp zoneCultivateInquiryTaskInfoResp6 = default;
			object obj4 = default;
			ZoneCultivateInquiryTaskInfoResp zoneCultivateInquiryTaskInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateInquiryTaskInfoResp zoneCultivateInquiryTaskInfoResp4;
				object obj3;
				ZoneCultivateInquiryTaskInfoResp zoneCultivateInquiryTaskInfoResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivateInquiryTaskInfoResp4 = zoneCultivateInquiryTaskInfoResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 6:
					zoneCultivateInquiryTaskInfoResp2 = zoneCultivateInquiryTaskInfoResp3;
					obj2 = ((ZoneCultivateTaskInfo)(other.taskInfo_)).Clone();
					goto IL_00c4;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateInquiryTaskInfoResp5 = this;
						num = 4;
					}
					else
					{
						zoneCultivateInquiryTaskInfoResp5 = this;
						num = 0;
					}
					break;
				case 5:
					zoneCultivateInquiryTaskInfoResp6.retInfo_ = (RetInfo)obj4;
					if (other.taskInfo_ == null)
					{
						zoneCultivateInquiryTaskInfoResp3 = this;
						num = 3;
					}
					else
					{
						zoneCultivateInquiryTaskInfoResp3 = this;
						num = 6;
					}
					break;
				case 4:
					zoneCultivateInquiryTaskInfoResp4 = zoneCultivateInquiryTaskInfoResp5;
					obj3 = null;
					goto IL_009d;
				case 3:
					zoneCultivateInquiryTaskInfoResp2 = zoneCultivateInquiryTaskInfoResp3;
					obj2 = null;
					goto IL_00c4;
				case 2:
					{
						zoneCultivateInquiryTaskInfoResp.taskInfo_ = (ZoneCultivateTaskInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj2;
					zoneCultivateInquiryTaskInfoResp = zoneCultivateInquiryTaskInfoResp2;
					num = 2;
					break;
					IL_009d:
					obj4 = obj3;
					zoneCultivateInquiryTaskInfoResp6 = zoneCultivateInquiryTaskInfoResp4;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryTaskInfoResp Clone()
		{
			return new ZoneCultivateInquiryTaskInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInquiryTaskInfoResp)(this)).Equals((ZoneCultivateInquiryTaskInfoResp)(other as ZoneCultivateInquiryTaskInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInquiryTaskInfoResp other)
		{
			int num = ((other != null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (object.Equals(((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo, ((ZoneCultivateInquiryTaskInfoResp)(other)).TaskInfo) ? 1 : 3);
					break;
				case 2:
					num = ((other == this) ? 0 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = (object.Equals(((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo, ((ZoneCultivateInquiryTaskInfoResp)(other)).RetInfo) ? 5 : 7);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00cd;
				case 1:
					num2 ^= ((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_00cd;
				case 5:
					if (taskInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00c2;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo.GetHashCode()));
						goto IL_00c2;
					}
					IL_00c2:
					num = 3;
					continue;
					IL_00cd:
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
						goto __obf_state_827_default;
			__obf_state_827_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo));
				goto IL_009f;
			__obf_state_827_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo));
				goto IL_00db;
			__obf_state_827_5:
				if (taskInfo_ != null)
				{
					goto __obf_state_827_3;
				}
				goto IL_009f;
			__obf_state_827_2:
				if (_unknownFields != null)
				{
					goto __obf_state_827_1;
				}
				return;
			__obf_state_827_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_827_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_827_4;
					}
					goto IL_00db;
				}
			IL_00db:
				goto __obf_state_827_5;
			IL_009f:
				goto __obf_state_827_2;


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
				case 5:
					if (taskInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0050;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo));
					goto IL_0050;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00e3;
				case 4:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo))));
						goto IL_00e3;
					}
					IL_0050:
					num = 1;
					continue;
					IL_00e3:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInquiryTaskInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_828_default;
			__obf_state_828_2:
				if (retInfo_ == null)
				{
					goto __obf_state_828_0;
				}
				goto IL_00e5;
			__obf_state_828_7:
				if (taskInfo_ == null)
				{
					goto __obf_state_828_4;
				}
				goto IL_00b9;
			__obf_state_828_0:
				((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00e5;
			__obf_state_828_6:
				((ZoneCultivateTaskInfo)(((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo)).MergeFrom((ZoneCultivateTaskInfo)(((ZoneCultivateInquiryTaskInfoResp)(other)).TaskInfo));
				goto IL_008c;
			__obf_state_828_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_828_2;
				}
				goto IL_0072;
			__obf_state_828_4:
				((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo = (ZoneCultivateTaskInfo)(new ZoneCultivateTaskInfo());
				goto IL_00b9;
			__obf_state_828_8:
				if (other.taskInfo_ != null)
				{
					goto __obf_state_828_7;
				}
				goto IL_008c;
			__obf_state_828_5:
				((RetInfo)(((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateInquiryTaskInfoResp)(other)).RetInfo));
				goto IL_0072;
			__obf_state_828_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b9:
				goto __obf_state_828_6;
			IL_0072:
				goto __obf_state_828_8;
			IL_008c:
				goto __obf_state_828_1;
			IL_00e5:
				goto __obf_state_828_5;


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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 9);
						continue;
					case 4:
						((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0083;
					case 0:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0083;
					case 1:
						if (taskInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0057;
					case 5:
						((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo = (ZoneCultivateTaskInfo)(new ZoneCultivateTaskInfo());
						goto IL_0057;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInquiryTaskInfoResp)(this)).TaskInfo));
						break;
					case 9:
						num = ((num2 == (uint)18) ? 1 : 7);
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInquiryTaskInfoResp)(this)).RetInfo));
						break;
					case 7:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0083:
						num = 2;
						continue;
						IL_0057:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
