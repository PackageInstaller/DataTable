namespace Vcm.Protocol
{
	public sealed class ZoneTaskInfoResp : IMessage<ZoneTaskInfoResp>, IMessage, IEquatable<ZoneTaskInfoResp>, IDeepCloneable<ZoneTaskInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneTaskInfoResp> _parser = new MessageParser<ZoneTaskInfoResp>(() => new ZoneTaskInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TaskDataListFieldNumber = 2;

		private static readonly FieldCodec<ZoneTaskDataItemMsg> _repeated_taskDataList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneTaskDataItemMsg>)(ZoneTaskDataItemMsg.Parser));

		private readonly RepeatedField<ZoneTaskDataItemMsg> taskDataList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneTaskInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleTaskReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneTaskInfoResp.Descriptor;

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
		public RepeatedField<ZoneTaskDataItemMsg> TaskDataList => taskDataList_;

		[DebuggerNonUserCode]
		public ZoneTaskInfoResp()
		{
			taskDataList_ = new RepeatedField<ZoneTaskDataItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneTaskInfoResp(ZoneTaskInfoResp other)
		{
			int num = 2;
			ZoneTaskInfoResp zoneTaskInfoResp3 = default;
			ZoneTaskInfoResp zoneTaskInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneTaskInfoResp zoneTaskInfoResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneTaskInfoResp2 = zoneTaskInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneTaskInfoResp2 = zoneTaskInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneTaskInfoResp.retInfo_ = (RetInfo)obj;
						taskDataList_ = ((RepeatedField<ZoneTaskDataItemMsg>)(other.taskDataList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneTaskInfoResp = zoneTaskInfoResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneTaskInfoResp3 = this;
					num = 0;
				}
				else
				{
					zoneTaskInfoResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneTaskInfoResp Clone()
		{
			return new ZoneTaskInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneTaskInfoResp)(this)).Equals((ZoneTaskInfoResp)(other as ZoneTaskInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneTaskInfoResp other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).Equals((RepeatedField<ZoneTaskDataItemMsg>)(other.taskDataList_))) ? 6 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (object.Equals(((ZoneTaskInfoResp)(this)).RetInfo, ((ZoneTaskInfoResp)(other)).RetInfo) ? 7 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 2 : 1);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
					num2 ^= ((ZoneTaskInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0059;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0059;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						num2 ^= taskDataList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0059:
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
						goto __obf_state_1138_default;
			__obf_state_1138_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneTaskInfoResp)(this)).RetInfo));
				goto IL_001e;
			__obf_state_1138_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1138_3;
				}
				goto IL_001e;
			__obf_state_1138_1:
				((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).WriteTo(ref output, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1138_2;
				}
				return;
			__obf_state_1138_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1138_1;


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
					num2 += ((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).CalculateSize((FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneTaskInfoResp)(this)).RetInfo))))));
					goto IL_00d0;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00d0;
					}
					IL_00d0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneTaskInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1139_default;
			__obf_state_1139_4:
				if (retInfo_ == null)
				{
					goto __obf_state_1139_0;
				}
				goto IL_007f;
			__obf_state_1139_2:
				((RetInfo)(((ZoneTaskInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneTaskInfoResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_1139_0:
				((ZoneTaskInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_007f;
			__obf_state_1139_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1139_4;
				}
				goto IL_0024;
			__obf_state_1139_3:
				{
					((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).Add((IEnumerable<ZoneTaskDataItemMsg>)(other.taskDataList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_1139_2;
			IL_0024:
				goto __obf_state_1139_3;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0051;
					case 7:
						num = ((num2 != (uint)18) ? 2 : 4);
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 7 : 3);
						continue;
					case 4:
						((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneTaskInfoResp)(this)).RetInfo));
						break;
					case 1:
						((ZoneTaskInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0051;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0051:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
