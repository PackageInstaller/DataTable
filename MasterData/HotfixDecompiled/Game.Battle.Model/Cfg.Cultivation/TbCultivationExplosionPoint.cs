namespace Cfg.Cultivation
{
	public sealed class TbCultivationExplosionPoint : IMessage<TbCultivationExplosionPoint>, IMessage, IEquatable<TbCultivationExplosionPoint>, IDeepCloneable<TbCultivationExplosionPoint>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationExplosionPoint> _parser = new MessageParser<TbCultivationExplosionPoint>(() => new TbCultivationExplosionPoint());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationExplosionPoint> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCultivationExplosionPoint>)(CCultivationExplosionPoint.Parser));

		private readonly RepeatedField<CCultivationExplosionPoint> dataList_ = new RepeatedField<CCultivationExplosionPoint>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationExplosionPoint> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[90];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationExplosionPoint.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationExplosionPoint> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationExplosionPoint()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationExplosionPoint(TbCultivationExplosionPoint other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationExplosionPoint>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationExplosionPoint Clone()
		{
			return new TbCultivationExplosionPoint(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationExplosionPoint)(this)).Equals((TbCultivationExplosionPoint)(other as TbCultivationExplosionPoint));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationExplosionPoint other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<CCultivationExplosionPoint>)(dataList_)).Equals((RepeatedField<CCultivationExplosionPoint>)(other.dataList_))) ? 0 : 4);
					break;
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
					((RepeatedField<CCultivationExplosionPoint>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationExplosionPoint>)(_repeated_dataList_codec));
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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCultivationExplosionPoint>)(dataList_)).CalculateSize((FieldCodec<CCultivationExplosionPoint>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationExplosionPoint other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationExplosionPoint>)(dataList_)).Add((IEnumerable<CCultivationExplosionPoint>)(other.dataList_));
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
					case 3:
						((RepeatedField<CCultivationExplosionPoint>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationExplosionPoint>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
