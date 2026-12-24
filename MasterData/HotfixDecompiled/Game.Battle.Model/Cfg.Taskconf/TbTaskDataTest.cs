namespace Cfg.Taskconf
{
	public sealed class TbTaskDataTest : IMessage<TbTaskDataTest>, IMessage, IEquatable<TbTaskDataTest>, IDeepCloneable<TbTaskDataTest>, IBufferMessage
	{
		private static readonly MessageParser<TbTaskDataTest> _parser = new MessageParser<TbTaskDataTest>(() => new TbTaskDataTest());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTaskData> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Taskconf.CTaskData>)(Cfg.Taskconf.CTaskData.Parser));

		private readonly RepeatedField<CTaskData> dataList_ = new RepeatedField<CTaskData>();

		[DebuggerNonUserCode]
		public static MessageParser<TbTaskDataTest> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[117];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TbTaskDataTest.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CTaskData> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbTaskDataTest()
		{
		}

		[DebuggerNonUserCode]
		public TbTaskDataTest(TbTaskDataTest other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Taskconf.CTaskData>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbTaskDataTest Clone()
		{
			return new TbTaskDataTest(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TbTaskDataTest)(this)).Equals((Cfg.Taskconf.TbTaskDataTest)(other as TbTaskDataTest));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbTaskDataTest other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).Equals((RepeatedField<Cfg.Taskconf.CTaskData>)(other.dataList_))) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				default:
					((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Taskconf.CTaskData>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).CalculateSize((FieldCodec<Cfg.Taskconf.CTaskData>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbTaskDataTest other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).Add((IEnumerable<Cfg.Taskconf.CTaskData>)(other.dataList_));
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
					case 2:
						((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Taskconf.CTaskData>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
