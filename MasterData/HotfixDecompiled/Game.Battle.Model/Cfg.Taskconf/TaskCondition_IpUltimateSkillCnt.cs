namespace Cfg.Taskconf
{
	public sealed class TaskCondition_IpUltimateSkillCnt : IMessage<TaskCondition_IpUltimateSkillCnt>, IMessage, IEquatable<TaskCondition_IpUltimateSkillCnt>, IDeepCloneable<TaskCondition_IpUltimateSkillCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_IpUltimateSkillCnt> _parser = new MessageParser<TaskCondition_IpUltimateSkillCnt>(() => new TaskCondition_IpUltimateSkillCnt());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int NumFieldNumber = 2;

		private int num_;

		public const int StatRangeFieldNumber = 3;

		private int statRange_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_IpUltimateSkillCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((968084791), (1396935756))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_IpUltimateSkillCnt.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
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
		public int StatRange
		{
			get
			{
				return statRange_;
			}
			set
			{
				statRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_IpUltimateSkillCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_IpUltimateSkillCnt(TaskCondition_IpUltimateSkillCnt other)
			: this()
		{
			ipId_ = other.ipId_;
			num_ = other.num_;
			statRange_ = other.statRange_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_IpUltimateSkillCnt Clone()
		{
			return new TaskCondition_IpUltimateSkillCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_IpUltimateSkillCnt)(this)).Equals((TaskCondition_IpUltimateSkillCnt)(other as TaskCondition_IpUltimateSkillCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_IpUltimateSkillCnt other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((TaskCondition_IpUltimateSkillCnt)(this)).IpId != ((TaskCondition_IpUltimateSkillCnt)(other)).IpId) ? 9 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((((TaskCondition_IpUltimateSkillCnt)(this)).StatRange != ((TaskCondition_IpUltimateSkillCnt)(other)).StatRange) ? 7 : 3);
					break;
				case 6:
					num = ((other != this) ? 4 : 2);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((TaskCondition_IpUltimateSkillCnt)(this)).Num != ((TaskCondition_IpUltimateSkillCnt)(other)).Num) ? 8 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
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
						num = 6;
						continue;
					}
					break;
				case 4:
					if (((TaskCondition_IpUltimateSkillCnt)(this)).StatRange != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006d;
				case 0:
					num2 ^= ((TaskCondition_IpUltimateSkillCnt)(this)).Num.GetHashCode();
					goto IL_00d6;
				case 3:
					if (((TaskCondition_IpUltimateSkillCnt)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d6;
				case 2:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_IpUltimateSkillCnt)(this)).StatRange.GetHashCode()));
					goto IL_006d;
				default:
					num2 = 1;
					if (((TaskCondition_IpUltimateSkillCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00c0;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					{
						num2 ^= ((TaskCondition_IpUltimateSkillCnt)(this)).IpId.GetHashCode();
						goto IL_00c0;
					}
					IL_00c0:
					num = 3;
					continue;
					IL_006d:
					num = 7;
					continue;
					IL_00d6:
					num = 4;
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
						goto __obf_state_194_default;
			__obf_state_194_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_IpUltimateSkillCnt)(this)).StatRange));
				goto IL_0031;
			__obf_state_194_4:
				if (((TaskCondition_IpUltimateSkillCnt)(this)).StatRange != 0)
				{
					goto __obf_state_194_0;
				}
				goto IL_0031;
			__obf_state_194_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_194_7:
				if (_unknownFields != null)
				{
					goto __obf_state_194_6;
				}
				return;
			__obf_state_194_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_IpUltimateSkillCnt)(this)).Num));
				goto IL_0079;
			__obf_state_194_default:
				if (((TaskCondition_IpUltimateSkillCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_194_5;
				}
				goto IL_00ed;
			__obf_state_194_3:
				if (((TaskCondition_IpUltimateSkillCnt)(this)).Num != 0)
				{
					goto __obf_state_194_2;
				}
				goto IL_0079;
			__obf_state_194_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_IpUltimateSkillCnt)(this)).IpId));
					goto IL_00ed;
				}
			IL_0031:
				goto __obf_state_194_7;
			IL_00ed:
				goto __obf_state_194_3;
			IL_0079:
				goto __obf_state_194_4;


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
					if (((TaskCondition_IpUltimateSkillCnt)(this)).StatRange != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0075;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((TaskCondition_IpUltimateSkillCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0065;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_IpUltimateSkillCnt)(this)).StatRange));
					goto IL_0075;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_IpUltimateSkillCnt)(this)).IpId))));
					goto IL_0065;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					if (((TaskCondition_IpUltimateSkillCnt)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005d;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_IpUltimateSkillCnt)(this)).Num))));
						goto IL_005d;
					}
					IL_005d:
					num = 6;
					continue;
					IL_0075:
					num = 3;
					continue;
					IL_0065:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_IpUltimateSkillCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_195_default;
			__obf_state_195_default:
				if (((TaskCondition_IpUltimateSkillCnt)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_195_2;
				}
				goto IL_0037;
			__obf_state_195_0:
				((TaskCondition_IpUltimateSkillCnt)(this)).StatRange = (((TaskCondition_IpUltimateSkillCnt)(other)).StatRange);
				goto IL_00cd;
			__obf_state_195_2:
				((TaskCondition_IpUltimateSkillCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((TaskCondition_IpUltimateSkillCnt)(other)).IpId);
				goto IL_0037;
			__obf_state_195_6:
				((TaskCondition_IpUltimateSkillCnt)(this)).Num = (((TaskCondition_IpUltimateSkillCnt)(other)).Num);
				goto IL_00bd;
			__obf_state_195_4:
				if (((TaskCondition_IpUltimateSkillCnt)(other)).Num != 0)
				{
					goto __obf_state_195_6;
				}
				goto IL_00bd;
			__obf_state_195_1:
				if (((TaskCondition_IpUltimateSkillCnt)(other)).StatRange != 0)
				{
					goto __obf_state_195_0;
				}
				goto IL_00cd;
			__obf_state_195_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_195_4;
			IL_00bd:
				goto __obf_state_195_1;
			IL_00cd:
				goto __obf_state_195_5;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 5:
						((TaskCondition_IpUltimateSkillCnt)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						((TaskCondition_IpUltimateSkillCnt)(this)).StatRange = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)16) ? 5 : 1);
						continue;
					case 1:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 0);
						continue;
					case 2:
						((TaskCondition_IpUltimateSkillCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 6 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
