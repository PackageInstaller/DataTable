namespace Cfg.Cultivation
{
	public sealed class CRelationshipStory : IMessage<CRelationshipStory>, IMessage, IEquatable<CRelationshipStory>, IDeepCloneable<CRelationshipStory>, IBufferMessage
	{
		private static readonly MessageParser<CRelationshipStory> _parser = new MessageParser<CRelationshipStory>(() => new CRelationshipStory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ScriptIDListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_scriptIDList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> scriptIDList_ = new RepeatedField<int>();

		public const int StoryIDFieldNumber = 3;

		private int storyID_;

		public const int ProbabilityFieldNumber = 4;

		private int probability_;

		public const int AIpIdFieldNumber = 5;

		private global::Cfg.IpCharacter.IPCharacterEnum aIpId_;

		public const int BIpIdFieldNumber = 6;

		private global::Cfg.IpCharacter.IPCharacterEnum bIpId_;

		public const int AtoBRelationshipMinFieldNumber = 7;

		private int atoBRelationshipMin_;

		public const int AtoBRelationshipMaxFieldNumber = 8;

		private int atoBRelationshipMax_;

		public const int BtoARelationshipMinFieldNumber = 9;

		private int btoARelationshipMin_;

		public const int BtoARelationshipMaxFieldNumber = 10;

		private int btoARelationshipMax_;

		[DebuggerNonUserCode]
		public static MessageParser<CRelationshipStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[80];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CRelationshipStory.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ScriptIDList => scriptIDList_;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Probability
		{
			get
			{
				return probability_;
			}
			set
			{
				probability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum AIpId
		{
			get
			{
				return aIpId_;
			}
			set
			{
				aIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum BIpId
		{
			get
			{
				return bIpId_;
			}
			set
			{
				bIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AtoBRelationshipMin
		{
			get
			{
				return atoBRelationshipMin_;
			}
			set
			{
				atoBRelationshipMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AtoBRelationshipMax
		{
			get
			{
				return atoBRelationshipMax_;
			}
			set
			{
				atoBRelationshipMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BtoARelationshipMin
		{
			get
			{
				return btoARelationshipMin_;
			}
			set
			{
				btoARelationshipMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BtoARelationshipMax
		{
			get
			{
				return btoARelationshipMax_;
			}
			set
			{
				btoARelationshipMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CRelationshipStory()
		{
		}

		[DebuggerNonUserCode]
		public CRelationshipStory(CRelationshipStory other)
			: this()
		{
			iD_ = other.iD_;
			scriptIDList_ = ((RepeatedField<int>)(other.scriptIDList_)).Clone();
			storyID_ = other.storyID_;
			probability_ = other.probability_;
			aIpId_ = other.aIpId_;
			bIpId_ = other.bIpId_;
			atoBRelationshipMin_ = other.atoBRelationshipMin_;
			atoBRelationshipMax_ = other.atoBRelationshipMax_;
			btoARelationshipMin_ = other.btoARelationshipMin_;
			btoARelationshipMax_ = other.btoARelationshipMax_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRelationshipStory Clone()
		{
			return new CRelationshipStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CRelationshipStory)(this)).Equals((CRelationshipStory)(other as CRelationshipStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRelationshipStory other)
		{
			int num = ((other != null) ? 1 : 11);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<int>)(scriptIDList_)).Equals((RepeatedField<int>)(other.scriptIDList_))) ? 15 : 17);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 18:
					num = ((((CRelationshipStory)(this)).ID != ((CRelationshipStory)(other)).ID) ? 12 : 5);
					break;
				case 4:
					num = ((((CRelationshipStory)(this)).BtoARelationshipMin != ((CRelationshipStory)(other)).BtoARelationshipMin) ? 23 : 10);
					break;
				case 23:
					return (byte)(0) != 0;
				case 14:
					num = ((((CRelationshipStory)(this)).Probability != ((CRelationshipStory)(other)).Probability) ? 16 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 20 : 18);
					break;
				case 10:
					num = ((((CRelationshipStory)(this)).BtoARelationshipMax != ((CRelationshipStory)(other)).BtoARelationshipMax) ? 0 : 19);
					break;
				case 6:
					num = ((((CRelationshipStory)(this)).AtoBRelationshipMin == ((CRelationshipStory)(other)).AtoBRelationshipMin) ? 9 : 8);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((CRelationshipStory)(this)).AIpId != ((CRelationshipStory)(other)).AIpId) ? 13 : 21);
					break;
				case 15:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((CRelationshipStory)(this)).StoryID != ((CRelationshipStory)(other)).StoryID) ? 3 : 14);
					break;
				case 9:
					num = ((((CRelationshipStory)(this)).AtoBRelationshipMax == ((CRelationshipStory)(other)).AtoBRelationshipMax) ? 4 : 22);
					break;
				case 21:
					num = ((((CRelationshipStory)(this)).BIpId == ((CRelationshipStory)(other)).BIpId) ? 6 : 2);
					break;
				case 19:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((CRelationshipStory)(this)).BtoARelationshipMin.GetHashCode();
					goto IL_02ac;
				case 6:
					num2 ^= ((CRelationshipStory)(this)).AtoBRelationshipMin.GetHashCode();
					goto IL_01e1;
				case 14:
					num2 ^= scriptIDList_.GetHashCode();
					if (((CRelationshipStory)(this)).StoryID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0110;
				case 12:
					if (((CRelationshipStory)(this)).BtoARelationshipMin != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02ac;
				case 13:
					num2 ^= ((CRelationshipStory)(this)).ID.GetHashCode();
					goto IL_01cb;
				case 4:
					if (((CRelationshipStory)(this)).Probability != 0)
					{
						num = 0;
						continue;
					}
					goto IL_023f;
				case 17:
					if (((CRelationshipStory)(this)).AtoBRelationshipMax != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01ec;
				case 11:
					if (((CRelationshipStory)(this)).BIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_01c0;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((CRelationshipStory)(this)).AIpId.GetHashCode();
					goto IL_00aa;
				case 2:
					if (((CRelationshipStory)(this)).AtoBRelationshipMin != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01e1;
				case 19:
					num2 ^= ((CRelationshipStory)(this)).StoryID.GetHashCode();
					goto IL_0110;
				case 16:
					if (((CRelationshipStory)(this)).BtoARelationshipMax != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0061;
				case 7:
					if (((CRelationshipStory)(this)).AIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00aa;
				case 9:
					num2 ^= ((CRelationshipStory)(this)).AtoBRelationshipMax.GetHashCode();
					goto IL_01ec;
				case 15:
					num2 ^= ((CRelationshipStory)(this)).BtoARelationshipMax.GetHashCode();
					goto IL_0061;
				case 0:
					num2 ^= ((CRelationshipStory)(this)).Probability.GetHashCode();
					goto IL_023f;
				case 5:
					num2 ^= ((CRelationshipStory)(this)).BIpId.GetHashCode();
					goto IL_01c0;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CRelationshipStory)(this)).ID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01cb;
				case 18:
					{
						if (_unknownFields != null)
						{
							num = 8;
							continue;
						}
						break;
					}
					IL_01cb:
					num = 14;
					continue;
					IL_0061:
					num = 18;
					continue;
					IL_02ac:
					num = 16;
					continue;
					IL_00aa:
					num = 11;
					continue;
					IL_0110:
					num = 4;
					continue;
					IL_01c0:
					num = 2;
					continue;
					IL_01ec:
					num = 12;
					continue;
					IL_01e1:
					num = 17;
					continue;
					IL_023f:
					num = 7;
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
						goto __obf_state_1050_default;
			__obf_state_1050_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRelationshipStory)(this)).AtoBRelationshipMax));
				goto IL_02d4;
			__obf_state_1050_default:
				if (((CRelationshipStory)(this)).ID != 0)
				{
					goto __obf_state_1050_0;
				}
				goto IL_021e;
			__obf_state_1050_5:
				if (((CRelationshipStory)(this)).BIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1050_13;
				}
				goto IL_0353;
			__obf_state_1050_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRelationshipStory)(this)).StoryID));
				goto IL_033d;
			__obf_state_1050_10:
				if (((CRelationshipStory)(this)).BtoARelationshipMax != 0)
				{
					goto __obf_state_1050_18;
				}
				goto IL_00e4;
			__obf_state_1050_3:
				((RepeatedField<int>)(scriptIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scriptIDList_codec));
				if (((CRelationshipStory)(this)).StoryID != 0)
				{
					goto __obf_state_1050_1;
				}
				goto IL_033d;
			__obf_state_1050_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CRelationshipStory)(this)).AIpId));
				goto IL_013d;
			__obf_state_1050_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CRelationshipStory)(this)).BIpId));
				goto IL_0353;
			__obf_state_1050_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRelationshipStory)(this)).ID));
				goto IL_021e;
			__obf_state_1050_15:
				if (_unknownFields != null)
				{
					goto __obf_state_1050_4;
				}
				return;
			__obf_state_1050_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRelationshipStory)(this)).BtoARelationshipMax));
				goto IL_00e4;
			__obf_state_1050_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRelationshipStory)(this)).BtoARelationshipMin));
				goto IL_0296;
			__obf_state_1050_17:
				if (((CRelationshipStory)(this)).AtoBRelationshipMax != 0)
				{
					goto __obf_state_1050_8;
				}
				goto IL_02d4;
			__obf_state_1050_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRelationshipStory)(this)).AtoBRelationshipMin));
				goto IL_02ea;
			__obf_state_1050_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRelationshipStory)(this)).Probability));
				goto IL_00a7;
			__obf_state_1050_7:
				if (((CRelationshipStory)(this)).AtoBRelationshipMin != 0)
				{
					goto __obf_state_1050_19;
				}
				goto IL_02ea;
			__obf_state_1050_14:
				if (((CRelationshipStory)(this)).Probability != 0)
				{
					goto __obf_state_1050_9;
				}
				goto IL_00a7;
			__obf_state_1050_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1050_2:
				if (((CRelationshipStory)(this)).BtoARelationshipMin != 0)
				{
					goto __obf_state_1050_16;
				}
				goto IL_0296;
			__obf_state_1050_12:
				{
					if (((CRelationshipStory)(this)).AIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						goto __obf_state_1050_6;
					}
					goto IL_013d;
				}
			IL_033d:
				goto __obf_state_1050_14;
			IL_00a7:
				goto __obf_state_1050_12;
			IL_02ea:
				goto __obf_state_1050_17;
			IL_0353:
				goto __obf_state_1050_7;
			IL_0296:
				goto __obf_state_1050_10;
			IL_013d:
				goto __obf_state_1050_5;
			IL_02d4:
				goto __obf_state_1050_2;
			IL_021e:
				goto __obf_state_1050_3;
			IL_00e4:
				goto __obf_state_1050_15;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CRelationshipStory)(this)).AtoBRelationshipMax))));
					goto IL_0270;
				case 3:
					if (((CRelationshipStory)(this)).AtoBRelationshipMax != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0270;
				case 16:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CRelationshipStory)(this)).Probability));
					goto IL_00b1;
				case 10:
					if (((CRelationshipStory)(this)).BtoARelationshipMin != 0)
					{
						num = 1;
						continue;
					}
					goto IL_03b6;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CRelationshipStory)(this)).StoryID));
					goto IL_0290;
				case 14:
					num2 += ((RepeatedField<int>)(scriptIDList_)).CalculateSize((FieldCodec<int>)(_repeated_scriptIDList_codec));
					if (((CRelationshipStory)(this)).StoryID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0290;
				case 15:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CRelationshipStory)(this)).BtoARelationshipMax))));
					goto IL_013f;
				case 0:
					if (((CRelationshipStory)(this)).Probability != 0)
					{
						num = 16;
						continue;
					}
					goto IL_00b1;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CRelationshipStory)(this)).AIpId))))));
					goto IL_038a;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CRelationshipStory)(this)).ID));
					goto IL_03ab;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CRelationshipStory)(this)).BtoARelationshipMin));
					goto IL_03b6;
				case 7:
					if (((CRelationshipStory)(this)).AtoBRelationshipMin != 0)
					{
						num = 18;
						continue;
					}
					goto IL_014a;
				case 11:
					if (((CRelationshipStory)(this)).BIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 8;
						continue;
					}
					goto IL_01cf;
				case 5:
					if (((CRelationshipStory)(this)).AIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 19;
						continue;
					}
					goto IL_038a;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CRelationshipStory)(this)).BIpId));
					goto IL_01cf;
				case 13:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CRelationshipStory)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_03ab;
				case 18:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CRelationshipStory)(this)).AtoBRelationshipMin))));
					goto IL_014a;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					{
						if (((CRelationshipStory)(this)).BtoARelationshipMax != 0)
						{
							num = 15;
							continue;
						}
						goto IL_013f;
					}
					IL_0290:
					num = 0;
					continue;
					IL_03b6:
					num = 9;
					continue;
					IL_01cf:
					num = 7;
					continue;
					IL_00b1:
					num = 5;
					continue;
					IL_014a:
					num = 3;
					continue;
					IL_03ab:
					num = 14;
					continue;
					IL_038a:
					num = 11;
					continue;
					IL_013f:
					num = 13;
					continue;
					IL_0270:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRelationshipStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1051_default;
			__obf_state_1051_2:
				((CRelationshipStory)(this)).AtoBRelationshipMax = (((CRelationshipStory)(other)).AtoBRelationshipMax);
				goto IL_0082;
			__obf_state_1051_16:
				((CRelationshipStory)(this)).Probability = (((CRelationshipStory)(other)).Probability);
				goto IL_01ab;
			__obf_state_1051_14:
				if (((CRelationshipStory)(other)).BtoARelationshipMin != 0)
				{
					goto __obf_state_1051_13;
				}
				goto IL_017d;
			__obf_state_1051_15:
				((CRelationshipStory)(this)).AtoBRelationshipMin = (((CRelationshipStory)(other)).AtoBRelationshipMin);
				goto IL_00d2;
			__obf_state_1051_0:
				((CRelationshipStory)(this)).BtoARelationshipMax = (((CRelationshipStory)(other)).BtoARelationshipMax);
				goto IL_0157;
			__obf_state_1051_17:
				if (((CRelationshipStory)(other)).AtoBRelationshipMin != 0)
				{
					goto __obf_state_1051_15;
				}
				goto IL_00d2;
			__obf_state_1051_8:
				if (((CRelationshipStory)(other)).AtoBRelationshipMax != 0)
				{
					goto __obf_state_1051_2;
				}
				goto IL_0082;
			__obf_state_1051_4:
				if (((CRelationshipStory)(other)).BtoARelationshipMax != 0)
				{
					goto __obf_state_1051_0;
				}
				goto IL_0157;
			__obf_state_1051_9:
				((CRelationshipStory)(this)).BIpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((CRelationshipStory)(other)).BIpId);
				goto IL_02c8;
			__obf_state_1051_1:
				((CRelationshipStory)(this)).ID = (((CRelationshipStory)(other)).ID);
				goto IL_01f9;
			__obf_state_1051_10:
				if (((CRelationshipStory)(other)).Probability != 0)
				{
					goto __obf_state_1051_16;
				}
				goto IL_01ab;
			__obf_state_1051_default:
				if (((CRelationshipStory)(other)).ID != 0)
				{
					goto __obf_state_1051_1;
				}
				goto IL_01f9;
			__obf_state_1051_13:
				((CRelationshipStory)(this)).BtoARelationshipMin = (((CRelationshipStory)(other)).BtoARelationshipMin);
				goto IL_017d;
			__obf_state_1051_11:
				if (((CRelationshipStory)(other)).AIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1051_3;
				}
				goto IL_00dd;
			__obf_state_1051_6:
				((RepeatedField<int>)(scriptIDList_)).Add((IEnumerable<int>)(other.scriptIDList_));
				if (((CRelationshipStory)(other)).StoryID != 0)
				{
					goto __obf_state_1051_12;
				}
				goto IL_010b;
			__obf_state_1051_12:
				((CRelationshipStory)(this)).StoryID = (((CRelationshipStory)(other)).StoryID);
				goto IL_010b;
			__obf_state_1051_3:
				((CRelationshipStory)(this)).AIpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((CRelationshipStory)(other)).AIpId);
				goto IL_00dd;
			__obf_state_1051_18:
				if (((CRelationshipStory)(other)).BIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1051_9;
				}
				goto IL_02c8;
			__obf_state_1051_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d2:
				goto __obf_state_1051_8;
			IL_010b:
				goto __obf_state_1051_10;
			IL_00dd:
				goto __obf_state_1051_18;
			IL_0082:
				goto __obf_state_1051_14;
			IL_017d:
				goto __obf_state_1051_4;
			IL_01f9:
				goto __obf_state_1051_6;
			IL_02c8:
				goto __obf_state_1051_17;
			IL_01ab:
				goto __obf_state_1051_11;
			IL_0157:
				goto __obf_state_1051_5;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 13:
						((CRelationshipStory)(this)).AtoBRelationshipMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)72) ? 16 : 4);
						continue;
					case 6:
						((CRelationshipStory)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 != (uint)56)
						{
							goto IL_0307;
						}
						num = 13;
						continue;
					case 7:
						((CRelationshipStory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((CRelationshipStory)(this)).AIpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 24:
						num = ((num2 == (uint)8) ? 7 : 22);
						continue;
					case 11:
						num = ((num2 > (uint)56) ? 1 : 21);
						continue;
					case 1:
						num = ((num2 == (uint)64) ? 10 : 0);
						continue;
					case 14:
						((CRelationshipStory)(this)).BtoARelationshipMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((CRelationshipStory)(this)).BIpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 15:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 18 : 20);
						continue;
					default:
						num = ((num2 <= (uint)32) ? 5 : 11);
						continue;
					case 22:
						if (num2 == (uint)16)
						{
							goto IL_02f1;
						}
						goto IL_0307;
					case 10:
						((CRelationshipStory)(this)).AtoBRelationshipMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 5:
						num = ((num2 <= (uint)16) ? 24 : 17);
						continue;
					case 3:
						num = ((num2 == (uint)(24)) ? 6 : 23);
						continue;
					case 2:
						((CRelationshipStory)(this)).Probability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((RepeatedField<int>)(scriptIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scriptIDList_codec));
						break;
					case 23:
						if (num2 != (uint)32)
						{
							goto IL_0307;
						}
						num = 2;
						continue;
					case 21:
						num = ((num2 == (uint)(40)) ? 19 : 15);
						continue;
					case 17:
						if (num2 != (uint)18)
						{
							num = 3;
							continue;
						}
						goto IL_02f1;
					case 16:
						((CRelationshipStory)(this)).BtoARelationshipMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							if (num2 == (uint)80)
							{
								num = 14;
								continue;
							}
							goto IL_0307;
						}
						IL_0307:
						num = 9;
						continue;
						IL_02f1:
						num = 25;
						continue;
					}
					break;
				}
			}
		}
	}
}
