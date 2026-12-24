namespace Vcm.Protocol
{
	public sealed class VideoSecretKeyInfoItem : IMessage<VideoSecretKeyInfoItem>, IMessage, IEquatable<VideoSecretKeyInfoItem>, IDeepCloneable<VideoSecretKeyInfoItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<VideoSecretKeyInfoItem> _parser = new MessageParser<VideoSecretKeyInfoItem>(() => new VideoSecretKeyInfoItem());

		private UnknownFieldSet _unknownFields;

		public const int VideoIdFieldNumber = 1;

		private int videoId_;

		public const int SecretKeyFieldNumber = 2;

		private string secretKey_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<VideoSecretKeyInfoItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[152];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => VideoSecretKeyInfoItem.Descriptor;

		[DebuggerNonUserCode]
		public int VideoId
		{
			get
			{
				return videoId_;
			}
			set
			{
				videoId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string SecretKey
		{
			get
			{
				return secretKey_;
			}
			set
			{
				secretKey_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoItem()
		{
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoItem(VideoSecretKeyInfoItem other)
			: this()
		{
			videoId_ = other.videoId_;
			secretKey_ = other.secretKey_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoItem Clone()
		{
			return new VideoSecretKeyInfoItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((VideoSecretKeyInfoItem)(this)).Equals((VideoSecretKeyInfoItem)(other as VideoSecretKeyInfoItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(VideoSecretKeyInfoItem other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!(((VideoSecretKeyInfoItem)(this)).SecretKey != ((VideoSecretKeyInfoItem)(other)).SecretKey)) ? 4 : 6);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 2:
					num = ((((VideoSecretKeyInfoItem)(this)).VideoId != ((VideoSecretKeyInfoItem)(other)).VideoId) ? 0 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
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
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((VideoSecretKeyInfoItem)(this)).SecretKey.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005a;
				case 3:
					num2 ^= ((VideoSecretKeyInfoItem)(this)).VideoId.GetHashCode();
					goto IL_0036;
				case 1:
					num2 ^= ((VideoSecretKeyInfoItem)(this)).SecretKey.GetHashCode();
					goto IL_005a;
				default:
					num2 = 1;
					if (((VideoSecretKeyInfoItem)(this)).VideoId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005a:
					num = 4;
					continue;
					IL_0036:
					num = 5;
					continue;
				}
				break;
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
						goto __obf_state_289_default;
			__obf_state_289_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_289_default:
				if (((VideoSecretKeyInfoItem)(this)).VideoId != 0)
				{
					goto __obf_state_289_3;
				}
				goto IL_00d2;
			__obf_state_289_4:
				if (((VideoSecretKeyInfoItem)(this)).SecretKey.Length != 0)
				{
					goto __obf_state_289_2;
				}
				goto IL_0065;
			__obf_state_289_5:
				if (_unknownFields != null)
				{
					goto __obf_state_289_1;
				}
				return;
			__obf_state_289_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((VideoSecretKeyInfoItem)(this)).VideoId));
				goto IL_00d2;
			__obf_state_289_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((VideoSecretKeyInfoItem)(this)).SecretKey));
					goto IL_0065;
				}
			IL_00d2:
				goto __obf_state_289_4;
			IL_0065:
				goto __obf_state_289_5;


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
				case 2:
					if (((VideoSecretKeyInfoItem)(this)).SecretKey.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0060;
				default:
					num2 = 0;
					if (((VideoSecretKeyInfoItem)(this)).VideoId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003d;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((VideoSecretKeyInfoItem)(this)).VideoId));
					goto IL_003d;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((VideoSecretKeyInfoItem)(this)).SecretKey))))));
						goto IL_0060;
					}
					IL_0060:
					num = 5;
					continue;
					IL_003d:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VideoSecretKeyInfoItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_290_default;
			__obf_state_290_0:
				((VideoSecretKeyInfoItem)(this)).SecretKey = (string)(((VideoSecretKeyInfoItem)(other)).SecretKey);
				goto IL_007d;
			__obf_state_290_4:
				if (((VideoSecretKeyInfoItem)(other)).SecretKey.Length != 0)
				{
					goto __obf_state_290_0;
				}
				goto IL_007d;
			__obf_state_290_3:
				((VideoSecretKeyInfoItem)(this)).VideoId = (((VideoSecretKeyInfoItem)(other)).VideoId);
				goto IL_00a0;
			__obf_state_290_default:
				if (((VideoSecretKeyInfoItem)(other)).VideoId != 0)
				{
					goto __obf_state_290_3;
				}
				goto IL_00a0;
			__obf_state_290_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a0:
				goto __obf_state_290_4;
			IL_007d:
				goto __obf_state_290_1;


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
					default:
						num = ((num2 == (uint)8) ? 5 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						((VideoSecretKeyInfoItem)(this)).VideoId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((VideoSecretKeyInfoItem)(this)).SecretKey = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)18) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
