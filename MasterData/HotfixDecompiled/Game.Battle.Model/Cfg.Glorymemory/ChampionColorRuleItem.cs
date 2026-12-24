namespace Cfg.Glorymemory
{
	public sealed class ChampionColorRuleItem : IMessage<ChampionColorRuleItem>, IMessage, IEquatable<ChampionColorRuleItem>, IDeepCloneable<ChampionColorRuleItem>, IBufferMessage
	{
		private static readonly MessageParser<ChampionColorRuleItem> _parser = new MessageParser<ChampionColorRuleItem>(() => new ChampionColorRuleItem());

		private UnknownFieldSet _unknownFields;

		public const int EvaluationFieldNumber = 1;

		private global::Cfg.Cultivation.EMemoryCardGradeType evaluation_;

		public const int BaseProbabilityFieldNumber = 2;

		private int baseProbability_;

		public const int MvpBonusProbabilityFieldNumber = 3;

		private int mvpBonusProbability_;

		[DebuggerNonUserCode]
		public static MessageParser<ChampionColorRuleItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ChampionColorRuleItem.Descriptor;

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
		public int MvpBonusProbability
		{
			get
			{
				return mvpBonusProbability_;
			}
			set
			{
				mvpBonusProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChampionColorRuleItem()
		{
		}

		[DebuggerNonUserCode]
		public ChampionColorRuleItem(ChampionColorRuleItem other)
			: this()
		{
			evaluation_ = other.evaluation_;
			baseProbability_ = other.baseProbability_;
			mvpBonusProbability_ = other.mvpBonusProbability_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChampionColorRuleItem Clone()
		{
			return new ChampionColorRuleItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ChampionColorRuleItem)(this)).Equals((ChampionColorRuleItem)(other as ChampionColorRuleItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChampionColorRuleItem other)
		{
			int num = ((other != null) ? 8 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((((ChampionColorRuleItem)(this)).MvpBonusProbability == ((ChampionColorRuleItem)(other)).MvpBonusProbability) ? 9 : 4);
					break;
				case 8:
					num = ((other == this) ? 5 : 7);
					break;
				case 7:
					num = ((((ChampionColorRuleItem)(this)).Evaluation == ((ChampionColorRuleItem)(other)).Evaluation) ? 3 : 2);
					break;
				case 3:
					num = ((((ChampionColorRuleItem)(this)).BaseProbability == ((ChampionColorRuleItem)(other)).BaseProbability) ? 6 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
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
				case 4:
					if (((ChampionColorRuleItem)(this)).BaseProbability != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 7:
					num2 ^= ((ChampionColorRuleItem)(this)).MvpBonusProbability.GetHashCode();
					goto IL_0111;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((ChampionColorRuleItem)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 6:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((ChampionColorRuleItem)(this)).MvpBonusProbability != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0111;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ChampionColorRuleItem)(this)).Evaluation.GetHashCode()));
					goto IL_0036;
				case 2:
					{
						num2 ^= ((ChampionColorRuleItem)(this)).BaseProbability.GetHashCode();
						goto IL_002e;
					}
					IL_0111:
					num = 6;
					continue;
					IL_002e:
					num = 1;
					continue;
					IL_0036:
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
						goto __obf_state_873_default;
			__obf_state_873_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_873_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((ChampionColorRuleItem)(this)).Evaluation));
				goto IL_00e8;
			__obf_state_873_6:
				if (((ChampionColorRuleItem)(this)).MvpBonusProbability != 0)
				{
					goto __obf_state_873_7;
				}
				goto IL_010f;
			__obf_state_873_0:
				if (((ChampionColorRuleItem)(this)).BaseProbability != 0)
				{
					goto __obf_state_873_1;
				}
				goto IL_0077;
			__obf_state_873_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChampionColorRuleItem)(this)).MvpBonusProbability));
				goto IL_010f;
			__obf_state_873_default:
				if (((ChampionColorRuleItem)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
				{
					goto __obf_state_873_4;
				}
				goto IL_00e8;
			__obf_state_873_3:
				if (_unknownFields != null)
				{
					goto __obf_state_873_2;
				}
				return;
			__obf_state_873_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChampionColorRuleItem)(this)).BaseProbability));
					goto IL_0077;
				}
			IL_010f:
				goto __obf_state_873_3;
			IL_00e8:
				goto __obf_state_873_0;
			IL_0077:
				goto __obf_state_873_6;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((ChampionColorRuleItem)(this)).MvpBonusProbability != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0058;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ChampionColorRuleItem)(this)).MvpBonusProbability));
					goto IL_0058;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((ChampionColorRuleItem)(this)).BaseProbability != 0)
					{
						num = 6;
						continue;
					}
					goto IL_015f;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ChampionColorRuleItem)(this)).BaseProbability))));
					goto IL_015f;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((ChampionColorRuleItem)(this)).Evaluation))));
					goto IL_0099;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ChampionColorRuleItem)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
						{
							num = 7;
							continue;
						}
						goto IL_0099;
					}
					IL_0099:
					num = 5;
					continue;
					IL_0058:
					num = 4;
					continue;
					IL_015f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChampionColorRuleItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_874_default;
			__obf_state_874_4:
				((ChampionColorRuleItem)(this)).BaseProbability = (((ChampionColorRuleItem)(other)).BaseProbability);
				goto IL_00a4;
			__obf_state_874_default:
				if (((ChampionColorRuleItem)(other)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
				{
					goto __obf_state_874_2;
				}
				goto IL_005e;
			__obf_state_874_0:
				((ChampionColorRuleItem)(this)).MvpBonusProbability = (((ChampionColorRuleItem)(other)).MvpBonusProbability);
				goto IL_008e;
			__obf_state_874_5:
				if (((ChampionColorRuleItem)(other)).BaseProbability != 0)
				{
					goto __obf_state_874_4;
				}
				goto IL_00a4;
			__obf_state_874_3:
				if (((ChampionColorRuleItem)(other)).MvpBonusProbability != 0)
				{
					goto __obf_state_874_0;
				}
				goto IL_008e;
			__obf_state_874_2:
				((ChampionColorRuleItem)(this)).Evaluation = (Cfg.Cultivation.EMemoryCardGradeType)((int)((ChampionColorRuleItem)(other)).Evaluation);
				goto IL_005e;
			__obf_state_874_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_874_5;
			IL_008e:
				goto __obf_state_874_1;
			IL_00a4:
				goto __obf_state_874_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)(24)) ? 1 : 7);
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 6:
						((ChampionColorRuleItem)(this)).BaseProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ChampionColorRuleItem)(this)).Evaluation = (Cfg.Cultivation.EMemoryCardGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						((ChampionColorRuleItem)(this)).MvpBonusProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)16) ? 6 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
