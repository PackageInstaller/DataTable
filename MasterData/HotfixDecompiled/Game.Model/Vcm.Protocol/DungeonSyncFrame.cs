namespace Vcm.Protocol
{
	public sealed class DungeonSyncFrame : IMessage<DungeonSyncFrame>, IMessage, IEquatable<DungeonSyncFrame>, IDeepCloneable<DungeonSyncFrame>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DungeonSyncFrame> _parser = new MessageParser<DungeonSyncFrame>(() => new DungeonSyncFrame());

		private UnknownFieldSet _unknownFields;

		public const int FrameIdFieldNumber = 1;

		private int frameId_;

		public const int CmdlstFieldNumber = 2;

		private static readonly FieldCodec<DungeonSyncCmd> _repeated_cmdlst_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Vcm.Protocol.DungeonSyncCmd>)(Vcm.Protocol.DungeonSyncCmd.Parser));

		private readonly RepeatedField<DungeonSyncCmd> cmdlst_ = new RepeatedField<DungeonSyncCmd>();

		[DebuggerNonUserCode]
		public static MessageParser<DungeonSyncFrame> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Vcm.Protocol.DungeonSyncFrame.Descriptor;

		[DebuggerNonUserCode]
		public int FrameId
		{
			get
			{
				return frameId_;
			}
			set
			{
				frameId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<DungeonSyncCmd> Cmdlst => cmdlst_;

		[DebuggerNonUserCode]
		public DungeonSyncFrame()
		{
		}

		[DebuggerNonUserCode]
		public DungeonSyncFrame(DungeonSyncFrame other)
			: this()
		{
			frameId_ = other.frameId_;
			cmdlst_ = ((RepeatedField<Vcm.Protocol.DungeonSyncCmd>)(other.cmdlst_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DungeonSyncFrame Clone()
		{
			return new DungeonSyncFrame(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Vcm.Protocol.DungeonSyncFrame)(this)).Equals((Vcm.Protocol.DungeonSyncFrame)(other as DungeonSyncFrame));
		}

		[DebuggerNonUserCode]
		public bool Equals(DungeonSyncFrame other)
		{
			int num = ((other != null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<Vcm.Protocol.DungeonSyncCmd>)(cmdlst_)).Equals((RepeatedField<Vcm.Protocol.DungeonSyncCmd>)(other.cmdlst_)) ? 3 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 7:
					num = ((((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId == ((Vcm.Protocol.DungeonSyncFrame)(other)).FrameId) ? 2 : 4);
					break;
				case 3:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId.GetHashCode()));
					goto IL_001e;
				case 0:
					num2 ^= cmdlst_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_001e:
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
						goto __obf_state_14_default;
			__obf_state_14_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId));
				goto IL_001e;
			__obf_state_14_1:
				((RepeatedField<Vcm.Protocol.DungeonSyncCmd>)(cmdlst_)).WriteTo(ref output, (FieldCodec<Vcm.Protocol.DungeonSyncCmd>)(_repeated_cmdlst_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_14_2;
				}
				return;
			__obf_state_14_default:
				if (((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId != 0)
				{
					goto __obf_state_14_0;
				}
				goto IL_001e;
			__obf_state_14_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_14_1;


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
				default:
					num2 = 0;
					if (((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0088;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ((RepeatedField<Vcm.Protocol.DungeonSyncCmd>)(cmdlst_)).CalculateSize((FieldCodec<Vcm.Protocol.DungeonSyncCmd>)(_repeated_cmdlst_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId))));
						goto IL_0088;
					}
					IL_0088:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DungeonSyncFrame other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_15_default;
			__obf_state_15_default:
				if (((Vcm.Protocol.DungeonSyncFrame)(other)).FrameId != 0)
				{
					goto __obf_state_15_2;
				}
				goto IL_0041;
			__obf_state_15_2:
				((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId = (((Vcm.Protocol.DungeonSyncFrame)(other)).FrameId);
				goto IL_0041;
			__obf_state_15_0:
				{
					((RepeatedField<Vcm.Protocol.DungeonSyncCmd>)(cmdlst_)).Add((IEnumerable<Vcm.Protocol.DungeonSyncCmd>)(other.cmdlst_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_15_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((RepeatedField<Vcm.Protocol.DungeonSyncCmd>)(cmdlst_)).AddEntriesFrom(ref input, (FieldCodec<Vcm.Protocol.DungeonSyncCmd>)(_repeated_cmdlst_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 != (uint)18) ? 3 : 5);
						continue;
					case 0:
						((Vcm.Protocol.DungeonSyncFrame)(this)).FrameId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
