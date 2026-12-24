namespace Vcm.Protocol
{
	public sealed class ServerFrameData : IMessage<ServerFrameData>, IMessage, IEquatable<ServerFrameData>, IDeepCloneable<ServerFrameData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ServerFrameData> _parser = new MessageParser<ServerFrameData>(() => new ServerFrameData());

		private UnknownFieldSet _unknownFields;

		public const int DataFieldNumber = 1;

		private ClientFrameData data_;

		public const int SegmentIdxFieldNumber = 2;

		private int segmentIdx_;

		public const int VerifyFrameDataNodeIdFieldNumber = 3;

		private ulong verifyFrameDataNodeId_;

		public const int ClientSegmentsFieldNumber = 4;

		private static readonly FieldCodec<FrameDataSegment> _repeated_clientSegments_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<FrameDataSegment>)(FrameDataSegment.Parser));

		private readonly RepeatedField<FrameDataSegment> clientSegments_;

		[DebuggerNonUserCode]
		public static MessageParser<ServerFrameData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[66];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ServerFrameData.Descriptor;

		[DebuggerNonUserCode]
		public ClientFrameData Data
		{
			get
			{
				return data_;
			}
			set
			{
				data_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SegmentIdx
		{
			get
			{
				return segmentIdx_;
			}
			set
			{
				segmentIdx_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong VerifyFrameDataNodeId
		{
			get
			{
				return verifyFrameDataNodeId_;
			}
			set
			{
				verifyFrameDataNodeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FrameDataSegment> ClientSegments => clientSegments_;

		[DebuggerNonUserCode]
		public ServerFrameData()
		{
			clientSegments_ = new RepeatedField<FrameDataSegment>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ServerFrameData(ServerFrameData other)
		{
			int num = 3;
			ServerFrameData serverFrameData3 = default;
			ServerFrameData serverFrameData = default;
			object obj = default;
			while (true)
			{
				ServerFrameData serverFrameData2;
				object obj2;
				switch (num)
				{
				case 0:
					serverFrameData2 = serverFrameData3;
					obj2 = ((ClientFrameData)(other.data_)).Clone();
					goto IL_0060;
				case 1:
					serverFrameData2 = serverFrameData3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						serverFrameData.data_ = (ClientFrameData)obj;
						segmentIdx_ = other.segmentIdx_;
						verifyFrameDataNodeId_ = other.verifyFrameDataNodeId_;
						clientSegments_ = ((RepeatedField<FrameDataSegment>)(other.clientSegments_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					serverFrameData = serverFrameData2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.data_ == null)
				{
					serverFrameData3 = this;
					num = 1;
				}
				else
				{
					serverFrameData3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ServerFrameData Clone()
		{
			return new ServerFrameData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ServerFrameData)(this)).Equals((ServerFrameData)(other as ServerFrameData));
		}

		[DebuggerNonUserCode]
		public bool Equals(ServerFrameData other)
		{
			int num = ((other != null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((ServerFrameData)(this)).Data, ((ServerFrameData)(other)).Data)) ? 7 : 11);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
					num = ((((ServerFrameData)(this)).SegmentIdx != ((ServerFrameData)(other)).SegmentIdx) ? 10 : 9);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = (((RepeatedField<FrameDataSegment>)(clientSegments_)).Equals((RepeatedField<FrameDataSegment>)(other.clientSegments_)) ? 1 : 8);
					break;
				case 9:
					num = ((((ServerFrameData)(this)).VerifyFrameDataNodeId != ((ServerFrameData)(other)).VerifyFrameDataNodeId) ? 0 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				case 6:
					num = ((other != this) ? 3 : 2);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (data_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0100;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ServerFrameData)(this)).VerifyFrameDataNodeId.GetHashCode()));
					goto IL_00bc;
				case 4:
					num2 ^= ((ServerFrameData)(this)).Data.GetHashCode();
					goto IL_0100;
				case 0:
					if (((ServerFrameData)(this)).SegmentIdx != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00dd;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((ServerFrameData)(this)).SegmentIdx.GetHashCode();
					goto IL_00dd;
				case 3:
					num2 = ExprUtility.Xor((num2), (clientSegments_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					{
						if (((ServerFrameData)(this)).VerifyFrameDataNodeId != 0L)
						{
							num = 5;
							continue;
						}
						goto IL_00bc;
					}
					IL_00bc:
					num = 3;
					continue;
					IL_0100:
					num = 0;
					continue;
					IL_00dd:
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
						goto __obf_state_146_default;
			__obf_state_146_default:
				if (data_ != null)
				{
					goto __obf_state_146_6;
				}
				goto IL_00f2;
			__obf_state_146_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ServerFrameData)(this)).Data));
				goto IL_00f2;
			__obf_state_146_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_146_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ServerFrameData)(this)).SegmentIdx));
				goto IL_00fd;
			__obf_state_146_4:
				if (((ServerFrameData)(this)).SegmentIdx != 0)
				{
					goto __obf_state_146_2;
				}
				goto IL_00fd;
			__obf_state_146_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ServerFrameData)(this)).VerifyFrameDataNodeId));
				goto IL_0074;
			__obf_state_146_0:
				((RepeatedField<FrameDataSegment>)(clientSegments_)).WriteTo(ref output, (FieldCodec<FrameDataSegment>)(_repeated_clientSegments_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_146_3;
				}
				return;
			__obf_state_146_1:
				{
					if (((ServerFrameData)(this)).VerifyFrameDataNodeId != 0L)
					{
						goto __obf_state_146_5;
					}
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_146_0;
			IL_00f2:
				goto __obf_state_146_4;
			IL_00fd:
				goto __obf_state_146_1;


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
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ServerFrameData)(this)).VerifyFrameDataNodeId));
					goto IL_00bb;
				default:
					num2 = 0;
					if (data_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					if (((ServerFrameData)(this)).VerifyFrameDataNodeId != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00bb;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ServerFrameData)(this)).Data))));
					goto IL_002e;
				case 6:
					if (((ServerFrameData)(this)).SegmentIdx != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0119;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ServerFrameData)(this)).SegmentIdx))));
					goto IL_0119;
				case 2:
					{
						num2 += ((RepeatedField<FrameDataSegment>)(clientSegments_)).CalculateSize((FieldCodec<FrameDataSegment>)(_repeated_clientSegments_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00bb:
					num = 2;
					continue;
					IL_002e:
					num = 6;
					continue;
					IL_0119:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ServerFrameData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_147_default;
			__obf_state_147_6:
				((ServerFrameData)(this)).Data = (ClientFrameData)(new ClientFrameData());
				goto IL_0034;
			__obf_state_147_7:
				if (data_ == null)
				{
					goto __obf_state_147_6;
				}
				goto IL_0034;
			__obf_state_147_2:
				if (((ServerFrameData)(other)).VerifyFrameDataNodeId != 0L)
				{
					goto __obf_state_147_8;
				}
				goto IL_005e;
			__obf_state_147_8:
				((ServerFrameData)(this)).VerifyFrameDataNodeId = (((ServerFrameData)(other)).VerifyFrameDataNodeId);
				goto IL_005e;
			__obf_state_147_default:
				if (other.data_ != null)
				{
					goto __obf_state_147_7;
				}
				goto IL_0114;
			__obf_state_147_1:
				if (((ServerFrameData)(other)).SegmentIdx != 0)
				{
					goto __obf_state_147_4;
				}
				goto IL_011f;
			__obf_state_147_5:
				((ClientFrameData)(((ServerFrameData)(this)).Data)).MergeFrom((ClientFrameData)(((ServerFrameData)(other)).Data));
				goto IL_0114;
			__obf_state_147_4:
				((ServerFrameData)(this)).SegmentIdx = (((ServerFrameData)(other)).SegmentIdx);
				goto IL_011f;
			__obf_state_147_0:
				{
					((RepeatedField<FrameDataSegment>)(clientSegments_)).Add((IEnumerable<FrameDataSegment>)(other.clientSegments_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011f:
				goto __obf_state_147_2;
			IL_0034:
				goto __obf_state_147_5;
			IL_0114:
				goto __obf_state_147_1;
			IL_005e:
				goto __obf_state_147_0;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ServerFrameData)(this)).Data));
						break;
					case 11:
						((ServerFrameData)(this)).VerifyFrameDataNodeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 11 : 6);
						continue;
					case 3:
						if (data_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0104;
					case 12:
						((RepeatedField<FrameDataSegment>)(clientSegments_)).AddEntriesFrom(ref input, (FieldCodec<FrameDataSegment>)(_repeated_clientSegments_codec));
						break;
					case 0:
						((ServerFrameData)(this)).SegmentIdx = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)(10)) ? 3 : 8);
						continue;
					case 5:
						((ServerFrameData)(this)).Data = (ClientFrameData)(new ClientFrameData());
						goto IL_0104;
					default:
						num = ((num2 > (uint)16) ? 2 : 4);
						continue;
					case 8:
						if (num2 == (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_006a;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 == (uint)34)
						{
							num = 12;
							continue;
						}
						goto IL_006a;
					case 7:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 9;
								continue;
							}
							return;
						}
						IL_006a:
						num = 10;
						continue;
						IL_0104:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
