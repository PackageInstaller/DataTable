namespace Cfg.Commoncondition
{
	public sealed class CharacterRelationInRange : IMessage<CharacterRelationInRange>, IMessage, IEquatable<CharacterRelationInRange>, IDeepCloneable<CharacterRelationInRange>, IBufferMessage
	{
		private static readonly MessageParser<CharacterRelationInRange> _parser = new MessageParser<CharacterRelationInRange>(() => new CharacterRelationInRange());

		private UnknownFieldSet _unknownFields;

		public const int MinFieldNumber = 1;

		private int min_;

		public const int MaxFieldNumber = 2;

		private int max_;

		public const int IpIdFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterRelationInRange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[64];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CharacterRelationInRange.Descriptor;

		[DebuggerNonUserCode]
		public int Min
		{
			get
			{
				return min_;
			}
			set
			{
				min_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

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
		public CharacterRelationInRange()
		{
		}

		[DebuggerNonUserCode]
		public CharacterRelationInRange(CharacterRelationInRange other)
			: this()
		{
			min_ = other.min_;
			max_ = other.max_;
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterRelationInRange Clone()
		{
			return new CharacterRelationInRange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CharacterRelationInRange)(this)).Equals((Cfg.Commoncondition.CharacterRelationInRange)(other as CharacterRelationInRange));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterRelationInRange other)
		{
			int num = ((other == null) ? 3 : 9);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((other != this) ? 4 : 5);
					break;
				case 7:
					num = ((((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max == ((Cfg.Commoncondition.CharacterRelationInRange)(other)).Max) ? 8 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min == ((Cfg.Commoncondition.CharacterRelationInRange)(other)).Min) ? 7 : 0);
					break;
				case 8:
					num = ((((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId != ((Cfg.Commoncondition.CharacterRelationInRange)(other)).IpId) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max.GetHashCode()));
					goto IL_00ea;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min.GetHashCode();
					goto IL_0078;
				case 0:
					num2 ^= ((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId.GetHashCode();
					goto IL_0134;
				case 2:
					if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0134;
				case 4:
					if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ea;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0078;
					}
					IL_00ea:
					num = 2;
					continue;
					IL_0134:
					num = 1;
					continue;
					IL_0078:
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
						goto __obf_state_1283_default;
			__obf_state_1283_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max));
				goto IL_008f;
			__obf_state_1283_default:
				if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min != 0)
				{
					goto __obf_state_1283_1;
				}
				goto IL_013b;
			__obf_state_1283_6:
				if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max != 0)
				{
					goto __obf_state_1283_4;
				}
				goto IL_008f;
			__obf_state_1283_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1283_7;
				}
				return;
			__obf_state_1283_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1283_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId));
				goto IL_0146;
			__obf_state_1283_5:
				if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1283_3;
				}
				goto IL_0146;
			__obf_state_1283_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min));
					goto IL_013b;
				}
			IL_008f:
				goto __obf_state_1283_5;
			IL_0146:
				goto __obf_state_1283_0;
			IL_013b:
				goto __obf_state_1283_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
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
				case 2:
					if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId));
					goto IL_0031;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007d;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max))));
					goto IL_0039;
				case 1:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min))));
						goto IL_007d;
					}
					IL_007d:
					num = 2;
					continue;
					IL_0039:
					num = 5;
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
		public void MergeFrom(CharacterRelationInRange other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1284_default;
			__obf_state_1284_5:
				if (((Cfg.Commoncondition.CharacterRelationInRange)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1284_2;
				}
				goto IL_00e0;
			__obf_state_1284_4:
				if (((Cfg.Commoncondition.CharacterRelationInRange)(other)).Max != 0)
				{
					goto __obf_state_1284_6;
				}
				goto IL_00c4;
			__obf_state_1284_6:
				((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max = (((Cfg.Commoncondition.CharacterRelationInRange)(other)).Max);
				goto IL_00c4;
			__obf_state_1284_2:
				((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.CharacterRelationInRange)(other)).IpId);
				goto IL_00e0;
			__obf_state_1284_3:
				((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min = (((Cfg.Commoncondition.CharacterRelationInRange)(other)).Min);
				goto IL_00b9;
			__obf_state_1284_default:
				if (((Cfg.Commoncondition.CharacterRelationInRange)(other)).Min != 0)
				{
					goto __obf_state_1284_3;
				}
				goto IL_00b9;
			__obf_state_1284_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b9:
				goto __obf_state_1284_4;
			IL_00e0:
				goto __obf_state_1284_0;
			IL_00c4:
				goto __obf_state_1284_5;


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
					case 7:
						((Cfg.Commoncondition.CharacterRelationInRange)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 3);
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 0 : 7);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Commoncondition.CharacterRelationInRange)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						((Cfg.Commoncondition.CharacterRelationInRange)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
