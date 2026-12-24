namespace Vcm.Protocol
{
	public sealed class SkillUseCountInfo : IMessage<SkillUseCountInfo>, IMessage, IEquatable<SkillUseCountInfo>, IDeepCloneable<SkillUseCountInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<SkillUseCountInfo> _parser = new MessageParser<SkillUseCountInfo>(() => new SkillUseCountInfo());

		private UnknownFieldSet _unknownFields;

		public const int SkillIdFieldNumber = 1;

		private int skillId_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int CountFieldNumber = 3;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<SkillUseCountInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1776063628), (1776063743))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => SkillUseCountInfo.Descriptor;

		[DebuggerNonUserCode]
		public int SkillId
		{
			get
			{
				return skillId_;
			}
			set
			{
				skillId_ = value;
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
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public SkillUseCountInfo()
		{
		}

		[DebuggerNonUserCode]
		public SkillUseCountInfo(SkillUseCountInfo other)
			: this()
		{
			skillId_ = other.skillId_;
			level_ = other.level_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SkillUseCountInfo Clone()
		{
			return new SkillUseCountInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((SkillUseCountInfo)(this)).Equals((SkillUseCountInfo)(other as SkillUseCountInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(SkillUseCountInfo other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((SkillUseCountInfo)(this)).SkillId == ((SkillUseCountInfo)(other)).SkillId) ? 6 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num = ((((SkillUseCountInfo)(this)).Count != ((SkillUseCountInfo)(other)).Count) ? 7 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 5 : 8);
					break;
				case 6:
					num = ((((SkillUseCountInfo)(this)).Level != ((SkillUseCountInfo)(other)).Level) ? 3 : 9);
					break;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((SkillUseCountInfo)(this)).Level.GetHashCode();
					goto IL_00bb;
				case 0:
					if (((SkillUseCountInfo)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00bb;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((SkillUseCountInfo)(this)).Count != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0060;
				case 7:
					num2 ^= ((SkillUseCountInfo)(this)).Count.GetHashCode();
					goto IL_0060;
				default:
					num2 = 1;
					if (((SkillUseCountInfo)(this)).SkillId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 4:
					{
						num2 ^= ((SkillUseCountInfo)(this)).SkillId.GetHashCode();
						goto IL_0049;
					}
					IL_0049:
					num = 0;
					continue;
					IL_00bb:
					num = 3;
					continue;
					IL_0060:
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
						goto __obf_state_229_default;
			__obf_state_229_0:
				if (((SkillUseCountInfo)(this)).Level != 0)
				{
					goto __obf_state_229_1;
				}
				goto IL_002e;
			__obf_state_229_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((SkillUseCountInfo)(this)).SkillId));
				goto IL_0036;
			__obf_state_229_default:
				if (((SkillUseCountInfo)(this)).SkillId != 0)
				{
					goto __obf_state_229_6;
				}
				goto IL_0036;
			__obf_state_229_4:
				if (_unknownFields != null)
				{
					goto __obf_state_229_2;
				}
				return;
			__obf_state_229_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((SkillUseCountInfo)(this)).Level));
				goto IL_002e;
			__obf_state_229_3:
				if (((SkillUseCountInfo)(this)).Count != 0)
				{
					goto __obf_state_229_7;
				}
				goto IL_00ec;
			__obf_state_229_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_229_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((SkillUseCountInfo)(this)).Count));
					goto IL_00ec;
				}
			IL_0036:
				goto __obf_state_229_0;
			IL_00ec:
				goto __obf_state_229_4;
			IL_002e:
				goto __obf_state_229_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((SkillUseCountInfo)(this)).Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e3;
				case 6:
					if (((SkillUseCountInfo)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_014f;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((SkillUseCountInfo)(this)).Count))))));
					goto IL_00e3;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((SkillUseCountInfo)(this)).Level));
					goto IL_014f;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((SkillUseCountInfo)(this)).SkillId))));
					goto IL_0095;
				default:
					{
						num2 = 0;
						if (((SkillUseCountInfo)(this)).SkillId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0095;
					}
					IL_00e3:
					num = 5;
					continue;
					IL_0095:
					num = 6;
					continue;
					IL_014f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SkillUseCountInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_230_default;
			__obf_state_230_0:
				if (((SkillUseCountInfo)(other)).Level != 0)
				{
					goto __obf_state_230_4;
				}
				goto IL_005c;
			__obf_state_230_1:
				((SkillUseCountInfo)(this)).Count = (((SkillUseCountInfo)(other)).Count);
				goto IL_0079;
			__obf_state_230_default:
				if (((SkillUseCountInfo)(other)).SkillId != 0)
				{
					goto __obf_state_230_2;
				}
				goto IL_0064;
			__obf_state_230_4:
				((SkillUseCountInfo)(this)).Level = (((SkillUseCountInfo)(other)).Level);
				goto IL_005c;
			__obf_state_230_3:
				if (((SkillUseCountInfo)(other)).Count != 0)
				{
					goto __obf_state_230_1;
				}
				goto IL_0079;
			__obf_state_230_2:
				((SkillUseCountInfo)(this)).SkillId = (((SkillUseCountInfo)(other)).SkillId);
				goto IL_0064;
			__obf_state_230_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005c:
				goto __obf_state_230_3;
			IL_0064:
				goto __obf_state_230_0;
			IL_0079:
				goto __obf_state_230_6;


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
					case 3:
						num = ((num2 == (uint)16) ? 4 : 0);
						continue;
					case 6:
						((SkillUseCountInfo)(this)).SkillId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						num = ((num2 == (uint)(24)) ? 1 : 7);
						continue;
					case 1:
						((SkillUseCountInfo)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 6 : 3);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((SkillUseCountInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
