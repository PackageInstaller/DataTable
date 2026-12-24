namespace Vcm.Protocol
{
	public sealed class ZoneMyidolFollowReq : IMessage<ZoneMyidolFollowReq>, IMessage, IEquatable<ZoneMyidolFollowReq>, IDeepCloneable<ZoneMyidolFollowReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMyidolFollowReq> _parser = new MessageParser<ZoneMyidolFollowReq>(() => new ZoneMyidolFollowReq());

		private UnknownFieldSet _unknownFields;

		public const int IpIdsFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_ipIds_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> ipIds_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolFollowReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolFollowReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> IpIds => ipIds_;

		[DebuggerNonUserCode]
		public ZoneMyidolFollowReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolFollowReq(ZoneMyidolFollowReq other)
			: this()
		{
			ipIds_ = ((RepeatedField<int>)(other.ipIds_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMyidolFollowReq Clone()
		{
			return new ZoneMyidolFollowReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolFollowReq)(this)).Equals((ZoneMyidolFollowReq)(other as ZoneMyidolFollowReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolFollowReq other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<int>)(ipIds_)).Equals((RepeatedField<int>)(other.ipIds_)) ? 4 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((num2), (ipIds_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
				((RepeatedField<int>)(ipIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_ipIds_codec));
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
					num2 += ((RepeatedField<int>)(ipIds_)).CalculateSize((FieldCodec<int>)(_repeated_ipIds_codec));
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
		public void MergeFrom(ZoneMyidolFollowReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(ipIds_)).Add((IEnumerable<int>)(other.ipIds_));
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
					case 1:
						if (num2 != (uint)(10))
						{
							num = 0;
							continue;
						}
						goto IL_00a5;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						((RepeatedField<int>)(ipIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_ipIds_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							if (num2 != (uint)8)
							{
								num = 1;
								continue;
							}
							goto IL_00a5;
						}
						IL_00a5:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
