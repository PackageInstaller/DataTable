namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardInfoReq : IMessage<ZoneMemoryCardInfoReq>, IMessage, IEquatable<ZoneMemoryCardInfoReq>, IDeepCloneable<ZoneMemoryCardInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardInfoReq> _parser = new MessageParser<ZoneMemoryCardInfoReq>(() => new ZoneMemoryCardInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int CardIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_cardIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> cardIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardInfoReq.Descriptor;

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
		public RepeatedField<int> CardIdList => cardIdList_;

		[DebuggerNonUserCode]
		public ZoneMemoryCardInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardInfoReq(ZoneMemoryCardInfoReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			cardIdList_ = ((RepeatedField<int>)(other.cardIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardInfoReq Clone()
		{
			return new ZoneMemoryCardInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardInfoReq)(this)).Equals((ZoneMemoryCardInfoReq)(other as ZoneMemoryCardInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardInfoReq other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 5 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<int>)(cardIdList_)).Equals((RepeatedField<int>)(other.cardIdList_))) ? 3 : 6);
					break;
				case 5:
					num = ((((ZoneMemoryCardInfoReq)(this)).ScriptId != ((ZoneMemoryCardInfoReq)(other)).ScriptId) ? 4 : 2);
					break;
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
				default:
					num2 = 1;
					if (((ZoneMemoryCardInfoReq)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= cardIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardInfoReq)(this)).ScriptId.GetHashCode()));
						goto IL_001e;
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
						goto __obf_state_977_default;
			__obf_state_977_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_977_default:
				if (((ZoneMemoryCardInfoReq)(this)).ScriptId != 0)
				{
					goto __obf_state_977_2;
				}
				goto IL_0034;
			__obf_state_977_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardInfoReq)(this)).ScriptId));
				goto IL_0034;
			__obf_state_977_1:
				{
					((RepeatedField<int>)(cardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_cardIdList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_977_3;
					}
					return;
				}
			IL_0034:
				goto __obf_state_977_1;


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
				default:
					num2 = 0;
					if (((ZoneMemoryCardInfoReq)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardInfoReq)(this)).ScriptId))))));
					goto IL_001e;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(cardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_cardIdList_codec))));
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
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
		public void MergeFrom(ZoneMemoryCardInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_978_default;
			__obf_state_978_1:
				((ZoneMemoryCardInfoReq)(this)).ScriptId = (((ZoneMemoryCardInfoReq)(other)).ScriptId);
				goto IL_003c;
			__obf_state_978_default:
				if (((ZoneMemoryCardInfoReq)(other)).ScriptId != 0)
				{
					goto __obf_state_978_1;
				}
				goto IL_003c;
			__obf_state_978_2:
				{
					((RepeatedField<int>)(cardIdList_)).Add((IEnumerable<int>)(other.cardIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_978_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							num = 3;
							continue;
						}
						goto IL_006f;
					case 4:
						((RepeatedField<int>)(cardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_cardIdList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 6 : 5);
						continue;
					case 3:
						if (num2 != (uint)90)
						{
							num = 2;
							continue;
						}
						goto IL_006f;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 6:
						{
							((ZoneMemoryCardInfoReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_006f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
