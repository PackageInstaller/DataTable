namespace Cfg.Cultivation
{
	public sealed class CharacterRelationInfo : IMessage<CharacterRelationInfo>, IMessage, IEquatable<CharacterRelationInfo>, IDeepCloneable<CharacterRelationInfo>, IBufferMessage
	{
		private static readonly MessageParser<CharacterRelationInfo> _parser = new MessageParser<CharacterRelationInfo>(() => new CharacterRelationInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int RelationValueFieldNumber = 2;

		private int relationValue_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterRelationInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CharacterRelationInfo.Descriptor;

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
		public int RelationValue
		{
			get
			{
				return relationValue_;
			}
			set
			{
				relationValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterRelationInfo()
		{
		}

		[DebuggerNonUserCode]
		public CharacterRelationInfo(CharacterRelationInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			relationValue_ = other.relationValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterRelationInfo Clone()
		{
			return new CharacterRelationInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CharacterRelationInfo)(this)).Equals((CharacterRelationInfo)(other as CharacterRelationInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterRelationInfo other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((CharacterRelationInfo)(this)).IpId != ((CharacterRelationInfo)(other)).IpId) ? 4 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 5 : 7);
					break;
				case 2:
					num = ((((CharacterRelationInfo)(this)).RelationValue == ((CharacterRelationInfo)(other)).RelationValue) ? 3 : 0);
					break;
				case 7:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((num2), (((CharacterRelationInfo)(this)).IpId.GetHashCode()));
					goto IL_00e0;
				case 3:
					num2 ^= ((CharacterRelationInfo)(this)).RelationValue.GetHashCode();
					goto IL_00d5;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((CharacterRelationInfo)(this)).RelationValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d5;
				default:
					num2 = 1;
					if (((CharacterRelationInfo)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00e0;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00d5:
					num = 2;
					continue;
					IL_00e0:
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
						goto __obf_state_927_default;
			__obf_state_927_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CharacterRelationInfo)(this)).IpId));
				goto IL_00eb;
			__obf_state_927_5:
				if (_unknownFields != null)
				{
					goto __obf_state_927_0;
				}
				return;
			__obf_state_927_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_927_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterRelationInfo)(this)).RelationValue));
				goto IL_00d5;
			__obf_state_927_4:
				if (((CharacterRelationInfo)(this)).RelationValue != 0)
				{
					goto __obf_state_927_3;
				}
				goto IL_00d5;
			__obf_state_927_default:
				{
					if (((CharacterRelationInfo)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						goto __obf_state_927_1;
					}
					goto IL_00eb;
				}
			IL_00eb:
				goto __obf_state_927_4;
			IL_00d5:
				goto __obf_state_927_5;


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
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CharacterRelationInfo)(this)).IpId))));
					goto IL_0026;
				default:
					num2 = 0;
					if (((CharacterRelationInfo)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 2:
					if (((CharacterRelationInfo)(this)).RelationValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005d;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterRelationInfo)(this)).RelationValue));
					goto IL_005d;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0026:
					num = 2;
					continue;
					IL_005d:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterRelationInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_928_default;
			__obf_state_928_2:
				((CharacterRelationInfo)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((CharacterRelationInfo)(other)).IpId);
				goto IL_0080;
			__obf_state_928_0:
				((CharacterRelationInfo)(this)).RelationValue = (((CharacterRelationInfo)(other)).RelationValue);
				goto IL_0029;
			__obf_state_928_4:
				if (((CharacterRelationInfo)(other)).RelationValue != 0)
				{
					goto __obf_state_928_0;
				}
				goto IL_0029;
			__obf_state_928_default:
				if (((CharacterRelationInfo)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_928_2;
				}
				goto IL_0080;
			__obf_state_928_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_928_4;
			IL_0029:
				goto __obf_state_928_1;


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
					case 4:
						((CharacterRelationInfo)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					case 2:
						((CharacterRelationInfo)(this)).RelationValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
