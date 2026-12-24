namespace Vcm.Protocol
{
	public sealed class ZoneAct3ChangePageInfo : IMessage<ZoneAct3ChangePageInfo>, IMessage, IEquatable<ZoneAct3ChangePageInfo>, IDeepCloneable<ZoneAct3ChangePageInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct3ChangePageInfo> _parser = new MessageParser<ZoneAct3ChangePageInfo>(() => new ZoneAct3ChangePageInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int BlessListFieldNumber = 11;

		private static readonly FieldCodec<ZoneActVtuberBlessItem> _repeated_blessList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneActVtuberBlessItem>)(ZoneActVtuberBlessItem.Parser));

		private readonly RepeatedField<ZoneActVtuberBlessItem> blessList_ = new RepeatedField<ZoneActVtuberBlessItem>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3ChangePageInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[31];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3ChangePageInfo.Descriptor;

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
		public ZoneAct3ChangePageInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3ChangePageInfo(ZoneAct3ChangePageInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			blessList_ = ((RepeatedField<ZoneActVtuberBlessItem>)(other.blessList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct3ChangePageInfo Clone()
		{
			return new ZoneAct3ChangePageInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3ChangePageInfo)(this)).Equals((ZoneAct3ChangePageInfo)(other as ZoneAct3ChangePageInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3ChangePageInfo other)
		{
			int num = ((other == null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((((ZoneAct3ChangePageInfo)(this)).IpId != ((ZoneAct3ChangePageInfo)(other)).IpId) ? 3 : 7);
					break;
				case 6:
					num = ((other != this) ? 1 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).Equals((RepeatedField<ZoneActVtuberBlessItem>)(other.blessList_))) ? 4 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneAct3ChangePageInfo)(this)).IpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneAct3ChangePageInfo)(this)).IpId.GetHashCode()));
					goto IL_001e;
				case 3:
					{
						num2 ^= blessList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_001e:
					num = 3;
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
						goto __obf_state_383_default;
			__obf_state_383_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_383_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3ChangePageInfo)(this)).IpId));
				goto IL_0031;
			__obf_state_383_default:
				if (((ZoneAct3ChangePageInfo)(this)).IpId != 0)
				{
					goto __obf_state_383_0;
				}
				goto IL_0031;
			__obf_state_383_3:
				{
					((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).WriteTo(ref output, (FieldCodec<ZoneActVtuberBlessItem>)(_repeated_blessList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_383_2;
					}
					return;
				}
			IL_0031:
				goto __obf_state_383_3;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).CalculateSize((FieldCodec<ZoneActVtuberBlessItem>)(_repeated_blessList_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct3ChangePageInfo)(this)).IpId));
					goto IL_0075;
				default:
					{
						num2 = 0;
						if (((ZoneAct3ChangePageInfo)(this)).IpId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0075;
					}
					IL_0075:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3ChangePageInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_384_default;
			__obf_state_384_default:
				if (((ZoneAct3ChangePageInfo)(other)).IpId != 0)
				{
					goto __obf_state_384_2;
				}
				goto IL_001c;
			__obf_state_384_2:
				((ZoneAct3ChangePageInfo)(this)).IpId = (((ZoneAct3ChangePageInfo)(other)).IpId);
				goto IL_001c;
			__obf_state_384_0:
				{
					((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).Add((IEnumerable<ZoneActVtuberBlessItem>)(other.blessList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_384_0;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 0:
						num = ((num2 == (uint)90) ? 3 : 5);
						continue;
					case 2:
						((ZoneAct3ChangePageInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((RepeatedField<ZoneActVtuberBlessItem>)(blessList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneActVtuberBlessItem>)(_repeated_blessList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
