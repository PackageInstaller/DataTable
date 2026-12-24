namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberStar : IMessage<TaskCondition_VtuberStar>, IMessage, IEquatable<TaskCondition_VtuberStar>, IDeepCloneable<TaskCondition_VtuberStar>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberStar> _parser = new MessageParser<TaskCondition_VtuberStar>(() => new TaskCondition_VtuberStar());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int StarFieldNumber = 2;

		private int star_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((-2053832094), (2053832183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberStar.Descriptor;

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
		public int Star
		{
			get
			{
				return star_;
			}
			set
			{
				star_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberStar()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberStar(TaskCondition_VtuberStar other)
			: this()
		{
			num_ = other.num_;
			star_ = other.star_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberStar Clone()
		{
			return new TaskCondition_VtuberStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberStar)(this)).Equals((TaskCondition_VtuberStar)(other as TaskCondition_VtuberStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberStar other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((((TaskCondition_VtuberStar)(this)).Num != ((TaskCondition_VtuberStar)(other)).Num) ? 7 : 5);
					break;
				case 5:
					num = ((((TaskCondition_VtuberStar)(this)).Star != ((TaskCondition_VtuberStar)(other)).Star) ? 6 : 3);
					break;
				case 3:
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
				case 1:
					num2 ^= ((TaskCondition_VtuberStar)(this)).Star.GetHashCode();
					goto IL_00d0;
				case 5:
					num2 ^= ((TaskCondition_VtuberStar)(this)).Num.GetHashCode();
					goto IL_00a8;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((TaskCondition_VtuberStar)(this)).Num != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a8;
				case 0:
					if (((TaskCondition_VtuberStar)(this)).Star != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d0;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00a8:
					num = 0;
					continue;
					IL_00d0:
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
						goto __obf_state_204_default;
			__obf_state_204_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_204_2:
				if (((TaskCondition_VtuberStar)(this)).Star != 0)
				{
					goto __obf_state_204_5;
				}
				goto IL_006e;
			__obf_state_204_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberStar)(this)).Star));
				goto IL_006e;
			__obf_state_204_0:
				if (_unknownFields != null)
				{
					goto __obf_state_204_1;
				}
				return;
			__obf_state_204_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberStar)(this)).Num));
				goto IL_0076;
			__obf_state_204_default:
				{
					if (((TaskCondition_VtuberStar)(this)).Num != 0)
					{
						goto __obf_state_204_4;
					}
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_204_2;
			IL_006e:
				goto __obf_state_204_0;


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
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberStar)(this)).Star));
					goto IL_0026;
				default:
					num2 = 0;
					if (((TaskCondition_VtuberStar)(this)).Num != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bb;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberStar)(this)).Num))));
					goto IL_00bb;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					{
						if (((TaskCondition_VtuberStar)(this)).Star != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0026;
					}
					IL_00bb:
					num = 0;
					continue;
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_205_default;
			__obf_state_205_default:
				if (((TaskCondition_VtuberStar)(other)).Num != 0)
				{
					goto __obf_state_205_4;
				}
				goto IL_005e;
			__obf_state_205_3:
				if (((TaskCondition_VtuberStar)(other)).Star != 0)
				{
					goto __obf_state_205_1;
				}
				goto IL_0056;
			__obf_state_205_1:
				((TaskCondition_VtuberStar)(this)).Star = (((TaskCondition_VtuberStar)(other)).Star);
				goto IL_0056;
			__obf_state_205_4:
				((TaskCondition_VtuberStar)(this)).Num = (((TaskCondition_VtuberStar)(other)).Num);
				goto IL_005e;
			__obf_state_205_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_205_3;
			IL_0056:
				goto __obf_state_205_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((TaskCondition_VtuberStar)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					case 1:
						((TaskCondition_VtuberStar)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
