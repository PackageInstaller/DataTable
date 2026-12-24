namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptInfoMsg : IMessage<ZoneCultivateScriptInfoMsg>, IMessage, IEquatable<ZoneCultivateScriptInfoMsg>, IDeepCloneable<ZoneCultivateScriptInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptInfoMsg> _parser = new MessageParser<ZoneCultivateScriptInfoMsg>(() => new ZoneCultivateScriptInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptPreviewListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateScriptPreviewMsg> _repeated_scriptPreviewList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateScriptPreviewMsg>)(ZoneCultivateScriptPreviewMsg.Parser));

		private readonly RepeatedField<ZoneCultivateScriptPreviewMsg> scriptPreviewList_ = new RepeatedField<ZoneCultivateScriptPreviewMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[127];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateScriptPreviewMsg> ScriptPreviewList => scriptPreviewList_;

		[DebuggerNonUserCode]
		public ZoneCultivateScriptInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptInfoMsg(ZoneCultivateScriptInfoMsg other)
			: this()
		{
			scriptPreviewList_ = ((RepeatedField<ZoneCultivateScriptPreviewMsg>)(other.scriptPreviewList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptInfoMsg Clone()
		{
			return new ZoneCultivateScriptInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptInfoMsg)(this)).Equals((ZoneCultivateScriptInfoMsg)(other as ZoneCultivateScriptInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptInfoMsg other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 1:
					num = (((RepeatedField<ZoneCultivateScriptPreviewMsg>)(scriptPreviewList_)).Equals((RepeatedField<ZoneCultivateScriptPreviewMsg>)(other.scriptPreviewList_)) ? 4 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (scriptPreviewList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_006d;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_006d:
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
					((RepeatedField<ZoneCultivateScriptPreviewMsg>)(scriptPreviewList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateScriptPreviewMsg>)(_repeated_scriptPreviewList_codec));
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
					num2 += ((RepeatedField<ZoneCultivateScriptPreviewMsg>)(scriptPreviewList_)).CalculateSize((FieldCodec<ZoneCultivateScriptPreviewMsg>)(_repeated_scriptPreviewList_codec));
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
		public void MergeFrom(ZoneCultivateScriptInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateScriptPreviewMsg>)(scriptPreviewList_)).Add((IEnumerable<ZoneCultivateScriptPreviewMsg>)(other.scriptPreviewList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)(10)) ? 3 : 2);
						continue;
					case 3:
						((RepeatedField<ZoneCultivateScriptPreviewMsg>)(scriptPreviewList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateScriptPreviewMsg>)(_repeated_scriptPreviewList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
