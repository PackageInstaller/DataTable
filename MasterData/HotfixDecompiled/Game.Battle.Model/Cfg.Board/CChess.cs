namespace Cfg.Board
{
	public sealed class CChess : IMessage<CChess>, IMessage, IEquatable<CChess>, IDeepCloneable<CChess>, IBufferMessage
	{
		private static readonly MessageParser<CChess> _parser = new MessageParser<CChess>(() => new CChess());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int TypeFieldNumber = 5;

		private ECellType type_;

		public const int RarityFieldNumber = 6;

		private ERarityType rarity_;

		public const int SizeXFieldNumber = 7;

		private int sizeX_;

		public const int SizeYFieldNumber = 8;

		private int sizeY_;

		public const int TagsFieldNumber = 9;

		private static readonly FieldCodec<CChessTag> _repeated_tags_codec = FieldCodec.ForMessage(((uint)(0x21E7AF9D ^ 568831959)), (MessageParser<Cfg.Board.CChessTag>)(Cfg.Board.CChessTag.Parser));

		private readonly RepeatedField<CChessTag> tags_ = new RepeatedField<CChessTag>();

		public const int KeyNumericFieldNumber = 10;

		private global::Cfg.Numeric.ENumericId keyNumeric_;

		public const int LevelListFieldNumber = 12;

		private static readonly FieldCodec<CChessLevel> _repeated_levelList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<Cfg.Board.CChessLevel>)(Cfg.Board.CChessLevel.Parser));

		private readonly RepeatedField<CChessLevel> levelList_ = new RepeatedField<CChessLevel>();

		public const int BuffEffectListFieldNumber = 13;

		private static readonly FieldCodec<CChessBuffEffect> _repeated_buffEffectList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<Cfg.Board.CChessBuffEffect>)(Cfg.Board.CChessBuffEffect.Parser));

		private readonly RepeatedField<CChessBuffEffect> buffEffectList_ = new RepeatedField<CChessBuffEffect>();

		[DebuggerNonUserCode]
		public static MessageParser<CChess> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChess.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ECellType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ERarityType Rarity
		{
			get
			{
				return rarity_;
			}
			set
			{
				rarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SizeX
		{
			get
			{
				return sizeX_;
			}
			set
			{
				sizeX_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SizeY
		{
			get
			{
				return sizeY_;
			}
			set
			{
				sizeY_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CChessTag> Tags => tags_;

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericId KeyNumeric
		{
			get
			{
				return keyNumeric_;
			}
			set
			{
				keyNumeric_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CChessLevel> LevelList => levelList_;

		[DebuggerNonUserCode]
		public RepeatedField<CChessBuffEffect> BuffEffectList => buffEffectList_;

		[DebuggerNonUserCode]
		public CChess()
		{
		}

		[DebuggerNonUserCode]
		public CChess(CChess other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			type_ = other.type_;
			rarity_ = other.rarity_;
			sizeX_ = other.sizeX_;
			sizeY_ = other.sizeY_;
			tags_ = ((RepeatedField<Cfg.Board.CChessTag>)(other.tags_)).Clone();
			keyNumeric_ = other.keyNumeric_;
			levelList_ = ((RepeatedField<Cfg.Board.CChessLevel>)(other.levelList_)).Clone();
			buffEffectList_ = ((RepeatedField<Cfg.Board.CChessBuffEffect>)(other.buffEffectList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChess Clone()
		{
			return new CChess(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChess)(this)).Equals((Cfg.Board.CChess)(other as CChess));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChess other)
		{
			int num = ((other != null) ? 9 : 10);
			while (true)
			{
				switch (num)
				{
				case 17:
					num = ((((Cfg.Board.CChess)(this)).SizeX == ((Cfg.Board.CChess)(other)).SizeX) ? 18 : 15);
					break;
				case 19:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Board.CChess)(this)).Id == ((Cfg.Board.CChess)(other)).Id) ? 22 : 16);
					break;
				case 22:
					num = ((((Cfg.Board.CChess)(this)).Name != ((Cfg.Board.CChess)(other)).Name) ? 11 : 0);
					break;
				case 16:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Board.CChess)(this)).Type != ((Cfg.Board.CChess)(other)).Type) ? 2 : 1);
					break;
				case 12:
					num = ((((Cfg.Board.CChess)(this)).KeyNumeric == ((Cfg.Board.CChess)(other)).KeyNumeric) ? 8 : 3);
					break;
				case 21:
					num = ((!((RepeatedField<Cfg.Board.CChessTag>)(tags_)).Equals((RepeatedField<Cfg.Board.CChessTag>)(other.tags_))) ? 19 : 12);
					break;
				case 6:
					num = ((!((RepeatedField<Cfg.Board.CChessBuffEffect>)(buffEffectList_)).Equals((RepeatedField<Cfg.Board.CChessBuffEffect>)(other.buffEffectList_))) ? 4 : 14);
					break;
				case 11:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Board.CChess)(this)).SizeY != ((Cfg.Board.CChess)(other)).SizeY) ? 23 : 21);
					break;
				case 15:
					return (byte)(0) != 0;
				case 8:
					num = (((RepeatedField<Cfg.Board.CChessLevel>)(levelList_)).Equals((RepeatedField<Cfg.Board.CChessLevel>)(other.levelList_)) ? 6 : 20);
					break;
				case 7:
					return (byte)(1) != 0;
				case 20:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 5 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Board.CChess)(this)).Rarity == ((Cfg.Board.CChess)(other)).Rarity) ? 17 : 13);
					break;
				case 3:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChess)(this)).Rarity.GetHashCode()));
					goto IL_02c8;
				case 0:
					if (((Cfg.Board.CChess)(this)).Name.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0163;
				case 6:
					num2 ^= ((Cfg.Board.CChess)(this)).KeyNumeric.GetHashCode();
					goto IL_016f;
				case 12:
					num2 = ExprUtility.Xor((num2), (levelList_.GetHashCode()));
					num2 ^= buffEffectList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 11:
					num2 = ExprUtility.Xor((num2), (tags_.GetHashCode()));
					if (((Cfg.Board.CChess)(this)).KeyNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 6;
						continue;
					}
					goto IL_016f;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChess)(this)).Id.GetHashCode()));
					goto IL_0253;
				case 7:
					if (((Cfg.Board.CChess)(this)).SizeX != 0)
					{
						num = 8;
						continue;
					}
					goto IL_028f;
				case 10:
					if (((Cfg.Board.CChess)(this)).SizeY != 0)
					{
						num = 13;
						continue;
					}
					goto IL_026e;
				case 3:
					num2 ^= ((Cfg.Board.CChess)(this)).Name.GetHashCode();
					goto IL_0163;
				case 8:
					num2 ^= ((Cfg.Board.CChess)(this)).SizeX.GetHashCode();
					goto IL_028f;
				default:
					num2 = 1;
					if (((Cfg.Board.CChess)(this)).Id != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0253;
				case 13:
					num2 ^= ((Cfg.Board.CChess)(this)).SizeY.GetHashCode();
					goto IL_026e;
				case 4:
					if (((Cfg.Board.CChess)(this)).Rarity != ERarityType.Nan)
					{
						num = 2;
						continue;
					}
					goto IL_02c8;
				case 9:
					if (((Cfg.Board.CChess)(this)).Type != ECellType.Feature)
					{
						num = 5;
						continue;
					}
					goto IL_005c;
				case 5:
					{
						num2 ^= ((Cfg.Board.CChess)(this)).Type.GetHashCode();
						goto IL_005c;
					}
					IL_005c:
					num = 4;
					continue;
					IL_016f:
					num = 12;
					continue;
					IL_026e:
					num = 11;
					continue;
					IL_02c8:
					num = 7;
					continue;
					IL_028f:
					num = 10;
					continue;
					IL_0253:
					num = 0;
					continue;
					IL_0163:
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
						goto __obf_state_1402_default;
			__obf_state_1402_11:
				((RepeatedField<Cfg.Board.CChessLevel>)(levelList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CChessLevel>)(_repeated_levelList_codec));
				((RepeatedField<Cfg.Board.CChessBuffEffect>)(buffEffectList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CChessBuffEffect>)(_repeated_buffEffectList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1402_1;
				}
				return;
			__obf_state_1402_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChess)(this)).SizeY));
				goto IL_027b;
			__obf_state_1402_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChess)(this)).Type));
				goto IL_0194;
			__obf_state_1402_10:
				if (((Cfg.Board.CChess)(this)).SizeY != 0)
				{
					goto __obf_state_1402_5;
				}
				goto IL_027b;
			__obf_state_1402_8:
				if (((Cfg.Board.CChess)(this)).Type != ECellType.Feature)
				{
					goto __obf_state_1402_12;
				}
				goto IL_0194;
			__obf_state_1402_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChess)(this)).Rarity));
				goto IL_015b;
			__obf_state_1402_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1402_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChess)(this)).SizeX));
				goto IL_013a;
			__obf_state_1402_4:
				((RepeatedField<Cfg.Board.CChessTag>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CChessTag>)(_repeated_tags_codec));
				if (((Cfg.Board.CChess)(this)).KeyNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_1402_0;
				}
				goto IL_02fe;
			__obf_state_1402_9:
				if (((Cfg.Board.CChess)(this)).Name.Length != 0)
				{
					goto __obf_state_1402_6;
				}
				goto IL_012f;
			__obf_state_1402_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Board.CChess)(this)).Name));
				goto IL_012f;
			__obf_state_1402_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChess)(this)).Id));
				goto IL_0145;
			__obf_state_1402_7:
				if (((Cfg.Board.CChess)(this)).SizeX != 0)
				{
					goto __obf_state_1402_13;
				}
				goto IL_013a;
			__obf_state_1402_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChess)(this)).KeyNumeric));
				goto IL_02fe;
			__obf_state_1402_3:
				if (((Cfg.Board.CChess)(this)).Rarity != ERarityType.Nan)
				{
					goto __obf_state_1402_2;
				}
				goto IL_015b;
			__obf_state_1402_default:
				{
					if (((Cfg.Board.CChess)(this)).Id != 0)
					{
						goto __obf_state_1402_14;
					}
					goto IL_0145;
				}
			IL_0145:
				goto __obf_state_1402_9;
			IL_0194:
				goto __obf_state_1402_3;
			IL_012f:
				goto __obf_state_1402_8;
			IL_02fe:
				goto __obf_state_1402_11;
			IL_013a:
				goto __obf_state_1402_10;
			IL_015b:
				goto __obf_state_1402_7;
			IL_027b:
				goto __obf_state_1402_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChess)(this)).KeyNumeric))));
					goto IL_0258;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Board.CChess)(this)).Id != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0368;
				case 2:
					num2 += ((RepeatedField<Cfg.Board.CChessLevel>)(levelList_)).CalculateSize((FieldCodec<Cfg.Board.CChessLevel>)(_repeated_levelList_codec));
					num2 += ((RepeatedField<Cfg.Board.CChessBuffEffect>)(buffEffectList_)).CalculateSize((FieldCodec<Cfg.Board.CChessBuffEffect>)(_repeated_buffEffectList_codec));
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChess)(this)).SizeY));
					goto IL_018a;
				case 6:
					if (((Cfg.Board.CChess)(this)).SizeX != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c0;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChess)(this)).Id));
					goto IL_0368;
				case 13:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Board.CChess)(this)).Name))));
					goto IL_02ea;
				case 14:
					if (((Cfg.Board.CChess)(this)).Rarity != ERarityType.Nan)
					{
						num = 8;
						continue;
					}
					goto IL_014b;
				case 1:
					if (((Cfg.Board.CChess)(this)).SizeY != 0)
					{
						num = 0;
						continue;
					}
					goto IL_018a;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChess)(this)).SizeX))));
					goto IL_00c0;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChess)(this)).Type))));
					goto IL_0195;
				case 15:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Board.CChessTag>)(tags_)).CalculateSize((FieldCodec<Cfg.Board.CChessTag>)(_repeated_tags_codec))));
					if (((Cfg.Board.CChess)(this)).KeyNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 3;
						continue;
					}
					goto IL_0258;
				case 12:
					if (((Cfg.Board.CChess)(this)).Name.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02ea;
				case 9:
					if (((Cfg.Board.CChess)(this)).Type != ECellType.Feature)
					{
						num = 5;
						continue;
					}
					goto IL_0195;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChess)(this)).Rarity))));
						goto IL_014b;
					}
					IL_018a:
					num = 15;
					continue;
					IL_0195:
					num = 14;
					continue;
					IL_0258:
					num = 2;
					continue;
					IL_014b:
					num = 6;
					continue;
					IL_02ea:
					num = 9;
					continue;
					IL_0368:
					num = 12;
					continue;
					IL_00c0:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChess other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1403_default;
			__obf_state_1403_1:
				((Cfg.Board.CChess)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Board.CChess)(other)).Rarity);
				goto IL_0171;
			__obf_state_1403_8:
				if (((Cfg.Board.CChess)(other)).SizeY != 0)
				{
					goto __obf_state_1403_4;
				}
				goto IL_00ff;
			__obf_state_1403_14:
				((Cfg.Board.CChess)(this)).Id = (((Cfg.Board.CChess)(other)).Id);
				goto IL_01c3;
			__obf_state_1403_12:
				if (((Cfg.Board.CChess)(other)).SizeX != 0)
				{
					goto __obf_state_1403_11;
				}
				goto IL_0211;
			__obf_state_1403_3:
				if (((Cfg.Board.CChess)(other)).Type != ECellType.Feature)
				{
					goto __obf_state_1403_6;
				}
				goto IL_0115;
			__obf_state_1403_4:
				((Cfg.Board.CChess)(this)).SizeY = (((Cfg.Board.CChess)(other)).SizeY);
				goto IL_00ff;
			__obf_state_1403_7:
				((RepeatedField<Cfg.Board.CChessTag>)(tags_)).Add((IEnumerable<Cfg.Board.CChessTag>)(other.tags_));
				if (((Cfg.Board.CChess)(other)).KeyNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_1403_10;
				}
				goto IL_01e6;
			__obf_state_1403_default:
				if (((Cfg.Board.CChess)(other)).Id != 0)
				{
					goto __obf_state_1403_14;
				}
				goto IL_01c3;
			__obf_state_1403_10:
				((Cfg.Board.CChess)(this)).KeyNumeric = (Cfg.Numeric.ENumericId)((int)((Cfg.Board.CChess)(other)).KeyNumeric);
				goto IL_01e6;
			__obf_state_1403_13:
				if (((Cfg.Board.CChess)(other)).Name.Length != 0)
				{
					goto __obf_state_1403_2;
				}
				goto IL_0206;
			__obf_state_1403_2:
				((Cfg.Board.CChess)(this)).Name = (string)(((Cfg.Board.CChess)(other)).Name);
				goto IL_0206;
			__obf_state_1403_11:
				((Cfg.Board.CChess)(this)).SizeX = (((Cfg.Board.CChess)(other)).SizeX);
				goto IL_0211;
			__obf_state_1403_0:
				if (((Cfg.Board.CChess)(other)).Rarity != ERarityType.Nan)
				{
					goto __obf_state_1403_1;
				}
				goto IL_0171;
			__obf_state_1403_6:
				((Cfg.Board.CChess)(this)).Type = (Cfg.Board.ECellType)((int)((Cfg.Board.CChess)(other)).Type);
				goto IL_0115;
			__obf_state_1403_9:
				{
					((RepeatedField<Cfg.Board.CChessLevel>)(levelList_)).Add((IEnumerable<Cfg.Board.CChessLevel>)(other.levelList_));
					((RepeatedField<Cfg.Board.CChessBuffEffect>)(buffEffectList_)).Add((IEnumerable<Cfg.Board.CChessBuffEffect>)(other.buffEffectList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01c3:
				goto __obf_state_1403_13;
			IL_0206:
				goto __obf_state_1403_3;
			IL_0171:
				goto __obf_state_1403_12;
			IL_01e6:
				goto __obf_state_1403_9;
			IL_00ff:
				goto __obf_state_1403_7;
			IL_0115:
				goto __obf_state_1403_0;
			IL_0211:
				goto __obf_state_1403_8;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 8:
						num = ((num2 == (uint)64) ? 22 : 18);
						continue;
					case 11:
						((RepeatedField<Cfg.Board.CChessBuffEffect>)(buffEffectList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CChessBuffEffect>)(_repeated_buffEffectList_codec));
						break;
					case 10:
						num = ((num2 == (uint)8) ? 24 : 3);
						continue;
					case 6:
						num = ((num2 != (uint)80) ? 9 : 12);
						continue;
					case 9:
						num = ((num2 != (uint)98) ? 4 : 17);
						continue;
					case 24:
						((Cfg.Board.CChess)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((Cfg.Board.CChess)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						((Cfg.Board.CChess)(this)).KeyNumeric = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						((Cfg.Board.CChess)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 19:
						if (num2 == (uint)56)
						{
							num = 2;
							continue;
						}
						goto IL_0383;
					case 14:
						num = ((num2 <= (uint)18) ? 10 : 16);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 15;
						continue;
					case 4:
						if (num2 == (uint)106)
						{
							num = 11;
							continue;
						}
						goto IL_0383;
					case 7:
						((RepeatedField<Cfg.Board.CChessTag>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CChessTag>)(_repeated_tags_codec));
						break;
					case 0:
						num = ((num2 <= (uint)ExprUtility.Xor((568831901), (568831959))) ? 8 : 6);
						continue;
					case 18:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_0383;
						}
						num = 7;
						continue;
					case 17:
						((RepeatedField<Cfg.Board.CChessLevel>)(levelList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CChessLevel>)(_repeated_levelList_codec));
						break;
					case 3:
						if (num2 == (uint)18)
						{
							num = 13;
							continue;
						}
						goto IL_0383;
					case 1:
						((Cfg.Board.CChess)(this)).Type = (Cfg.Board.ECellType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((Cfg.Board.CChess)(this)).SizeX = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 21 : 19);
						continue;
					default:
						num = ((num2 <= (uint)56) ? 14 : 0);
						continue;
					case 20:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						((Cfg.Board.CChess)(this)).SizeY = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						{
							num = ((num2 != (uint)(40)) ? 23 : 1);
							continue;
						}
						IL_0383:
						num = 20;
						continue;
					}
					break;
				}
			}
		}
	}
}
