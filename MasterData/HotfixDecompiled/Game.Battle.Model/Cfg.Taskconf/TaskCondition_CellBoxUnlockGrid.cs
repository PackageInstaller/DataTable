namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CellBoxUnlockGrid : IMessage<TaskCondition_CellBoxUnlockGrid>, IMessage, IEquatable<TaskCondition_CellBoxUnlockGrid>, IDeepCloneable<TaskCondition_CellBoxUnlockGrid>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CellBoxUnlockGrid> _parser = new MessageParser<TaskCondition_CellBoxUnlockGrid>(() => new TaskCondition_CellBoxUnlockGrid());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CellBoxUnlockGrid> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[92];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CellBoxUnlockGrid.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CellBoxUnlockGrid()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CellBoxUnlockGrid(TaskCondition_CellBoxUnlockGrid other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CellBoxUnlockGrid Clone()
		{
			return new TaskCondition_CellBoxUnlockGrid(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CellBoxUnlockGrid)(this)).Equals((TaskCondition_CellBoxUnlockGrid)(other as TaskCondition_CellBoxUnlockGrid));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CellBoxUnlockGrid other)
		{
			int num = ((other == null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 0);
					break;
				case 1:
					num = ((((TaskCondition_CellBoxUnlockGrid)(this)).Num != ((TaskCondition_CellBoxUnlockGrid)(other)).Num) ? 5 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
				case 3:
					num2 ^= ((TaskCondition_CellBoxUnlockGrid)(this)).Num.GetHashCode();
					goto IL_007a;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_CellBoxUnlockGrid)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007a;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_007a:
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
						goto __obf_state_210_default;
			__obf_state_210_1:
				if (_unknownFields != null)
				{
					goto __obf_state_210_2;
				}
				return;
			__obf_state_210_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_210_default:
				if (((TaskCondition_CellBoxUnlockGrid)(this)).Num != 0)
				{
					goto __obf_state_210_3;
				}
				goto IL_0028;
			__obf_state_210_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CellBoxUnlockGrid)(this)).Num));
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_210_1;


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
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CellBoxUnlockGrid)(this)).Num))));
					goto IL_00b1;
				default:
					num2 = 0;
					if (((TaskCondition_CellBoxUnlockGrid)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b1;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00b1:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CellBoxUnlockGrid other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_211_default;
			__obf_state_211_0:
				((TaskCondition_CellBoxUnlockGrid)(this)).Num = (((TaskCondition_CellBoxUnlockGrid)(other)).Num);
				goto IL_0041;
			__obf_state_211_default:
				if (((TaskCondition_CellBoxUnlockGrid)(other)).Num != 0)
				{
					goto __obf_state_211_0;
				}
				goto IL_0041;
			__obf_state_211_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_211_1;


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
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 2:
						((TaskCondition_CellBoxUnlockGrid)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
