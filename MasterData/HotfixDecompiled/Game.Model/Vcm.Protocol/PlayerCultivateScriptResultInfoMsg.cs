namespace Vcm.Protocol
{
	public sealed class PlayerCultivateScriptResultInfoMsg : IMessage<PlayerCultivateScriptResultInfoMsg>, IMessage, IEquatable<PlayerCultivateScriptResultInfoMsg>, IDeepCloneable<PlayerCultivateScriptResultInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateScriptResultInfoMsg> _parser = new MessageParser<PlayerCultivateScriptResultInfoMsg>(() => new PlayerCultivateScriptResultInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int ScriptTypeFieldNumber = 2;

		private int scriptType_;

		public const int ResultTypeInfoFieldNumber = 3;

		private static readonly FieldCodec<PlayerCultivateScriptResultTypeInfoMsg> _repeated_resultTypeInfo_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<PlayerCultivateScriptResultTypeInfoMsg>)(PlayerCultivateScriptResultTypeInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateScriptResultTypeInfoMsg> resultTypeInfo_ = new RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateScriptResultInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x21E7AF9D ^ 568831959];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateScriptResultInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptType
		{
			get
			{
				return scriptType_;
			}
			set
			{
				scriptType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateScriptResultTypeInfoMsg> ResultTypeInfo => resultTypeInfo_;

		[DebuggerNonUserCode]
		public PlayerCultivateScriptResultInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptResultInfoMsg(PlayerCultivateScriptResultInfoMsg other)
			: this()
		{
			scriptId_ = other.scriptId_;
			scriptType_ = other.scriptType_;
			resultTypeInfo_ = ((RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>)(other.resultTypeInfo_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptResultInfoMsg Clone()
		{
			return new PlayerCultivateScriptResultInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateScriptResultInfoMsg)(this)).Equals((PlayerCultivateScriptResultInfoMsg)(other as PlayerCultivateScriptResultInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateScriptResultInfoMsg other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>)(resultTypeInfo_)).Equals((RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>)(other.resultTypeInfo_))) ? 0 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType != ((PlayerCultivateScriptResultInfoMsg)(other)).ScriptType) ? 7 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 5 : 9);
					break;
				case 5:
					num = ((((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId != ((PlayerCultivateScriptResultInfoMsg)(other)).ScriptId) ? 8 : 3);
					break;
				case 2:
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
				case 0:
					num2 ^= resultTypeInfo_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0087;
				case 3:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId.GetHashCode()));
					goto IL_00de;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType.GetHashCode()));
					goto IL_0087;
				default:
					{
						num2 = 1;
						if (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00de;
					}
					IL_0087:
					num = 0;
					continue;
					IL_00de:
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
						goto __obf_state_160_default;
			__obf_state_160_default:
				if (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId != 0)
				{
					goto __obf_state_160_4;
				}
				goto IL_0050;
			__obf_state_160_1:
				if (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType != 0)
				{
					goto __obf_state_160_2;
				}
				goto IL_00f0;
			__obf_state_160_5:
				((RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>)(resultTypeInfo_)).WriteTo(ref output, (FieldCodec<PlayerCultivateScriptResultTypeInfoMsg>)(_repeated_resultTypeInfo_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_160_3;
				}
				return;
			__obf_state_160_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType));
				goto IL_00f0;
			__obf_state_160_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId));
				goto IL_0050;
			__obf_state_160_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0050:
				goto __obf_state_160_1;
			IL_00f0:
				goto __obf_state_160_5;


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
				case 0:
					if (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c0;
				default:
					num2 = 0;
					if (((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e0;
				case 3:
					num2 += ((RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>)(resultTypeInfo_)).CalculateSize((FieldCodec<PlayerCultivateScriptResultTypeInfoMsg>)(_repeated_resultTypeInfo_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType))));
					goto IL_00c0;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId));
						goto IL_00e0;
					}
					IL_00c0:
					num = 3;
					continue;
					IL_00e0:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateScriptResultInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_161_default;
			__obf_state_161_2:
				((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId = (((PlayerCultivateScriptResultInfoMsg)(other)).ScriptId);
				goto IL_0049;
			__obf_state_161_default:
				if (((PlayerCultivateScriptResultInfoMsg)(other)).ScriptId != 0)
				{
					goto __obf_state_161_2;
				}
				goto IL_0049;
			__obf_state_161_4:
				if (((PlayerCultivateScriptResultInfoMsg)(other)).ScriptType != 0)
				{
					goto __obf_state_161_1;
				}
				goto IL_0090;
			__obf_state_161_1:
				((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType = (((PlayerCultivateScriptResultInfoMsg)(other)).ScriptType);
				goto IL_0090;
			__obf_state_161_3:
				{
					((RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>)(resultTypeInfo_)).Add((IEnumerable<PlayerCultivateScriptResultTypeInfoMsg>)(other.resultTypeInfo_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_161_3;
			IL_0049:
				goto __obf_state_161_4;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						num = ((num2 == (uint)(26)) ? 6 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((PlayerCultivateScriptResultInfoMsg)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((RepeatedField<PlayerCultivateScriptResultTypeInfoMsg>)(resultTypeInfo_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateScriptResultTypeInfoMsg>)(_repeated_resultTypeInfo_codec));
						break;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 4:
						((PlayerCultivateScriptResultInfoMsg)(this)).ScriptType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
