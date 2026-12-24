namespace Cfg.Logiccondition
{
	public sealed class ConditionRelationBestCharacter : IMessage<ConditionRelationBestCharacter>, IMessage, IEquatable<ConditionRelationBestCharacter>, IDeepCloneable<ConditionRelationBestCharacter>, IBufferMessage
	{
		private static readonly MessageParser<ConditionRelationBestCharacter> _parser = new MessageParser<ConditionRelationBestCharacter>(() => new ConditionRelationBestCharacter());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionRelationBestCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionRelationBestCharacter.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionRelationBestCharacter()
		{
		}

		[DebuggerNonUserCode]
		public ConditionRelationBestCharacter(ConditionRelationBestCharacter other)
			: this()
		{
			ipID_ = other.ipID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionRelationBestCharacter Clone()
		{
			return new ConditionRelationBestCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).Equals((Cfg.Logiccondition.ConditionRelationBestCharacter)(other as ConditionRelationBestCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionRelationBestCharacter other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((other != this) ? 1 : 5);
					break;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID != ((Cfg.Logiccondition.ConditionRelationBestCharacter)(other)).IpID) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0078;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID.GetHashCode()));
					goto IL_0078;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0078:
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
						goto __obf_state_771_default;
			__obf_state_771_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_771_default:
				if (((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_771_2;
				}
				goto IL_0082;
			__obf_state_771_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID));
				goto IL_0082;
			__obf_state_771_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_771_3;
					}
					return;
				}
			IL_0082:
				goto __obf_state_771_1;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID));
					goto IL_002b;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_002b;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_002b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionRelationBestCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_772_default;
			__obf_state_772_0:
				((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionRelationBestCharacter)(other)).IpID);
				goto IL_0024;
			__obf_state_772_default:
				if (((Cfg.Logiccondition.ConditionRelationBestCharacter)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_772_0;
				}
				goto IL_0024;
			__obf_state_772_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_772_1;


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
						((Cfg.Logiccondition.ConditionRelationBestCharacter)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
