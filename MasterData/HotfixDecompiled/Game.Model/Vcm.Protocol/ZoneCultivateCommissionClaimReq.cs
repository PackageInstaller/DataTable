namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionClaimReq : IMessage<ZoneCultivateCommissionClaimReq>, IMessage, IEquatable<ZoneCultivateCommissionClaimReq>, IDeepCloneable<ZoneCultivateCommissionClaimReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionClaimReq> _parser = new MessageParser<ZoneCultivateCommissionClaimReq>(() => new ZoneCultivateCommissionClaimReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionClaimReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[162];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionClaimReq.Descriptor;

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
		public ZoneCultivateCommissionClaimReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionClaimReq(ZoneCultivateCommissionClaimReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionClaimReq Clone()
		{
			return new ZoneCultivateCommissionClaimReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionClaimReq)(this)).Equals((ZoneCultivateCommissionClaimReq)(other as ZoneCultivateCommissionClaimReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionClaimReq other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateCommissionClaimReq)(this)).ScriptId == ((ZoneCultivateCommissionClaimReq)(other)).ScriptId) ? 2 : 3);
					break;
				case 4:
					num = ((other == this) ? 0 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
				case 0:
					num2 ^= ((ZoneCultivateCommissionClaimReq)(this)).ScriptId.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (((ZoneCultivateCommissionClaimReq)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_001e:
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
						goto __obf_state_852_default;
			__obf_state_852_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionClaimReq)(this)).ScriptId));
				goto IL_001e;
			__obf_state_852_default:
				if (((ZoneCultivateCommissionClaimReq)(this)).ScriptId != 0)
				{
					goto __obf_state_852_0;
				}
				goto IL_001e;
			__obf_state_852_2:
				if (_unknownFields != null)
				{
					goto __obf_state_852_1;
				}
				return;
			__obf_state_852_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_852_2;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateCommissionClaimReq)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0030;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionClaimReq)(this)).ScriptId));
						goto IL_0030;
					}
					IL_0030:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionClaimReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_853_default;
			__obf_state_853_default:
				if (((ZoneCultivateCommissionClaimReq)(other)).ScriptId != 0)
				{
					goto __obf_state_853_0;
				}
				goto IL_0059;
			__obf_state_853_0:
				((ZoneCultivateCommissionClaimReq)(this)).ScriptId = (((ZoneCultivateCommissionClaimReq)(other)).ScriptId);
				goto IL_0059;
			__obf_state_853_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_853_2;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((ZoneCultivateCommissionClaimReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
