namespace Cfg.Task
{
	public sealed class TaskCondition_CultivateActivateSpecialFrequency : IMessage<TaskCondition_CultivateActivateSpecialFrequency>, IMessage, IEquatable<TaskCondition_CultivateActivateSpecialFrequency>, IDeepCloneable<TaskCondition_CultivateActivateSpecialFrequency>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateActivateSpecialFrequency> _parser = new MessageParser<TaskCondition_CultivateActivateSpecialFrequency>(() => new TaskCondition_CultivateActivateSpecialFrequency());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ShakeIdFieldNumber = 2;

		private int shakeId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateActivateSpecialFrequency> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CultivateActivateSpecialFrequency.Descriptor;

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
		public int ShakeId
		{
			get
			{
				return shakeId_;
			}
			set
			{
				shakeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateActivateSpecialFrequency()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateActivateSpecialFrequency(TaskCondition_CultivateActivateSpecialFrequency other)
			: this()
		{
			cnt_ = other.cnt_;
			shakeId_ = other.shakeId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateActivateSpecialFrequency Clone()
		{
			return new TaskCondition_CultivateActivateSpecialFrequency(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CultivateActivateSpecialFrequency)(this)).Equals((TaskCondition_CultivateActivateSpecialFrequency)(other as TaskCondition_CultivateActivateSpecialFrequency));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateActivateSpecialFrequency other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId != ((TaskCondition_CultivateActivateSpecialFrequency)(other)).ShakeId) ? 3 : 6);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt != ((TaskCondition_CultivateActivateSpecialFrequency)(other)).Cnt) ? 4 : 5);
					break;
				case 0:
					num = ((other != this) ? 2 : 1);
					break;
				case 6:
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
				case 5:
					if (((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b0;
				default:
					num2 = 1;
					if (((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				case 1:
					num2 ^= ((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId.GetHashCode();
					goto IL_00b0;
				case 4:
					num2 ^= ((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt.GetHashCode();
					goto IL_0055;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00b0:
					num = 3;
					continue;
					IL_0055:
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
						goto __obf_state_306_default;
			__obf_state_306_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt));
				goto IL_0046;
			__obf_state_306_default:
				if (((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt != 0)
				{
					goto __obf_state_306_3;
				}
				goto IL_0046;
			__obf_state_306_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId));
				goto IL_0026;
			__obf_state_306_5:
				if (((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId != 0)
				{
					goto __obf_state_306_4;
				}
				goto IL_0026;
			__obf_state_306_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_306_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_306_2;
					}
					return;
				}
			IL_0046:
				goto __obf_state_306_5;
			IL_0026:
				goto __obf_state_306_1;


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
				case 0:
					if (((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId));
					goto IL_002e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f0;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt))));
					goto IL_00f0;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_002e:
					num = 2;
					continue;
					IL_00f0:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateActivateSpecialFrequency other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_307_default;
			__obf_state_307_1:
				((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId = (((TaskCondition_CultivateActivateSpecialFrequency)(other)).ShakeId);
				goto IL_0068;
			__obf_state_307_4:
				((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt = (((TaskCondition_CultivateActivateSpecialFrequency)(other)).Cnt);
				goto IL_0070;
			__obf_state_307_3:
				if (((TaskCondition_CultivateActivateSpecialFrequency)(other)).ShakeId != 0)
				{
					goto __obf_state_307_1;
				}
				goto IL_0068;
			__obf_state_307_default:
				if (((TaskCondition_CultivateActivateSpecialFrequency)(other)).Cnt != 0)
				{
					goto __obf_state_307_4;
				}
				goto IL_0070;
			__obf_state_307_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_307_2;
			IL_0070:
				goto __obf_state_307_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 3:
						((TaskCondition_CultivateActivateSpecialFrequency)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((TaskCondition_CultivateActivateSpecialFrequency)(this)).ShakeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 1:
						num = ((num2 == (uint)16) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
