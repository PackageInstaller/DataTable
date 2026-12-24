namespace Cfg.Commoncondition
{
	public sealed class CharacterRelationInRangeByShowPos : IMessage<CharacterRelationInRangeByShowPos>, IMessage, IEquatable<CharacterRelationInRangeByShowPos>, IDeepCloneable<CharacterRelationInRangeByShowPos>, IBufferMessage
	{
		private static readonly MessageParser<CharacterRelationInRangeByShowPos> _parser = new MessageParser<CharacterRelationInRangeByShowPos>(() => new CharacterRelationInRangeByShowPos());

		private UnknownFieldSet _unknownFields;

		public const int MinFieldNumber = 1;

		private int min_;

		public const int MaxFieldNumber = 2;

		private int max_;

		public const int ShowOrderFieldNumber = 3;

		private int showOrder_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterRelationInRangeByShowPos> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[65];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CharacterRelationInRangeByShowPos.Descriptor;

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
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterRelationInRangeByShowPos()
		{
		}

		[DebuggerNonUserCode]
		public CharacterRelationInRangeByShowPos(CharacterRelationInRangeByShowPos other)
			: this()
		{
			min_ = other.min_;
			max_ = other.max_;
			showOrder_ = other.showOrder_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterRelationInRangeByShowPos Clone()
		{
			return new CharacterRelationInRangeByShowPos(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Equals((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other as CharacterRelationInRangeByShowPos));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterRelationInRangeByShowPos other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder != ((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).ShowOrder) ? 8 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 4:
					num = ((other == this) ? 6 : 7);
					break;
				case 0:
					num = ((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max != ((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).Max) ? 3 : 9);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min == ((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).Min) ? 0 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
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
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0131;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min.GetHashCode()));
					goto IL_0131;
				case 1:
					num2 ^= ((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder.GetHashCode();
					goto IL_0126;
				case 4:
					if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0126;
				case 5:
					if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max.GetHashCode()));
						goto IL_0061;
					}
					IL_0061:
					num = 4;
					continue;
					IL_0126:
					num = 6;
					continue;
					IL_0131:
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
						goto __obf_state_1285_default;
			__obf_state_1285_1:
				if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder != 0)
				{
					goto __obf_state_1285_0;
				}
				goto IL_0031;
			__obf_state_1285_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder));
				goto IL_0031;
			__obf_state_1285_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max));
				goto IL_0110;
			__obf_state_1285_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min));
				goto IL_013d;
			__obf_state_1285_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1285_7;
				}
				return;
			__obf_state_1285_default:
				if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min != 0)
				{
					goto __obf_state_1285_2;
				}
				goto IL_013d;
			__obf_state_1285_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1285_4:
				{
					if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max != 0)
					{
						goto __obf_state_1285_3;
					}
					goto IL_0110;
				}
			IL_0031:
				goto __obf_state_1285_5;
			IL_013d:
				goto __obf_state_1285_4;
			IL_0110:
				goto __obf_state_1285_1;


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
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max))));
					goto IL_0172;
				case 5:
					if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0172;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min));
					goto IL_002e;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder))))));
					goto IL_015c;
				case 0:
					if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder != 0)
					{
						num = 4;
						continue;
					}
					goto IL_015c;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0172:
					num = 0;
					continue;
					IL_015c:
					num = 2;
					continue;
					IL_002e:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterRelationInRangeByShowPos other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1286_default;
			__obf_state_1286_6:
				if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).ShowOrder != 0)
				{
					goto __obf_state_1286_2;
				}
				goto IL_005b;
			__obf_state_1286_0:
				((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min = (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).Min);
				goto IL_0079;
			__obf_state_1286_5:
				if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).Max != 0)
				{
					goto __obf_state_1286_3;
				}
				goto IL_0063;
			__obf_state_1286_default:
				if (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).Min != 0)
				{
					goto __obf_state_1286_0;
				}
				goto IL_0079;
			__obf_state_1286_2:
				((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder = (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).ShowOrder);
				goto IL_005b;
			__obf_state_1286_3:
				((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max = (((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(other)).Max);
				goto IL_0063;
			__obf_state_1286_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005b:
				goto __obf_state_1286_4;
			IL_0063:
				goto __obf_state_1286_6;
			IL_0079:
				goto __obf_state_1286_5;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 0 : 3);
						continue;
					case 0:
						((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)16) ? 7 : 5);
						continue;
					case 7:
						((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
