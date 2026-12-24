namespace Cfg.Video
{
	public sealed class CDungeonWithVideoId : IMessage<CDungeonWithVideoId>, IMessage, IEquatable<CDungeonWithVideoId>, IDeepCloneable<CDungeonWithVideoId>, IBufferMessage
	{
		private static readonly MessageParser<CDungeonWithVideoId> _parser = new MessageParser<CDungeonWithVideoId>(() => new CDungeonWithVideoId());

		private UnknownFieldSet _unknownFields;

		public const int DUNGEONIDFieldNumber = 1;

		private int dUNGEONID_;

		public const int VIDEOIDLISTFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_vIDEOIDLIST_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> vIDEOIDLIST_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CDungeonWithVideoId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVideoReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CDungeonWithVideoId.Descriptor;

		[DebuggerNonUserCode]
		public int DUNGEONID
		{
			get
			{
				return dUNGEONID_;
			}
			set
			{
				dUNGEONID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> VIDEOIDLIST => vIDEOIDLIST_;

		[DebuggerNonUserCode]
		public CDungeonWithVideoId()
		{
		}

		[DebuggerNonUserCode]
		public CDungeonWithVideoId(CDungeonWithVideoId other)
			: this()
		{
			dUNGEONID_ = other.dUNGEONID_;
			vIDEOIDLIST_ = ((RepeatedField<int>)(other.vIDEOIDLIST_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDungeonWithVideoId Clone()
		{
			return new CDungeonWithVideoId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CDungeonWithVideoId)(this)).Equals((CDungeonWithVideoId)(other as CDungeonWithVideoId));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDungeonWithVideoId other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other == this) ? 2 : 4);
					break;
				case 4:
					num = ((((CDungeonWithVideoId)(this)).DUNGEONID != ((CDungeonWithVideoId)(other)).DUNGEONID) ? 7 : 6);
					break;
				case 6:
					num = ((!((RepeatedField<int>)(vIDEOIDLIST_)).Equals((RepeatedField<int>)(other.vIDEOIDLIST_))) ? 0 : 1);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CDungeonWithVideoId)(this)).DUNGEONID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008a;
				case 0:
					num2 ^= vIDEOIDLIST_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((CDungeonWithVideoId)(this)).DUNGEONID.GetHashCode();
					goto IL_008a;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008a:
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
						goto __obf_state_34_default;
			__obf_state_34_1:
				((RepeatedField<int>)(vIDEOIDLIST_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_vIDEOIDLIST_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_34_2;
				}
				return;
			__obf_state_34_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDungeonWithVideoId)(this)).DUNGEONID));
				goto IL_008d;
			__obf_state_34_default:
				if (((CDungeonWithVideoId)(this)).DUNGEONID != 0)
				{
					goto __obf_state_34_0;
				}
				goto IL_008d;
			__obf_state_34_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008d:
				goto __obf_state_34_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((RepeatedField<int>)(vIDEOIDLIST_)).CalculateSize((FieldCodec<int>)(_repeated_vIDEOIDLIST_codec));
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
					num2 = 0;
					if (((CDungeonWithVideoId)(this)).DUNGEONID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004b;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CDungeonWithVideoId)(this)).DUNGEONID))));
						goto IL_004b;
					}
					IL_004b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDungeonWithVideoId other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_35_default;
			__obf_state_35_default:
				if (((CDungeonWithVideoId)(other)).DUNGEONID != 0)
				{
					goto __obf_state_35_1;
				}
				goto IL_0044;
			__obf_state_35_1:
				((CDungeonWithVideoId)(this)).DUNGEONID = (((CDungeonWithVideoId)(other)).DUNGEONID);
				goto IL_0044;
			__obf_state_35_2:
				{
					((RepeatedField<int>)(vIDEOIDLIST_)).Add((IEnumerable<int>)(other.vIDEOIDLIST_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_35_2;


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
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 3:
						if (num2 != (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_0076;
					case 2:
						((CDungeonWithVideoId)(this)).DUNGEONID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 0:
						if (num2 != (uint)18)
						{
							num = 4;
							continue;
						}
						goto IL_0076;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						{
							((RepeatedField<int>)(vIDEOIDLIST_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_vIDEOIDLIST_codec));
							break;
						}
						IL_0076:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
