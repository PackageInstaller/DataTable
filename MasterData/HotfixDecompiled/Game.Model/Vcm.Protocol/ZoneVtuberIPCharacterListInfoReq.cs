namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterListInfoReq : IMessage<ZoneVtuberIPCharacterListInfoReq>, IMessage, IEquatable<ZoneVtuberIPCharacterListInfoReq>, IDeepCloneable<ZoneVtuberIPCharacterListInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterListInfoReq> _parser = new MessageParser<ZoneVtuberIPCharacterListInfoReq>(() => new ZoneVtuberIPCharacterListInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_vtuberIpIdList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> vtuberIpIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterListInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterListInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> VtuberIpIdList => vtuberIpIdList_;

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterListInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterListInfoReq(ZoneVtuberIPCharacterListInfoReq other)
			: this()
		{
			vtuberIpIdList_ = ((RepeatedField<int>)(other.vtuberIpIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterListInfoReq Clone()
		{
			return new ZoneVtuberIPCharacterListInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterListInfoReq)(this)).Equals((ZoneVtuberIPCharacterListInfoReq)(other as ZoneVtuberIPCharacterListInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterListInfoReq other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<int>)(vtuberIpIdList_)).Equals((RepeatedField<int>)(other.vtuberIpIdList_)) ? 0 : 1);
					break;
				case 5:
					num = ((other == this) ? 3 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= vtuberIpIdList_.GetHashCode();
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
				((RepeatedField<int>)(vtuberIpIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_vtuberIpIdList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<int>)(vtuberIpIdList_)).CalculateSize((FieldCodec<int>)(_repeated_vtuberIpIdList_codec));
					if (_unknownFields != null)
					{
						goto IL_003c;
					}
					break;
				}
				break;
				IL_003c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterListInfoReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(vtuberIpIdList_)).Add((IEnumerable<int>)(other.vtuberIpIdList_));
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
						if (num2 != (uint)8)
						{
							num = 3;
							continue;
						}
						goto IL_0095;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						((RepeatedField<int>)(vtuberIpIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_vtuberIpIdList_codec));
						break;
					case 3:
						{
							if (num2 != (uint)(10))
							{
								num = 1;
								continue;
							}
							goto IL_0095;
						}
						IL_0095:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
