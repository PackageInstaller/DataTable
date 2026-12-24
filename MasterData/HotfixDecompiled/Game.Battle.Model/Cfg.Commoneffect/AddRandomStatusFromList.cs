namespace Cfg.Commoneffect
{
	public sealed class AddRandomStatusFromList : IMessage<AddRandomStatusFromList>, IMessage, IEquatable<AddRandomStatusFromList>, IDeepCloneable<AddRandomStatusFromList>, IBufferMessage
	{
		private static readonly MessageParser<AddRandomStatusFromList> _parser = new MessageParser<AddRandomStatusFromList>(() => new AddRandomStatusFromList());

		private UnknownFieldSet _unknownFields;

		public const int StatusIDListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_statusIDList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> statusIDList_ = new RepeatedField<int>();

		public const int WeightListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_weightList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> weightList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<AddRandomStatusFromList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1705688535), (-2088206810))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.AddRandomStatusFromList.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> StatusIDList => statusIDList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> WeightList => weightList_;

		[DebuggerNonUserCode]
		public AddRandomStatusFromList()
		{
		}

		[DebuggerNonUserCode]
		public AddRandomStatusFromList(AddRandomStatusFromList other)
			: this()
		{
			statusIDList_ = ((RepeatedField<int>)(other.statusIDList_)).Clone();
			weightList_ = ((RepeatedField<int>)(other.weightList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AddRandomStatusFromList Clone()
		{
			return new AddRandomStatusFromList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.AddRandomStatusFromList)(this)).Equals((Cfg.Commoneffect.AddRandomStatusFromList)(other as AddRandomStatusFromList));
		}

		[DebuggerNonUserCode]
		public bool Equals(AddRandomStatusFromList other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 3:
					num = ((!((RepeatedField<int>)(statusIDList_)).Equals((RepeatedField<int>)(other.statusIDList_))) ? 6 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<int>)(weightList_)).Equals((RepeatedField<int>)(other.weightList_)) ? 7 : 0);
					break;
				case 7:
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
					num2 = ExprUtility.Xor((num2), (statusIDList_.GetHashCode()));
					num2 ^= weightList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0059;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0059:
				num = 1;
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
				default:
					((RepeatedField<int>)(statusIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_statusIDList_codec));
					((RepeatedField<int>)(weightList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_weightList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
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
					num2 += ((RepeatedField<int>)(statusIDList_)).CalculateSize((FieldCodec<int>)(_repeated_statusIDList_codec));
					num2 += ((RepeatedField<int>)(weightList_)).CalculateSize((FieldCodec<int>)(_repeated_weightList_codec));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0064:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AddRandomStatusFromList other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(statusIDList_)).Add((IEnumerable<int>)(other.statusIDList_));
				((RepeatedField<int>)(weightList_)).Add((IEnumerable<int>)(other.weightList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						((RepeatedField<int>)(statusIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_statusIDList_codec));
						break;
					case 6:
						if (num2 == (uint)18)
						{
							goto IL_00bd;
						}
						goto IL_012b;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (num2 != (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_00bd;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 8);
						continue;
					case 2:
						((RepeatedField<int>)(weightList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_weightList_codec));
						break;
					case 4:
						if (num2 == (uint)(10))
						{
							goto IL_00a7;
						}
						goto IL_012b;
					case 1:
						{
							if (num2 != (uint)8)
							{
								num = 4;
								continue;
							}
							goto IL_00a7;
						}
						IL_00a7:
						num = 0;
						continue;
						IL_012b:
						num = 5;
						continue;
						IL_00bd:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
