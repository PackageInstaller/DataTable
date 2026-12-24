namespace Cfg.Commoncondition
{
	public sealed class VtuberOutSiderBattleCondition : IMessage<VtuberOutSiderBattleCondition>, IMessage, IEquatable<VtuberOutSiderBattleCondition>, IDeepCloneable<VtuberOutSiderBattleCondition>, IBufferMessage
	{
		private static readonly MessageParser<VtuberOutSiderBattleCondition> _parser = new MessageParser<VtuberOutSiderBattleCondition>(() => new VtuberOutSiderBattleCondition());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<VtuberOutSiderBattleCondition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.VtuberOutSiderBattleCondition.Descriptor;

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
		public VtuberOutSiderBattleCondition()
		{
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderBattleCondition(VtuberOutSiderBattleCondition other)
			: this()
		{
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderBattleCondition Clone()
		{
			return new VtuberOutSiderBattleCondition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).Equals((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(other as VtuberOutSiderBattleCondition));
		}

		[DebuggerNonUserCode]
		public bool Equals(VtuberOutSiderBattleCondition other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId == ((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(other)).IpId) ? 5 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 4 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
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
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0043;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId.GetHashCode();
					goto IL_0043;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
						goto __obf_state_1229_default;
			__obf_state_1229_default:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1229_0;
				}
				goto IL_0055;
			__obf_state_1229_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId));
				goto IL_0055;
			__obf_state_1229_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1229_1;
				}
				return;
			__obf_state_1229_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0055:
				goto __obf_state_1229_2;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0082;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId));
						goto IL_0082;
					}
					IL_0082:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VtuberOutSiderBattleCondition other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1230_default;
			__obf_state_1230_default:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1230_2;
				}
				goto IL_0034;
			__obf_state_1230_2:
				((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(other)).IpId);
				goto IL_0034;
			__obf_state_1230_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1230_1;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
