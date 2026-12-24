namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionQueryReq : IMessage<ZoneCultivateCommissionQueryReq>, IMessage, IEquatable<ZoneCultivateCommissionQueryReq>, IDeepCloneable<ZoneCultivateCommissionQueryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionQueryReq> _parser = new MessageParser<ZoneCultivateCommissionQueryReq>(() => new ZoneCultivateCommissionQueryReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_scriptIdList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> scriptIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionQueryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[160];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionQueryReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> ScriptIdList => scriptIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionQueryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionQueryReq(ZoneCultivateCommissionQueryReq other)
			: this()
		{
			scriptIdList_ = ((RepeatedField<int>)(other.scriptIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionQueryReq Clone()
		{
			return new ZoneCultivateCommissionQueryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionQueryReq)(this)).Equals((ZoneCultivateCommissionQueryReq)(other as ZoneCultivateCommissionQueryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionQueryReq other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<int>)(scriptIdList_)).Equals((RepeatedField<int>)(other.scriptIdList_))) ? 3 : 0);
					break;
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
					num2 = ExprUtility.Xor((num2), (scriptIdList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<int>)(scriptIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scriptIdList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<int>)(scriptIdList_)).CalculateSize((FieldCodec<int>)(_repeated_scriptIdList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionQueryReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(scriptIdList_)).Add((IEnumerable<int>)(other.scriptIdList_));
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
						((RepeatedField<int>)(scriptIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scriptIdList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						if (num2 != (uint)8)
						{
							num = 4;
							continue;
						}
						goto IL_00a0;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							if (num2 != (uint)(10))
							{
								num = 2;
								continue;
							}
							goto IL_00a0;
						}
						IL_00a0:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
