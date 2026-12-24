namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNightHealthStageShowReq : IMessage<ZoneCultivateNightHealthStageShowReq>, IMessage, IEquatable<ZoneCultivateNightHealthStageShowReq>, IDeepCloneable<ZoneCultivateNightHealthStageShowReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNightHealthStageShowReq> _parser = new MessageParser<ZoneCultivateNightHealthStageShowReq>(() => new ZoneCultivateNightHealthStageShowReq());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNightHealthStageShowReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((-253563510), (253563575))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNightHealthStageShowReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowReq(ZoneCultivateNightHealthStageShowReq other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowReq Clone()
		{
			return new ZoneCultivateNightHealthStageShowReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNightHealthStageShowReq)(this)).Equals((ZoneCultivateNightHealthStageShowReq)(other as ZoneCultivateNightHealthStageShowReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNightHealthStageShowReq other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 1);
					break;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNightHealthStageShowReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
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
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag() == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
			}
		}
	}
}
