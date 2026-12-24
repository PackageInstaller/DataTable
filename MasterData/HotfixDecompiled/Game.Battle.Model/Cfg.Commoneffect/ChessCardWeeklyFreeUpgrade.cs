namespace Cfg.Commoneffect
{
	public sealed class ChessCardWeeklyFreeUpgrade : IMessage<ChessCardWeeklyFreeUpgrade>, IMessage, IEquatable<ChessCardWeeklyFreeUpgrade>, IDeepCloneable<ChessCardWeeklyFreeUpgrade>, IBufferMessage
	{
		private static readonly MessageParser<ChessCardWeeklyFreeUpgrade> _parser = new MessageParser<ChessCardWeeklyFreeUpgrade>(() => new ChessCardWeeklyFreeUpgrade());

		private UnknownFieldSet _unknownFields;

		public const int TriggerNeedBattleWinFieldNumber = 1;

		private bool triggerNeedBattleWin_;

		public const int FreeTimesFieldNumber = 2;

		private int freeTimes_;

		public const int ModificationTypeFieldNumber = 3;

		private global::Cfg.Cultivation.EValueModifierType modificationType_;

		public const int ModificationValueFieldNumber = 4;

		private int modificationValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessCardWeeklyFreeUpgrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[75];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade.Descriptor;

		[DebuggerNonUserCode]
		public bool TriggerNeedBattleWin
		{
			get
			{
				return triggerNeedBattleWin_;
			}
			set
			{
				triggerNeedBattleWin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FreeTimes
		{
			get
			{
				return freeTimes_;
			}
			set
			{
				freeTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType ModificationType
		{
			get
			{
				return modificationType_;
			}
			set
			{
				modificationType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ModificationValue
		{
			get
			{
				return modificationValue_;
			}
			set
			{
				modificationValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardWeeklyFreeUpgrade()
		{
		}

		[DebuggerNonUserCode]
		public ChessCardWeeklyFreeUpgrade(ChessCardWeeklyFreeUpgrade other)
			: this()
		{
			triggerNeedBattleWin_ = other.triggerNeedBattleWin_;
			freeTimes_ = other.freeTimes_;
			modificationType_ = other.modificationType_;
			modificationValue_ = other.modificationValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessCardWeeklyFreeUpgrade Clone()
		{
			return new ChessCardWeeklyFreeUpgrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).Equals((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other as ChessCardWeeklyFreeUpgrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessCardWeeklyFreeUpgrade other)
		{
			int num = ((other != null) ? 11 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue != ((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).ModificationValue) ? 5 : 8);
					break;
				case 10:
					num = ((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType == ((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).ModificationType) ? 6 : 0);
					break;
				case 11:
					num = ((other != this) ? 3 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num = ((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes == ((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).FreeTimes) ? 10 : 1);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin != ((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).TriggerNeedBattleWin) ? 7 : 9);
					break;
				case 8:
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
				case 2:
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 9;
						continue;
					}
					goto IL_01a2;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType.GetHashCode()));
					goto IL_01a2;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_015d;
				case 8:
					num2 ^= ((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes.GetHashCode();
					goto IL_00b8;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue.GetHashCode()));
					goto IL_015d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin)
					{
						num = 1;
						continue;
					}
					goto IL_0196;
				case 3:
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00b8;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin.GetHashCode()));
						goto IL_0196;
					}
					IL_0196:
					num = 3;
					continue;
					IL_00b8:
					num = 2;
					continue;
					IL_015d:
					num = 7;
					continue;
					IL_01a2:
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
						goto __obf_state_1164_default;
			__obf_state_1164_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1164_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType));
				goto IL_009f;
			__obf_state_1164_3:
				if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1164_0;
				}
				goto IL_009f;
			__obf_state_1164_4:
				if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes != 0)
				{
					goto __obf_state_1164_7;
				}
				goto IL_007d;
			__obf_state_1164_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1164_2;
				}
				return;
			__obf_state_1164_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes));
				goto IL_007d;
			__obf_state_1164_default:
				if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin)
				{
					goto __obf_state_1164_8;
				}
				goto IL_00aa;
			__obf_state_1164_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00aa;
			__obf_state_1164_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue));
				goto IL_0193;
			__obf_state_1164_1:
				{
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue != 0)
					{
						goto __obf_state_1164_9;
					}
					goto IL_0193;
				}
			IL_0193:
				goto __obf_state_1164_6;
			IL_00aa:
				goto __obf_state_1164_4;
			IL_009f:
				goto __obf_state_1164_1;
			IL_007d:
				goto __obf_state_1164_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_0112;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType))));
					goto IL_0112;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue))));
					goto IL_01ad;
				case 6:
					num2 += 2;
					goto IL_011d;
				case 8:
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes != 0)
					{
						num = 9;
						continue;
					}
					goto IL_007b;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes))))));
					goto IL_007b;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin)
					{
						num = 6;
						continue;
					}
					goto IL_011d;
				case 2:
					{
						if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue != 0)
						{
							num = 7;
							continue;
						}
						goto IL_01ad;
					}
					IL_007b:
					num = 3;
					continue;
					IL_011d:
					num = 8;
					continue;
					IL_01ad:
					num = 4;
					continue;
					IL_0112:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessCardWeeklyFreeUpgrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1165_default;
			__obf_state_1165_1:
				((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes = (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).FreeTimes);
				goto IL_00be;
			__obf_state_1165_0:
				if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).FreeTimes != 0)
				{
					goto __obf_state_1165_1;
				}
				goto IL_00be;
			__obf_state_1165_8:
				if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).ModificationValue != 0)
				{
					goto __obf_state_1165_4;
				}
				goto IL_00db;
			__obf_state_1165_6:
				((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).ModificationType);
				goto IL_0054;
			__obf_state_1165_default:
				if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).TriggerNeedBattleWin)
				{
					goto __obf_state_1165_7;
				}
				goto IL_00a3;
			__obf_state_1165_2:
				if (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1165_6;
				}
				goto IL_0054;
			__obf_state_1165_7:
				((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin = ((((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).TriggerNeedBattleWin ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00a3;
			__obf_state_1165_4:
				((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue = (((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(other)).ModificationValue);
				goto IL_00db;
			__obf_state_1165_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00be:
				goto __obf_state_1165_2;
			IL_00a3:
				goto __obf_state_1165_0;
			IL_0054:
				goto __obf_state_1165_8;
			IL_00db:
				goto __obf_state_1165_5;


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
					case 6:
						((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 5 : 3);
						continue;
					case 3:
						num = ((num2 != (uint)8) ? 7 : 9);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 2:
						((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						if (num2 == (uint)32)
						{
							num = 6;
							continue;
						}
						goto IL_018c;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 1 : 0);
						continue;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						{
							if (num2 == (uint)16)
							{
								num = 2;
								continue;
							}
							goto IL_018c;
						}
						IL_018c:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
