namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionCancelReq : IMessage<ZoneCultivateCommissionCancelReq>, IMessage, IEquatable<ZoneCultivateCommissionCancelReq>, IDeepCloneable<ZoneCultivateCommissionCancelReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionCancelReq> _parser = new MessageParser<ZoneCultivateCommissionCancelReq>(() => new ZoneCultivateCommissionCancelReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionCancelReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[164];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionCancelReq.Descriptor;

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
		public ZoneCultivateCommissionCancelReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionCancelReq(ZoneCultivateCommissionCancelReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionCancelReq Clone()
		{
			return new ZoneCultivateCommissionCancelReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionCancelReq)(this)).Equals((ZoneCultivateCommissionCancelReq)(other as ZoneCultivateCommissionCancelReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionCancelReq other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 2:
					num = ((((ZoneCultivateCommissionCancelReq)(this)).ScriptId == ((ZoneCultivateCommissionCancelReq)(other)).ScriptId) ? 5 : 1);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((ZoneCultivateCommissionCancelReq)(this)).ScriptId.GetHashCode();
					goto IL_0068;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneCultivateCommissionCancelReq)(this)).ScriptId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0068;
					}
					IL_0068:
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
						goto __obf_state_856_default;
			__obf_state_856_3:
				if (_unknownFields != null)
				{
					goto __obf_state_856_1;
				}
				return;
			__obf_state_856_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionCancelReq)(this)).ScriptId));
				goto IL_0040;
			__obf_state_856_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_856_default:
				{
					if (((ZoneCultivateCommissionCancelReq)(this)).ScriptId != 0)
					{
						goto __obf_state_856_0;
					}
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_856_3;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateCommissionCancelReq)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionCancelReq)(this)).ScriptId))));
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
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
		public void MergeFrom(ZoneCultivateCommissionCancelReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_857_default;
			__obf_state_857_default:
				if (((ZoneCultivateCommissionCancelReq)(other)).ScriptId != 0)
				{
					goto __obf_state_857_2;
				}
				goto IL_0054;
			__obf_state_857_2:
				((ZoneCultivateCommissionCancelReq)(this)).ScriptId = (((ZoneCultivateCommissionCancelReq)(other)).ScriptId);
				goto IL_0054;
			__obf_state_857_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_857_1;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneCultivateCommissionCancelReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
