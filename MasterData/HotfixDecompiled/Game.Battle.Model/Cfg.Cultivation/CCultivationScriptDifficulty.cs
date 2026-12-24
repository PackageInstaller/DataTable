namespace Cfg.Cultivation
{
	public sealed class CCultivationScriptDifficulty : IMessage<CCultivationScriptDifficulty>, IMessage, IEquatable<CCultivationScriptDifficulty>, IDeepCloneable<CCultivationScriptDifficulty>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationScriptDifficulty> _parser = new MessageParser<CCultivationScriptDifficulty>(() => new CCultivationScriptDifficulty());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ScriptDifficultyItemListFieldNumber = 2;

		private static readonly FieldCodec<ScriptDifficultyItem> _repeated_scriptDifficultyItemList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Cultivation.ScriptDifficultyItem>)(Cfg.Cultivation.ScriptDifficultyItem.Parser));

		private readonly RepeatedField<ScriptDifficultyItem> scriptDifficultyItemList_ = new RepeatedField<ScriptDifficultyItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationScriptDifficulty> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((589979090), (-589979049))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationScriptDifficulty.Descriptor;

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
		public RepeatedField<ScriptDifficultyItem> ScriptDifficultyItemList => scriptDifficultyItemList_;

		[DebuggerNonUserCode]
		public CCultivationScriptDifficulty()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationScriptDifficulty(CCultivationScriptDifficulty other)
			: this()
		{
			scriptID_ = other.scriptID_;
			scriptDifficultyItemList_ = ((RepeatedField<Cfg.Cultivation.ScriptDifficultyItem>)(other.scriptDifficultyItemList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationScriptDifficulty Clone()
		{
			return new CCultivationScriptDifficulty(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).Equals((Cfg.Cultivation.CCultivationScriptDifficulty)(other as CCultivationScriptDifficulty));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationScriptDifficulty other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID != ((Cfg.Cultivation.CCultivationScriptDifficulty)(other)).ScriptID) ? 5 : 7);
					break;
				case 7:
					num = (((RepeatedField<Cfg.Cultivation.ScriptDifficultyItem>)(scriptDifficultyItemList_)).Equals((RepeatedField<Cfg.Cultivation.ScriptDifficultyItem>)(other.scriptDifficultyItemList_)) ? 4 : 6);
					break;
				case 3:
					num = ((other != this) ? 2 : 1);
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
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007a;
				case 0:
					num2 ^= scriptDifficultyItemList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID.GetHashCode();
						goto IL_007a;
					}
					IL_007a:
					num = 0;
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
						goto __obf_state_983_default;
			__obf_state_983_default:
				if (((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID != 0)
				{
					goto __obf_state_983_1;
				}
				goto IL_001e;
			__obf_state_983_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID));
				goto IL_001e;
			__obf_state_983_2:
				((RepeatedField<Cfg.Cultivation.ScriptDifficultyItem>)(scriptDifficultyItemList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.ScriptDifficultyItem>)(_repeated_scriptDifficultyItemList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_983_3;
				}
				return;
			__obf_state_983_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_983_2;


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
				case 2:
					num2 += ((RepeatedField<Cfg.Cultivation.ScriptDifficultyItem>)(scriptDifficultyItemList_)).CalculateSize((FieldCodec<Cfg.Cultivation.ScriptDifficultyItem>)(_repeated_scriptDifficultyItemList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00cd;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID))));
						goto IL_00cd;
					}
					IL_00cd:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationScriptDifficulty other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_984_default;
			__obf_state_984_default:
				if (((Cfg.Cultivation.CCultivationScriptDifficulty)(other)).ScriptID != 0)
				{
					goto __obf_state_984_0;
				}
				goto IL_0024;
			__obf_state_984_0:
				((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID = (((Cfg.Cultivation.CCultivationScriptDifficulty)(other)).ScriptID);
				goto IL_0024;
			__obf_state_984_1:
				{
					((RepeatedField<Cfg.Cultivation.ScriptDifficultyItem>)(scriptDifficultyItemList_)).Add((IEnumerable<Cfg.Cultivation.ScriptDifficultyItem>)(other.scriptDifficultyItemList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_984_1;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					case 4:
						((RepeatedField<Cfg.Cultivation.ScriptDifficultyItem>)(scriptDifficultyItemList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.ScriptDifficultyItem>)(_repeated_scriptDifficultyItemList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)18) ? 4 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
