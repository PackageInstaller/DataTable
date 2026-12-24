namespace Vcm.Protocol
{
	public sealed class ZoneArenaSelectCellBoxReq : IMessage<ZoneArenaSelectCellBoxReq>, IMessage, IEquatable<ZoneArenaSelectCellBoxReq>, IDeepCloneable<ZoneArenaSelectCellBoxReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaSelectCellBoxReq> _parser = new MessageParser<ZoneArenaSelectCellBoxReq>(() => new ZoneArenaSelectCellBoxReq());

		private UnknownFieldSet _unknownFields;

		public const int IdxFieldNumber = 1;

		private int idx_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaSelectCellBoxReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2145438344), (2145438343))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaSelectCellBoxReq.Descriptor;

		[DebuggerNonUserCode]
		public int Idx
		{
			get
			{
				return idx_;
			}
			set
			{
				idx_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectCellBoxReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectCellBoxReq(ZoneArenaSelectCellBoxReq other)
			: this()
		{
			idx_ = other.idx_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectCellBoxReq Clone()
		{
			return new ZoneArenaSelectCellBoxReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaSelectCellBoxReq)(this)).Equals((ZoneArenaSelectCellBoxReq)(other as ZoneArenaSelectCellBoxReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaSelectCellBoxReq other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 1 : 3);
					break;
				case 3:
					num = ((((ZoneArenaSelectCellBoxReq)(this)).Idx != ((ZoneArenaSelectCellBoxReq)(other)).Idx) ? 4 : 0);
					break;
				case 0:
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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((ZoneArenaSelectCellBoxReq)(this)).Idx != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0049;
				case 2:
					{
						num2 ^= ((ZoneArenaSelectCellBoxReq)(this)).Idx.GetHashCode();
						goto IL_0049;
					}
					IL_0049:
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
						goto __obf_state_427_default;
			__obf_state_427_default:
				if (((ZoneArenaSelectCellBoxReq)(this)).Idx != 0)
				{
					goto __obf_state_427_0;
				}
				goto IL_0037;
			__obf_state_427_2:
				if (_unknownFields != null)
				{
					goto __obf_state_427_1;
				}
				return;
			__obf_state_427_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_427_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaSelectCellBoxReq)(this)).Idx));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_427_2;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneArenaSelectCellBoxReq)(this)).Idx));
					goto IL_002b;
				default:
					num2 = 0;
					if (((ZoneArenaSelectCellBoxReq)(this)).Idx != 0)
					{
						num = 0;
						continue;
					}
					goto IL_002b;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_002b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaSelectCellBoxReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_428_default;
			__obf_state_428_default:
				if (((ZoneArenaSelectCellBoxReq)(other)).Idx != 0)
				{
					goto __obf_state_428_2;
				}
				goto IL_0059;
			__obf_state_428_2:
				((ZoneArenaSelectCellBoxReq)(this)).Idx = (((ZoneArenaSelectCellBoxReq)(other)).Idx);
				goto IL_0059;
			__obf_state_428_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_428_0;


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
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						((ZoneArenaSelectCellBoxReq)(this)).Idx = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
