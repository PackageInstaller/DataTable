namespace Vcm.Protocol
{
	public sealed class PlayerCultivateScriptResultTypeInfoMsg : IMessage<PlayerCultivateScriptResultTypeInfoMsg>, IMessage, IEquatable<PlayerCultivateScriptResultTypeInfoMsg>, IDeepCloneable<PlayerCultivateScriptResultTypeInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateScriptResultTypeInfoMsg> _parser = new MessageParser<PlayerCultivateScriptResultTypeInfoMsg>(() => new PlayerCultivateScriptResultTypeInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ResultTypeFieldNumber = 1;

		private int resultType_;

		public const int CountFieldNumber = 2;

		private int count_;

		public const int IpIdFieldNumber = 3;

		private int ipId_;

		public const int ScriptResultIdFieldNumber = 4;

		private int scriptResultId_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateScriptResultTypeInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[73];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateScriptResultTypeInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ResultType
		{
			get
			{
				return resultType_;
			}
			set
			{
				resultType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptResultId
		{
			get
			{
				return scriptResultId_;
			}
			set
			{
				scriptResultId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptResultTypeInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptResultTypeInfoMsg(PlayerCultivateScriptResultTypeInfoMsg other)
			: this()
		{
			resultType_ = other.resultType_;
			count_ = other.count_;
			ipId_ = other.ipId_;
			scriptResultId_ = other.scriptResultId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptResultTypeInfoMsg Clone()
		{
			return new PlayerCultivateScriptResultTypeInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateScriptResultTypeInfoMsg)(this)).Equals((PlayerCultivateScriptResultTypeInfoMsg)(other as PlayerCultivateScriptResultTypeInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateScriptResultTypeInfoMsg other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId == ((PlayerCultivateScriptResultTypeInfoMsg)(other)).ScriptResultId) ? 6 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count == ((PlayerCultivateScriptResultTypeInfoMsg)(other)).Count) ? 11 : 10);
					break;
				case 3:
					num = ((other != this) ? 0 : 4);
					break;
				case 0:
					num = ((((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType != ((PlayerCultivateScriptResultTypeInfoMsg)(other)).ResultType) ? 1 : 9);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId != ((PlayerCultivateScriptResultTypeInfoMsg)(other)).IpId) ? 2 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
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
				case 5:
					if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0152;
				case 4:
					num2 ^= ((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId.GetHashCode();
					goto IL_00b6;
				case 3:
					if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b6;
				case 8:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType.GetHashCode()));
					goto IL_006e;
				case 6:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId.GetHashCode();
					goto IL_0168;
				case 2:
					if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0168;
				default:
					num2 = 1;
					if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_006e;
				case 9:
					{
						num2 ^= ((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count.GetHashCode();
						goto IL_0152;
					}
					IL_00b6:
					num = 2;
					continue;
					IL_0168:
					num = 6;
					continue;
					IL_006e:
					num = 5;
					continue;
					IL_0152:
					num = 3;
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
						goto __obf_state_158_default;
			__obf_state_158_5:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count != 0)
				{
					goto __obf_state_158_2;
				}
				goto IL_0103;
			__obf_state_158_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_158_6:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_158_9;
				}
				goto IL_005b;
			__obf_state_158_default:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType != 0)
				{
					goto __obf_state_158_1;
				}
				goto IL_0053;
			__obf_state_158_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType));
				goto IL_0053;
			__obf_state_158_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId));
				goto IL_005b;
			__obf_state_158_4:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId != 0)
				{
					goto __obf_state_158_7;
				}
				goto IL_018d;
			__obf_state_158_8:
				if (_unknownFields != null)
				{
					goto __obf_state_158_3;
				}
				return;
			__obf_state_158_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count));
				goto IL_0103;
			__obf_state_158_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId));
					goto IL_018d;
				}
			IL_005b:
				goto __obf_state_158_4;
			IL_018d:
				goto __obf_state_158_8;
			IL_0053:
				goto __obf_state_158_5;
			IL_0103:
				goto __obf_state_158_6;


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
				case 5:
					if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_012a;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId))))));
					goto IL_00e6;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType))));
					goto IL_01c9;
				case 8:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01c9;
				case 6:
					if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e6;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count))));
					goto IL_0041;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId))));
					goto IL_012a;
				case 3:
					{
						if (((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0041;
					}
					IL_0041:
					num = 5;
					continue;
					IL_00e6:
					num = 8;
					continue;
					IL_012a:
					num = 6;
					continue;
					IL_01c9:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateScriptResultTypeInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_159_default;
			__obf_state_159_7:
				((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count = (((PlayerCultivateScriptResultTypeInfoMsg)(other)).Count);
				goto IL_003b;
			__obf_state_159_3:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(other)).Count != 0)
				{
					goto __obf_state_159_7;
				}
				goto IL_003b;
			__obf_state_159_4:
				((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId = (((PlayerCultivateScriptResultTypeInfoMsg)(other)).IpId);
				goto IL_0053;
			__obf_state_159_default:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(other)).ResultType != 0)
				{
					goto __obf_state_159_0;
				}
				goto IL_00f6;
			__obf_state_159_1:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_159_4;
				}
				goto IL_0053;
			__obf_state_159_6:
				if (((PlayerCultivateScriptResultTypeInfoMsg)(other)).ScriptResultId != 0)
				{
					goto __obf_state_159_5;
				}
				goto IL_0090;
			__obf_state_159_0:
				((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType = (((PlayerCultivateScriptResultTypeInfoMsg)(other)).ResultType);
				goto IL_00f6;
			__obf_state_159_5:
				((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId = (((PlayerCultivateScriptResultTypeInfoMsg)(other)).ScriptResultId);
				goto IL_0090;
			__obf_state_159_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_159_8;
			IL_003b:
				goto __obf_state_159_1;
			IL_00f6:
				goto __obf_state_159_3;
			IL_0053:
				goto __obf_state_159_6;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 2:
						((PlayerCultivateScriptResultTypeInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_00b5;
						}
						num = 4;
						continue;
					case 7:
						((PlayerCultivateScriptResultTypeInfoMsg)(this)).ScriptResultId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)8) ? 9 : 1);
						continue;
					case 9:
						((PlayerCultivateScriptResultTypeInfoMsg)(this)).ResultType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 3);
						continue;
					case 4:
						((PlayerCultivateScriptResultTypeInfoMsg)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 3:
						if (num2 != (uint)32)
						{
							goto IL_00b5;
						}
						num = 7;
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 <= (uint)16) ? 5 : 0);
							continue;
						}
						IL_00b5:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
