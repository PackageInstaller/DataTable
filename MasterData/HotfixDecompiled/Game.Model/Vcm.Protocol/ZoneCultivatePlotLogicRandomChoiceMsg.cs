namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotLogicRandomChoiceMsg : IMessage<ZoneCultivatePlotLogicRandomChoiceMsg>, IMessage, IEquatable<ZoneCultivatePlotLogicRandomChoiceMsg>, IDeepCloneable<ZoneCultivatePlotLogicRandomChoiceMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotLogicRandomChoiceMsg> _parser = new MessageParser<ZoneCultivatePlotLogicRandomChoiceMsg>(() => new ZoneCultivatePlotLogicRandomChoiceMsg());

		private UnknownFieldSet _unknownFields;

		public const int IsRandomFieldNumber = 1;

		private bool isRandom_;

		public const int RandomChoiceIdListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_randomChoiceIdList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> randomChoiceIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotLogicRandomChoiceMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[106];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotLogicRandomChoiceMsg.Descriptor;

		[DebuggerNonUserCode]
		public bool IsRandom
		{
			get
			{
				return isRandom_;
			}
			set
			{
				isRandom_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> RandomChoiceIdList => randomChoiceIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivatePlotLogicRandomChoiceMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotLogicRandomChoiceMsg(ZoneCultivatePlotLogicRandomChoiceMsg other)
			: this()
		{
			isRandom_ = other.isRandom_;
			randomChoiceIdList_ = ((RepeatedField<int>)(other.randomChoiceIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotLogicRandomChoiceMsg Clone()
		{
			return new ZoneCultivatePlotLogicRandomChoiceMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).Equals((ZoneCultivatePlotLogicRandomChoiceMsg)(other as ZoneCultivatePlotLogicRandomChoiceMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotLogicRandomChoiceMsg other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<int>)(randomChoiceIdList_)).Equals((RepeatedField<int>)(other.randomChoiceIdList_))) ? 4 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom != ((ZoneCultivatePlotLogicRandomChoiceMsg)(other)).IsRandom) ? 7 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other == this) ? 2 : 1);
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
				case 1:
					num2 ^= randomChoiceIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom.GetHashCode()));
					goto IL_0093;
				default:
					{
						num2 = 1;
						if (((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom)
						{
							num = 2;
							continue;
						}
						goto IL_0093;
					}
					IL_0093:
					num = 1;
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
						goto __obf_state_766_default;
			__obf_state_766_default:
				if (((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom)
				{
					goto __obf_state_766_1;
				}
				goto IL_0070;
			__obf_state_766_2:
				((RepeatedField<int>)(randomChoiceIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_randomChoiceIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_766_3;
				}
				return;
			__obf_state_766_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_766_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0070;
				}
			IL_0070:
				goto __obf_state_766_2;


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
				case 0:
					num2 += ((RepeatedField<int>)(randomChoiceIdList_)).CalculateSize((FieldCodec<int>)(_repeated_randomChoiceIdList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += 2;
					goto IL_0075;
				default:
					num2 = 0;
					if (((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom)
					{
						num = 1;
						continue;
					}
					goto IL_0075;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0075:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePlotLogicRandomChoiceMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_767_default;
			__obf_state_767_default:
				if (((ZoneCultivatePlotLogicRandomChoiceMsg)(other)).IsRandom)
				{
					goto __obf_state_767_1;
				}
				goto IL_0059;
			__obf_state_767_1:
				((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom = ((((ZoneCultivatePlotLogicRandomChoiceMsg)(other)).IsRandom ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0059;
			__obf_state_767_0:
				{
					((RepeatedField<int>)(randomChoiceIdList_)).Add((IEnumerable<int>)(other.randomChoiceIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_767_0;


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
					default:
						num = ((num2 != (uint)8) ? 2 : 6);
						continue;
					case 6:
						((ZoneCultivatePlotLogicRandomChoiceMsg)(this)).IsRandom = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						((RepeatedField<int>)(randomChoiceIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_randomChoiceIdList_codec));
						break;
					case 2:
						if (num2 != (uint)16)
						{
							num = 3;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							if (num2 != (uint)18)
							{
								num = 5;
								continue;
							}
							goto IL_007a;
						}
						IL_007a:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
