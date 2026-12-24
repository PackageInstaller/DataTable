namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CompleteBattle : IMessage<TaskCondition_CompleteBattle>, IMessage, IEquatable<TaskCondition_CompleteBattle>, IDeepCloneable<TaskCondition_CompleteBattle>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CompleteBattle> _parser = new MessageParser<TaskCondition_CompleteBattle>(() => new TaskCondition_CompleteBattle());

		private UnknownFieldSet _unknownFields;

		public const int BattleIDFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_battleID_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> battleID_ = new RepeatedField<int>();

		public const int BattleResultFieldNumber = 2;

		private int battleResult_;

		public const int FinishNumFieldNumber = 3;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CompleteBattle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[72];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CompleteBattle.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> BattleID => battleID_;

		[DebuggerNonUserCode]
		public int BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteBattle()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteBattle(TaskCondition_CompleteBattle other)
			: this()
		{
			battleID_ = ((RepeatedField<int>)(other.battleID_)).Clone();
			battleResult_ = other.battleResult_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteBattle Clone()
		{
			return new TaskCondition_CompleteBattle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CompleteBattle)(this)).Equals((TaskCondition_CompleteBattle)(other as TaskCondition_CompleteBattle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CompleteBattle other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 9:
					num = ((!((RepeatedField<int>)(battleID_)).Equals((RepeatedField<int>)(other.battleID_))) ? 5 : 0);
					break;
				case 6:
					return (byte)(0) != 0;
				case 8:
					num = ((((TaskCondition_CompleteBattle)(this)).FinishNum == ((TaskCondition_CompleteBattle)(other)).FinishNum) ? 7 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((((TaskCondition_CompleteBattle)(this)).BattleResult != ((TaskCondition_CompleteBattle)(other)).BattleResult) ? 1 : 8);
					break;
				case 2:
					num = ((other == this) ? 3 : 9);
					break;
				case 5:
					return (byte)(0) != 0;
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
				case 0:
					if (((TaskCondition_CompleteBattle)(this)).FinishNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				case 3:
					num2 ^= ((TaskCondition_CompleteBattle)(this)).BattleResult.GetHashCode();
					goto IL_0029;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 ^= ((TaskCondition_CompleteBattle)(this)).FinishNum.GetHashCode();
					goto IL_00a8;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						num2 = ExprUtility.Xor((num2), (battleID_.GetHashCode()));
						if (((TaskCondition_CompleteBattle)(this)).BattleResult != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0029;
					}
					IL_00a8:
					num = 5;
					continue;
					IL_0029:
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
						goto __obf_state_172_default;
			__obf_state_172_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_172_4:
				if (_unknownFields != null)
				{
					goto __obf_state_172_0;
				}
				return;
			__obf_state_172_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteBattle)(this)).BattleResult));
				goto IL_0077;
			__obf_state_172_5:
				if (((TaskCondition_CompleteBattle)(this)).FinishNum != 0)
				{
					goto __obf_state_172_1;
				}
				goto IL_0099;
			__obf_state_172_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteBattle)(this)).FinishNum));
				goto IL_0099;
			__obf_state_172_default:
				{
					((RepeatedField<int>)(battleID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_battleID_codec));
					if (((TaskCondition_CompleteBattle)(this)).BattleResult != 0)
					{
						goto __obf_state_172_3;
					}
					goto IL_0077;
				}
			IL_0099:
				goto __obf_state_172_4;
			IL_0077:
				goto __obf_state_172_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteBattle)(this)).FinishNum));
					goto IL_00e4;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((TaskCondition_CompleteBattle)(this)).FinishNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e4;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteBattle)(this)).BattleResult))));
					goto IL_009f;
				default:
					{
						num2 = 0;
						num2 += ((RepeatedField<int>)(battleID_)).CalculateSize((FieldCodec<int>)(_repeated_battleID_codec));
						if (((TaskCondition_CompleteBattle)(this)).BattleResult != 0)
						{
							num = 3;
							continue;
						}
						goto IL_009f;
					}
					IL_009f:
					num = 0;
					continue;
					IL_00e4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CompleteBattle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_173_default;
			__obf_state_173_0:
				((TaskCondition_CompleteBattle)(this)).FinishNum = (((TaskCondition_CompleteBattle)(other)).FinishNum);
				goto IL_0025;
			__obf_state_173_3:
				((TaskCondition_CompleteBattle)(this)).BattleResult = (((TaskCondition_CompleteBattle)(other)).BattleResult);
				goto IL_003d;
			__obf_state_173_default:
				((RepeatedField<int>)(battleID_)).Add((IEnumerable<int>)(other.battleID_));
				if (((TaskCondition_CompleteBattle)(other)).BattleResult != 0)
				{
					goto __obf_state_173_3;
				}
				goto IL_003d;
			__obf_state_173_2:
				if (((TaskCondition_CompleteBattle)(other)).FinishNum != 0)
				{
					goto __obf_state_173_0;
				}
				goto IL_0025;
			__obf_state_173_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_173_1;
			IL_003d:
				goto __obf_state_173_2;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 4;
							continue;
						}
						goto IL_0168;
					default:
						num = ((num2 > (uint)(10)) ? 3 : 6);
						continue;
					case 6:
						if (num2 != (uint)8)
						{
							num = 7;
							continue;
						}
						goto IL_015b;
					case 4:
						((TaskCondition_CompleteBattle)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((TaskCondition_CompleteBattle)(this)).BattleResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 == (uint)(10))
						{
							goto IL_015b;
						}
						goto IL_0168;
					case 3:
						num = ((num2 == (uint)16) ? 9 : 2);
						continue;
					case 8:
						{
							((RepeatedField<int>)(battleID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_battleID_codec));
							break;
						}
						IL_0168:
						num = 0;
						continue;
						IL_015b:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
