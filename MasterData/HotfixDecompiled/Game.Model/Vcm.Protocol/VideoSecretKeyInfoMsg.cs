namespace Vcm.Protocol
{
	public sealed class VideoSecretKeyInfoMsg : IMessage<VideoSecretKeyInfoMsg>, IMessage, IEquatable<VideoSecretKeyInfoMsg>, IDeepCloneable<VideoSecretKeyInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<VideoSecretKeyInfoMsg> _parser = new MessageParser<VideoSecretKeyInfoMsg>(() => new VideoSecretKeyInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int VideoListFieldNumber = 1;

		private static readonly FieldCodec<VideoSecretKeyInfoItem> _repeated_videoList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<VideoSecretKeyInfoItem>)(VideoSecretKeyInfoItem.Parser));

		private readonly RepeatedField<VideoSecretKeyInfoItem> videoList_ = new RepeatedField<VideoSecretKeyInfoItem>();

		[DebuggerNonUserCode]
		public static MessageParser<VideoSecretKeyInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-75311197), (-2044462445))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => VideoSecretKeyInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<VideoSecretKeyInfoItem> VideoList => videoList_;

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg(VideoSecretKeyInfoMsg other)
			: this()
		{
			videoList_ = ((RepeatedField<VideoSecretKeyInfoItem>)(other.videoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg Clone()
		{
			return new VideoSecretKeyInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((VideoSecretKeyInfoMsg)(this)).Equals((VideoSecretKeyInfoMsg)(other as VideoSecretKeyInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(VideoSecretKeyInfoMsg other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((!((RepeatedField<VideoSecretKeyInfoItem>)(videoList_)).Equals((RepeatedField<VideoSecretKeyInfoItem>)(other.videoList_))) ? 0 : 2);
					break;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (videoList_.GetHashCode()));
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
				((RepeatedField<VideoSecretKeyInfoItem>)(videoList_)).WriteTo(ref output, (FieldCodec<VideoSecretKeyInfoItem>)(_repeated_videoList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<VideoSecretKeyInfoItem>)(videoList_)).CalculateSize((FieldCodec<VideoSecretKeyInfoItem>)(_repeated_videoList_codec))));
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
		public void MergeFrom(VideoSecretKeyInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<VideoSecretKeyInfoItem>)(videoList_)).Add((IEnumerable<VideoSecretKeyInfoItem>)(other.videoList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<VideoSecretKeyInfoItem>)(videoList_)).AddEntriesFrom(ref input, (FieldCodec<VideoSecretKeyInfoItem>)(_repeated_videoList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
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
