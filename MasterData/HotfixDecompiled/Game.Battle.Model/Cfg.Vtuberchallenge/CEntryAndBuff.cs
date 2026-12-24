namespace Cfg.Vtuberchallenge
{
	public sealed class CEntryAndBuff : IMessage<CEntryAndBuff>, IMessage, IEquatable<CEntryAndBuff>, IDeepCloneable<CEntryAndBuff>, IBufferMessage
	{
		private static readonly MessageParser<CEntryAndBuff> _parser = new MessageParser<CEntryAndBuff>(() => new CEntryAndBuff());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int DescFieldNumber = 3;

		private string desc_ = "";

		public const int FeatureIdFieldNumber = 4;

		private int featureId_;

		public const int DifficultyFieldNumber = 5;

		private int difficulty_;

		public const int CellBuffTypeFieldNumber = 6;

		private global::Cfg.Board.ECellBuff cellBuffType_;

		[DebuggerNonUserCode]
		public static MessageParser<CEntryAndBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Vtuberchallenge.CEntryAndBuff.Descriptor;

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
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int FeatureId
		{
			get
			{
				return featureId_;
			}
			set
			{
				featureId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Board.ECellBuff CellBuffType
		{
			get
			{
				return cellBuffType_;
			}
			set
			{
				cellBuffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CEntryAndBuff()
		{
		}

		[DebuggerNonUserCode]
		public CEntryAndBuff(CEntryAndBuff other)
			: this()
		{
			iD_ = other.iD_;
			name_ = other.name_;
			desc_ = other.desc_;
			featureId_ = other.featureId_;
			difficulty_ = other.difficulty_;
			cellBuffType_ = other.cellBuffType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CEntryAndBuff Clone()
		{
			return new CEntryAndBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Equals((Cfg.Vtuberchallenge.CEntryAndBuff)(other as CEntryAndBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(CEntryAndBuff other)
		{
			int num = ((other == null) ? 4 : 12);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((!(((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc != ((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Desc)) ? 14 : 9);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID == ((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).ID) ? 0 : 6);
					break;
				case 0:
					num = ((!(((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name != ((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Name)) ? 11 : 8);
					break;
				case 14:
					num = ((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId == ((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).FeatureId) ? 2 : 15);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 12:
					num = ((other != this) ? 10 : 1);
					break;
				case 2:
					num = ((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty != ((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Difficulty) ? 3 : 13);
					break;
				case 13:
					num = ((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType == ((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).CellBuffType) ? 5 : 7);
					break;
				case 9:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 ^= ((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name.GetHashCode();
					goto IL_01cb;
				case 13:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01b5;
				case 10:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01c0;
				case 2:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 8;
						continue;
					}
					goto IL_00e5;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0166;
				case 11:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0132;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId.GetHashCode()));
					goto IL_0132;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc.GetHashCode();
					goto IL_01b5;
				case 4:
					num2 ^= ((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID.GetHashCode();
					goto IL_0166;
				case 7:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01cb;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType.GetHashCode()));
					goto IL_00e5;
				case 0:
					num2 ^= ((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty.GetHashCode();
					goto IL_01c0;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_01c0:
					num = 2;
					continue;
					IL_0132:
					num = 10;
					continue;
					IL_01cb:
					num = 13;
					continue;
					IL_0166:
					num = 7;
					continue;
					IL_01b5:
					num = 11;
					continue;
					IL_00e5:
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
						goto __obf_state_30_default;
			__obf_state_30_11:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId != 0)
				{
					goto __obf_state_30_4;
				}
				goto IL_0140;
			__obf_state_30_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc));
				goto IL_00e4;
			__obf_state_30_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID));
				goto IL_023b;
			__obf_state_30_default:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID != 0)
				{
					goto __obf_state_30_10;
				}
				goto IL_023b;
			__obf_state_30_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name));
				goto IL_0230;
			__obf_state_30_13:
				if (_unknownFields != null)
				{
					goto __obf_state_30_6;
				}
				return;
			__obf_state_30_3:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_30_2;
				}
				goto IL_00d9;
			__obf_state_30_0:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty != 0)
				{
					goto __obf_state_30_1;
				}
				goto IL_0063;
			__obf_state_30_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId));
				goto IL_0140;
			__obf_state_30_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty));
				goto IL_0063;
			__obf_state_30_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType));
				goto IL_00d9;
			__obf_state_30_5:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc.Length != 0)
				{
					goto __obf_state_30_9;
				}
				goto IL_00e4;
			__obf_state_30_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_30_7:
				{
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name.Length != 0)
					{
						goto __obf_state_30_12;
					}
					goto IL_0230;
				}
			IL_023b:
				goto __obf_state_30_7;
			IL_0063:
				goto __obf_state_30_3;
			IL_00e4:
				goto __obf_state_30_11;
			IL_00d9:
				goto __obf_state_30_13;
			IL_0230:
				goto __obf_state_30_5;
			IL_0140:
				goto __obf_state_30_0;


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
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name));
					goto IL_0104;
				case 12:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f9;
				case 10:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0256;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId));
					goto IL_0160;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID))))));
					goto IL_029b;
				case 11:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 7;
						continue;
					}
					goto IL_0155;
				default:
					num2 = 0;
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_029b;
				case 0:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0104;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc))));
					goto IL_00f9;
				case 13:
					if (((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0160;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType));
					goto IL_0155;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty))));
					goto IL_0256;
				case 8:
					{
						if (_unknownFields != null)
						{
							num = 12;
							continue;
						}
						break;
					}
					IL_0256:
					num = 11;
					continue;
					IL_0104:
					num = 5;
					continue;
					IL_00f9:
					num = 13;
					continue;
					IL_0155:
					num = 8;
					continue;
					IL_029b:
					num = 0;
					continue;
					IL_0160:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CEntryAndBuff other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_31_default;
			__obf_state_31_8:
				((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty = (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Difficulty);
				goto IL_00a0;
			__obf_state_31_11:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).FeatureId != 0)
				{
					goto __obf_state_31_6;
				}
				goto IL_00c8;
			__obf_state_31_1:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Name.Length != 0)
				{
					goto __obf_state_31_0;
				}
				goto IL_005f;
			__obf_state_31_default:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).ID != 0)
				{
					goto __obf_state_31_7;
				}
				goto IL_01ab;
			__obf_state_31_3:
				((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc = (string)(((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Desc);
				goto IL_00d3;
			__obf_state_31_9:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Difficulty != 0)
				{
					goto __obf_state_31_8;
				}
				goto IL_00a0;
			__obf_state_31_2:
				((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).CellBuffType);
				goto IL_018e;
			__obf_state_31_7:
				((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID = (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).ID);
				goto IL_01ab;
			__obf_state_31_6:
				((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId = (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).FeatureId);
				goto IL_00c8;
			__obf_state_31_4:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Desc.Length != 0)
				{
					goto __obf_state_31_3;
				}
				goto IL_00d3;
			__obf_state_31_12:
				if (((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).CellBuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_31_2;
				}
				goto IL_018e;
			__obf_state_31_0:
				((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name = (string)(((Cfg.Vtuberchallenge.CEntryAndBuff)(other)).Name);
				goto IL_005f;
			__obf_state_31_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005f:
				goto __obf_state_31_4;
			IL_018e:
				goto __obf_state_31_10;
			IL_00a0:
				goto __obf_state_31_12;
			IL_00d3:
				goto __obf_state_31_11;
			IL_00c8:
				goto __obf_state_31_9;
			IL_01ab:
				goto __obf_state_31_1;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 12:
						((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).CellBuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_015f;
						}
						num = 12;
						continue;
					case 1:
						num = ((num2 == (uint)8) ? 4 : 3);
						continue;
					case 9:
						((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 != (uint)32) ? 11 : 13);
						continue;
					case 13:
						((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).FeatureId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)18) ? 7 : 9);
						continue;
					case 7:
						if (num2 == (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							num = 10;
							continue;
						}
						goto IL_015f;
					case 0:
						((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 == (uint)(40)) ? 0 : 5);
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 6 : 1);
						continue;
					case 4:
						((Cfg.Vtuberchallenge.CEntryAndBuff)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						IL_015f:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
