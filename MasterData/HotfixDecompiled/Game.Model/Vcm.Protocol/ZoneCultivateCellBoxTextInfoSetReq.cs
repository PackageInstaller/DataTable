namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCellBoxTextInfoSetReq : IMessage<ZoneCultivateCellBoxTextInfoSetReq>, IMessage, IEquatable<ZoneCultivateCellBoxTextInfoSetReq>, IDeepCloneable<ZoneCultivateCellBoxTextInfoSetReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCellBoxTextInfoSetReq> _parser = new MessageParser<ZoneCultivateCellBoxTextInfoSetReq>(() => new ZoneCultivateCellBoxTextInfoSetReq());

		private UnknownFieldSet _unknownFields;

		public const int LabelListFieldNumber = 11;

		private static readonly FieldCodec<string> _repeated_labelList_codec = FieldCodec.ForString(((uint)90));

		private readonly RepeatedField<string> labelList_ = new RepeatedField<string>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCellBoxTextInfoSetReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[89];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCellBoxTextInfoSetReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<string> LabelList => labelList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxTextInfoSetReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxTextInfoSetReq(ZoneCultivateCellBoxTextInfoSetReq other)
			: this()
		{
			labelList_ = ((RepeatedField<string>)(other.labelList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxTextInfoSetReq Clone()
		{
			return new ZoneCultivateCellBoxTextInfoSetReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCellBoxTextInfoSetReq)(this)).Equals((ZoneCultivateCellBoxTextInfoSetReq)(other as ZoneCultivateCellBoxTextInfoSetReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCellBoxTextInfoSetReq other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<string>)(labelList_)).Equals((RepeatedField<string>)(other.labelList_)) ? 4 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				default:
					num2 = 1;
					num2 ^= labelList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0052:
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
				((RepeatedField<string>)(labelList_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_labelList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<string>)(labelList_)).CalculateSize((FieldCodec<string>)(_repeated_labelList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCellBoxTextInfoSetReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<string>)(labelList_)).Add((IEnumerable<string>)(other.labelList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)90) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((RepeatedField<string>)(labelList_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_labelList_codec));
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
