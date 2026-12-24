namespace Cfg.IpCharacter
{
	public sealed class VtypeSkill : IMessage<VtypeSkill>, IMessage, IEquatable<VtypeSkill>, IDeepCloneable<VtypeSkill>, IBufferMessage
	{
		private static readonly MessageParser<VtypeSkill> _parser = new MessageParser<VtypeSkill>(() => new VtypeSkill());

		private UnknownFieldSet _unknownFields;

		public const int SkillNumberIDFieldNumber = 1;

		private int skillNumberID_;

		[DebuggerNonUserCode]
		public static MessageParser<VtypeSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.VtypeSkill.Descriptor;

		[DebuggerNonUserCode]
		public int SkillNumberID
		{
			get
			{
				return skillNumberID_;
			}
			set
			{
				skillNumberID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VtypeSkill()
		{
		}

		[DebuggerNonUserCode]
		public VtypeSkill(VtypeSkill other)
			: this()
		{
			skillNumberID_ = other.skillNumberID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VtypeSkill Clone()
		{
			return new VtypeSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.VtypeSkill)(this)).Equals((Cfg.IpCharacter.VtypeSkill)(other as VtypeSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(VtypeSkill other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 3);
					break;
				case 3:
					num = ((((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID != ((Cfg.IpCharacter.VtypeSkill)(other)).SkillNumberID) ? 5 : 0);
					break;
				case 0:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0043;
				case 1:
					num2 ^= ((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID.GetHashCode();
					goto IL_0043;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0043:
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
						goto __obf_state_828_default;
			__obf_state_828_2:
				if (_unknownFields != null)
				{
					goto __obf_state_828_3;
				}
				return;
			__obf_state_828_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID));
				goto IL_0030;
			__obf_state_828_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_828_default:
				{
					if (((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID != 0)
					{
						goto __obf_state_828_1;
					}
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_828_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID))));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VtypeSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_829_default;
			__obf_state_829_default:
				if (((Cfg.IpCharacter.VtypeSkill)(other)).SkillNumberID != 0)
				{
					goto __obf_state_829_0;
				}
				goto IL_0059;
			__obf_state_829_0:
				((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID = (((Cfg.IpCharacter.VtypeSkill)(other)).SkillNumberID);
				goto IL_0059;
			__obf_state_829_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_829_1;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.IpCharacter.VtypeSkill)(this)).SkillNumberID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
