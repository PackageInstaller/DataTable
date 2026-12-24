namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CultivateRating : IMessage<TaskCondition_CultivateRating>, IMessage, IEquatable<TaskCondition_CultivateRating>, IDeepCloneable<TaskCondition_CultivateRating>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateRating> _parser = new MessageParser<TaskCondition_CultivateRating>(() => new TaskCondition_CultivateRating());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ScoreValueFieldNumber = 2;

		private int scoreValue_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateRating> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[63];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CultivateRating.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreValue
		{
			get
			{
				return scoreValue_;
			}
			set
			{
				scoreValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateRating()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateRating(TaskCondition_CultivateRating other)
			: this()
		{
			scriptID_ = other.scriptID_;
			scoreValue_ = other.scoreValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateRating Clone()
		{
			return new TaskCondition_CultivateRating(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CultivateRating)(this)).Equals((TaskCondition_CultivateRating)(other as TaskCondition_CultivateRating));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateRating other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 0 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((TaskCondition_CultivateRating)(this)).ScriptID == ((TaskCondition_CultivateRating)(other)).ScriptID) ? 7 : 1);
					break;
				case 7:
					num = ((((TaskCondition_CultivateRating)(this)).ScoreValue == ((TaskCondition_CultivateRating)(other)).ScoreValue) ? 2 : 6);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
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
				case 2:
					if (((TaskCondition_CultivateRating)(this)).ScoreValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0040;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 ^= ((TaskCondition_CultivateRating)(this)).ScoreValue.GetHashCode();
					goto IL_0040;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_CultivateRating)(this)).ScriptID.GetHashCode()));
					goto IL_0075;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((TaskCondition_CultivateRating)(this)).ScriptID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0075;
					}
					IL_0075:
					num = 2;
					continue;
					IL_0040:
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
						goto __obf_state_156_default;
			__obf_state_156_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_156_2:
				if (_unknownFields != null)
				{
					goto __obf_state_156_1;
				}
				return;
			__obf_state_156_default:
				if (((TaskCondition_CultivateRating)(this)).ScriptID != 0)
				{
					goto __obf_state_156_0;
				}
				goto IL_0060;
			__obf_state_156_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CultivateRating)(this)).ScoreValue));
				goto IL_0058;
			__obf_state_156_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CultivateRating)(this)).ScriptID));
				goto IL_0060;
			__obf_state_156_4:
				{
					if (((TaskCondition_CultivateRating)(this)).ScoreValue != 0)
					{
						goto __obf_state_156_5;
					}
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_156_2;
			IL_0060:
				goto __obf_state_156_4;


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
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (((TaskCondition_CultivateRating)(this)).ScoreValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CultivateRating)(this)).ScoreValue))))));
					goto IL_0071;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CultivateRating)(this)).ScriptID))))));
					goto IL_008c;
				default:
					{
						num2 = 0;
						if (((TaskCondition_CultivateRating)(this)).ScriptID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_008c;
					}
					IL_008c:
					num = 2;
					continue;
					IL_0071:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateRating other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_157_default;
			__obf_state_157_1:
				if (((TaskCondition_CultivateRating)(other)).ScoreValue != 0)
				{
					goto __obf_state_157_4;
				}
				goto IL_0024;
			__obf_state_157_4:
				((TaskCondition_CultivateRating)(this)).ScoreValue = (((TaskCondition_CultivateRating)(other)).ScoreValue);
				goto IL_0024;
			__obf_state_157_default:
				if (((TaskCondition_CultivateRating)(other)).ScriptID != 0)
				{
					goto __obf_state_157_3;
				}
				goto IL_0078;
			__obf_state_157_3:
				((TaskCondition_CultivateRating)(this)).ScriptID = (((TaskCondition_CultivateRating)(other)).ScriptID);
				goto IL_0078;
			__obf_state_157_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_157_0;
			IL_0078:
				goto __obf_state_157_1;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 0:
						num = ((num2 == (uint)16) ? 5 : 2);
						continue;
					case 5:
						((TaskCondition_CultivateRating)(this)).ScoreValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((TaskCondition_CultivateRating)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
