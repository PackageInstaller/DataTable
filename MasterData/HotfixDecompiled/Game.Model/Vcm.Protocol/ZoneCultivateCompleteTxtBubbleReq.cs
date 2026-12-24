namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCompleteTxtBubbleReq : IMessage<ZoneCultivateCompleteTxtBubbleReq>, IMessage, IEquatable<ZoneCultivateCompleteTxtBubbleReq>, IDeepCloneable<ZoneCultivateCompleteTxtBubbleReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCompleteTxtBubbleReq> _parser = new MessageParser<ZoneCultivateCompleteTxtBubbleReq>(() => new ZoneCultivateCompleteTxtBubbleReq());

		private UnknownFieldSet _unknownFields;

		public const int TxtBubbleIdFieldNumber = 1;

		private int txtBubbleId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCompleteTxtBubbleReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[111];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCompleteTxtBubbleReq.Descriptor;

		[DebuggerNonUserCode]
		public int TxtBubbleId
		{
			get
			{
				return txtBubbleId_;
			}
			set
			{
				txtBubbleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompleteTxtBubbleReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompleteTxtBubbleReq(ZoneCultivateCompleteTxtBubbleReq other)
			: this()
		{
			txtBubbleId_ = other.txtBubbleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompleteTxtBubbleReq Clone()
		{
			return new ZoneCultivateCompleteTxtBubbleReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCompleteTxtBubbleReq)(this)).Equals((ZoneCultivateCompleteTxtBubbleReq)(other as ZoneCultivateCompleteTxtBubbleReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCompleteTxtBubbleReq other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId != ((ZoneCultivateCompleteTxtBubbleReq)(other)).TxtBubbleId) ? 0 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 1 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId.GetHashCode()));
					goto IL_0059;
				default:
					num2 = 1;
					if (((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0059:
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
						goto __obf_state_776_default;
			__obf_state_776_default:
				if (((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId != 0)
				{
					goto __obf_state_776_0;
				}
				goto IL_0035;
			__obf_state_776_2:
				if (_unknownFields != null)
				{
					goto __obf_state_776_1;
				}
				return;
			__obf_state_776_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId));
				goto IL_0035;
			__obf_state_776_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0035:
				goto __obf_state_776_2;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0045;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId));
						goto IL_0045;
					}
					IL_0045:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCompleteTxtBubbleReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_777_default;
			__obf_state_777_default:
				if (((ZoneCultivateCompleteTxtBubbleReq)(other)).TxtBubbleId != 0)
				{
					goto __obf_state_777_1;
				}
				goto IL_0059;
			__obf_state_777_1:
				((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId = (((ZoneCultivateCompleteTxtBubbleReq)(other)).TxtBubbleId);
				goto IL_0059;
			__obf_state_777_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_777_2;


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
						((ZoneCultivateCompleteTxtBubbleReq)(this)).TxtBubbleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
