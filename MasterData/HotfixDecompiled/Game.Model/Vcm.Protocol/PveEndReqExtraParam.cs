namespace Vcm.Protocol
{
	public sealed class PveEndReqExtraParam : IMessage<PveEndReqExtraParam>, IMessage, IEquatable<PveEndReqExtraParam>, IDeepCloneable<PveEndReqExtraParam>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PveEndReqExtraParam> _parser = new MessageParser<PveEndReqExtraParam>(() => new PveEndReqExtraParam());

		private UnknownFieldSet _unknownFields;

		public const int MonsterDeadListFieldNumber = 1;

		private static readonly FieldCodec<UIntKV> _repeated_monsterDeadList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<UIntKV>)(UIntKV.Parser));

		private readonly RepeatedField<UIntKV> monsterDeadList_ = new RepeatedField<UIntKV>();

		[DebuggerNonUserCode]
		public static MessageParser<PveEndReqExtraParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PveEndReqExtraParam.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<UIntKV> MonsterDeadList => monsterDeadList_;

		[DebuggerNonUserCode]
		public PveEndReqExtraParam()
		{
		}

		[DebuggerNonUserCode]
		public PveEndReqExtraParam(PveEndReqExtraParam other)
			: this()
		{
			monsterDeadList_ = ((RepeatedField<UIntKV>)(other.monsterDeadList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PveEndReqExtraParam Clone()
		{
			return new PveEndReqExtraParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PveEndReqExtraParam)(this)).Equals((PveEndReqExtraParam)(other as PveEndReqExtraParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(PveEndReqExtraParam other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = ((!((RepeatedField<UIntKV>)(monsterDeadList_)).Equals((RepeatedField<UIntKV>)(other.monsterDeadList_))) ? 5 : 1);
					break;
				case 3:
					num = ((other == this) ? 4 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (monsterDeadList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				}
				break;
				IL_005b:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<UIntKV>)(monsterDeadList_)).WriteTo(ref output, (FieldCodec<UIntKV>)(_repeated_monsterDeadList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
			}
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<UIntKV>)(monsterDeadList_)).CalculateSize((FieldCodec<UIntKV>)(_repeated_monsterDeadList_codec));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PveEndReqExtraParam other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<UIntKV>)(monsterDeadList_)).Add((IEnumerable<UIntKV>)(other.monsterDeadList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						((RepeatedField<UIntKV>)(monsterDeadList_)).AddEntriesFrom(ref input, (FieldCodec<UIntKV>)(_repeated_monsterDeadList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
