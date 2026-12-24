namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotScriptRewardPreviewMsg : IMessage<ZoneCultivatePlotScriptRewardPreviewMsg>, IMessage, IEquatable<ZoneCultivatePlotScriptRewardPreviewMsg>, IDeepCloneable<ZoneCultivatePlotScriptRewardPreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotScriptRewardPreviewMsg> _parser = new MessageParser<ZoneCultivatePlotScriptRewardPreviewMsg>(() => new ZoneCultivatePlotScriptRewardPreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int RewardPreviewFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivatePlotScriptResultRewardPreviewMsg> _repeated_rewardPreview_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(ZoneCultivatePlotScriptResultRewardPreviewMsg.Parser));

		private readonly RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg> rewardPreview_ = new RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotScriptRewardPreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[125];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotScriptRewardPreviewMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg> RewardPreview => rewardPreview_;

		[DebuggerNonUserCode]
		public ZoneCultivatePlotScriptRewardPreviewMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotScriptRewardPreviewMsg(ZoneCultivatePlotScriptRewardPreviewMsg other)
			: this()
		{
			rewardPreview_ = ((RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(other.rewardPreview_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotScriptRewardPreviewMsg Clone()
		{
			return new ZoneCultivatePlotScriptRewardPreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotScriptRewardPreviewMsg)(this)).Equals((ZoneCultivatePlotScriptRewardPreviewMsg)(other as ZoneCultivatePlotScriptRewardPreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotScriptRewardPreviewMsg other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(rewardPreview_)).Equals((RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(other.rewardPreview_)) ? 5 : 2);
					break;
				case 4:
					num = ((other == this) ? 0 : 1);
					break;
				case 5:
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
					num2 ^= rewardPreview_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				((RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(rewardPreview_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(_repeated_rewardPreview_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(rewardPreview_)).CalculateSize((FieldCodec<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(_repeated_rewardPreview_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePlotScriptRewardPreviewMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(rewardPreview_)).Add((IEnumerable<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(other.rewardPreview_));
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
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(rewardPreview_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(_repeated_rewardPreview_codec));
						break;
					case 1:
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
