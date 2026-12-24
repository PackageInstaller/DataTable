namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_InheritCultivateCard.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Equals((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other as TaskCondition_InheritCultivateCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_InheritCultivateCard other)
		{
			int num = ((other == null) ? 6 : 9);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((other != this) ? 8 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity == ((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Rarity) ? 7 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Cnt) ? 5 : 2);
					break;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level != ((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Level) ? 1 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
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
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity.GetHashCode()));
					goto IL_00a3;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c3;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ae;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level.GetHashCode();
					goto IL_00c3;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 5;
						continue;
					}
					goto IL_00a3;
				case 4:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt.GetHashCode();
						goto IL_00ae;
					}
					IL_00c3:
					num = 7;
					continue;
					IL_00a3:
					num = 0;
					continue;
					IL_00ae:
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
						goto __obf_state_67_default;
			__obf_state_67_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level));
				goto IL_00ad;
			__obf_state_67_7:
				if (_unknownFields != null)
				{
					goto __obf_state_67_3;
				}
				return;
			__obf_state_67_6:
				if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level != 0)
				{
					goto __obf_state_67_1;
				}
				goto IL_00ad;
			__obf_state_67_4:
				if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_67_5;
				}
				goto IL_00b8;
			__obf_state_67_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity));
				goto IL_00b8;
			__obf_state_67_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_67_default:
				if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt != 0)
				{
					goto __obf_state_67_0;
				}
				goto IL_0067;
			__obf_state_67_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt));
					goto IL_0067;
				}
			IL_0067:
				goto __obf_state_67_4;
			IL_00ad:
				goto __obf_state_67_7;
			IL_00b8:
				goto __obf_state_67_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt))));
					goto IL_0087;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0137;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0087;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level))));
					goto IL_0137;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity));
						goto IL_002e;
					}
					IL_0087:
					num = 7;
					continue;
					IL_002e:
					num = 2;
					continue;
					IL_0137:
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
						goto __obf_state_68_default;
			__obf_state_68_3:
				((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Rarity);
				goto IL_0074;
			__obf_state_68_6:
				((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Cnt);
				goto IL_00ab;
			__obf_state_68_1:
				((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level = (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Level);
				goto IL_005f;
			__obf_state_68_default:
				if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Cnt != 0)
				{
					goto __obf_state_68_6;
				}
				goto IL_00ab;
			__obf_state_68_0:
				if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_68_3;
				}
				goto IL_0074;
			__obf_state_68_5:
				if (((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(other)).Level != 0)
				{
					goto __obf_state_68_1;
				}
				goto IL_005f;
			__obf_state_68_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ab:
				goto __obf_state_68_0;
			IL_0074:
				goto __obf_state_68_5;
			IL_005f:
				goto __obf_state_68_2;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 7);
						continue;
					case 7:
						((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 6);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
