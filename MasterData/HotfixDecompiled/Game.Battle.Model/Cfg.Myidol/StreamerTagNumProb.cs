namespace Cfg.Myidol
{
	public sealed class StreamerTagNumProb : IMessage<StreamerTagNumProb>, IMessage, IEquatable<StreamerTagNumProb>, IDeepCloneable<StreamerTagNumProb>, IBufferMessage
	{
		private static readonly MessageParser<StreamerTagNumProb> _parser = new MessageParser<StreamerTagNumProb>(() => new StreamerTagNumProb());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int TagProbFieldNumber = 2;

		private static readonly FieldCodec<TagProb> _repeated_tagProb_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Myidol.TagProb>)(Cfg.Myidol.TagProb.Parser));

		private readonly RepeatedField<TagProb> tagProb_ = new RepeatedField<TagProb>();

		[DebuggerNonUserCode]
		public static MessageParser<StreamerTagNumProb> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.StreamerTagNumProb.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<TagProb> TagProb => tagProb_;

		[DebuggerNonUserCode]
		public StreamerTagNumProb()
		{
		}

		[DebuggerNonUserCode]
		public StreamerTagNumProb(StreamerTagNumProb other)
			: this()
		{
			num_ = other.num_;
			tagProb_ = ((RepeatedField<Cfg.Myidol.TagProb>)(other.tagProb_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StreamerTagNumProb Clone()
		{
			return new StreamerTagNumProb(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.StreamerTagNumProb)(this)).Equals((Cfg.Myidol.StreamerTagNumProb)(other as StreamerTagNumProb));
		}

		[DebuggerNonUserCode]
		public bool Equals(StreamerTagNumProb other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Myidol.StreamerTagNumProb)(this)).Num == ((Cfg.Myidol.StreamerTagNumProb)(other)).Num) ? 4 : 6);
					break;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 4:
					num = (((RepeatedField<Cfg.Myidol.TagProb>)(tagProb_)).Equals((RepeatedField<Cfg.Myidol.TagProb>)(other.tagProb_)) ? 3 : 0);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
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
					if (((Cfg.Myidol.StreamerTagNumProb)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 2:
					num2 ^= ((Cfg.Myidol.StreamerTagNumProb)(this)).Num.GetHashCode();
					goto IL_0079;
				case 3:
					{
						num2 ^= tagProb_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0079:
					num = 3;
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
						goto __obf_state_694_default;
			__obf_state_694_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.StreamerTagNumProb)(this)).Num));
				goto IL_001e;
			__obf_state_694_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_694_default:
				if (((Cfg.Myidol.StreamerTagNumProb)(this)).Num != 0)
				{
					goto __obf_state_694_0;
				}
				goto IL_001e;
			__obf_state_694_3:
				{
					((RepeatedField<Cfg.Myidol.TagProb>)(tagProb_)).WriteTo(ref output, (FieldCodec<Cfg.Myidol.TagProb>)(_repeated_tagProb_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_694_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_694_3;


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
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.StreamerTagNumProb)(this)).Num))));
					goto IL_0021;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Myidol.TagProb>)(tagProb_)).CalculateSize((FieldCodec<Cfg.Myidol.TagProb>)(_repeated_tagProb_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Myidol.StreamerTagNumProb)(this)).Num != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0021;
					}
					IL_0021:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StreamerTagNumProb other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_695_default;
			__obf_state_695_0:
				((Cfg.Myidol.StreamerTagNumProb)(this)).Num = (((Cfg.Myidol.StreamerTagNumProb)(other)).Num);
				goto IL_001c;
			__obf_state_695_default:
				if (((Cfg.Myidol.StreamerTagNumProb)(other)).Num != 0)
				{
					goto __obf_state_695_0;
				}
				goto IL_001c;
			__obf_state_695_2:
				{
					((RepeatedField<Cfg.Myidol.TagProb>)(tagProb_)).Add((IEnumerable<Cfg.Myidol.TagProb>)(other.tagProb_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_695_2;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)18) ? 2 : 0);
						continue;
					case 1:
						((Cfg.Myidol.StreamerTagNumProb)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((RepeatedField<Cfg.Myidol.TagProb>)(tagProb_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Myidol.TagProb>)(_repeated_tagProb_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
