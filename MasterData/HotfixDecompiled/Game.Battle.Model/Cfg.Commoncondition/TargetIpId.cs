namespace Cfg.Commoncondition
{
	public sealed class TargetIpId : IMessage<TargetIpId>, IMessage, IEquatable<TargetIpId>, IDeepCloneable<TargetIpId>, IBufferMessage
	{
		private static readonly MessageParser<TargetIpId> _parser = new MessageParser<TargetIpId>(() => new TargetIpId());

		private UnknownFieldSet _unknownFields;

		public const int IpIdListFieldNumber = 1;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipIdList_codec = FieldCodec.ForEnum(((uint)8), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipIdList_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		[DebuggerNonUserCode]
		public static MessageParser<TargetIpId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[54];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TargetIpId.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public TargetIpId()
		{
		}

		[DebuggerNonUserCode]
		public TargetIpId(TargetIpId other)
			: this()
		{
			ipIdList_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TargetIpId Clone()
		{
			return new TargetIpId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TargetIpId)(this)).Equals((Cfg.Commoncondition.TargetIpId)(other as TargetIpId));
		}

		[DebuggerNonUserCode]
		public bool Equals(TargetIpId other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 5 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_)) ? 2 : 0);
					break;
				case 2:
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
					num2 ^= ipIdList_.GetHashCode();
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
				default:
					((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TargetIpId other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_));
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
						if (num2 != (uint)8)
						{
							num = 1;
							continue;
						}
						goto IL_0040;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
						break;
					case 1:
						{
							if (num2 != (uint)(10))
							{
								num = 4;
								continue;
							}
							goto IL_0040;
						}
						IL_0040:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
