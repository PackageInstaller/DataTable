namespace Cfg.Dungeonconf
{
	public sealed class CBattleSuggestion : IMessage<CBattleSuggestion>, IMessage, IEquatable<CBattleSuggestion>, IDeepCloneable<CBattleSuggestion>, IBufferMessage
	{
		private static readonly MessageParser<CBattleSuggestion> _parser = new MessageParser<CBattleSuggestion>(() => new CBattleSuggestion());

		private UnknownFieldSet _unknownFields;

		public const int BattleIDFieldNumber = 1;

		private int battleID_;

		public const int SuggestedScoreFieldNumber = 2;

		private string suggestedScore_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CBattleSuggestion> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CBattleSuggestion.Descriptor;

		[DebuggerNonUserCode]
		public int BattleID
		{
			get
			{
				return battleID_;
			}
			set
			{
				battleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string SuggestedScore
		{
			get
			{
				return suggestedScore_;
			}
			set
			{
				suggestedScore_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CBattleSuggestion()
		{
		}

		[DebuggerNonUserCode]
		public CBattleSuggestion(CBattleSuggestion other)
			: this()
		{
			battleID_ = other.battleID_;
			suggestedScore_ = other.suggestedScore_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBattleSuggestion Clone()
		{
			return new CBattleSuggestion(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CBattleSuggestion)(this)).Equals((CBattleSuggestion)(other as CBattleSuggestion));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBattleSuggestion other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((CBattleSuggestion)(this)).SuggestedScore != ((CBattleSuggestion)(other)).SuggestedScore) ? 4 : 3);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 6 : 0);
					break;
				case 6:
					num = ((((CBattleSuggestion)(this)).BattleID != ((CBattleSuggestion)(other)).BattleID) ? 1 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((CBattleSuggestion)(this)).BattleID.GetHashCode()));
					goto IL_00f4;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((CBattleSuggestion)(this)).SuggestedScore.GetHashCode();
					goto IL_009b;
				case 5:
					if (((CBattleSuggestion)(this)).SuggestedScore.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009b;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((CBattleSuggestion)(this)).BattleID != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00f4;
					}
					IL_009b:
					num = 2;
					continue;
					IL_00f4:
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
						goto __obf_state_890_default;
			__obf_state_890_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBattleSuggestion)(this)).BattleID));
				goto IL_0026;
			__obf_state_890_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CBattleSuggestion)(this)).SuggestedScore));
				goto IL_00e7;
			__obf_state_890_5:
				if (_unknownFields != null)
				{
					goto __obf_state_890_0;
				}
				return;
			__obf_state_890_default:
				if (((CBattleSuggestion)(this)).BattleID != 0)
				{
					goto __obf_state_890_1;
				}
				goto IL_0026;
			__obf_state_890_4:
				if (((CBattleSuggestion)(this)).SuggestedScore.Length != 0)
				{
					goto __obf_state_890_3;
				}
				goto IL_00e7;
			__obf_state_890_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00e7:
				goto __obf_state_890_5;
			IL_0026:
				goto __obf_state_890_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((CBattleSuggestion)(this)).SuggestedScore.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_009c;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CBattleSuggestion)(this)).BattleID))));
					goto IL_0109;
				default:
					num2 = 0;
					if (((CBattleSuggestion)(this)).BattleID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0109;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CBattleSuggestion)(this)).SuggestedScore));
						goto IL_009c;
					}
					IL_0109:
					num = 0;
					continue;
					IL_009c:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBattleSuggestion other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_891_default;
			__obf_state_891_default:
				if (((CBattleSuggestion)(other)).BattleID != 0)
				{
					goto __obf_state_891_3;
				}
				goto IL_004b;
			__obf_state_891_2:
				if (((CBattleSuggestion)(other)).SuggestedScore.Length != 0)
				{
					goto __obf_state_891_0;
				}
				goto IL_003b;
			__obf_state_891_0:
				((CBattleSuggestion)(this)).SuggestedScore = (string)(((CBattleSuggestion)(other)).SuggestedScore);
				goto IL_003b;
			__obf_state_891_3:
				((CBattleSuggestion)(this)).BattleID = (((CBattleSuggestion)(other)).BattleID);
				goto IL_004b;
			__obf_state_891_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004b:
				goto __obf_state_891_2;
			IL_003b:
				goto __obf_state_891_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						((CBattleSuggestion)(this)).SuggestedScore = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((CBattleSuggestion)(this)).BattleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)18) ? 1 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
