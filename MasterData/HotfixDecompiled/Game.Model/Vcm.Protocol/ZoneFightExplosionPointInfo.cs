namespace Vcm.Protocol
{
	public sealed class ZoneFightExplosionPointInfo : IMessage<ZoneFightExplosionPointInfo>, IMessage, IEquatable<ZoneFightExplosionPointInfo>, IDeepCloneable<ZoneFightExplosionPointInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightExplosionPointInfo> _parser = new MessageParser<ZoneFightExplosionPointInfo>(() => new ZoneFightExplosionPointInfo());

		private UnknownFieldSet _unknownFields;

		public const int ExplosionPointListFieldNumber = 1;

		private static readonly FieldCodec<ZoneFightExplosionPointDetailInfo> _repeated_explosionPointList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneFightExplosionPointDetailInfo>)(ZoneFightExplosionPointDetailInfo.Parser));

		private readonly RepeatedField<ZoneFightExplosionPointDetailInfo> explosionPointList_ = new RepeatedField<ZoneFightExplosionPointDetailInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightExplosionPointInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[112];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightExplosionPointInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneFightExplosionPointDetailInfo> ExplosionPointList => explosionPointList_;

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointInfo(ZoneFightExplosionPointInfo other)
			: this()
		{
			explosionPointList_ = ((RepeatedField<ZoneFightExplosionPointDetailInfo>)(other.explosionPointList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointInfo Clone()
		{
			return new ZoneFightExplosionPointInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightExplosionPointInfo)(this)).Equals((ZoneFightExplosionPointInfo)(other as ZoneFightExplosionPointInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightExplosionPointInfo other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<ZoneFightExplosionPointDetailInfo>)(explosionPointList_)).Equals((RepeatedField<ZoneFightExplosionPointDetailInfo>)(other.explosionPointList_)) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 2 : 3);
					break;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= explosionPointList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
					((RepeatedField<ZoneFightExplosionPointDetailInfo>)(explosionPointList_)).WriteTo(ref output, (FieldCodec<ZoneFightExplosionPointDetailInfo>)(_repeated_explosionPointList_codec));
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
					num2 += ((RepeatedField<ZoneFightExplosionPointDetailInfo>)(explosionPointList_)).CalculateSize((FieldCodec<ZoneFightExplosionPointDetailInfo>)(_repeated_explosionPointList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightExplosionPointInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneFightExplosionPointDetailInfo>)(explosionPointList_)).Add((IEnumerable<ZoneFightExplosionPointDetailInfo>)(other.explosionPointList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((RepeatedField<ZoneFightExplosionPointDetailInfo>)(explosionPointList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneFightExplosionPointDetailInfo>)(_repeated_explosionPointList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
