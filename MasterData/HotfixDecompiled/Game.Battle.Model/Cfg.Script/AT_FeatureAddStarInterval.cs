namespace Cfg.Script
{
	public sealed class AT_FeatureAddStarInterval : IMessage<AT_FeatureAddStarInterval>, IMessage, IEquatable<AT_FeatureAddStarInterval>, IDeepCloneable<AT_FeatureAddStarInterval>, IBufferMessage
	{
		private static readonly MessageParser<AT_FeatureAddStarInterval> _parser = new MessageParser<AT_FeatureAddStarInterval>(() => new AT_FeatureAddStarInterval());

		private UnknownFieldSet _unknownFields;

		public const int AttributeFieldNumber = 1;

		private global::Cfg.Cultivation.EAttributeType attribute_;

		public const int CheckRangeFieldNumber = 2;

		private EChessCheckRange checkRange_;

		public const int IntervalFieldNumber = 3;

		private int interval_;

		public const int AddStarFieldNumber = 4;

		private int addStar_;

		public const int TargetTagsFieldNumber = 5;

		private static readonly FieldCodec<global::Cfg.Board.EChessTag> _repeated_targetTags_codec = FieldCodec.ForEnum(((uint)(40)), (Func<Cfg.Board.EChessTag, int>)((Func<global::Cfg.Board.EChessTag, int>)((global::Cfg.Board.EChessTag x) => (int)x)), (Func<int, Cfg.Board.EChessTag>)((Func<int, global::Cfg.Board.EChessTag>)((int x) => (global::Cfg.Board.EChessTag)x)));

		private readonly RepeatedField<global::Cfg.Board.EChessTag> targetTags_ = new RepeatedField<global::Cfg.Board.EChessTag>();

		public const int BTotalFieldNumber = 6;

		private bool bTotal_;

		public const int BOnlyOnBuffCellFieldNumber = 7;

		private bool bOnlyOnBuffCell_;

		public const int BOnlyUnlinkedToCharacterFieldNumber = 8;

		private bool bOnlyUnlinkedToCharacter_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_FeatureAddStarInterval> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_FeatureAddStarInterval.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EAttributeType Attribute
		{
			get
			{
				return attribute_;
			}
			set
			{
				attribute_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EChessCheckRange CheckRange
		{
			get
			{
				return checkRange_;
			}
			set
			{
				checkRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Interval
		{
			get
			{
				return interval_;
			}
			set
			{
				interval_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AddStar
		{
			get
			{
				return addStar_;
			}
			set
			{
				addStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Board.EChessTag> TargetTags => targetTags_;

		[DebuggerNonUserCode]
		public bool BTotal
		{
			get
			{
				return bTotal_;
			}
			set
			{
				bTotal_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BOnlyOnBuffCell
		{
			get
			{
				return bOnlyOnBuffCell_;
			}
			set
			{
				bOnlyOnBuffCell_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BOnlyUnlinkedToCharacter
		{
			get
			{
				return bOnlyUnlinkedToCharacter_;
			}
			set
			{
				bOnlyUnlinkedToCharacter_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStarInterval()
		{
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStarInterval(AT_FeatureAddStarInterval other)
			: this()
		{
			attribute_ = other.attribute_;
			checkRange_ = other.checkRange_;
			interval_ = other.interval_;
			addStar_ = other.addStar_;
			targetTags_ = ((RepeatedField<Cfg.Board.EChessTag>)(other.targetTags_)).Clone();
			bTotal_ = other.bTotal_;
			bOnlyOnBuffCell_ = other.bOnlyOnBuffCell_;
			bOnlyUnlinkedToCharacter_ = other.bOnlyUnlinkedToCharacter_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStarInterval Clone()
		{
			return new AT_FeatureAddStarInterval(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_FeatureAddStarInterval)(this)).Equals((Cfg.Script.AT_FeatureAddStarInterval)(other as AT_FeatureAddStarInterval));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_FeatureAddStarInterval other)
		{
			int num = ((other != null) ? 16 : 4);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((!((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).Equals((RepeatedField<Cfg.Board.EChessTag>)(other.targetTags_))) ? 1 : 9);
					break;
				case 2:
					num = ((((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell == ((Cfg.Script.AT_FeatureAddStarInterval)(other)).BOnlyOnBuffCell) ? 0 : 14);
					break;
				case 1:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval == ((Cfg.Script.AT_FeatureAddStarInterval)(other)).Interval) ? 8 : 19);
					break;
				case 13:
					return (byte)(0) != 0;
				case 16:
					num = ((other == this) ? 18 : 15);
					break;
				case 7:
					return (byte)(0) != 0;
				case 17:
					num = ((((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange != ((Cfg.Script.AT_FeatureAddStarInterval)(other)).CheckRange) ? 5 : 11);
					break;
				case 18:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 19:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal != ((Cfg.Script.AT_FeatureAddStarInterval)(other)).BTotal) ? 7 : 2);
					break;
				case 8:
					num = ((((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar == ((Cfg.Script.AT_FeatureAddStarInterval)(other)).AddStar) ? 10 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter != ((Cfg.Script.AT_FeatureAddStarInterval)(other)).BOnlyUnlinkedToCharacter) ? 13 : 12);
					break;
				case 5:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute != ((Cfg.Script.AT_FeatureAddStarInterval)(other)).Attribute) ? 6 : 17);
					break;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= ((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell.GetHashCode();
					goto IL_025b;
				case 11:
					num2 ^= ((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval.GetHashCode();
					goto IL_0291;
				default:
					num2 = 1;
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 12;
						continue;
					}
					goto IL_00cc;
				case 15:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0291;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 12:
					num2 ^= ((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute.GetHashCode();
					goto IL_00cc;
				case 6:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell)
					{
						num = 8;
						continue;
					}
					goto IL_025b;
				case 3:
					num2 ^= ((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter.GetHashCode();
					goto IL_0154;
				case 5:
					num2 ^= ((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal.GetHashCode();
					goto IL_01d2;
				case 9:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0103;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 14:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 13;
						continue;
					}
					goto IL_00f7;
				case 10:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter)
					{
						num = 3;
						continue;
					}
					goto IL_0154;
				case 0:
					num2 ^= targetTags_.GetHashCode();
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal)
					{
						num = 5;
						continue;
					}
					goto IL_01d2;
				case 2:
					num2 ^= ((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar.GetHashCode();
					goto IL_0103;
				case 13:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange.GetHashCode()));
						goto IL_00f7;
					}
					IL_025b:
					num = 10;
					continue;
					IL_00f7:
					num = 15;
					continue;
					IL_00cc:
					num = 14;
					continue;
					IL_0103:
					num = 0;
					continue;
					IL_01d2:
					num = 6;
					continue;
					IL_0154:
					num = 1;
					continue;
					IL_0291:
					num = 9;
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
						goto __obf_state_475_default;
			__obf_state_475_0:
				((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).WriteTo(ref output, (FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
				if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal)
				{
					goto __obf_state_475_11;
				}
				goto IL_009c;
			__obf_state_475_4:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_475_3;
				}
				goto IL_00c1;
			__obf_state_475_8:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell)
				{
					goto __obf_state_475_12;
				}
				goto IL_0051;
			__obf_state_475_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0051;
			__obf_state_475_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar));
				goto IL_0086;
			__obf_state_475_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval));
				goto IL_00e2;
			__obf_state_475_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal ? ((byte)1) : ((byte)0))) != 0);
				goto IL_009c;
			__obf_state_475_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange));
				goto IL_00c1;
			__obf_state_475_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute));
				goto IL_00d7;
			__obf_state_475_14:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar != 0)
				{
					goto __obf_state_475_1;
				}
				goto IL_0086;
			__obf_state_475_15:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval != 0)
				{
					goto __obf_state_475_6;
				}
				goto IL_00e2;
			__obf_state_475_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter ? ((byte)1) : ((byte)0))) != 0);
				goto IL_02da;
			__obf_state_475_9:
				if (_unknownFields != null)
				{
					goto __obf_state_475_2;
				}
				return;
			__obf_state_475_5:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter)
				{
					goto __obf_state_475_10;
				}
				goto IL_02da;
			__obf_state_475_default:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_475_13;
				}
				goto IL_00d7;
			__obf_state_475_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0051:
				goto __obf_state_475_5;
			IL_02da:
				goto __obf_state_475_9;
			IL_009c:
				goto __obf_state_475_8;
			IL_00c1:
				goto __obf_state_475_15;
			IL_00d7:
				goto __obf_state_475_4;
			IL_00e2:
				goto __obf_state_475_14;
			IL_0086:
				goto __obf_state_475_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar));
					goto IL_0203;
				case 0:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0203;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval));
					goto IL_024d;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).CalculateSize((FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec))));
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal)
					{
						num = 1;
						continue;
					}
					goto IL_01c1;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 13:
					num2 += 2;
					goto IL_0275;
				case 5:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell)
					{
						num = 14;
						continue;
					}
					goto IL_00e7;
				case 1:
					num2 += 2;
					goto IL_01c1;
				case 14:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00e7;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 11;
						continue;
					}
					goto IL_0128;
				case 4:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter)
					{
						num = 13;
						continue;
					}
					goto IL_0275;
				case 10:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 9:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 8;
						continue;
					}
					goto IL_0163;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute));
					goto IL_0128;
				case 7:
					if (((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval != 0)
					{
						num = 6;
						continue;
					}
					goto IL_024d;
				case 8:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange));
						goto IL_0163;
					}
					IL_01c1:
					num = 5;
					continue;
					IL_0163:
					num = 7;
					continue;
					IL_024d:
					num = 0;
					continue;
					IL_0128:
					num = 9;
					continue;
					IL_0203:
					num = 3;
					continue;
					IL_00e7:
					num = 4;
					continue;
					IL_0275:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_FeatureAddStarInterval other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_476_default;
			__obf_state_476_7:
				((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Script.AT_FeatureAddStarInterval)(other)).Attribute);
				goto IL_0144;
			__obf_state_476_12:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(other)).BOnlyOnBuffCell)
				{
					goto __obf_state_476_9;
				}
				goto IL_0091;
			__obf_state_476_default:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(other)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_476_7;
				}
				goto IL_0144;
			__obf_state_476_13:
				((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Script.AT_FeatureAddStarInterval)(other)).CheckRange);
				goto IL_01b0;
			__obf_state_476_11:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(other)).BOnlyUnlinkedToCharacter)
				{
					goto __obf_state_476_5;
				}
				goto IL_00ce;
			__obf_state_476_9:
				((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell = ((((Cfg.Script.AT_FeatureAddStarInterval)(other)).BOnlyOnBuffCell ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0091;
			__obf_state_476_6:
				((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).Add((IEnumerable<Cfg.Board.EChessTag>)(other.targetTags_));
				if (((Cfg.Script.AT_FeatureAddStarInterval)(other)).BTotal)
				{
					goto __obf_state_476_2;
				}
				goto IL_0243;
			__obf_state_476_3:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(other)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_476_13;
				}
				goto IL_01b0;
			__obf_state_476_1:
				((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval = (((Cfg.Script.AT_FeatureAddStarInterval)(other)).Interval);
				goto IL_009c;
			__obf_state_476_2:
				((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal = ((((Cfg.Script.AT_FeatureAddStarInterval)(other)).BTotal ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0243;
			__obf_state_476_10:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(other)).Interval != 0)
				{
					goto __obf_state_476_1;
				}
				goto IL_009c;
			__obf_state_476_5:
				((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter = ((((Cfg.Script.AT_FeatureAddStarInterval)(other)).BOnlyUnlinkedToCharacter ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00ce;
			__obf_state_476_14:
				if (((Cfg.Script.AT_FeatureAddStarInterval)(other)).AddStar != 0)
				{
					goto __obf_state_476_0;
				}
				goto IL_01bb;
			__obf_state_476_0:
				((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar = (((Cfg.Script.AT_FeatureAddStarInterval)(other)).AddStar);
				goto IL_01bb;
			__obf_state_476_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01bb:
				goto __obf_state_476_6;
			IL_009c:
				goto __obf_state_476_14;
			IL_0144:
				goto __obf_state_476_3;
			IL_0243:
				goto __obf_state_476_12;
			IL_0091:
				goto __obf_state_476_11;
			IL_00ce:
				goto __obf_state_476_4;
			IL_01b0:
				goto __obf_state_476_10;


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
					case 9:
						num = ((num2 != (uint)56) ? 13 : 6);
						continue;
					case 17:
						if (num2 != (uint)(40))
						{
							num = 1;
							continue;
						}
						goto IL_0137;
					case 13:
						if (num2 != (uint)64)
						{
							goto IL_0179;
						}
						num = 2;
						continue;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 19;
						continue;
					case 16:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 5);
						continue;
					case 6:
						((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyOnBuffCell = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 <= (uint)32) ? 14 : 0);
						continue;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((Cfg.Script.AT_FeatureAddStarInterval)(this)).Attribute = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 == (uint)8) ? 10 : 4);
						continue;
					case 18:
						((Cfg.Script.AT_FeatureAddStarInterval)(this)).AddStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 > (uint)ExprUtility.Add((-890109571), (890109613))) ? 20 : 17);
						continue;
					case 21:
						((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
						break;
					case 2:
						((Cfg.Script.AT_FeatureAddStarInterval)(this)).BOnlyUnlinkedToCharacter = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						if (num2 != (uint)32)
						{
							goto IL_0179;
						}
						num = 18;
						continue;
					case 1:
						if (num2 == (uint)(42))
						{
							goto IL_0137;
						}
						goto IL_0179;
					case 14:
						num = ((num2 > (uint)16) ? 16 : 3);
						continue;
					case 11:
						((Cfg.Script.AT_FeatureAddStarInterval)(this)).CheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						((Cfg.Script.AT_FeatureAddStarInterval)(this)).Interval = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)16)
						{
							num = 11;
							continue;
						}
						goto IL_0179;
					case 20:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 9 : 15);
						continue;
					case 15:
						{
							((Cfg.Script.AT_FeatureAddStarInterval)(this)).BTotal = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_0179:
						num = 8;
						continue;
						IL_0137:
						num = 21;
						continue;
					}
					break;
				}
			}
		}
	}
}
