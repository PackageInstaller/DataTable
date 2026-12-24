namespace Cfg.Task
{
	public sealed class TaskCondition_InheritCultivateCard : IMessage<TaskCondition_InheritCultivateCard>, IMessage, IEquatable<TaskCondition_InheritCultivateCard>, IDeepCloneable<TaskCondition_InheritCultivateCard>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_InheritCultivateCard> _parser = new MessageParser<TaskCondition_InheritCultivateCard>(() => new TaskCondition_InheritCultivateCard());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int RarityFieldNumber = 2;

		private global::Cfg.Board.ERarityType rarity_;

		public const int LevelFieldNumber = 3;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_InheritCultivateCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_InheritCultivateCard.Descriptor;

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
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_InheritCultivateCard()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_InheritCultivateCard(TaskCondition_InheritCultivateCard other)
			: this()
		{
			cnt_ = other.cnt_;
			rarity_ = other.rarity_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_InheritCultivateCard Clone()
		{
			return new TaskCondition_InheritCultivateCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Equals((Cfg.Task.TaskCondition_InheritCultivateCard)(other as TaskCondition_InheritCultivateCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_InheritCultivateCard other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity == ((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Rarity) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level == ((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Level) ? 9 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 1 : 6);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt != ((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Cnt) ? 8 : 7);
					break;
				case 9:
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
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_004e;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0056;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity.GetHashCode()));
					goto IL_002e;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt.GetHashCode()));
					goto IL_0056;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level.GetHashCode()));
						goto IL_004e;
					}
					IL_0056:
					num = 3;
					continue;
					IL_004e:
					num = 7;
					continue;
					IL_002e:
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
						goto __obf_state_275_default;
			__obf_state_275_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt));
				goto IL_00c9;
			__obf_state_275_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_275_3:
				if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_275_5;
				}
				goto IL_00be;
			__obf_state_275_6:
				if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level != 0)
				{
					goto __obf_state_275_4;
				}
				goto IL_0095;
			__obf_state_275_default:
				if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt != 0)
				{
					goto __obf_state_275_0;
				}
				goto IL_00c9;
			__obf_state_275_7:
				if (_unknownFields != null)
				{
					goto __obf_state_275_1;
				}
				return;
			__obf_state_275_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity));
				goto IL_00be;
			__obf_state_275_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level));
					goto IL_0095;
				}
			IL_00be:
				goto __obf_state_275_6;
			IL_0095:
				goto __obf_state_275_7;
			IL_00c9:
				goto __obf_state_275_3;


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
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level));
					goto IL_0039;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity));
					goto IL_0031;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ec;
				case 7:
					if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt))));
					goto IL_00ec;
				case 0:
					if (((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0039:
					num = 4;
					continue;
					IL_00ec:
					num = 7;
					continue;
					IL_0031:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_InheritCultivateCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_276_default;
			__obf_state_276_6:
				((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level = (((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Level);
				goto IL_007a;
			__obf_state_276_default:
				if (((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Cnt != 0)
				{
					goto __obf_state_276_3;
				}
				goto IL_00a5;
			__obf_state_276_1:
				if (((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_276_4;
				}
				goto IL_004c;
			__obf_state_276_4:
				((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Rarity);
				goto IL_004c;
			__obf_state_276_3:
				((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt = (((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Cnt);
				goto IL_00a5;
			__obf_state_276_0:
				if (((Cfg.Task.TaskCondition_InheritCultivateCard)(other)).Level != 0)
				{
					goto __obf_state_276_6;
				}
				goto IL_007a;
			__obf_state_276_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a5:
				goto __obf_state_276_1;
			IL_004c:
				goto __obf_state_276_0;
			IL_007a:
				goto __obf_state_276_2;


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
					case 7:
						((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)(24)) ? 7 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 0:
						((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 6);
						continue;
					case 6:
						((Cfg.Task.TaskCondition_InheritCultivateCard)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 4 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
