namespace Cfg.Glorymemory
{
	public sealed class CBattleStatusProbability : IMessage<CBattleStatusProbability>, IMessage, IEquatable<CBattleStatusProbability>, IDeepCloneable<CBattleStatusProbability>, IBufferMessage
	{
		private static readonly MessageParser<CBattleStatusProbability> _parser = new MessageParser<CBattleStatusProbability>(() => new CBattleStatusProbability());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int BattleStatusRuleListFieldNumber = 2;

		private static readonly FieldCodec<BattleStatusRuleItem> _repeated_battleStatusRuleList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<BattleStatusRuleItem>)(BattleStatusRuleItem.Parser));

		private readonly RepeatedField<BattleStatusRuleItem> battleStatusRuleList_ = new RepeatedField<BattleStatusRuleItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CBattleStatusProbability> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CBattleStatusProbability.Descriptor;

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
		public RepeatedField<BattleStatusRuleItem> BattleStatusRuleList => battleStatusRuleList_;

		[DebuggerNonUserCode]
		public CBattleStatusProbability()
		{
		}

		[DebuggerNonUserCode]
		public CBattleStatusProbability(CBattleStatusProbability other)
			: this()
		{
			scriptID_ = other.scriptID_;
			battleStatusRuleList_ = ((RepeatedField<BattleStatusRuleItem>)(other.battleStatusRuleList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBattleStatusProbability Clone()
		{
			return new CBattleStatusProbability(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CBattleStatusProbability)(this)).Equals((CBattleStatusProbability)(other as CBattleStatusProbability));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBattleStatusProbability other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
				case 0:
					num = ((!((RepeatedField<BattleStatusRuleItem>)(battleStatusRuleList_)).Equals((RepeatedField<BattleStatusRuleItem>)(other.battleStatusRuleList_))) ? 6 : 4);
					break;
				case 1:
					num = ((((CBattleStatusProbability)(this)).ScriptID != ((CBattleStatusProbability)(other)).ScriptID) ? 7 : 0);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				default:
					num2 = 1;
					if (((CBattleStatusProbability)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CBattleStatusProbability)(this)).ScriptID.GetHashCode()));
					goto IL_0051;
				case 1:
					num2 ^= battleStatusRuleList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0051:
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
						goto __obf_state_862_default;
			__obf_state_862_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBattleStatusProbability)(this)).ScriptID));
				goto IL_005d;
			__obf_state_862_default:
				if (((CBattleStatusProbability)(this)).ScriptID != 0)
				{
					goto __obf_state_862_0;
				}
				goto IL_005d;
			__obf_state_862_1:
				((RepeatedField<BattleStatusRuleItem>)(battleStatusRuleList_)).WriteTo(ref output, (FieldCodec<BattleStatusRuleItem>)(_repeated_battleStatusRuleList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_862_2;
				}
				return;
			__obf_state_862_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_005d:
				goto __obf_state_862_1;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((CBattleStatusProbability)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004f;
				case 2:
					num2 += ((RepeatedField<BattleStatusRuleItem>)(battleStatusRuleList_)).CalculateSize((FieldCodec<BattleStatusRuleItem>)(_repeated_battleStatusRuleList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((CBattleStatusProbability)(this)).ScriptID));
						goto IL_004f;
					}
					IL_004f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBattleStatusProbability other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_863_default;
			__obf_state_863_2:
				((CBattleStatusProbability)(this)).ScriptID = (((CBattleStatusProbability)(other)).ScriptID);
				goto IL_001c;
			__obf_state_863_default:
				if (((CBattleStatusProbability)(other)).ScriptID != 0)
				{
					goto __obf_state_863_2;
				}
				goto IL_001c;
			__obf_state_863_1:
				{
					((RepeatedField<BattleStatusRuleItem>)(battleStatusRuleList_)).Add((IEnumerable<BattleStatusRuleItem>)(other.battleStatusRuleList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_863_1;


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
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((CBattleStatusProbability)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						((RepeatedField<BattleStatusRuleItem>)(battleStatusRuleList_)).AddEntriesFrom(ref input, (FieldCodec<BattleStatusRuleItem>)(_repeated_battleStatusRuleList_codec));
						break;
					case 0:
						num = ((num2 == (uint)18) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
