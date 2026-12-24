namespace Vcm.Protocol
{
	public sealed class ZoneTaskDataItemMsg : IMessage<ZoneTaskDataItemMsg>, IMessage, IEquatable<ZoneTaskDataItemMsg>, IDeepCloneable<ZoneTaskDataItemMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneTaskDataItemMsg> _parser = new MessageParser<ZoneTaskDataItemMsg>(() => new ZoneTaskDataItemMsg());

		private UnknownFieldSet _unknownFields;

		public const int TaskIdFieldNumber = 1;

		private int taskId_;

		public const int ConditionIdFieldNumber = 2;

		private int conditionId_;

		public const int ProgressFieldNumber = 3;

		private int progress_;

		public const int StatusFieldNumber = 4;

		private int status_;

		public const int MaxProgressFieldNumber = 5;

		private int maxProgress_;

		public const int TaskCfgDataFieldNumber = 11;

		private CTaskData taskCfgData_;

		public const int ConditionCfgDataFieldNumber = 12;

		private CTaskDataCondition conditionCfgData_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneTaskDataItemMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[123];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneTaskDataItemMsg.Descriptor;

		[DebuggerNonUserCode]
		public int TaskId
		{
			get
			{
				return taskId_;
			}
			set
			{
				taskId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ConditionId
		{
			get
			{
				return conditionId_;
			}
			set
			{
				conditionId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Progress
		{
			get
			{
				return progress_;
			}
			set
			{
				progress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxProgress
		{
			get
			{
				return maxProgress_;
			}
			set
			{
				maxProgress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CTaskData TaskCfgData
		{
			get
			{
				return taskCfgData_;
			}
			set
			{
				taskCfgData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CTaskDataCondition ConditionCfgData
		{
			get
			{
				return conditionCfgData_;
			}
			set
			{
				conditionCfgData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneTaskDataItemMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneTaskDataItemMsg(ZoneTaskDataItemMsg other)
		{
			int num = 2;
			ZoneTaskDataItemMsg zoneTaskDataItemMsg6 = default;
			ZoneTaskDataItemMsg zoneTaskDataItemMsg3 = default;
			ZoneTaskDataItemMsg zoneTaskDataItemMsg4 = default;
			object obj3 = default;
			ZoneTaskDataItemMsg zoneTaskDataItemMsg = default;
			object obj = default;
			while (true)
			{
				ZoneTaskDataItemMsg zoneTaskDataItemMsg5;
				object obj4;
				ZoneTaskDataItemMsg zoneTaskDataItemMsg2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneTaskDataItemMsg5 = zoneTaskDataItemMsg6;
					obj4 = ((CTaskData)(other.taskCfgData_)).Clone();
					goto IL_00df;
				case 6:
					zoneTaskDataItemMsg2 = zoneTaskDataItemMsg3;
					obj2 = ((CTaskDataCondition)(other.conditionCfgData_)).Clone();
					goto IL_0106;
				case 0:
					zoneTaskDataItemMsg5 = zoneTaskDataItemMsg6;
					obj4 = null;
					goto IL_00df;
				case 5:
					zoneTaskDataItemMsg4.taskCfgData_ = (CTaskData)obj3;
					if (other.conditionCfgData_ == null)
					{
						zoneTaskDataItemMsg3 = this;
						num = 4;
					}
					else
					{
						zoneTaskDataItemMsg3 = this;
						num = 6;
					}
					continue;
				case 4:
					zoneTaskDataItemMsg2 = zoneTaskDataItemMsg3;
					obj2 = null;
					goto IL_0106;
				case 3:
					{
						zoneTaskDataItemMsg.conditionCfgData_ = (CTaskDataCondition)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00df:
					obj3 = obj4;
					zoneTaskDataItemMsg4 = zoneTaskDataItemMsg5;
					num = 5;
					continue;
					IL_0106:
					obj = obj2;
					zoneTaskDataItemMsg = zoneTaskDataItemMsg2;
					num = 3;
					continue;
				}
				this..ctor();
				taskId_ = other.taskId_;
				conditionId_ = other.conditionId_;
				progress_ = other.progress_;
				status_ = other.status_;
				maxProgress_ = other.maxProgress_;
				if (other.taskCfgData_ == null)
				{
					zoneTaskDataItemMsg6 = this;
					num = 0;
				}
				else
				{
					zoneTaskDataItemMsg6 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneTaskDataItemMsg Clone()
		{
			return new ZoneTaskDataItemMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneTaskDataItemMsg)(this)).Equals((ZoneTaskDataItemMsg)(other as ZoneTaskDataItemMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneTaskDataItemMsg other)
		{
			int num = ((other == null) ? 5 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 13:
					num = ((!object.Equals(((ZoneTaskDataItemMsg)(this)).ConditionCfgData, ((ZoneTaskDataItemMsg)(other)).ConditionCfgData)) ? 1 : 8);
					break;
				case 14:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((ZoneTaskDataItemMsg)(this)).TaskCfgData, ((ZoneTaskDataItemMsg)(other)).TaskCfgData) ? 13 : 11);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((ZoneTaskDataItemMsg)(this)).Status != ((ZoneTaskDataItemMsg)(other)).Status) ? 17 : 15);
					break;
				case 0:
					num = ((other == this) ? 9 : 12);
					break;
				case 12:
					num = ((((ZoneTaskDataItemMsg)(this)).TaskId == ((ZoneTaskDataItemMsg)(other)).TaskId) ? 7 : 14);
					break;
				case 7:
					num = ((((ZoneTaskDataItemMsg)(this)).ConditionId != ((ZoneTaskDataItemMsg)(other)).ConditionId) ? 2 : 16);
					break;
				case 16:
					num = ((((ZoneTaskDataItemMsg)(this)).Progress != ((ZoneTaskDataItemMsg)(other)).Progress) ? 6 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 15:
					num = ((((ZoneTaskDataItemMsg)(this)).MaxProgress != ((ZoneTaskDataItemMsg)(other)).MaxProgress) ? 4 : 3);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (((ZoneTaskDataItemMsg)(this)).ConditionId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_012e;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneTaskDataItemMsg)(this)).ConditionId.GetHashCode()));
					goto IL_012e;
				case 7:
					if (((ZoneTaskDataItemMsg)(this)).Status != 0)
					{
						num = 11;
						continue;
					}
					goto IL_014b;
				case 0:
					num2 ^= ((ZoneTaskDataItemMsg)(this)).ConditionCfgData.GetHashCode();
					goto IL_0051;
				case 5:
					num2 ^= ((ZoneTaskDataItemMsg)(this)).TaskId.GetHashCode();
					goto IL_01d2;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((ZoneTaskDataItemMsg)(this)).Progress != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ea;
				case 13:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 14:
					num2 ^= ((ZoneTaskDataItemMsg)(this)).MaxProgress.GetHashCode();
					goto IL_0073;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneTaskDataItemMsg)(this)).TaskId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01d2;
				case 1:
					if (((ZoneTaskDataItemMsg)(this)).MaxProgress != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0073;
				case 2:
					if (conditionCfgData_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 6:
					num2 ^= ((ZoneTaskDataItemMsg)(this)).Progress.GetHashCode();
					goto IL_00ea;
				case 10:
					if (taskCfgData_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_009f;
				case 3:
					num2 ^= ((ZoneTaskDataItemMsg)(this)).TaskCfgData.GetHashCode();
					goto IL_009f;
				case 11:
					{
						num2 ^= ((ZoneTaskDataItemMsg)(this)).Status.GetHashCode();
						goto IL_014b;
					}
					IL_0051:
					num = 13;
					continue;
					IL_009f:
					num = 2;
					continue;
					IL_012e:
					num = 9;
					continue;
					IL_014b:
					num = 1;
					continue;
					IL_0073:
					num = 10;
					continue;
					IL_00ea:
					num = 7;
					continue;
					IL_01d2:
					num = 15;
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
						goto __obf_state_245_default;
			__obf_state_245_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneTaskDataItemMsg)(this)).ConditionId));
				goto IL_013a;
			__obf_state_245_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneTaskDataItemMsg)(this)).Status));
				goto IL_0145;
			__obf_state_245_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneTaskDataItemMsg)(this)).TaskCfgData));
				goto IL_023d;
			__obf_state_245_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneTaskDataItemMsg)(this)).TaskId));
				goto IL_0160;
			__obf_state_245_7:
				if (_unknownFields != null)
				{
					goto __obf_state_245_9;
				}
				return;
			__obf_state_245_8:
				if (((ZoneTaskDataItemMsg)(this)).Status != 0)
				{
					goto __obf_state_245_11;
				}
				goto IL_0145;
			__obf_state_245_2:
				if (taskCfgData_ != null)
				{
					goto __obf_state_245_1;
				}
				goto IL_023d;
			__obf_state_245_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneTaskDataItemMsg)(this)).MaxProgress));
				goto IL_01f5;
			__obf_state_245_15:
				if (((ZoneTaskDataItemMsg)(this)).ConditionId != 0)
				{
					goto __obf_state_245_12;
				}
				goto IL_013a;
			__obf_state_245_5:
				if (conditionCfgData_ != null)
				{
					goto __obf_state_245_13;
				}
				goto IL_02ac;
			__obf_state_245_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_245_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneTaskDataItemMsg)(this)).ConditionCfgData));
				goto IL_02ac;
			__obf_state_245_10:
				if (((ZoneTaskDataItemMsg)(this)).Progress != 0)
				{
					goto __obf_state_245_0;
				}
				goto IL_0248;
			__obf_state_245_default:
				if (((ZoneTaskDataItemMsg)(this)).TaskId != 0)
				{
					goto __obf_state_245_3;
				}
				goto IL_0160;
			__obf_state_245_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneTaskDataItemMsg)(this)).Progress));
				goto IL_0248;
			__obf_state_245_14:
				{
					if (((ZoneTaskDataItemMsg)(this)).MaxProgress != 0)
					{
						goto __obf_state_245_4;
					}
					goto IL_01f5;
				}
			IL_0160:
				goto __obf_state_245_15;
			IL_0248:
				goto __obf_state_245_8;
			IL_023d:
				goto __obf_state_245_5;
			IL_02ac:
				goto __obf_state_245_7;
			IL_01f5:
				goto __obf_state_245_2;
			IL_0145:
				goto __obf_state_245_14;
			IL_013a:
				goto __obf_state_245_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ZoneTaskDataItemMsg)(this)).ConditionId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_020e;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneTaskDataItemMsg)(this)).TaskId));
					goto IL_0203;
				case 15:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneTaskDataItemMsg)(this)).MaxProgress))));
					goto IL_019d;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneTaskDataItemMsg)(this)).TaskCfgData));
					goto IL_0219;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneTaskDataItemMsg)(this)).ConditionId))));
					goto IL_020e;
				case 2:
					if (((ZoneTaskDataItemMsg)(this)).MaxProgress != 0)
					{
						num = 5;
						continue;
					}
					goto IL_019d;
				case 4:
					if (taskCfgData_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0219;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (((ZoneTaskDataItemMsg)(this)).Progress != 0)
					{
						num = 13;
						continue;
					}
					goto IL_006b;
				default:
					num2 = 0;
					if (((ZoneTaskDataItemMsg)(this)).TaskId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0203;
				case 3:
					if (conditionCfgData_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_01f8;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneTaskDataItemMsg)(this)).Progress));
					goto IL_006b;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneTaskDataItemMsg)(this)).Status))));
					goto IL_0063;
				case 9:
					if (((ZoneTaskDataItemMsg)(this)).Status != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0063;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneTaskDataItemMsg)(this)).ConditionCfgData));
						goto IL_01f8;
					}
					IL_019d:
					num = 4;
					continue;
					IL_0063:
					num = 2;
					continue;
					IL_01f8:
					num = 15;
					continue;
					IL_020e:
					num = 8;
					continue;
					IL_006b:
					num = 9;
					continue;
					IL_0203:
					num = 7;
					continue;
					IL_0219:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneTaskDataItemMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_246_default;
			__obf_state_246_14:
				((ZoneTaskDataItemMsg)(this)).ConditionId = (((ZoneTaskDataItemMsg)(other)).ConditionId);
				goto IL_01dc;
			__obf_state_246_5:
				((CTaskData)(((ZoneTaskDataItemMsg)(this)).TaskCfgData)).MergeFrom((CTaskData)(((ZoneTaskDataItemMsg)(other)).TaskCfgData));
				goto IL_0214;
			__obf_state_246_3:
				if (((ZoneTaskDataItemMsg)(other)).ConditionId != 0)
				{
					goto __obf_state_246_14;
				}
				goto IL_01dc;
			__obf_state_246_13:
				((ZoneTaskDataItemMsg)(this)).Status = (((ZoneTaskDataItemMsg)(other)).Status);
				goto IL_0062;
			__obf_state_246_16:
				((ZoneTaskDataItemMsg)(this)).ConditionCfgData = (CTaskDataCondition)(new CTaskDataCondition());
				goto IL_0186;
			__obf_state_246_1:
				((CTaskDataCondition)(((ZoneTaskDataItemMsg)(this)).ConditionCfgData)).MergeFrom((CTaskDataCondition)(((ZoneTaskDataItemMsg)(other)).ConditionCfgData));
				goto IL_0191;
			__obf_state_246_8:
				((ZoneTaskDataItemMsg)(this)).TaskCfgData = (CTaskData)(new CTaskData());
				goto IL_00d7;
			__obf_state_246_0:
				if (conditionCfgData_ == null)
				{
					goto __obf_state_246_16;
				}
				goto IL_0186;
			__obf_state_246_15:
				((ZoneTaskDataItemMsg)(this)).Progress = (((ZoneTaskDataItemMsg)(other)).Progress);
				goto IL_0252;
			__obf_state_246_11:
				if (((ZoneTaskDataItemMsg)(other)).MaxProgress != 0)
				{
					goto __obf_state_246_12;
				}
				goto IL_022f;
			__obf_state_246_7:
				if (((ZoneTaskDataItemMsg)(other)).Status != 0)
				{
					goto __obf_state_246_13;
				}
				goto IL_0062;
			__obf_state_246_10:
				if (taskCfgData_ == null)
				{
					goto __obf_state_246_8;
				}
				goto IL_00d7;
			__obf_state_246_6:
				if (other.conditionCfgData_ != null)
				{
					goto __obf_state_246_0;
				}
				goto IL_0191;
			__obf_state_246_12:
				((ZoneTaskDataItemMsg)(this)).MaxProgress = (((ZoneTaskDataItemMsg)(other)).MaxProgress);
				goto IL_022f;
			__obf_state_246_18:
				if (other.taskCfgData_ != null)
				{
					goto __obf_state_246_10;
				}
				goto IL_0214;
			__obf_state_246_9:
				((ZoneTaskDataItemMsg)(this)).TaskId = (((ZoneTaskDataItemMsg)(other)).TaskId);
				goto IL_0159;
			__obf_state_246_2:
				if (((ZoneTaskDataItemMsg)(other)).Progress != 0)
				{
					goto __obf_state_246_15;
				}
				goto IL_0252;
			__obf_state_246_default:
				if (((ZoneTaskDataItemMsg)(other)).TaskId != 0)
				{
					goto __obf_state_246_9;
				}
				goto IL_0159;
			__obf_state_246_17:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0186:
				goto __obf_state_246_1;
			IL_0159:
				goto __obf_state_246_3;
			IL_0062:
				goto __obf_state_246_11;
			IL_01dc:
				goto __obf_state_246_2;
			IL_0214:
				goto __obf_state_246_6;
			IL_022f:
				goto __obf_state_246_18;
			IL_0252:
				goto __obf_state_246_7;
			IL_00d7:
				goto __obf_state_246_5;
			IL_0191:
				goto __obf_state_246_17;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 18 : 19);
						continue;
					case 7:
						if (num2 != (uint)(40))
						{
							goto IL_02a6;
						}
						num = 9;
						continue;
					case 11:
						((ZoneTaskDataItemMsg)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 > (uint)(40)) ? 4 : 21);
						continue;
					case 15:
						if (conditionCfgData_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_006b;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneTaskDataItemMsg)(this)).TaskCfgData));
						break;
					case 1:
						if (taskCfgData_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_008f;
					case 21:
						num = ((num2 != (uint)32) ? 7 : 11);
						continue;
					case 16:
						num = ((num2 != (uint)16) ? 8 : 17);
						continue;
					case 9:
						((ZoneTaskDataItemMsg)(this)).MaxProgress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 != (uint)8) ? 16 : 0);
						continue;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneTaskDataItemMsg)(this)).ConditionCfgData));
						break;
					case 4:
						num = ((num2 == (uint)90) ? 1 : 20);
						continue;
					case 5:
						((ZoneTaskDataItemMsg)(this)).TaskCfgData = (CTaskData)(new CTaskData());
						goto IL_008f;
					case 2:
						((ZoneTaskDataItemMsg)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 != (uint)98)
						{
							goto IL_02a6;
						}
						num = 15;
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 14;
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (num2 != (uint)(24))
						{
							goto IL_02a6;
						}
						num = 2;
						continue;
					case 17:
						((ZoneTaskDataItemMsg)(this)).ConditionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneTaskDataItemMsg)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							((ZoneTaskDataItemMsg)(this)).ConditionCfgData = (CTaskDataCondition)(new CTaskDataCondition());
							goto IL_006b;
						}
						IL_008f:
						num = 3;
						continue;
						IL_006b:
						num = 12;
						continue;
						IL_02a6:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
