namespace Vcm.Protocol
{
	public sealed class ZoneCultivateUnlockScriptReq : IMessage<ZoneCultivateUnlockScriptReq>, IMessage, IEquatable<ZoneCultivateUnlockScriptReq>, IDeepCloneable<ZoneCultivateUnlockScriptReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateUnlockScriptReq> _parser = new MessageParser<ZoneCultivateUnlockScriptReq>(() => new ZoneCultivateUnlockScriptReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateUnlockScriptReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[151];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateUnlockScriptReq.Descriptor;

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
		public ZoneCultivateUnlockScriptReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUnlockScriptReq(ZoneCultivateUnlockScriptReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUnlockScriptReq Clone()
		{
			return new ZoneCultivateUnlockScriptReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateUnlockScriptReq)(this)).Equals((ZoneCultivateUnlockScriptReq)(other as ZoneCultivateUnlockScriptReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateUnlockScriptReq other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneCultivateUnlockScriptReq)(this)).ScriptId == ((ZoneCultivateUnlockScriptReq)(other)).ScriptId) ? 0 : 1);
					break;
				case 5:
					num = ((other != this) ? 2 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				case 0:
					num2 ^= ((ZoneCultivateUnlockScriptReq)(this)).ScriptId.GetHashCode();
					goto IL_002e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateUnlockScriptReq)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_002e:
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
						goto __obf_state_833_default;
			__obf_state_833_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateUnlockScriptReq)(this)).ScriptId));
				goto IL_001e;
			__obf_state_833_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_833_default:
				if (((ZoneCultivateUnlockScriptReq)(this)).ScriptId != 0)
				{
					goto __obf_state_833_0;
				}
				goto IL_001e;
			__obf_state_833_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_833_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_833_3;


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
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateUnlockScriptReq)(this)).ScriptId))))));
					goto IL_001e;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((ZoneCultivateUnlockScriptReq)(this)).ScriptId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateUnlockScriptReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_834_default;
			__obf_state_834_default:
				if (((ZoneCultivateUnlockScriptReq)(other)).ScriptId != 0)
				{
					goto __obf_state_834_2;
				}
				goto IL_002b;
			__obf_state_834_2:
				((ZoneCultivateUnlockScriptReq)(this)).ScriptId = (((ZoneCultivateUnlockScriptReq)(other)).ScriptId);
				goto IL_002b;
			__obf_state_834_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_834_1;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					case 1:
						((ZoneCultivateUnlockScriptReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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
