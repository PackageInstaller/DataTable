namespace Cfg.Glorymemory
{
	public sealed class CChampionColorProbability : IMessage<CChampionColorProbability>, IMessage, IEquatable<CChampionColorProbability>, IDeepCloneable<CChampionColorProbability>, IBufferMessage
	{
		private static readonly MessageParser<CChampionColorProbability> _parser = new MessageParser<CChampionColorProbability>(() => new CChampionColorProbability());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ChampionColorRuleListFieldNumber = 2;

		private static readonly FieldCodec<ChampionColorRuleItem> _repeated_championColorRuleList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ChampionColorRuleItem>)(ChampionColorRuleItem.Parser));

		private readonly RepeatedField<ChampionColorRuleItem> championColorRuleList_ = new RepeatedField<ChampionColorRuleItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CChampionColorProbability> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CChampionColorProbability.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ChampionColorRuleItem> ChampionColorRuleList => championColorRuleList_;

		[DebuggerNonUserCode]
		public CChampionColorProbability()
		{
		}

		[DebuggerNonUserCode]
		public CChampionColorProbability(CChampionColorProbability other)
			: this()
		{
			scriptID_ = other.scriptID_;
			championColorRuleList_ = ((RepeatedField<ChampionColorRuleItem>)(other.championColorRuleList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChampionColorProbability Clone()
		{
			return new CChampionColorProbability(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CChampionColorProbability)(this)).Equals((CChampionColorProbability)(other as CChampionColorProbability));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChampionColorProbability other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 2 : 7);
					break;
				case 7:
					num = ((((CChampionColorProbability)(this)).ScriptID != ((CChampionColorProbability)(other)).ScriptID) ? 5 : 6);
					break;
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (((RepeatedField<ChampionColorRuleItem>)(championColorRuleList_)).Equals((RepeatedField<ChampionColorRuleItem>)(other.championColorRuleList_)) ? 3 : 4);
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
					num2 ^= championColorRuleList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((CChampionColorProbability)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 0:
					{
						num2 ^= ((CChampionColorProbability)(this)).ScriptID.GetHashCode();
						goto IL_003e;
					}
					IL_003e:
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
						goto __obf_state_871_default;
			__obf_state_871_default:
				if (((CChampionColorProbability)(this)).ScriptID != 0)
				{
					goto __obf_state_871_0;
				}
				goto IL_005d;
			__obf_state_871_1:
				((RepeatedField<ChampionColorRuleItem>)(championColorRuleList_)).WriteTo(ref output, (FieldCodec<ChampionColorRuleItem>)(_repeated_championColorRuleList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_871_2;
				}
				return;
			__obf_state_871_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_871_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CChampionColorProbability)(this)).ScriptID));
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_871_1;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CChampionColorProbability)(this)).ScriptID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CChampionColorProbability)(this)).ScriptID))));
					goto IL_0081;
				case 0:
					num2 += ((RepeatedField<ChampionColorRuleItem>)(championColorRuleList_)).CalculateSize((FieldCodec<ChampionColorRuleItem>)(_repeated_championColorRuleList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0081:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChampionColorProbability other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_872_default;
			__obf_state_872_default:
				if (((CChampionColorProbability)(other)).ScriptID != 0)
				{
					goto __obf_state_872_0;
				}
				goto IL_0040;
			__obf_state_872_0:
				((CChampionColorProbability)(this)).ScriptID = (((CChampionColorProbability)(other)).ScriptID);
				goto IL_0040;
			__obf_state_872_1:
				{
					((RepeatedField<ChampionColorRuleItem>)(championColorRuleList_)).Add((IEnumerable<ChampionColorRuleItem>)(other.championColorRuleList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0040:
				goto __obf_state_872_1;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)18) ? 3 : 5);
						continue;
					case 5:
						((RepeatedField<ChampionColorRuleItem>)(championColorRuleList_)).AddEntriesFrom(ref input, (FieldCodec<ChampionColorRuleItem>)(_repeated_championColorRuleList_codec));
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((CChampionColorProbability)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
