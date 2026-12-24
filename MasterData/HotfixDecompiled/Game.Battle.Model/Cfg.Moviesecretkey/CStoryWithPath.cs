namespace Cfg.Moviesecretkey
{
	public sealed class CStoryWithPath : IMessage<CStoryWithPath>, IMessage, IEquatable<CStoryWithPath>, IDeepCloneable<CStoryWithPath>, IBufferMessage
	{
		private static readonly MessageParser<CStoryWithPath> _parser = new MessageParser<CStoryWithPath>(() => new CStoryWithPath());

		private UnknownFieldSet _unknownFields;

		public const int STORYIDFieldNumber = 1;

		private int sTORYID_;

		public const int PATHLISTFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_pATHLIST_codec = FieldCodec.ForString(((uint)18));

		private readonly RepeatedField<string> pATHLIST_ = new RepeatedField<string>();

		[DebuggerNonUserCode]
		public static MessageParser<CStoryWithPath> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMoviesecretkeyReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CStoryWithPath.Descriptor;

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
		public RepeatedField<string> PATHLIST => pATHLIST_;

		[DebuggerNonUserCode]
		public CStoryWithPath()
		{
		}

		[DebuggerNonUserCode]
		public CStoryWithPath(CStoryWithPath other)
			: this()
		{
			sTORYID_ = other.sTORYID_;
			pATHLIST_ = ((RepeatedField<string>)(other.pATHLIST_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStoryWithPath Clone()
		{
			return new CStoryWithPath(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CStoryWithPath)(this)).Equals((CStoryWithPath)(other as CStoryWithPath));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStoryWithPath other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 6 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((CStoryWithPath)(this)).STORYID == ((CStoryWithPath)(other)).STORYID) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<string>)(pATHLIST_)).Equals((RepeatedField<string>)(other.pATHLIST_))) ? 5 : 7);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((CStoryWithPath)(this)).STORYID.GetHashCode();
					goto IL_002e;
				default:
					num2 = 1;
					if (((CStoryWithPath)(this)).STORYID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 3:
					{
						num2 ^= pATHLIST_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_002e:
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
						goto __obf_state_702_default;
			__obf_state_702_default:
				if (((CStoryWithPath)(this)).STORYID != 0)
				{
					goto __obf_state_702_0;
				}
				goto IL_0065;
			__obf_state_702_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CStoryWithPath)(this)).STORYID));
				goto IL_0065;
			__obf_state_702_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_702_3:
				{
					((RepeatedField<string>)(pATHLIST_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_pATHLIST_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_702_1;
					}
					return;
				}
			IL_0065:
				goto __obf_state_702_3;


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
				case 3:
					num2 += ((RepeatedField<string>)(pATHLIST_)).CalculateSize((FieldCodec<string>)(_repeated_pATHLIST_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CStoryWithPath)(this)).STORYID));
					goto IL_0021;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((CStoryWithPath)(this)).STORYID != 0)
						{
							num = 2;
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
		public void MergeFrom(CStoryWithPath other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_703_default;
			__obf_state_703_default:
				if (((CStoryWithPath)(other)).STORYID != 0)
				{
					goto __obf_state_703_2;
				}
				goto IL_0058;
			__obf_state_703_2:
				((CStoryWithPath)(this)).STORYID = (((CStoryWithPath)(other)).STORYID);
				goto IL_0058;
			__obf_state_703_0:
				{
					((RepeatedField<string>)(pATHLIST_)).Add((IEnumerable<string>)(other.pATHLIST_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_703_0;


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
						((RepeatedField<string>)(pATHLIST_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_pATHLIST_codec));
						break;
					case 2:
						num = ((num2 == (uint)18) ? 3 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						((CStoryWithPath)(this)).STORYID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
