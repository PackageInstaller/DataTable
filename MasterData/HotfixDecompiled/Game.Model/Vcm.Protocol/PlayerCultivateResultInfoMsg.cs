namespace Vcm.Protocol
{
	public sealed class PlayerCultivateResultInfoMsg : IMessage<PlayerCultivateResultInfoMsg>, IMessage, IEquatable<PlayerCultivateResultInfoMsg>, IDeepCloneable<PlayerCultivateResultInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateResultInfoMsg> _parser = new MessageParser<PlayerCultivateResultInfoMsg>(() => new PlayerCultivateResultInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptResultListFieldNumber = 1;

		private static readonly FieldCodec<PlayerCultivateScriptResultInfoMsg> _repeated_scriptResultList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<PlayerCultivateScriptResultInfoMsg>)(PlayerCultivateScriptResultInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateScriptResultInfoMsg> scriptResultList_ = new RepeatedField<PlayerCultivateScriptResultInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateResultInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[75];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateResultInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateScriptResultInfoMsg> ScriptResultList => scriptResultList_;

		[DebuggerNonUserCode]
		public PlayerCultivateResultInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateResultInfoMsg(PlayerCultivateResultInfoMsg other)
			: this()
		{
			scriptResultList_ = ((RepeatedField<PlayerCultivateScriptResultInfoMsg>)(other.scriptResultList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateResultInfoMsg Clone()
		{
			return new PlayerCultivateResultInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateResultInfoMsg)(this)).Equals((PlayerCultivateResultInfoMsg)(other as PlayerCultivateResultInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateResultInfoMsg other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<PlayerCultivateScriptResultInfoMsg>)(scriptResultList_)).Equals((RepeatedField<PlayerCultivateScriptResultInfoMsg>)(other.scriptResultList_))) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 0:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (scriptResultList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<PlayerCultivateScriptResultInfoMsg>)(scriptResultList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateScriptResultInfoMsg>)(_repeated_scriptResultList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<PlayerCultivateScriptResultInfoMsg>)(scriptResultList_)).CalculateSize((FieldCodec<PlayerCultivateScriptResultInfoMsg>)(_repeated_scriptResultList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateResultInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<PlayerCultivateScriptResultInfoMsg>)(scriptResultList_)).Add((IEnumerable<PlayerCultivateScriptResultInfoMsg>)(other.scriptResultList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((RepeatedField<PlayerCultivateScriptResultInfoMsg>)(scriptResultList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateScriptResultInfoMsg>)(_repeated_scriptResultList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
