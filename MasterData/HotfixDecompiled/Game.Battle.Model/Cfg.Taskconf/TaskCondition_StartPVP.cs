namespace Cfg.Taskconf
{
	public sealed class TaskCondition_StartPVP : IMessage<TaskCondition_StartPVP>, IMessage, IEquatable<TaskCondition_StartPVP>, IDeepCloneable<TaskCondition_StartPVP>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_StartPVP> _parser = new MessageParser<TaskCondition_StartPVP>(() => new TaskCondition_StartPVP());

		private UnknownFieldSet _unknownFields;

		public const int DungeonTypeFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_dungeonType_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> dungeonType_ = new RepeatedField<int>();

		public const int CntFieldNumber = 2;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_StartPVP> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[104];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_StartPVP.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> DungeonType => dungeonType_;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPVP()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPVP(TaskCondition_StartPVP other)
			: this()
		{
			dungeonType_ = ((RepeatedField<int>)(other.dungeonType_)).Clone();
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPVP Clone()
		{
			return new TaskCondition_StartPVP(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_StartPVP)(this)).Equals((TaskCondition_StartPVP)(other as TaskCondition_StartPVP));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StartPVP other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((TaskCondition_StartPVP)(this)).Cnt == ((TaskCondition_StartPVP)(other)).Cnt) ? 3 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 6 : 7);
					break;
				case 6:
					num = (((RepeatedField<int>)(dungeonType_)).Equals((RepeatedField<int>)(other.dungeonType_)) ? 4 : 2);
					break;
				case 3:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_StartPVP)(this)).Cnt.GetHashCode()));
					goto IL_001e;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						num2 ^= dungeonType_.GetHashCode();
						if (((TaskCondition_StartPVP)(this)).Cnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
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
						goto __obf_state_232_default;
			__obf_state_232_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_StartPVP)(this)).Cnt));
				goto IL_001e;
			__obf_state_232_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_232_3:
				if (_unknownFields != null)
				{
					goto __obf_state_232_0;
				}
				return;
			__obf_state_232_default:
				{
					((RepeatedField<int>)(dungeonType_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_dungeonType_codec));
					if (((TaskCondition_StartPVP)(this)).Cnt != 0)
					{
						goto __obf_state_232_2;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_232_3;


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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(dungeonType_)).CalculateSize((FieldCodec<int>)(_repeated_dungeonType_codec))));
					if (((TaskCondition_StartPVP)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005a;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_StartPVP)(this)).Cnt))));
					goto IL_005a;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_005a:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_StartPVP other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_233_default;
			__obf_state_233_default:
				((RepeatedField<int>)(dungeonType_)).Add((IEnumerable<int>)(other.dungeonType_));
				if (((TaskCondition_StartPVP)(other)).Cnt != 0)
				{
					goto __obf_state_233_1;
				}
				goto IL_005e;
			__obf_state_233_1:
				((TaskCondition_StartPVP)(this)).Cnt = (((TaskCondition_StartPVP)(other)).Cnt);
				goto IL_005e;
			__obf_state_233_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_233_2;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 5:
						((RepeatedField<int>)(dungeonType_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_dungeonType_codec));
						break;
					case 0:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 2;
							continue;
						}
						goto IL_009d;
					case 2:
						num = ((num2 == (uint)16) ? 3 : 6);
						continue;
					case 3:
						((TaskCondition_StartPVP)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						{
							if (num2 != (uint)8)
							{
								num = 0;
								continue;
							}
							goto IL_009d;
						}
						IL_009d:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
