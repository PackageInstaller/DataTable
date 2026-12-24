namespace Cfg.Commoncondition
{
	public sealed class CharacterSkillNum : IMessage<CharacterSkillNum>, IMessage, IEquatable<CharacterSkillNum>, IDeepCloneable<CharacterSkillNum>, IBufferMessage
	{
		private static readonly MessageParser<CharacterSkillNum> _parser = new MessageParser<CharacterSkillNum>(() => new CharacterSkillNum());

		private UnknownFieldSet _unknownFields;

		public const int CharacterNumFieldNumber = 1;

		private int characterNum_;

		public const int SkillNumFieldNumber = 2;

		private int skillNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterSkillNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CharacterSkillNum.Descriptor;

		[DebuggerNonUserCode]
		public int CharacterNum
		{
			get
			{
				return characterNum_;
			}
			set
			{
				characterNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkillNum
		{
			get
			{
				return skillNum_;
			}
			set
			{
				skillNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterSkillNum()
		{
		}

		[DebuggerNonUserCode]
		public CharacterSkillNum(CharacterSkillNum other)
			: this()
		{
			characterNum_ = other.characterNum_;
			skillNum_ = other.skillNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterSkillNum Clone()
		{
			return new CharacterSkillNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CharacterSkillNum)(this)).Equals((Cfg.Commoncondition.CharacterSkillNum)(other as CharacterSkillNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterSkillNum other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 0 : 4);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum != ((Cfg.Commoncondition.CharacterSkillNum)(other)).SkillNum) ? 3 : 1);
					break;
				case 4:
					num = ((((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum != ((Cfg.Commoncondition.CharacterSkillNum)(other)).CharacterNum) ? 7 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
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
					num2 ^= ((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum.GetHashCode();
					goto IL_006d;
				case 3:
					if (((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_003e;
				case 5:
					{
						num2 ^= ((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum.GetHashCode();
						goto IL_003e;
					}
					IL_006d:
					num = 2;
					continue;
					IL_003e:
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
						goto __obf_state_1193_default;
			__obf_state_1193_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum));
				goto IL_006d;
			__obf_state_1193_3:
				if (((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum != 0)
				{
					goto __obf_state_1193_5;
				}
				goto IL_0065;
			__obf_state_1193_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1193_2;
				}
				return;
			__obf_state_1193_default:
				if (((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum != 0)
				{
					goto __obf_state_1193_4;
				}
				goto IL_006d;
			__obf_state_1193_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum));
				goto IL_0065;
			__obf_state_1193_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0065:
				goto __obf_state_1193_0;
			IL_006d:
				goto __obf_state_1193_3;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum));
					goto IL_006d;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0075;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_006d;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum));
						goto IL_0075;
					}
					IL_006d:
					num = 2;
					continue;
					IL_0075:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterSkillNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1194_default;
			__obf_state_1194_3:
				if (((Cfg.Commoncondition.CharacterSkillNum)(other)).SkillNum != 0)
				{
					goto __obf_state_1194_0;
				}
				goto IL_006d;
			__obf_state_1194_0:
				((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum = (((Cfg.Commoncondition.CharacterSkillNum)(other)).SkillNum);
				goto IL_006d;
			__obf_state_1194_default:
				if (((Cfg.Commoncondition.CharacterSkillNum)(other)).CharacterNum != 0)
				{
					goto __obf_state_1194_4;
				}
				goto IL_0036;
			__obf_state_1194_4:
				((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum = (((Cfg.Commoncondition.CharacterSkillNum)(other)).CharacterNum);
				goto IL_0036;
			__obf_state_1194_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006d:
				goto __obf_state_1194_1;
			IL_0036:
				goto __obf_state_1194_3;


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
						((Cfg.Commoncondition.CharacterSkillNum)(this)).SkillNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Commoncondition.CharacterSkillNum)(this)).CharacterNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
