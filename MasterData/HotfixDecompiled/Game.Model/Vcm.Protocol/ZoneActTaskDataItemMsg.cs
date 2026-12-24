namespace Vcm.Protocol
{
	public sealed class ZoneActTaskDataItemMsg : IMessage<ZoneActTaskDataItemMsg>, IMessage, IEquatable<ZoneActTaskDataItemMsg>, IDeepCloneable<ZoneActTaskDataItemMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActTaskDataItemMsg> _parser = new MessageParser<ZoneActTaskDataItemMsg>(() => new ZoneActTaskDataItemMsg());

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

		public const int TaskCfgFieldNumber = 11;

		private CActTaskConfig taskCfg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActTaskDataItemMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1101543975), (1751648955))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActTaskDataItemMsg.Descriptor;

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
		public CActTaskConfig TaskCfg
		{
			get
			{
				return taskCfg_;
			}
			set
			{
				taskCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActTaskDataItemMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActTaskDataItemMsg(ZoneActTaskDataItemMsg other)
		{
			int num = 1;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg3 = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			object obj = default;
			while (true)
			{
				ZoneActTaskDataItemMsg zoneActTaskDataItemMsg2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneActTaskDataItemMsg2 = zoneActTaskDataItemMsg3;
					obj2 = null;
					goto IL_00a5;
				case 0:
					zoneActTaskDataItemMsg2 = zoneActTaskDataItemMsg3;
					obj2 = ((CActTaskConfig)(other.taskCfg_)).Clone();
					goto IL_00a5;
				case 3:
					{
						zoneActTaskDataItemMsg.taskCfg_ = (CActTaskConfig)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a5:
					obj = obj2;
					zoneActTaskDataItemMsg = zoneActTaskDataItemMsg2;
					num = 3;
					continue;
				}
				this..ctor();
				taskId_ = other.taskId_;
				conditionId_ = other.conditionId_;
				progress_ = other.progress_;
				status_ = other.status_;
				maxProgress_ = other.maxProgress_;
				if (other.taskCfg_ == null)
				{
					zoneActTaskDataItemMsg3 = this;
					num = 2;
				}
				else
				{
					zoneActTaskDataItemMsg3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActTaskDataItemMsg Clone()
		{
			return new ZoneActTaskDataItemMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActTaskDataItemMsg)(this)).Equals((ZoneActTaskDataItemMsg)(other as ZoneActTaskDataItemMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActTaskDataItemMsg other)
		{
			int num = ((other == null) ? 2 : 12);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneActTaskDataItemMsg)(this)).ConditionId == ((ZoneActTaskDataItemMsg)(other)).ConditionId) ? 6 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneActTaskDataItemMsg)(this)).Status != ((ZoneActTaskDataItemMsg)(other)).Status) ? 5 : 13);
					break;
				case 11:
					num = ((((ZoneActTaskDataItemMsg)(this)).TaskId != ((ZoneActTaskDataItemMsg)(other)).TaskId) ? 3 : 14);
					break;
				case 13:
					num = ((((ZoneActTaskDataItemMsg)(this)).MaxProgress == ((ZoneActTaskDataItemMsg)(other)).MaxProgress) ? 0 : 10);
					break;
				case 0:
					num = (object.Equals(((ZoneActTaskDataItemMsg)(this)).TaskCfg, ((ZoneActTaskDataItemMsg)(other)).TaskCfg) ? 8 : 15);
					break;
				case 3:
					return (byte)(0) != 0;
				case 12:
					num = ((other == this) ? 7 : 11);
					break;
				case 10:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneActTaskDataItemMsg)(this)).Progress == ((ZoneActTaskDataItemMsg)(other)).Progress) ? 1 : 4);
					break;
				case 7:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneActTaskDataItemMsg)(this)).TaskId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 ^= ((ZoneActTaskDataItemMsg)(this)).ConditionId.GetHashCode();
					goto IL_00ce;
				case 11:
					num2 ^= ((ZoneActTaskDataItemMsg)(this)).MaxProgress.GetHashCode();
					goto IL_01a8;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((ZoneActTaskDataItemMsg)(this)).Status != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01eb;
				case 1:
					if (((ZoneActTaskDataItemMsg)(this)).MaxProgress != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01a8;
				case 13:
					num2 ^= ((ZoneActTaskDataItemMsg)(this)).Status.GetHashCode();
					goto IL_01eb;
				case 9:
					if (taskCfg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0216;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneActTaskDataItemMsg)(this)).Progress.GetHashCode()));
					goto IL_00b8;
				case 2:
					num2 ^= ((ZoneActTaskDataItemMsg)(this)).TaskCfg.GetHashCode();
					goto IL_0216;
				case 7:
					num2 ^= ((ZoneActTaskDataItemMsg)(this)).TaskId.GetHashCode();
					goto IL_0046;
				case 3:
					if (((ZoneActTaskDataItemMsg)(this)).ConditionId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ce;
				case 8:
					{
						if (((ZoneActTaskDataItemMsg)(this)).Progress != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00b8;
					}
					IL_00ce:
					num = 8;
					continue;
					IL_00b8:
					num = 0;
					continue;
					IL_0216:
					num = 12;
					continue;
					IL_0046:
					num = 3;
					continue;
					IL_01eb:
					num = 1;
					continue;
					IL_01a8:
					num = 9;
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
						goto __obf_state_247_default;
			__obf_state_247_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActTaskDataItemMsg)(this)).Status));
				goto IL_00c6;
			__obf_state_247_default:
				if (((ZoneActTaskDataItemMsg)(this)).TaskId != 0)
				{
					goto __obf_state_247_8;
				}
				goto IL_00bb;
			__obf_state_247_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActTaskDataItemMsg)(this)).TaskCfg));
				goto IL_0199;
			__obf_state_247_4:
				if (((ZoneActTaskDataItemMsg)(this)).ConditionId != 0)
				{
					goto __obf_state_247_5;
				}
				goto IL_0264;
			__obf_state_247_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_247_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActTaskDataItemMsg)(this)).MaxProgress));
				goto IL_0226;
			__obf_state_247_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActTaskDataItemMsg)(this)).ConditionId));
				goto IL_0264;
			__obf_state_247_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActTaskDataItemMsg)(this)).TaskId));
				goto IL_00bb;
			__obf_state_247_7:
				if (taskCfg_ != null)
				{
					goto __obf_state_247_13;
				}
				goto IL_0199;
			__obf_state_247_6:
				if (((ZoneActTaskDataItemMsg)(this)).Progress != 0)
				{
					goto __obf_state_247_11;
				}
				goto IL_0163;
			__obf_state_247_10:
				if (((ZoneActTaskDataItemMsg)(this)).MaxProgress != 0)
				{
					goto __obf_state_247_2;
				}
				goto IL_0226;
			__obf_state_247_0:
				if (_unknownFields != null)
				{
					goto __obf_state_247_1;
				}
				return;
			__obf_state_247_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActTaskDataItemMsg)(this)).Progress));
				goto IL_0163;
			__obf_state_247_3:
				{
					if (((ZoneActTaskDataItemMsg)(this)).Status != 0)
					{
						goto __obf_state_247_12;
					}
					goto IL_00c6;
				}
			IL_0199:
				goto __obf_state_247_0;
			IL_00c6:
				goto __obf_state_247_10;
			IL_0163:
				goto __obf_state_247_3;
			IL_00bb:
				goto __obf_state_247_4;
			IL_0226:
				goto __obf_state_247_7;
			IL_0264:
				goto __obf_state_247_6;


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
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneActTaskDataItemMsg)(this)).Progress))));
					goto IL_01ee;
				case 7:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 0:
					if (((ZoneActTaskDataItemMsg)(this)).Status != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007b;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActTaskDataItemMsg)(this)).TaskId));
					goto IL_0083;
				case 3:
					if (((ZoneActTaskDataItemMsg)(this)).ConditionId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e9;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneActTaskDataItemMsg)(this)).Status));
					goto IL_007b;
				case 8:
					if (taskCfg_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_014b;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActTaskDataItemMsg)(this)).TaskCfg))));
					goto IL_014b;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneActTaskDataItemMsg)(this)).MaxProgress))));
					goto IL_00f4;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActTaskDataItemMsg)(this)).ConditionId));
					goto IL_00e9;
				case 4:
					if (((ZoneActTaskDataItemMsg)(this)).MaxProgress != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00f4;
				case 9:
					if (((ZoneActTaskDataItemMsg)(this)).Progress != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01ee;
				case 13:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((ZoneActTaskDataItemMsg)(this)).TaskId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0083;
					}
					IL_007b:
					num = 4;
					continue;
					IL_00f4:
					num = 8;
					continue;
					IL_014b:
					num = 7;
					continue;
					IL_01ee:
					num = 0;
					continue;
					IL_00e9:
					num = 9;
					continue;
					IL_0083:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActTaskDataItemMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_248_default;
			__obf_state_248_11:
				if (((ZoneActTaskDataItemMsg)(other)).MaxProgress != 0)
				{
					goto __obf_state_248_12;
				}
				goto IL_01f4;
			__obf_state_248_14:
				if (((ZoneActTaskDataItemMsg)(other)).Status != 0)
				{
					goto __obf_state_248_8;
				}
				goto IL_00ac;
			__obf_state_248_12:
				((ZoneActTaskDataItemMsg)(this)).MaxProgress = (((ZoneActTaskDataItemMsg)(other)).MaxProgress);
				goto IL_01f4;
			__obf_state_248_5:
				if (other.taskCfg_ != null)
				{
					goto __obf_state_248_13;
				}
				goto IL_01e9;
			__obf_state_248_1:
				if (((ZoneActTaskDataItemMsg)(other)).ConditionId != 0)
				{
					goto __obf_state_248_2;
				}
				goto IL_00cf;
			__obf_state_248_13:
				if (taskCfg_ == null)
				{
					goto __obf_state_248_7;
				}
				goto IL_00c4;
			__obf_state_248_6:
				((ZoneActTaskDataItemMsg)(this)).Progress = (((ZoneActTaskDataItemMsg)(other)).Progress);
				goto IL_01c3;
			__obf_state_248_2:
				((ZoneActTaskDataItemMsg)(this)).ConditionId = (((ZoneActTaskDataItemMsg)(other)).ConditionId);
				goto IL_00cf;
			__obf_state_248_4:
				((ZoneActTaskDataItemMsg)(this)).TaskId = (((ZoneActTaskDataItemMsg)(other)).TaskId);
				goto IL_0179;
			__obf_state_248_default:
				if (((ZoneActTaskDataItemMsg)(other)).TaskId != 0)
				{
					goto __obf_state_248_4;
				}
				goto IL_0179;
			__obf_state_248_9:
				((CActTaskConfig)(((ZoneActTaskDataItemMsg)(this)).TaskCfg)).MergeFrom((CActTaskConfig)(((ZoneActTaskDataItemMsg)(other)).TaskCfg));
				goto IL_01e9;
			__obf_state_248_8:
				((ZoneActTaskDataItemMsg)(this)).Status = (((ZoneActTaskDataItemMsg)(other)).Status);
				goto IL_00ac;
			__obf_state_248_7:
				((ZoneActTaskDataItemMsg)(this)).TaskCfg = (CActTaskConfig)(new CActTaskConfig());
				goto IL_00c4;
			__obf_state_248_0:
				if (((ZoneActTaskDataItemMsg)(other)).Progress != 0)
				{
					goto __obf_state_248_6;
				}
				goto IL_01c3;
			__obf_state_248_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0179:
				goto __obf_state_248_1;
			IL_01c3:
				goto __obf_state_248_14;
			IL_01f4:
				goto __obf_state_248_5;
			IL_00c4:
				goto __obf_state_248_9;
			IL_00ac:
				goto __obf_state_248_11;
			IL_00cf:
				goto __obf_state_248_0;
			IL_01e9:
				goto __obf_state_248_10;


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
						((ZoneActTaskDataItemMsg)(this)).ConditionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ZoneActTaskDataItemMsg)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)16) ? 10 : 1);
						continue;
					case 13:
						((ZoneActTaskDataItemMsg)(this)).TaskCfg = (CActTaskConfig)(new CActTaskConfig());
						goto IL_016e;
					case 11:
						((ZoneActTaskDataItemMsg)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)8) ? 12 : 6);
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 2);
						continue;
					case 5:
						((ZoneActTaskDataItemMsg)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (num2 == (uint)90)
						{
							num = 0;
							continue;
						}
						goto IL_0268;
					case 14:
						((ZoneActTaskDataItemMsg)(this)).MaxProgress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)(40)) ? 14 : 16);
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActTaskDataItemMsg)(this)).TaskCfg));
						break;
					case 0:
						if (taskCfg_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_016e;
					case 10:
						if (num2 == (uint)(24))
						{
							num = 5;
							continue;
						}
						goto IL_0268;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 15;
						continue;
					case 7:
						num = ((num2 != (uint)32) ? 4 : 11);
						continue;
					case 9:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_016e:
						num = 8;
						continue;
						IL_0268:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
