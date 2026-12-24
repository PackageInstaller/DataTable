namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UseItem : IMessage<TaskCondition_UseItem>, IMessage, IEquatable<TaskCondition_UseItem>, IDeepCloneable<TaskCondition_UseItem>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UseItem> _parser = new MessageParser<TaskCondition_UseItem>(() => new TaskCondition_UseItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIDFieldNumber = 1;

		private int itemID_;

		public const int NumFieldNumber = 2;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UseItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1379296056), (-1379296121))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_UseItem.Descriptor;

		[DebuggerNonUserCode]
		public int ItemID
		{
			get
			{
				return itemID_;
			}
			set
			{
				itemID_ = value;
			}
		}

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
		public TaskCondition_UseItem()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UseItem(TaskCondition_UseItem other)
			: this()
		{
			itemID_ = other.itemID_;
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UseItem Clone()
		{
			return new TaskCondition_UseItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_UseItem)(this)).Equals((TaskCondition_UseItem)(other as TaskCondition_UseItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UseItem other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 3 : 1);
					break;
				case 3:
					num = ((((TaskCondition_UseItem)(this)).ItemID == ((TaskCondition_UseItem)(other)).ItemID) ? 2 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((TaskCondition_UseItem)(this)).Num == ((TaskCondition_UseItem)(other)).Num) ? 7 : 6);
					break;
				case 7:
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
				case 1:
					if (((TaskCondition_UseItem)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0048;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 ^= ((TaskCondition_UseItem)(this)).ItemID.GetHashCode();
					goto IL_0040;
				case 2:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_UseItem)(this)).Num.GetHashCode()));
					goto IL_0048;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = 1;
						if (((TaskCondition_UseItem)(this)).ItemID != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0040;
					}
					IL_0040:
					num = 1;
					continue;
					IL_0048:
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
						goto __obf_state_184_default;
			__obf_state_184_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_184_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UseItem)(this)).ItemID));
				goto IL_005c;
			__obf_state_184_default:
				if (((TaskCondition_UseItem)(this)).ItemID != 0)
				{
					goto __obf_state_184_0;
				}
				goto IL_005c;
			__obf_state_184_2:
				if (((TaskCondition_UseItem)(this)).Num != 0)
				{
					goto __obf_state_184_1;
				}
				goto IL_0054;
			__obf_state_184_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UseItem)(this)).Num));
				goto IL_0054;
			__obf_state_184_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_184_5;
					}
					return;
				}
			IL_005c:
				goto __obf_state_184_2;
			IL_0054:
				goto __obf_state_184_3;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((TaskCondition_UseItem)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00aa;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_UseItem)(this)).Num));
					goto IL_00aa;
				default:
					num2 = 0;
					if (((TaskCondition_UseItem)(this)).ItemID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009f;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_UseItem)(this)).ItemID))));
					goto IL_009f;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00aa:
					num = 2;
					continue;
					IL_009f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UseItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_185_default;
			__obf_state_185_2:
				if (((TaskCondition_UseItem)(other)).Num != 0)
				{
					goto __obf_state_185_3;
				}
				goto IL_0041;
			__obf_state_185_3:
				((TaskCondition_UseItem)(this)).Num = (((TaskCondition_UseItem)(other)).Num);
				goto IL_0041;
			__obf_state_185_default:
				if (((TaskCondition_UseItem)(other)).ItemID != 0)
				{
					goto __obf_state_185_4;
				}
				goto IL_0024;
			__obf_state_185_4:
				((TaskCondition_UseItem)(this)).ItemID = (((TaskCondition_UseItem)(other)).ItemID);
				goto IL_0024;
			__obf_state_185_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_185_0;
			IL_0024:
				goto __obf_state_185_2;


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
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((TaskCondition_UseItem)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 5 : 4);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((TaskCondition_UseItem)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
