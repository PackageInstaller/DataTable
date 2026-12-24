namespace Cfg.Cultivation
{
	public sealed class CultivateStatusTypeScriptExclusive : IMessage<CultivateStatusTypeScriptExclusive>, IMessage, IEquatable<CultivateStatusTypeScriptExclusive>, IDeepCloneable<CultivateStatusTypeScriptExclusive>, IBufferMessage
	{
		private static readonly MessageParser<CultivateStatusTypeScriptExclusive> _parser = new MessageParser<CultivateStatusTypeScriptExclusive>(() => new CultivateStatusTypeScriptExclusive());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateStatusTypeScriptExclusive> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[52];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CultivateStatusTypeScriptExclusive.Descriptor;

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
		public CultivateStatusTypeScriptExclusive()
		{
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeScriptExclusive(CultivateStatusTypeScriptExclusive other)
			: this()
		{
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeScriptExclusive Clone()
		{
			return new CultivateStatusTypeScriptExclusive(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).Equals((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(other as CultivateStatusTypeScriptExclusive));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateStatusTypeScriptExclusive other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId == ((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(other)).ScriptId) ? 4 : 0);
					break;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008b;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId.GetHashCode()));
					goto IL_008b;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_008b:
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
						goto __obf_state_1003_default;
			__obf_state_1003_default:
				if (((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId != 0)
				{
					goto __obf_state_1003_0;
				}
				goto IL_002d;
			__obf_state_1003_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId));
				goto IL_002d;
			__obf_state_1003_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1003_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1003_1;
					}
					return;
				}
			IL_002d:
				goto __obf_state_1003_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId))));
					goto IL_005d;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_005d;
					}
					IL_005d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateStatusTypeScriptExclusive other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1004_default;
			__obf_state_1004_0:
				((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId = (((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(other)).ScriptId);
				goto IL_0058;
			__obf_state_1004_default:
				if (((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(other)).ScriptId != 0)
				{
					goto __obf_state_1004_0;
				}
				goto IL_0058;
			__obf_state_1004_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_1004_2;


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
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 1:
						((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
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
