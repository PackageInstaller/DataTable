namespace Vcm.Protocol
{
	public sealed class ZoneTaskInfoReq : IMessage<ZoneTaskInfoReq>, IMessage, IEquatable<ZoneTaskInfoReq>, IDeepCloneable<ZoneTaskInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneTaskInfoReq> _parser = new MessageParser<ZoneTaskInfoReq>(() => new ZoneTaskInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int TaskIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_taskIdList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> taskIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneTaskInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleTaskReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneTaskInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> TaskIdList => taskIdList_;

		[DebuggerNonUserCode]
		public ZoneTaskInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneTaskInfoReq(ZoneTaskInfoReq other)
			: this()
		{
			taskIdList_ = ((RepeatedField<int>)(other.taskIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneTaskInfoReq Clone()
		{
			return new ZoneTaskInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneTaskInfoReq)(this)).Equals((ZoneTaskInfoReq)(other as ZoneTaskInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneTaskInfoReq other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = (((RepeatedField<int>)(taskIdList_)).Equals((RepeatedField<int>)(other.taskIdList_)) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= taskIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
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
				((RepeatedField<int>)(taskIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_taskIdList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(taskIdList_)).CalculateSize((FieldCodec<int>)(_repeated_taskIdList_codec))));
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
		public void MergeFrom(ZoneTaskInfoReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(taskIdList_)).Add((IEnumerable<int>)(other.taskIdList_));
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
						((RepeatedField<int>)(taskIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_taskIdList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						if (num2 != (uint)8)
						{
							num = 1;
							continue;
						}
						goto IL_00ab;
					case 1:
						{
							if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
							{
								num = 0;
								continue;
							}
							goto IL_00ab;
						}
						IL_00ab:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
