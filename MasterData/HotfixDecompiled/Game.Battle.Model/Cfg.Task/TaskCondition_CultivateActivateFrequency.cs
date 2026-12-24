namespace Cfg.Task
{
	public sealed class TaskCondition_CultivateActivateFrequency : IMessage<TaskCondition_CultivateActivateFrequency>, IMessage, IEquatable<TaskCondition_CultivateActivateFrequency>, IDeepCloneable<TaskCondition_CultivateActivateFrequency>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateActivateFrequency> _parser = new MessageParser<TaskCondition_CultivateActivateFrequency>(() => new TaskCondition_CultivateActivateFrequency());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateActivateFrequency> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Add((-883016648), (883016679))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CultivateActivateFrequency.Descriptor;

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
		public TaskCondition_CultivateActivateFrequency()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateActivateFrequency(TaskCondition_CultivateActivateFrequency other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateActivateFrequency Clone()
		{
			return new TaskCondition_CultivateActivateFrequency(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CultivateActivateFrequency)(this)).Equals((TaskCondition_CultivateActivateFrequency)(other as TaskCondition_CultivateActivateFrequency));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateActivateFrequency other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((TaskCondition_CultivateActivateFrequency)(this)).Cnt != ((TaskCondition_CultivateActivateFrequency)(other)).Cnt) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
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
				default:
					num2 = 1;
					if (((TaskCondition_CultivateActivateFrequency)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0049;
				case 2:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_CultivateActivateFrequency)(this)).Cnt.GetHashCode()));
					goto IL_0049;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0049:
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
						goto __obf_state_302_default;
			__obf_state_302_0:
				if (_unknownFields != null)
				{
					goto __obf_state_302_1;
				}
				return;
			__obf_state_302_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CultivateActivateFrequency)(this)).Cnt));
				goto IL_001e;
			__obf_state_302_default:
				if (((TaskCondition_CultivateActivateFrequency)(this)).Cnt != 0)
				{
					goto __obf_state_302_2;
				}
				goto IL_001e;
			__obf_state_302_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_302_0;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((TaskCondition_CultivateActivateFrequency)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CultivateActivateFrequency)(this)).Cnt));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateActivateFrequency other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_303_default;
			__obf_state_303_default:
				if (((TaskCondition_CultivateActivateFrequency)(other)).Cnt != 0)
				{
					goto __obf_state_303_2;
				}
				goto IL_0031;
			__obf_state_303_2:
				((TaskCondition_CultivateActivateFrequency)(this)).Cnt = (((TaskCondition_CultivateActivateFrequency)(other)).Cnt);
				goto IL_0031;
			__obf_state_303_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_303_1;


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
						num = 1;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((TaskCondition_CultivateActivateFrequency)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
