namespace Vcm.Protocol
{
	public sealed class ZoneActVtuberBlessIpID : IMessage<ZoneActVtuberBlessIpID>, IMessage, IEquatable<ZoneActVtuberBlessIpID>, IDeepCloneable<ZoneActVtuberBlessIpID>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActVtuberBlessIpID> _parser = new MessageParser<ZoneActVtuberBlessIpID>(() => new ZoneActVtuberBlessIpID());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int BlessListFieldNumber = 11;

		private static readonly FieldCodec<ZoneActVtuberBlessItem> _repeated_blessList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneActVtuberBlessItem>)(ZoneActVtuberBlessItem.Parser));

		private readonly RepeatedField<ZoneActVtuberBlessItem> blessList_ = new RepeatedField<ZoneActVtuberBlessItem>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActVtuberBlessIpID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActVtuberBlessIpID.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneActVtuberBlessItem> BlessList => blessList_;

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessIpID()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessIpID(ZoneActVtuberBlessIpID other)
			: this()
		{
			ipId_ = other.ipId_;
			blessList_ = ((RepeatedField<ZoneActVtuberBlessItem>)(other.blessList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessIpID Clone()
		{
			return new ZoneActVtuberBlessIpID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActVtuberBlessIpID)(this)).Equals((ZoneActVtuberBlessIpID)(other as ZoneActVtuberBlessIpID));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActVtuberBlessIpID other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneActVtuberBlessIpID)(this)).IpId != ((ZoneActVtuberBlessIpID)(other)).IpId) ? 7 : 1);
					break;
				case 2:
					num = ((other != this) ? 5 : 0);
					break;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).Equals((RepeatedField<ZoneActVtuberBlessItem>)(other.blessList_))) ? 6 : 4);
					break;
				case 4:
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
				case 3:
					num2 ^= ((ZoneActVtuberBlessIpID)(this)).IpId.GetHashCode();
					goto IL_00a3;
				case 2:
					num2 = ExprUtility.Xor((num2), (blessList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneActVtuberBlessIpID)(this)).IpId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00a3;
					}
					IL_00a3:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).WriteTo(ref output, (FieldCodec<ZoneActVtuberBlessItem>)(_repeated_blessList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActVtuberBlessIpID)(this)).IpId));
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((ZoneActVtuberBlessIpID)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 2;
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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActVtuberBlessIpID)(this)).IpId));
					goto IL_0095;
				case 1:
					num2 += ((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).CalculateSize((FieldCodec<ZoneActVtuberBlessItem>)(_repeated_blessList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((ZoneActVtuberBlessIpID)(this)).IpId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0095;
					}
					IL_0095:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActVtuberBlessIpID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_376_default;
			__obf_state_376_1:
				((ZoneActVtuberBlessIpID)(this)).IpId = (((ZoneActVtuberBlessIpID)(other)).IpId);
				goto IL_0035;
			__obf_state_376_default:
				if (((ZoneActVtuberBlessIpID)(other)).IpId != 0)
				{
					goto __obf_state_376_1;
				}
				goto IL_0035;
			__obf_state_376_2:
				{
					((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).Add((IEnumerable<ZoneActVtuberBlessItem>)(other.blessList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0035:
				goto __obf_state_376_2;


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
					case 2:
						((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneActVtuberBlessItem>)(_repeated_blessList_codec));
						break;
					case 3:
						num = ((num2 != (uint)90) ? 4 : 2);
						continue;
					case 5:
						((ZoneActVtuberBlessIpID)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
