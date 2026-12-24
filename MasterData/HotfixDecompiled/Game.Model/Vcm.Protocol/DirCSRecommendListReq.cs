namespace Vcm.Protocol
{
	public sealed class DirCSRecommendListReq : IMessage<DirCSRecommendListReq>, IMessage, IEquatable<DirCSRecommendListReq>, IDeepCloneable<DirCSRecommendListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSRecommendListReq> _parser = new MessageParser<DirCSRecommendListReq>(() => new DirCSRecommendListReq());

		private UnknownFieldSet _unknownFields;

		public const int ClientVersionFieldNumber = 1;

		private uint clientVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSRecommendListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSRecommendListReq.Descriptor;

		[DebuggerNonUserCode]
		public uint ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSRecommendListReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSRecommendListReq(DirCSRecommendListReq other)
			: this()
		{
			clientVersion_ = other.clientVersion_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSRecommendListReq Clone()
		{
			return new DirCSRecommendListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSRecommendListReq)(this)).Equals((DirCSRecommendListReq)(other as DirCSRecommendListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSRecommendListReq other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 5:
					num = ((((DirCSRecommendListReq)(this)).ClientVersion != ((DirCSRecommendListReq)(other)).ClientVersion) ? 1 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				default:
					num2 = 1;
					if (((DirCSRecommendListReq)(this)).ClientVersion != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006b;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((DirCSRecommendListReq)(this)).ClientVersion.GetHashCode();
					goto IL_006b;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_006b:
					num = 0;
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
						goto __obf_state_311_default;
			__obf_state_311_default:
				if (((DirCSRecommendListReq)(this)).ClientVersion != 0)
				{
					goto __obf_state_311_1;
				}
				goto IL_001e;
			__obf_state_311_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_311_0:
				if (_unknownFields != null)
				{
					goto __obf_state_311_3;
				}
				return;
			__obf_state_311_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirCSRecommendListReq)(this)).ClientVersion));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_311_0;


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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((DirCSRecommendListReq)(this)).ClientVersion))))));
					goto IL_002b;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((DirCSRecommendListReq)(this)).ClientVersion != 0)
						{
							num = 1;
							continue;
						}
						goto IL_002b;
					}
					IL_002b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSRecommendListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_312_default;
			__obf_state_312_default:
				if (((DirCSRecommendListReq)(other)).ClientVersion != 0)
				{
					goto __obf_state_312_2;
				}
				goto IL_0043;
			__obf_state_312_2:
				((DirCSRecommendListReq)(this)).ClientVersion = (((DirCSRecommendListReq)(other)).ClientVersion);
				goto IL_0043;
			__obf_state_312_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0043:
				goto __obf_state_312_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((DirCSRecommendListReq)(this)).ClientVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
