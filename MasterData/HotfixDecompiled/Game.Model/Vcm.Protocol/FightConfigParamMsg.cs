namespace Vcm.Protocol
{
	public sealed class FightConfigParamMsg : IMessage<FightConfigParamMsg>, IMessage, IEquatable<FightConfigParamMsg>, IDeepCloneable<FightConfigParamMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightConfigParamMsg> _parser = new MessageParser<FightConfigParamMsg>(() => new FightConfigParamMsg());

		private UnknownFieldSet _unknownFields;

		public const int ParamBoardTbboardFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_paramBoardTbboard_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> paramBoardTbboard_ = new RepeatedField<int>();

		public const int ParamBoardTbchessFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_paramBoardTbchess_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> paramBoardTbchess_ = new RepeatedField<int>();

		public const int ParamNumericTbnumericFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_paramNumericTbnumeric_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> paramNumericTbnumeric_ = new RepeatedField<int>();

		public const int ParamNumericTbcharacternumericFieldNumber = 4;

		private static readonly FieldCodec<IntKV> _repeated_paramNumericTbcharacternumeric_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> paramNumericTbcharacternumeric_ = new RepeatedField<IntKV>();

		public const int ParamSkillTbdamagedefineFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_paramSkillTbdamagedefine_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> paramSkillTbdamagedefine_ = new RepeatedField<int>();

		public const int ParamTokenTbtokenFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_paramTokenTbtoken_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> paramTokenTbtoken_ = new RepeatedField<int>();

		public const int ParamPassiveskillTbfeatureFieldNumber = 7;

		private static readonly FieldCodec<int> _repeated_paramPassiveskillTbfeature_codec = FieldCodec.ForInt32(((uint)(58)));

		private readonly RepeatedField<int> paramPassiveskillTbfeature_ = new RepeatedField<int>();

		public const int ParamPassiveskillTbnumericskillFieldNumber = 8;

		private static readonly FieldCodec<int> _repeated_paramPassiveskillTbnumericskill_codec = FieldCodec.ForInt32(((uint)66));

		private readonly RepeatedField<int> paramPassiveskillTbnumericskill_ = new RepeatedField<int>();

		public const int ParamPassiveskillTbpassiveskillFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_paramPassiveskillTbpassiveskill_codec = FieldCodec.ForInt32(((uint)(0x21E7AF9D ^ 568831959)));

		private readonly RepeatedField<int> paramPassiveskillTbpassiveskill_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<FightConfigParamMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[147];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightConfigParamMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamBoardTbboard => paramBoardTbboard_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamBoardTbchess => paramBoardTbchess_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamNumericTbnumeric => paramNumericTbnumeric_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> ParamNumericTbcharacternumeric => paramNumericTbcharacternumeric_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamSkillTbdamagedefine => paramSkillTbdamagedefine_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamTokenTbtoken => paramTokenTbtoken_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamPassiveskillTbfeature => paramPassiveskillTbfeature_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamPassiveskillTbnumericskill => paramPassiveskillTbnumericskill_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamPassiveskillTbpassiveskill => paramPassiveskillTbpassiveskill_;

		[DebuggerNonUserCode]
		public FightConfigParamMsg()
		{
		}

		[DebuggerNonUserCode]
		public FightConfigParamMsg(FightConfigParamMsg other)
			: this()
		{
			paramBoardTbboard_ = ((RepeatedField<int>)(other.paramBoardTbboard_)).Clone();
			paramBoardTbchess_ = ((RepeatedField<int>)(other.paramBoardTbchess_)).Clone();
			paramNumericTbnumeric_ = ((RepeatedField<int>)(other.paramNumericTbnumeric_)).Clone();
			paramNumericTbcharacternumeric_ = ((RepeatedField<IntKV>)(other.paramNumericTbcharacternumeric_)).Clone();
			paramSkillTbdamagedefine_ = ((RepeatedField<int>)(other.paramSkillTbdamagedefine_)).Clone();
			paramTokenTbtoken_ = ((RepeatedField<int>)(other.paramTokenTbtoken_)).Clone();
			paramPassiveskillTbfeature_ = ((RepeatedField<int>)(other.paramPassiveskillTbfeature_)).Clone();
			paramPassiveskillTbnumericskill_ = ((RepeatedField<int>)(other.paramPassiveskillTbnumericskill_)).Clone();
			paramPassiveskillTbpassiveskill_ = ((RepeatedField<int>)(other.paramPassiveskillTbpassiveskill_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightConfigParamMsg Clone()
		{
			return new FightConfigParamMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightConfigParamMsg)(this)).Equals((FightConfigParamMsg)(other as FightConfigParamMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightConfigParamMsg other)
		{
			int num = ((other == null) ? 16 : 13);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((other != this) ? 14 : 19);
					break;
				case 21:
					num = (((RepeatedField<int>)(paramBoardTbchess_)).Equals((RepeatedField<int>)(other.paramBoardTbchess_)) ? 10 : 1);
					break;
				case 10:
					num = (((RepeatedField<int>)(paramNumericTbnumeric_)).Equals((RepeatedField<int>)(other.paramNumericTbnumeric_)) ? 9 : 11);
					break;
				case 2:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = (((RepeatedField<int>)(paramSkillTbdamagedefine_)).Equals((RepeatedField<int>)(other.paramSkillTbdamagedefine_)) ? 8 : 2);
					break;
				case 20:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<int>)(paramPassiveskillTbnumericskill_)).Equals((RepeatedField<int>)(other.paramPassiveskillTbnumericskill_)) ? 6 : 18);
					break;
				case 14:
					num = (((RepeatedField<int>)(paramBoardTbboard_)).Equals((RepeatedField<int>)(other.paramBoardTbboard_)) ? 21 : 12);
					break;
				case 12:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = (((RepeatedField<IntKV>)(paramNumericTbcharacternumeric_)).Equals((RepeatedField<IntKV>)(other.paramNumericTbcharacternumeric_)) ? 7 : 20);
					break;
				case 6:
					num = ((!((RepeatedField<int>)(paramPassiveskillTbpassiveskill_)).Equals((RepeatedField<int>)(other.paramPassiveskillTbpassiveskill_))) ? 4 : 17);
					break;
				case 8:
					num = ((!((RepeatedField<int>)(paramTokenTbtoken_)).Equals((RepeatedField<int>)(other.paramTokenTbtoken_))) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<int>)(paramPassiveskillTbfeature_)).Equals((RepeatedField<int>)(other.paramPassiveskillTbfeature_)) ? 0 : 15);
					break;
				case 15:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 17:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= paramBoardTbboard_.GetHashCode();
					num2 ^= paramBoardTbchess_.GetHashCode();
					num2 ^= paramNumericTbnumeric_.GetHashCode();
					num2 ^= paramNumericTbcharacternumeric_.GetHashCode();
					num2 ^= paramSkillTbdamagedefine_.GetHashCode();
					num2 ^= paramTokenTbtoken_.GetHashCode();
					num2 ^= paramPassiveskillTbfeature_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (paramPassiveskillTbnumericskill_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (paramPassiveskillTbpassiveskill_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_001e:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<int>)(paramBoardTbboard_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramBoardTbboard_codec));
					((RepeatedField<int>)(paramBoardTbchess_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramBoardTbchess_codec));
					((RepeatedField<int>)(paramNumericTbnumeric_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramNumericTbnumeric_codec));
					((RepeatedField<IntKV>)(paramNumericTbcharacternumeric_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_paramNumericTbcharacternumeric_codec));
					((RepeatedField<int>)(paramSkillTbdamagedefine_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramSkillTbdamagedefine_codec));
					((RepeatedField<int>)(paramTokenTbtoken_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramTokenTbtoken_codec));
					((RepeatedField<int>)(paramPassiveskillTbfeature_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramPassiveskillTbfeature_codec));
					((RepeatedField<int>)(paramPassiveskillTbnumericskill_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramPassiveskillTbnumericskill_codec));
					((RepeatedField<int>)(paramPassiveskillTbpassiveskill_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramPassiveskillTbpassiveskill_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(paramBoardTbboard_)).CalculateSize((FieldCodec<int>)(_repeated_paramBoardTbboard_codec));
					num2 += ((RepeatedField<int>)(paramBoardTbchess_)).CalculateSize((FieldCodec<int>)(_repeated_paramBoardTbchess_codec));
					num2 += ((RepeatedField<int>)(paramNumericTbnumeric_)).CalculateSize((FieldCodec<int>)(_repeated_paramNumericTbnumeric_codec));
					num2 += ((RepeatedField<IntKV>)(paramNumericTbcharacternumeric_)).CalculateSize((FieldCodec<IntKV>)(_repeated_paramNumericTbcharacternumeric_codec));
					num2 += ((RepeatedField<int>)(paramSkillTbdamagedefine_)).CalculateSize((FieldCodec<int>)(_repeated_paramSkillTbdamagedefine_codec));
					num2 += ((RepeatedField<int>)(paramTokenTbtoken_)).CalculateSize((FieldCodec<int>)(_repeated_paramTokenTbtoken_codec));
					num2 += ((RepeatedField<int>)(paramPassiveskillTbfeature_)).CalculateSize((FieldCodec<int>)(_repeated_paramPassiveskillTbfeature_codec));
					num2 += ((RepeatedField<int>)(paramPassiveskillTbnumericskill_)).CalculateSize((FieldCodec<int>)(_repeated_paramPassiveskillTbnumericskill_codec));
					num2 += ((RepeatedField<int>)(paramPassiveskillTbpassiveskill_)).CalculateSize((FieldCodec<int>)(_repeated_paramPassiveskillTbpassiveskill_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightConfigParamMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(paramBoardTbboard_)).Add((IEnumerable<int>)(other.paramBoardTbboard_));
				((RepeatedField<int>)(paramBoardTbchess_)).Add((IEnumerable<int>)(other.paramBoardTbchess_));
				((RepeatedField<int>)(paramNumericTbnumeric_)).Add((IEnumerable<int>)(other.paramNumericTbnumeric_));
				((RepeatedField<IntKV>)(paramNumericTbcharacternumeric_)).Add((IEnumerable<IntKV>)(other.paramNumericTbcharacternumeric_));
				((RepeatedField<int>)(paramSkillTbdamagedefine_)).Add((IEnumerable<int>)(other.paramSkillTbdamagedefine_));
				((RepeatedField<int>)(paramTokenTbtoken_)).Add((IEnumerable<int>)(other.paramTokenTbtoken_));
				((RepeatedField<int>)(paramPassiveskillTbfeature_)).Add((IEnumerable<int>)(other.paramPassiveskillTbfeature_));
				((RepeatedField<int>)(paramPassiveskillTbnumericskill_)).Add((IEnumerable<int>)(other.paramPassiveskillTbnumericskill_));
				((RepeatedField<int>)(paramPassiveskillTbpassiveskill_)).Add((IEnumerable<int>)(other.paramPassiveskillTbpassiveskill_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (num2 != (uint)8)
						{
							num = 2;
							continue;
						}
						goto IL_00c8;
					case 10:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_0366;
						}
						goto IL_03d4;
					case 31:
						((RepeatedField<int>)(paramTokenTbtoken_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramTokenTbtoken_codec));
						break;
					case 6:
						if (num2 != (uint)(58))
						{
							num = 8;
							continue;
						}
						goto IL_048d;
					case 29:
						if (num2 != (uint)56)
						{
							goto IL_03d4;
						}
						goto IL_048d;
					case 22:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_03d4;
						}
						goto IL_03e1;
					case 17:
						if (num2 != (uint)72)
						{
							num = 10;
							continue;
						}
						goto IL_0366;
					case 33:
						((RepeatedField<int>)(paramBoardTbchess_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramBoardTbchess_codec));
						break;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						num = ((num2 > (uint)ExprUtility.Add((-201418147), (201418157))) ? 19 : 4);
						continue;
					case 12:
						((RepeatedField<int>)(paramSkillTbdamagedefine_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramSkillTbdamagedefine_codec));
						break;
					case 3:
						((RepeatedField<int>)(paramBoardTbboard_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramBoardTbboard_codec));
						break;
					case 15:
						if (num2 == (uint)18)
						{
							goto IL_0178;
						}
						goto IL_03d4;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 21 : 14);
						continue;
					case 7:
						if (num2 != (uint)(26))
						{
							goto IL_03d4;
						}
						goto IL_045b;
					case 28:
						if (num2 != (uint)(24))
						{
							num = 7;
							continue;
						}
						goto IL_045b;
					case 25:
						((RepeatedField<int>)(paramPassiveskillTbfeature_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramPassiveskillTbfeature_codec));
						break;
					case 24:
						if (num2 != (uint)(50))
						{
							num = 29;
							continue;
						}
						goto IL_03e1;
					case 14:
						num = ((num2 > (uint)56) ? 27 : 30);
						continue;
					case 5:
						((RepeatedField<int>)(paramPassiveskillTbpassiveskill_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramPassiveskillTbpassiveskill_codec));
						break;
					case 16:
						if (num2 != (uint)66)
						{
							num = 17;
							continue;
						}
						goto IL_04d6;
					case 26:
						num = ((num2 != (uint)34) ? 13 : 20);
						continue;
					case 2:
						if (num2 == (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							goto IL_00c8;
						}
						goto IL_03d4;
					case 30:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 24 : 34);
						continue;
					case 9:
						((RepeatedField<int>)(paramPassiveskillTbnumericskill_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramPassiveskillTbnumericskill_codec));
						break;
					case 27:
						num = ((num2 > (uint)64) ? 16 : 6);
						continue;
					case 23:
						num = ((num2 <= (uint)(26)) ? 28 : 26);
						continue;
					case 32:
						((RepeatedField<int>)(paramNumericTbnumeric_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramNumericTbnumeric_codec));
						break;
					case 8:
						if (num2 != (uint)64)
						{
							goto IL_03d4;
						}
						goto IL_04d6;
					case 13:
						if (num2 == (uint)(40))
						{
							goto IL_02d7;
						}
						goto IL_03d4;
					case 18:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						num = ((num2 <= (uint)18) ? 1 : 23);
						continue;
					case 20:
						((RepeatedField<IntKV>)(paramNumericTbcharacternumeric_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_paramNumericTbcharacternumeric_codec));
						break;
					case 34:
						if (num2 != (uint)(42))
						{
							num = 22;
							continue;
						}
						goto IL_02d7;
					case 19:
						{
							if (num2 != (uint)16)
							{
								num = 15;
								continue;
							}
							goto IL_0178;
						}
						IL_0178:
						num = 33;
						continue;
						IL_02d7:
						num = 12;
						continue;
						IL_03d4:
						num = 18;
						continue;
						IL_0366:
						num = 5;
						continue;
						IL_04d6:
						num = 9;
						continue;
						IL_03e1:
						num = 31;
						continue;
						IL_00c8:
						num = 3;
						continue;
						IL_045b:
						num = 32;
						continue;
						IL_048d:
						num = 25;
						continue;
					}
					break;
				}
			}
		}
	}
}
