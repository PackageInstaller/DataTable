namespace Cfg.Task
{
	public sealed class TaskCondition_CultivateBuyCardCnt : IMessage<TaskCondition_CultivateBuyCardCnt>, IMessage, IEquatable<TaskCondition_CultivateBuyCardCnt>, IDeepCloneable<TaskCondition_CultivateBuyCardCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateBuyCardCnt> _parser = new MessageParser<TaskCondition_CultivateBuyCardCnt>(() => new TaskCondition_CultivateBuyCardCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int RarityFieldNumber = 2;

		private global::Cfg.Board.ERarityType rarity_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateBuyCardCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CultivateBuyCardCnt.Descriptor;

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
		public global::Cfg.Board.ERarityType Rarity
		{
			get
			{
				return rarity_;
			}
			set
			{
				rarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateBuyCardCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateBuyCardCnt(TaskCondition_CultivateBuyCardCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			rarity_ = other.rarity_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateBuyCardCnt Clone()
		{
			return new TaskCondition_CultivateBuyCardCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Equals((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(other as TaskCondition_CultivateBuyCardCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateBuyCardCnt other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != ((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(other)).Rarity) ? 3 : 4);
					break;
				case 0:
					num = ((other != this) ? 1 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(other)).Cnt) ? 5 : 6);
					break;
				case 4:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt.GetHashCode()));
					goto IL_00c8;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c8;
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity.GetHashCode();
					goto IL_0026;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					{
						if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
						{
							num = 4;
							continue;
						}
						goto IL_0026;
					}
					IL_00c8:
					num = 2;
					continue;
					IL_0026:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity));
					goto IL_0069;
				default:
					if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt));
					break;
				case 0:
					{
						if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
						{
							num = 1;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 2;
					continue;
				}
				num = 0;
			}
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
					if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 5;
						continue;
					}
					goto IL_00ef;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity))));
					goto IL_00ef;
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
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt));
					goto IL_0095;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0095;
					}
					IL_0095:
					num = 1;
					continue;
					IL_00ef:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateBuyCardCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_284_default;
			__obf_state_284_default:
				if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(other)).Cnt != 0)
				{
					goto __obf_state_284_2;
				}
				goto IL_0076;
			__obf_state_284_4:
				if (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(other)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_284_0;
				}
				goto IL_0096;
			__obf_state_284_2:
				((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(other)).Cnt);
				goto IL_0076;
			__obf_state_284_0:
				((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(other)).Rarity);
				goto IL_0096;
			__obf_state_284_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0076:
				goto __obf_state_284_4;
			IL_0096:
				goto __obf_state_284_1;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
