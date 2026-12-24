namespace Cfg.Video
{
	public sealed class CStoryWithVideoId : IMessage<CStoryWithVideoId>, IMessage, IEquatable<CStoryWithVideoId>, IDeepCloneable<CStoryWithVideoId>, IBufferMessage
	{
		private static readonly MessageParser<CStoryWithVideoId> _parser = new MessageParser<CStoryWithVideoId>(() => new CStoryWithVideoId());

		private UnknownFieldSet _unknownFields;

		public const int STORYIDFieldNumber = 1;

		private int sTORYID_;

		public const int VIDEOIDLISTFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_vIDEOIDLIST_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> vIDEOIDLIST_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CStoryWithVideoId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVideoReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CStoryWithVideoId.Descriptor;

		[DebuggerNonUserCode]
		public int STORYID
		{
			get
			{
				return sTORYID_;
			}
			set
			{
				sTORYID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> VIDEOIDLIST => vIDEOIDLIST_;

		[DebuggerNonUserCode]
		public CStoryWithVideoId()
		{
		}

		[DebuggerNonUserCode]
		public CStoryWithVideoId(CStoryWithVideoId other)
			: this()
		{
			sTORYID_ = other.sTORYID_;
			vIDEOIDLIST_ = ((RepeatedField<int>)(other.vIDEOIDLIST_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStoryWithVideoId Clone()
		{
			return new CStoryWithVideoId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CStoryWithVideoId)(this)).Equals((CStoryWithVideoId)(other as CStoryWithVideoId));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStoryWithVideoId other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<int>)(vIDEOIDLIST_)).Equals((RepeatedField<int>)(other.vIDEOIDLIST_))) ? 7 : 2);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 0 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((CStoryWithVideoId)(this)).STORYID == ((CStoryWithVideoId)(other)).STORYID) ? 5 : 6);
					break;
				case 2:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((CStoryWithVideoId)(this)).STORYID.GetHashCode()));
					goto IL_009a;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((CStoryWithVideoId)(this)).STORYID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009a;
				case 2:
					{
						num2 ^= vIDEOIDLIST_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_009a:
					num = 2;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RepeatedField<int>)(vIDEOIDLIST_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_vIDEOIDLIST_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CStoryWithVideoId)(this)).STORYID));
					break;
				default:
					if (((CStoryWithVideoId)(this)).STORYID != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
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
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CStoryWithVideoId)(this)).STORYID))));
					goto IL_001e;
				default:
					num2 = 0;
					if (((CStoryWithVideoId)(this)).STORYID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += ((RepeatedField<int>)(vIDEOIDLIST_)).CalculateSize((FieldCodec<int>)(_repeated_vIDEOIDLIST_codec));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStoryWithVideoId other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_36_default;
			__obf_state_36_default:
				if (((CStoryWithVideoId)(other)).STORYID != 0)
				{
					goto __obf_state_36_2;
				}
				goto IL_0039;
			__obf_state_36_2:
				((CStoryWithVideoId)(this)).STORYID = (((CStoryWithVideoId)(other)).STORYID);
				goto IL_0039;
			__obf_state_36_1:
				{
					((RepeatedField<int>)(vIDEOIDLIST_)).Add((IEnumerable<int>)(other.vIDEOIDLIST_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_36_1;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_00ee;
					case 2:
						((RepeatedField<int>)(vIDEOIDLIST_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_vIDEOIDLIST_codec));
						break;
					case 0:
						((CStoryWithVideoId)(this)).STORYID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 != (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_00ee;
					default:
						{
							num = ((num2 != (uint)8) ? 6 : 0);
							continue;
						}
						IL_00ee:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
