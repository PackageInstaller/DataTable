namespace Vcm.Protocol
{
	public sealed class ZoneCultivateExplosionPointInfo : IMessage<ZoneCultivateExplosionPointInfo>, IMessage, IEquatable<ZoneCultivateExplosionPointInfo>, IDeepCloneable<ZoneCultivateExplosionPointInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateExplosionPointInfo> _parser = new MessageParser<ZoneCultivateExplosionPointInfo>(() => new ZoneCultivateExplosionPointInfo());

		private UnknownFieldSet _unknownFields;

		public const int ExplosionPointListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateExplosionPointDetailInfo> _repeated_explosionPointList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateExplosionPointDetailInfo>)(ZoneCultivateExplosionPointDetailInfo.Parser));

		private readonly RepeatedField<ZoneCultivateExplosionPointDetailInfo> explosionPointList_ = new RepeatedField<ZoneCultivateExplosionPointDetailInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateExplosionPointInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[0x21E7AF9D ^ 568831959];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateExplosionPointInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateExplosionPointDetailInfo> ExplosionPointList => explosionPointList_;

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointInfo(ZoneCultivateExplosionPointInfo other)
			: this()
		{
			explosionPointList_ = ((RepeatedField<ZoneCultivateExplosionPointDetailInfo>)(other.explosionPointList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointInfo Clone()
		{
			return new ZoneCultivateExplosionPointInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateExplosionPointInfo)(this)).Equals((ZoneCultivateExplosionPointInfo)(other as ZoneCultivateExplosionPointInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateExplosionPointInfo other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<ZoneCultivateExplosionPointDetailInfo>)(explosionPointList_)).Equals((RepeatedField<ZoneCultivateExplosionPointDetailInfo>)(other.explosionPointList_))) ? 4 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 2 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= explosionPointList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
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
				((RepeatedField<ZoneCultivateExplosionPointDetailInfo>)(explosionPointList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateExplosionPointDetailInfo>)(_repeated_explosionPointList_codec));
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<ZoneCultivateExplosionPointDetailInfo>)(explosionPointList_)).CalculateSize((FieldCodec<ZoneCultivateExplosionPointDetailInfo>)(_repeated_explosionPointList_codec));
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
		public void MergeFrom(ZoneCultivateExplosionPointInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateExplosionPointDetailInfo>)(explosionPointList_)).Add((IEnumerable<ZoneCultivateExplosionPointDetailInfo>)(other.explosionPointList_));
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
					case 2:
						((RepeatedField<ZoneCultivateExplosionPointDetailInfo>)(explosionPointList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateExplosionPointDetailInfo>)(_repeated_explosionPointList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
