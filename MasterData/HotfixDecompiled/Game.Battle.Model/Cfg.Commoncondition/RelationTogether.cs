namespace Cfg.Commoncondition
{
	public sealed class RelationTogether : IMessage<RelationTogether>, IMessage, IEquatable<RelationTogether>, IDeepCloneable<RelationTogether>, IBufferMessage
	{
		private static readonly MessageParser<RelationTogether> _parser = new MessageParser<RelationTogether>(() => new RelationTogether());

		private UnknownFieldSet _unknownFields;

		public const int CharacterId1FieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum characterId1_;

		public const int CharacterId2FieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum characterId2_;

		public const int RelationMinFieldNumber = 3;

		private int relationMin_;

		public const int RelationMaxFieldNumber = 4;

		private int relationMax_;

		public const int ExclusiveModeFieldNumber = 5;

		private int exclusiveMode_;

		public const int ScheduleTypeFieldNumber = 6;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		[DebuggerNonUserCode]
		public static MessageParser<RelationTogether> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[45];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.RelationTogether.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum CharacterId1
		{
			get
			{
				return characterId1_;
			}
			set
			{
				characterId1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum CharacterId2
		{
			get
			{
				return characterId2_;
			}
			set
			{
				characterId2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RelationMin
		{
			get
			{
				return relationMin_;
			}
			set
			{
				relationMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RelationMax
		{
			get
			{
				return relationMax_;
			}
			set
			{
				relationMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExclusiveMode
		{
			get
			{
				return exclusiveMode_;
			}
			set
			{
				exclusiveMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ECharacterScheduleType ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RelationTogether()
		{
		}

		[DebuggerNonUserCode]
		public RelationTogether(RelationTogether other)
			: this()
		{
			characterId1_ = other.characterId1_;
			characterId2_ = other.characterId2_;
			relationMin_ = other.relationMin_;
			relationMax_ = other.relationMax_;
			exclusiveMode_ = other.exclusiveMode_;
			scheduleType_ = other.scheduleType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RelationTogether Clone()
		{
			return new RelationTogether(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.RelationTogether)(this)).Equals((Cfg.Commoncondition.RelationTogether)(other as RelationTogether));
		}

		[DebuggerNonUserCode]
		public bool Equals(RelationTogether other)
		{
			int num = ((other == null) ? 0 : 9);
			while (true)
			{
				switch (num)
				{
				case 14:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode == ((Cfg.Commoncondition.RelationTogether)(other)).ExclusiveMode) ? 4 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1 == ((Cfg.Commoncondition.RelationTogether)(other)).CharacterId1) ? 7 : 11);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType == ((Cfg.Commoncondition.RelationTogether)(other)).ScheduleType) ? 12 : 13);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Commoncondition.RelationTogether)(this)).RelationMin != ((Cfg.Commoncondition.RelationTogether)(other)).RelationMin) ? 6 : 15);
					break;
				case 15:
					num = ((((Cfg.Commoncondition.RelationTogether)(this)).RelationMax == ((Cfg.Commoncondition.RelationTogether)(other)).RelationMax) ? 5 : 1);
					break;
				case 9:
					num = ((other == this) ? 3 : 10);
					break;
				case 3:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2 == ((Cfg.Commoncondition.RelationTogether)(other)).CharacterId2) ? 8 : 14);
					break;
				case 12:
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
				case 4:
					num2 ^= ((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2.GetHashCode();
					goto IL_01cd;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1.GetHashCode()));
					goto IL_010d;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType.GetHashCode()));
					goto IL_00d0;
				case 12:
					if (((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00a5;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.RelationTogether)(this)).RelationMin.GetHashCode()));
					goto IL_0200;
				case 13:
					if (((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_00d0;
				case 7:
					if (((Cfg.Commoncondition.RelationTogether)(this)).RelationMax != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e9;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.RelationTogether)(this)).RelationMax.GetHashCode()));
					goto IL_00e9;
				case 9:
					num2 ^= ((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode.GetHashCode();
					goto IL_00a5;
				case 11:
					if (((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2 != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_01cd;
				case 2:
					if (((Cfg.Commoncondition.RelationTogether)(this)).RelationMin != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0200;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1 != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 3;
							continue;
						}
						goto IL_010d;
					}
					IL_01cd:
					num = 2;
					continue;
					IL_00e9:
					num = 12;
					continue;
					IL_010d:
					num = 11;
					continue;
					IL_0200:
					num = 7;
					continue;
					IL_00a5:
					num = 13;
					continue;
					IL_00d0:
					num = 10;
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
						goto __obf_state_1259_default;
			__obf_state_1259_5:
				if (((Cfg.Commoncondition.RelationTogether)(this)).RelationMin != 0)
				{
					goto __obf_state_1259_6;
				}
				goto IL_010e;
			__obf_state_1259_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.RelationTogether)(this)).RelationMin));
				goto IL_010e;
			__obf_state_1259_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1));
				goto IL_00f1;
			__obf_state_1259_12:
				if (((Cfg.Commoncondition.RelationTogether)(this)).RelationMax != 0)
				{
					goto __obf_state_1259_8;
				}
				goto IL_0157;
			__obf_state_1259_default:
				if (((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1 != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1259_3;
				}
				goto IL_00f1;
			__obf_state_1259_2:
				if (((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode != 0)
				{
					goto __obf_state_1259_9;
				}
				goto IL_01f3;
			__obf_state_1259_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1259_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.RelationTogether)(this)).RelationMax));
				goto IL_0157;
			__obf_state_1259_13:
				if (((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1259_10;
				}
				goto IL_019f;
			__obf_state_1259_7:
				if (_unknownFields != null)
				{
					goto __obf_state_1259_11;
				}
				return;
			__obf_state_1259_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2));
				goto IL_0194;
			__obf_state_1259_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode));
				goto IL_01f3;
			__obf_state_1259_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType));
				goto IL_019f;
			__obf_state_1259_0:
				{
					if (((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2 != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						goto __obf_state_1259_1;
					}
					goto IL_0194;
				}
			IL_0157:
				goto __obf_state_1259_2;
			IL_0194:
				goto __obf_state_1259_5;
			IL_00f1:
				goto __obf_state_1259_0;
			IL_019f:
				goto __obf_state_1259_7;
			IL_01f3:
				goto __obf_state_1259_13;
			IL_010e:
				goto __obf_state_1259_12;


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
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.RelationTogether)(this)).RelationMin));
					goto IL_012c;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					if (((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2 != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 9;
						continue;
					}
					goto IL_02aa;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1))))));
					goto IL_0295;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1 != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_0295;
				case 5:
					if (((Cfg.Commoncondition.RelationTogether)(this)).RelationMin != 0)
					{
						num = 6;
						continue;
					}
					goto IL_012c;
				case 12:
					if (((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0121;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType))));
					goto IL_027f;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.RelationTogether)(this)).RelationMax));
					goto IL_00a8;
				case 13:
					if (((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 7;
						continue;
					}
					goto IL_027f;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode));
					goto IL_0121;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2))))));
					goto IL_02aa;
				case 8:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					{
						if (((Cfg.Commoncondition.RelationTogether)(this)).RelationMax != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00a8;
					}
					IL_0295:
					num = 11;
					continue;
					IL_012c:
					num = 4;
					continue;
					IL_00a8:
					num = 12;
					continue;
					IL_027f:
					num = 8;
					continue;
					IL_02aa:
					num = 5;
					continue;
					IL_0121:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RelationTogether other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1260_default;
			__obf_state_1260_10:
				if (((Cfg.Commoncondition.RelationTogether)(other)).ExclusiveMode != 0)
				{
					goto __obf_state_1260_0;
				}
				goto IL_0194;
			__obf_state_1260_9:
				((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2 = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.RelationTogether)(other)).CharacterId2);
				goto IL_0071;
			__obf_state_1260_default:
				if (((Cfg.Commoncondition.RelationTogether)(other)).CharacterId1 != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1260_3;
				}
				goto IL_0108;
			__obf_state_1260_7:
				if (((Cfg.Commoncondition.RelationTogether)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1260_4;
				}
				goto IL_00ab;
			__obf_state_1260_12:
				if (((Cfg.Commoncondition.RelationTogether)(other)).CharacterId2 != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1260_9;
				}
				goto IL_0071;
			__obf_state_1260_6:
				((Cfg.Commoncondition.RelationTogether)(this)).RelationMin = (((Cfg.Commoncondition.RelationTogether)(other)).RelationMin);
				goto IL_019f;
			__obf_state_1260_0:
				((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode = (((Cfg.Commoncondition.RelationTogether)(other)).ExclusiveMode);
				goto IL_0194;
			__obf_state_1260_1:
				if (((Cfg.Commoncondition.RelationTogether)(other)).RelationMin != 0)
				{
					goto __obf_state_1260_6;
				}
				goto IL_019f;
			__obf_state_1260_4:
				((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoncondition.RelationTogether)(other)).ScheduleType);
				goto IL_00ab;
			__obf_state_1260_11:
				((Cfg.Commoncondition.RelationTogether)(this)).RelationMax = (((Cfg.Commoncondition.RelationTogether)(other)).RelationMax);
				goto IL_00b6;
			__obf_state_1260_5:
				if (((Cfg.Commoncondition.RelationTogether)(other)).RelationMax != 0)
				{
					goto __obf_state_1260_11;
				}
				goto IL_00b6;
			__obf_state_1260_3:
				((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1 = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.RelationTogether)(other)).CharacterId1);
				goto IL_0108;
			__obf_state_1260_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0108:
				goto __obf_state_1260_12;
			IL_00b6:
				goto __obf_state_1260_10;
			IL_019f:
				goto __obf_state_1260_5;
			IL_0071:
				goto __obf_state_1260_1;
			IL_00ab:
				goto __obf_state_1260_2;
			IL_0194:
				goto __obf_state_1260_7;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 11:
						((Cfg.Commoncondition.RelationTogether)(this)).CharacterId2 = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						((Cfg.Commoncondition.RelationTogether)(this)).RelationMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Commoncondition.RelationTogether)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 == (uint)(40)) ? 7 : 4);
						continue;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 14 : 11);
						continue;
					case 4:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 6;
							continue;
						}
						goto IL_0178;
					default:
						num = ((num2 <= (uint)(24)) ? 1 : 0);
						continue;
					case 9:
						((Cfg.Commoncondition.RelationTogether)(this)).RelationMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)32) ? 2 : 8);
						continue;
					case 1:
						num = ((num2 == (uint)8) ? 12 : 3);
						continue;
					case 14:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_0178;
						}
						num = 9;
						continue;
					case 12:
						((Cfg.Commoncondition.RelationTogether)(this)).CharacterId1 = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						{
							((Cfg.Commoncondition.RelationTogether)(this)).ExclusiveMode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0178:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
