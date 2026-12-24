namespace Cfg.Dungeonconf
{
	public sealed class CBattleResultScore : IMessage<CBattleResultScore>, IMessage, IEquatable<CBattleResultScore>, IDeepCloneable<CBattleResultScore>, IBufferMessage
	{
		private static readonly MessageParser<CBattleResultScore> _parser = new MessageParser<CBattleResultScore>(() => new CBattleResultScore());

		private UnknownFieldSet _unknownFields;

		public const int BattleResultFieldNumber = 1;

		private EBattleResultType battleResult_;

		public const int ScoreFieldNumber = 2;

		private int score_;

		[DebuggerNonUserCode]
		public static MessageParser<CBattleResultScore> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CBattleResultScore.Descriptor;

		[DebuggerNonUserCode]
		public EBattleResultType BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Score
		{
			get
			{
				return score_;
			}
			set
			{
				score_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CBattleResultScore()
		{
		}

		[DebuggerNonUserCode]
		public CBattleResultScore(CBattleResultScore other)
			: this()
		{
			battleResult_ = other.battleResult_;
			score_ = other.score_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBattleResultScore Clone()
		{
			return new CBattleResultScore(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CBattleResultScore)(this)).Equals((CBattleResultScore)(other as CBattleResultScore));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBattleResultScore other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((CBattleResultScore)(this)).Score == ((CBattleResultScore)(other)).Score) ? 3 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 2 : 7);
					break;
				case 7:
					num = ((((CBattleResultScore)(this)).BattleResult == ((CBattleResultScore)(other)).BattleResult) ? 1 : 6);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 ^= ((CBattleResultScore)(this)).BattleResult.GetHashCode();
					goto IL_0073;
				case 0:
					if (((CBattleResultScore)(this)).Score != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0029;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((CBattleResultScore)(this)).Score.GetHashCode();
					goto IL_0029;
				default:
					{
						num2 = 1;
						if (((CBattleResultScore)(this)).BattleResult != EBattleResultType.NotCare)
						{
							num = 4;
							continue;
						}
						goto IL_0073;
					}
					IL_0073:
					num = 0;
					continue;
					IL_0029:
					num = 2;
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
						goto __obf_state_888_default;
			__obf_state_888_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBattleResultScore)(this)).Score));
				goto IL_0070;
			__obf_state_888_0:
				if (((CBattleResultScore)(this)).Score != 0)
				{
					goto __obf_state_888_4;
				}
				goto IL_0070;
			__obf_state_888_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_888_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CBattleResultScore)(this)).BattleResult));
				goto IL_0078;
			__obf_state_888_1:
				if (_unknownFields != null)
				{
					goto __obf_state_888_2;
				}
				return;
			__obf_state_888_default:
				{
					if (((CBattleResultScore)(this)).BattleResult != EBattleResultType.NotCare)
					{
						goto __obf_state_888_5;
					}
					goto IL_0078;
				}
			IL_0070:
				goto __obf_state_888_1;
			IL_0078:
				goto __obf_state_888_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CBattleResultScore)(this)).Score));
					goto IL_00a9;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CBattleResultScore)(this)).BattleResult))));
					goto IL_00fb;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((CBattleResultScore)(this)).BattleResult != EBattleResultType.NotCare)
					{
						num = 5;
						continue;
					}
					goto IL_00fb;
				case 2:
					{
						if (((CBattleResultScore)(this)).Score != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00a9;
					}
					IL_00a9:
					num = 0;
					continue;
					IL_00fb:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBattleResultScore other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_889_default;
			__obf_state_889_default:
				if (((CBattleResultScore)(other)).BattleResult != EBattleResultType.NotCare)
				{
					goto __obf_state_889_0;
				}
				goto IL_002f;
			__obf_state_889_0:
				((CBattleResultScore)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)((int)((CBattleResultScore)(other)).BattleResult);
				goto IL_002f;
			__obf_state_889_3:
				((CBattleResultScore)(this)).Score = (((CBattleResultScore)(other)).Score);
				goto IL_006e;
			__obf_state_889_2:
				if (((CBattleResultScore)(other)).Score != 0)
				{
					goto __obf_state_889_3;
				}
				goto IL_006e;
			__obf_state_889_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_889_2;
			IL_006e:
				goto __obf_state_889_1;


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
					case 4:
						((CBattleResultScore)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 1 : 5);
						continue;
					case 5:
						((CBattleResultScore)(this)).Score = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
