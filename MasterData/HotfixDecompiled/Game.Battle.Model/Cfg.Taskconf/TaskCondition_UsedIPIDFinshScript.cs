namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UsedIPIDFinshScript : IMessage<TaskCondition_UsedIPIDFinshScript>, IMessage, IEquatable<TaskCondition_UsedIPIDFinshScript>, IDeepCloneable<TaskCondition_UsedIPIDFinshScript>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UsedIPIDFinshScript> _parser = new MessageParser<TaskCondition_UsedIPIDFinshScript>(() => new TaskCondition_UsedIPIDFinshScript());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int IpidNumFieldNumber = 2;

		private int ipidNum_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UsedIPIDFinshScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[71];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_UsedIPIDFinshScript.Descriptor;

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
		public int IpidNum
		{
			get
			{
				return ipidNum_;
			}
			set
			{
				ipidNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UsedIPIDFinshScript()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UsedIPIDFinshScript(TaskCondition_UsedIPIDFinshScript other)
			: this()
		{
			scriptID_ = other.scriptID_;
			ipidNum_ = other.ipidNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UsedIPIDFinshScript Clone()
		{
			return new TaskCondition_UsedIPIDFinshScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_UsedIPIDFinshScript)(this)).Equals((TaskCondition_UsedIPIDFinshScript)(other as TaskCondition_UsedIPIDFinshScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UsedIPIDFinshScript other)
		{
			int num = ((other == null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum != ((TaskCondition_UsedIPIDFinshScript)(other)).IpidNum) ? 0 : 3);
					break;
				case 2:
					num = ((other != this) ? 5 : 6);
					break;
				case 5:
					num = ((((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID != ((TaskCondition_UsedIPIDFinshScript)(other)).ScriptID) ? 4 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID.GetHashCode();
					goto IL_008f;
				case 5:
					num2 ^= ((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum.GetHashCode();
					goto IL_003c;
				case 2:
					if (((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_003c;
				default:
					num2 = 1;
					if (((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008f;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_008f:
					num = 2;
					continue;
					IL_003c:
					num = 1;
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
						goto __obf_state_170_default;
			__obf_state_170_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum));
				goto IL_0068;
			__obf_state_170_0:
				if (((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum != 0)
				{
					goto __obf_state_170_1;
				}
				goto IL_0068;
			__obf_state_170_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_170_2:
				if (_unknownFields != null)
				{
					goto __obf_state_170_5;
				}
				return;
			__obf_state_170_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID));
				goto IL_0099;
			__obf_state_170_default:
				{
					if (((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID != 0)
					{
						goto __obf_state_170_4;
					}
					goto IL_0099;
				}
			IL_0068:
				goto __obf_state_170_2;
			IL_0099:
				goto __obf_state_170_0;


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
				case 0:
					if (((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b6;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum))));
					goto IL_00b6;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID))));
					goto IL_0029;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0029;
					}
					IL_00b6:
					num = 2;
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
		public void MergeFrom(TaskCondition_UsedIPIDFinshScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_171_default;
			__obf_state_171_2:
				((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID = (((TaskCondition_UsedIPIDFinshScript)(other)).ScriptID);
				goto IL_0088;
			__obf_state_171_4:
				if (((TaskCondition_UsedIPIDFinshScript)(other)).IpidNum != 0)
				{
					goto __obf_state_171_1;
				}
				goto IL_0029;
			__obf_state_171_default:
				if (((TaskCondition_UsedIPIDFinshScript)(other)).ScriptID != 0)
				{
					goto __obf_state_171_2;
				}
				goto IL_0088;
			__obf_state_171_1:
				((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum = (((TaskCondition_UsedIPIDFinshScript)(other)).IpidNum);
				goto IL_0029;
			__obf_state_171_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_171_4;
			IL_0029:
				goto __obf_state_171_3;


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
					case 0:
						((TaskCondition_UsedIPIDFinshScript)(this)).IpidNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((TaskCondition_UsedIPIDFinshScript)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 0 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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
