namespace Vcm.Protocol
{
	public sealed class ZoneActGetListReq : IMessage<ZoneActGetListReq>, IMessage, IEquatable<ZoneActGetListReq>, IDeepCloneable<ZoneActGetListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActGetListReq> _parser = new MessageParser<ZoneActGetListReq>(() => new ZoneActGetListReq());

		private UnknownFieldSet _unknownFields;

		public const int ActIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_actIdList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> actIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActGetListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActGetListReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> ActIdList => actIdList_;

		[DebuggerNonUserCode]
		public ZoneActGetListReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActGetListReq(ZoneActGetListReq other)
			: this()
		{
			actIdList_ = ((RepeatedField<int>)(other.actIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActGetListReq Clone()
		{
			return new ZoneActGetListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActGetListReq)(this)).Equals((ZoneActGetListReq)(other as ZoneActGetListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActGetListReq other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 2 : 4);
					break;
				case 2:
					num = (((RepeatedField<int>)(actIdList_)).Equals((RepeatedField<int>)(other.actIdList_)) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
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
					num2 ^= actIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<int>)(actIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_actIdList_codec));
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
					num2 += ((RepeatedField<int>)(actIdList_)).CalculateSize((FieldCodec<int>)(_repeated_actIdList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActGetListReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(actIdList_)).Add((IEnumerable<int>)(other.actIdList_));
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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						if (num2 != (uint)8)
						{
							num = 0;
							continue;
						}
						goto IL_0024;
					case 0:
						if (num2 != (uint)(10))
						{
							num = 2;
							continue;
						}
						goto IL_0024;
					case 4:
						((RepeatedField<int>)(actIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_actIdList_codec));
						break;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0024:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
