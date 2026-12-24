namespace Cfg.Glorymemory
{
	public sealed class BattleStatusRuleItem : IMessage<BattleStatusRuleItem>, IMessage, IEquatable<BattleStatusRuleItem>, IDeepCloneable<BattleStatusRuleItem>, IBufferMessage
	{
		private static readonly MessageParser<BattleStatusRuleItem> _parser = new MessageParser<BattleStatusRuleItem>(() => new BattleStatusRuleItem());

		private UnknownFieldSet _unknownFields;

		public const int EvaluationFieldNumber = 1;

		private global::Cfg.Cultivation.EMemoryCardGradeType evaluation_;

		public const int BaseProbabilityFieldNumber = 2;

		private int baseProbability_;

		public const int GroupIDFieldNumber = 3;

		private int groupID_;

		public const int EndBattleMvpProbabilityFieldNumber = 4;

		private int endBattleMvpProbability_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleStatusRuleItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BattleStatusRuleItem.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EMemoryCardGradeType Evaluation
		{
			get
			{
				return evaluation_;
			}
			set
			{
				evaluation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BaseProbability
		{
			get
			{
				return baseProbability_;
			}
			set
			{
				baseProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GroupID
		{
			get
			{
				return groupID_;
			}
			set
			{
				groupID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndBattleMvpProbability
		{
			get
			{
				return endBattleMvpProbability_;
			}
			set
			{
				endBattleMvpProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleStatusRuleItem()
		{
		}

		[DebuggerNonUserCode]
		public BattleStatusRuleItem(BattleStatusRuleItem other)
			: this()
		{
			evaluation_ = other.evaluation_;
			baseProbability_ = other.baseProbability_;
			groupID_ = other.groupID_;
			endBattleMvpProbability_ = other.endBattleMvpProbability_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleStatusRuleItem Clone()
		{
			return new BattleStatusRuleItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BattleStatusRuleItem)(this)).Equals((BattleStatusRuleItem)(other as BattleStatusRuleItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleStatusRuleItem other)
		{
			int num = ((other != null) ? 1 : 11);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((BattleStatusRuleItem)(this)).Evaluation == ((BattleStatusRuleItem)(other)).Evaluation) ? 7 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((((BattleStatusRuleItem)(this)).GroupID != ((BattleStatusRuleItem)(other)).GroupID) ? 5 : 2);
					break;
				case 2:
					num = ((((BattleStatusRuleItem)(this)).EndBattleMvpProbability != ((BattleStatusRuleItem)(other)).EndBattleMvpProbability) ? 4 : 10);
					break;
				case 1:
					num = ((other == this) ? 3 : 8);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((BattleStatusRuleItem)(this)).BaseProbability != ((BattleStatusRuleItem)(other)).BaseProbability) ? 9 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 10:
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
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((BattleStatusRuleItem)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 4:
					if (((BattleStatusRuleItem)(this)).GroupID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0069;
				case 8:
					if (((BattleStatusRuleItem)(this)).EndBattleMvpProbability != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c0;
				case 9:
					num2 ^= ((BattleStatusRuleItem)(this)).BaseProbability.GetHashCode();
					goto IL_00cb;
				case 3:
					if (((BattleStatusRuleItem)(this)).BaseProbability != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00cb;
				case 6:
					num2 ^= ((BattleStatusRuleItem)(this)).EndBattleMvpProbability.GetHashCode();
					goto IL_00c0;
				case 0:
					num2 = ExprUtility.Xor((num2), (((BattleStatusRuleItem)(this)).GroupID.GetHashCode()));
					goto IL_0069;
				case 2:
					{
						num2 ^= ((BattleStatusRuleItem)(this)).Evaluation.GetHashCode();
						goto IL_0061;
					}
					IL_00cb:
					num = 4;
					continue;
					IL_0061:
					num = 3;
					continue;
					IL_00c0:
					num = 1;
					continue;
					IL_0069:
					num = 8;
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
						goto __obf_state_864_default;
			__obf_state_864_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleStatusRuleItem)(this)).EndBattleMvpProbability));
				goto IL_00a4;
			__obf_state_864_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_864_8:
				if (((BattleStatusRuleItem)(this)).EndBattleMvpProbability != 0)
				{
					goto __obf_state_864_9;
				}
				goto IL_00a4;
			__obf_state_864_1:
				if (_unknownFields != null)
				{
					goto __obf_state_864_0;
				}
				return;
			__obf_state_864_default:
				if (((BattleStatusRuleItem)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
				{
					goto __obf_state_864_4;
				}
				goto IL_0186;
			__obf_state_864_6:
				if (((BattleStatusRuleItem)(this)).GroupID != 0)
				{
					goto __obf_state_864_3;
				}
				goto IL_00af;
			__obf_state_864_5:
				if (((BattleStatusRuleItem)(this)).BaseProbability != 0)
				{
					goto __obf_state_864_7;
				}
				goto IL_008e;
			__obf_state_864_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleStatusRuleItem)(this)).BaseProbability));
				goto IL_008e;
			__obf_state_864_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleStatusRuleItem)(this)).GroupID));
				goto IL_00af;
			__obf_state_864_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((BattleStatusRuleItem)(this)).Evaluation));
					goto IL_0186;
				}
			IL_008e:
				goto __obf_state_864_6;
			IL_00a4:
				goto __obf_state_864_1;
			IL_00af:
				goto __obf_state_864_8;
			IL_0186:
				goto __obf_state_864_5;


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
				case 5:
					if (((BattleStatusRuleItem)(this)).BaseProbability != 0)
					{
						num = 9;
						continue;
					}
					goto IL_014c;
				case 0:
					if (((BattleStatusRuleItem)(this)).EndBattleMvpProbability != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 2:
					if (((BattleStatusRuleItem)(this)).GroupID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01ed;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((BattleStatusRuleItem)(this)).GroupID))));
					goto IL_01ed;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((BattleStatusRuleItem)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
					{
						num = 8;
						continue;
					}
					goto IL_019a;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((BattleStatusRuleItem)(this)).BaseProbability));
					goto IL_014c;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((BattleStatusRuleItem)(this)).Evaluation))))));
					goto IL_019a;
				case 7:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((BattleStatusRuleItem)(this)).EndBattleMvpProbability));
						goto IL_0039;
					}
					IL_014c:
					num = 2;
					continue;
					IL_0039:
					num = 1;
					continue;
					IL_019a:
					num = 5;
					continue;
					IL_01ed:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleStatusRuleItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_865_default;
			__obf_state_865_default:
				if (((BattleStatusRuleItem)(other)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
				{
					goto __obf_state_865_6;
				}
				goto IL_0084;
			__obf_state_865_3:
				((BattleStatusRuleItem)(this)).BaseProbability = (((BattleStatusRuleItem)(other)).BaseProbability);
				goto IL_00cb;
			__obf_state_865_1:
				if (((BattleStatusRuleItem)(other)).GroupID != 0)
				{
					goto __obf_state_865_2;
				}
				goto IL_009a;
			__obf_state_865_4:
				if (((BattleStatusRuleItem)(other)).EndBattleMvpProbability != 0)
				{
					goto __obf_state_865_8;
				}
				goto IL_00a5;
			__obf_state_865_6:
				((BattleStatusRuleItem)(this)).Evaluation = (Cfg.Cultivation.EMemoryCardGradeType)((int)((BattleStatusRuleItem)(other)).Evaluation);
				goto IL_0084;
			__obf_state_865_8:
				((BattleStatusRuleItem)(this)).EndBattleMvpProbability = (((BattleStatusRuleItem)(other)).EndBattleMvpProbability);
				goto IL_00a5;
			__obf_state_865_2:
				((BattleStatusRuleItem)(this)).GroupID = (((BattleStatusRuleItem)(other)).GroupID);
				goto IL_009a;
			__obf_state_865_7:
				if (((BattleStatusRuleItem)(other)).BaseProbability != 0)
				{
					goto __obf_state_865_3;
				}
				goto IL_00cb;
			__obf_state_865_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cb:
				goto __obf_state_865_1;
			IL_00a5:
				goto __obf_state_865_0;
			IL_0084:
				goto __obf_state_865_7;
			IL_009a:
				goto __obf_state_865_4;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 0:
						((BattleStatusRuleItem)(this)).BaseProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((BattleStatusRuleItem)(this)).Evaluation = (Cfg.Cultivation.EMemoryCardGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 10:
						((BattleStatusRuleItem)(this)).GroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((BattleStatusRuleItem)(this)).EndBattleMvpProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 5 : 4);
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 10 : 8);
						continue;
					case 4:
						num = ((num2 != (uint)8) ? 7 : 3);
						continue;
					case 8:
						if (num2 == (uint)32)
						{
							num = 6;
							continue;
						}
						goto IL_0104;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_0104;
						}
						num = 0;
						continue;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0104:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
