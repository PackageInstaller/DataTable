namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardInfoReq : IMessage<ZoneAssistCardInfoReq>, IMessage, IEquatable<ZoneAssistCardInfoReq>, IDeepCloneable<ZoneAssistCardInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardInfoReq> _parser = new MessageParser<ZoneAssistCardInfoReq>(() => new ZoneAssistCardInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int SourceFieldNumber = 1;

		private int source_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int Source
		{
			get
			{
				return source_;
			}
			set
			{
				source_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfoReq(ZoneAssistCardInfoReq other)
			: this()
		{
			source_ = other.source_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfoReq Clone()
		{
			return new ZoneAssistCardInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardInfoReq)(this)).Equals((ZoneAssistCardInfoReq)(other as ZoneAssistCardInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardInfoReq other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneAssistCardInfoReq)(this)).Source == ((ZoneAssistCardInfoReq)(other)).Source) ? 1 : 3);
					break;
				case 0:
					num = ((other == this) ? 2 : 5);
					break;
				case 2:
					return (byte)(1) != 0;
				case 1:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneAssistCardInfoReq)(this)).Source != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardInfoReq)(this)).Source.GetHashCode()));
					goto IL_0026;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0026:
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
			int num = 0;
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
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardInfoReq)(this)).Source));
					break;
				default:
					if (((ZoneAssistCardInfoReq)(this)).Source != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 2;
			}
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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardInfoReq)(this)).Source));
					goto IL_0099;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneAssistCardInfoReq)(this)).Source != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0099;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0099:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_458_default;
			__obf_state_458_2:
				((ZoneAssistCardInfoReq)(this)).Source = (((ZoneAssistCardInfoReq)(other)).Source);
				goto IL_001c;
			__obf_state_458_default:
				if (((ZoneAssistCardInfoReq)(other)).Source != 0)
				{
					goto __obf_state_458_2;
				}
				goto IL_001c;
			__obf_state_458_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_458_1;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 2:
						((ZoneAssistCardInfoReq)(this)).Source = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
