namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNightBattleInfo : IMessage<ZoneCultivateNightBattleInfo>, IMessage, IEquatable<ZoneCultivateNightBattleInfo>, IDeepCloneable<ZoneCultivateNightBattleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNightBattleInfo> _parser = new MessageParser<ZoneCultivateNightBattleInfo>(() => new ZoneCultivateNightBattleInfo());

		private UnknownFieldSet _unknownFields;

		public const int NightBattleListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateNightBattleOneInfo> _repeated_nightBattleList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneCultivateNightBattleOneInfo>)(ZoneCultivateNightBattleOneInfo.Parser));

		private readonly RepeatedField<ZoneCultivateNightBattleOneInfo> nightBattleList_ = new RepeatedField<ZoneCultivateNightBattleOneInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNightBattleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNightBattleInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateNightBattleOneInfo> NightBattleList => nightBattleList_;

		[DebuggerNonUserCode]
		public ZoneCultivateNightBattleInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightBattleInfo(ZoneCultivateNightBattleInfo other)
			: this()
		{
			nightBattleList_ = ((RepeatedField<ZoneCultivateNightBattleOneInfo>)(other.nightBattleList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightBattleInfo Clone()
		{
			return new ZoneCultivateNightBattleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNightBattleInfo)(this)).Equals((ZoneCultivateNightBattleInfo)(other as ZoneCultivateNightBattleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNightBattleInfo other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					num = ((!((RepeatedField<ZoneCultivateNightBattleOneInfo>)(nightBattleList_)).Equals((RepeatedField<ZoneCultivateNightBattleOneInfo>)(other.nightBattleList_))) ? 5 : 2);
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (nightBattleList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				}
				break;
				IL_0064:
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
				((RepeatedField<ZoneCultivateNightBattleOneInfo>)(nightBattleList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateNightBattleOneInfo>)(_repeated_nightBattleList_codec));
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateNightBattleOneInfo>)(nightBattleList_)).CalculateSize((FieldCodec<ZoneCultivateNightBattleOneInfo>)(_repeated_nightBattleList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNightBattleInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateNightBattleOneInfo>)(nightBattleList_)).Add((IEnumerable<ZoneCultivateNightBattleOneInfo>)(other.nightBattleList_));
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
					case 3:
						((RepeatedField<ZoneCultivateNightBattleOneInfo>)(nightBattleList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateNightBattleOneInfo>)(_repeated_nightBattleList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
