namespace Vcm.Protocol
{
	public sealed class DungeonRecord : IMessage<DungeonRecord>, IMessage, IEquatable<DungeonRecord>, IDeepCloneable<DungeonRecord>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DungeonRecord> _parser = new MessageParser<DungeonRecord>(() => new DungeonRecord());

		private UnknownFieldSet _unknownFields;

		public const int ParamFieldNumber = 1;

		private DungeonParam param_;

		public const int FramelstFieldNumber = 2;

		private static readonly FieldCodec<DungeonSyncFrame> _repeated_framelst_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Vcm.Protocol.DungeonSyncFrame>)(Vcm.Protocol.DungeonSyncFrame.Parser));

		private readonly RepeatedField<DungeonSyncFrame> framelst_;

		public const int AppVerFieldNumber = 3;

		private uint appVer_;

		public const int ResVerFieldNumber = 4;

		private uint resVer_;

		public const int HashCodeFieldNumber = 5;

		private ulong hashCode_;

		[DebuggerNonUserCode]
		public static MessageParser<DungeonRecord> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Vcm.Protocol.DungeonRecord.Descriptor;

		[DebuggerNonUserCode]
		public DungeonParam Param
		{
			get
			{
				return param_;
			}
			set
			{
				param_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<DungeonSyncFrame> Framelst => framelst_;

		[DebuggerNonUserCode]
		public uint AppVer
		{
			get
			{
				return appVer_;
			}
			set
			{
				appVer_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ResVer
		{
			get
			{
				return resVer_;
			}
			set
			{
				resVer_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong HashCode
		{
			get
			{
				return hashCode_;
			}
			set
			{
				hashCode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DungeonRecord()
		{
			framelst_ = new RepeatedField<DungeonSyncFrame>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public DungeonRecord(DungeonRecord other)
		{
			int num = 2;
			DungeonRecord dungeonRecord2 = default;
			DungeonRecord dungeonRecord = default;
			object obj = default;
			while (true)
			{
				DungeonRecord dungeonRecord3;
				object obj2;
				switch (num)
				{
				case 1:
					dungeonRecord3 = dungeonRecord2;
					obj2 = ((DungeonParam)(other.param_)).Clone();
					goto IL_0060;
				case 3:
					dungeonRecord3 = dungeonRecord2;
					obj2 = null;
					goto IL_0060;
				default:
					this..ctor();
					if (other.param_ == null)
					{
						dungeonRecord2 = this;
						num = 3;
					}
					else
					{
						dungeonRecord2 = this;
						num = 1;
					}
					break;
				case 0:
					{
						dungeonRecord.param_ = (DungeonParam)obj;
						framelst_ = ((RepeatedField<Vcm.Protocol.DungeonSyncFrame>)(other.framelst_)).Clone();
						appVer_ = other.appVer_;
						resVer_ = other.resVer_;
						hashCode_ = other.hashCode_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					dungeonRecord = dungeonRecord3;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public DungeonRecord Clone()
		{
			return new DungeonRecord(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Vcm.Protocol.DungeonRecord)(this)).Equals((Vcm.Protocol.DungeonRecord)(other as DungeonRecord));
		}

		[DebuggerNonUserCode]
		public bool Equals(DungeonRecord other)
		{
			int num = ((other != null) ? 11 : 9);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((!((RepeatedField<Vcm.Protocol.DungeonSyncFrame>)(framelst_)).Equals((RepeatedField<Vcm.Protocol.DungeonSyncFrame>)(other.framelst_))) ? 8 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 12:
					num = ((((Vcm.Protocol.DungeonRecord)(this)).ResVer != ((Vcm.Protocol.DungeonRecord)(other)).ResVer) ? 2 : 7);
					break;
				case 7:
					num = ((((Vcm.Protocol.DungeonRecord)(this)).HashCode == ((Vcm.Protocol.DungeonRecord)(other)).HashCode) ? 10 : 4);
					break;
				case 11:
					num = ((other == this) ? 3 : 6);
					break;
				case 6:
					num = (object.Equals(((Vcm.Protocol.DungeonRecord)(this)).Param, ((Vcm.Protocol.DungeonRecord)(other)).Param) ? 13 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((((Vcm.Protocol.DungeonRecord)(this)).AppVer == ((Vcm.Protocol.DungeonRecord)(other)).AppVer) ? 12 : 5);
					break;
				case 10:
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
				case 4:
					num2 ^= framelst_.GetHashCode();
					if (((Vcm.Protocol.DungeonRecord)(this)).AppVer != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01a3;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (param_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0036;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Vcm.Protocol.DungeonRecord)(this)).ResVer.GetHashCode()));
					goto IL_004e;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Vcm.Protocol.DungeonRecord)(this)).AppVer.GetHashCode()));
					goto IL_01a3;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((Vcm.Protocol.DungeonRecord)(this)).HashCode != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_00b1;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Vcm.Protocol.DungeonRecord)(this)).Param.GetHashCode()));
					goto IL_0036;
				case 5:
					if (((Vcm.Protocol.DungeonRecord)(this)).ResVer != 0)
					{
						num = 8;
						continue;
					}
					goto IL_004e;
				case 9:
					{
						num2 = ExprUtility.Xor((num2), (((Vcm.Protocol.DungeonRecord)(this)).HashCode.GetHashCode()));
						goto IL_00b1;
					}
					IL_01a3:
					num = 5;
					continue;
					IL_0036:
					num = 4;
					continue;
					IL_00b1:
					num = 7;
					continue;
					IL_004e:
					num = 1;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((Vcm.Protocol.DungeonRecord)(this)).ResVer));
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((Vcm.Protocol.DungeonRecord)(this)).HashCode));
					goto IL_00d0;
				case 4:
					if (((Vcm.Protocol.DungeonRecord)(this)).HashCode != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_00d0;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((Vcm.Protocol.DungeonRecord)(this)).AppVer));
					goto IL_01aa;
				case 8:
					((RepeatedField<Vcm.Protocol.DungeonSyncFrame>)(framelst_)).WriteTo(ref output, (FieldCodec<Vcm.Protocol.DungeonSyncFrame>)(_repeated_framelst_codec));
					if (((Vcm.Protocol.DungeonRecord)(this)).AppVer != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01aa;
				case 9:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Vcm.Protocol.DungeonRecord)(this)).Param));
					goto IL_0039;
				case 2:
					if (((Vcm.Protocol.DungeonRecord)(this)).ResVer != 0)
					{
						num = 7;
						continue;
					}
					break;
				default:
					{
						if (param_ != null)
						{
							num = 9;
							continue;
						}
						goto IL_0039;
					}
					IL_00d0:
					num = 0;
					continue;
					IL_0039:
					num = 8;
					continue;
					IL_01aa:
					num = 2;
					continue;
				}
				num = 4;
			}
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
				case 6:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Vcm.Protocol.DungeonSyncFrame>)(framelst_)).CalculateSize((FieldCodec<Vcm.Protocol.DungeonSyncFrame>)(_repeated_framelst_codec))));
					if (((Vcm.Protocol.DungeonRecord)(this)).AppVer != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((Vcm.Protocol.DungeonRecord)(this)).ResVer));
					goto IL_01ff;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Vcm.Protocol.DungeonRecord)(this)).Param))))));
					goto IL_009f;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((Vcm.Protocol.DungeonRecord)(this)).HashCode))));
					goto IL_01c8;
				default:
					num2 = 0;
					if (param_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_009f;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((Vcm.Protocol.DungeonRecord)(this)).AppVer))));
					goto IL_0046;
				case 2:
					if (((Vcm.Protocol.DungeonRecord)(this)).HashCode != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_01c8;
				case 5:
					{
						if (((Vcm.Protocol.DungeonRecord)(this)).ResVer != 0)
						{
							num = 4;
							continue;
						}
						goto IL_01ff;
					}
					IL_0046:
					num = 5;
					continue;
					IL_01c8:
					num = 6;
					continue;
					IL_009f:
					num = 1;
					continue;
					IL_01ff:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DungeonRecord other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_13_default;
			__obf_state_13_5:
				((Vcm.Protocol.DungeonRecord)(this)).Param = (DungeonParam)(new DungeonParam());
				goto IL_0087;
			__obf_state_13_8:
				((Vcm.Protocol.DungeonRecord)(this)).AppVer = (((Vcm.Protocol.DungeonRecord)(other)).AppVer);
				goto IL_0178;
			__obf_state_13_3:
				if (((Vcm.Protocol.DungeonRecord)(other)).ResVer != 0)
				{
					goto __obf_state_13_7;
				}
				goto IL_0042;
			__obf_state_13_default:
				if (other.param_ != null)
				{
					goto __obf_state_13_2;
				}
				goto IL_0052;
			__obf_state_13_1:
				((RepeatedField<Vcm.Protocol.DungeonSyncFrame>)(framelst_)).Add((IEnumerable<Vcm.Protocol.DungeonSyncFrame>)(other.framelst_));
				if (((Vcm.Protocol.DungeonRecord)(other)).AppVer != 0)
				{
					goto __obf_state_13_8;
				}
				goto IL_0178;
			__obf_state_13_4:
				((DungeonParam)(((Vcm.Protocol.DungeonRecord)(this)).Param)).MergeFrom((DungeonParam)(((Vcm.Protocol.DungeonRecord)(other)).Param));
				goto IL_0052;
			__obf_state_13_7:
				((Vcm.Protocol.DungeonRecord)(this)).ResVer = (((Vcm.Protocol.DungeonRecord)(other)).ResVer);
				goto IL_0042;
			__obf_state_13_2:
				if (param_ == null)
				{
					goto __obf_state_13_5;
				}
				goto IL_0087;
			__obf_state_13_9:
				((Vcm.Protocol.DungeonRecord)(this)).HashCode = (((Vcm.Protocol.DungeonRecord)(other)).HashCode);
				goto IL_00b7;
			__obf_state_13_6:
				if (((Vcm.Protocol.DungeonRecord)(other)).HashCode != 0L)
				{
					goto __obf_state_13_9;
				}
				goto IL_00b7;
			__obf_state_13_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_13_6;
			IL_00b7:
				goto __obf_state_13_10;
			IL_0178:
				goto __obf_state_13_3;
			IL_0052:
				goto __obf_state_13_1;
			IL_0087:
				goto __obf_state_13_4;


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
					case 12:
						((RepeatedField<Vcm.Protocol.DungeonSyncFrame>)(framelst_)).AddEntriesFrom(ref input, (FieldCodec<Vcm.Protocol.DungeonSyncFrame>)(_repeated_framelst_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 6);
						continue;
					case 7:
						((Vcm.Protocol.DungeonRecord)(this)).HashCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 6:
						num = ((num2 != (uint)32) ? 2 : 13);
						continue;
					case 2:
						if (num2 == (uint)(40))
						{
							num = 7;
							continue;
						}
						goto IL_01a7;
					case 11:
						((Vcm.Protocol.DungeonRecord)(this)).Param = (DungeonParam)(new DungeonParam());
						goto IL_0105;
					case 8:
						if (param_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_0105;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Vcm.Protocol.DungeonRecord)(this)).Param));
						break;
					case 9:
						((Vcm.Protocol.DungeonRecord)(this)).AppVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 5:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 8 : 10);
						continue;
					case 13:
						((Vcm.Protocol.DungeonRecord)(this)).ResVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 10:
						if (num2 != (uint)18)
						{
							goto IL_01a7;
						}
						num = 12;
						continue;
					default:
						{
							num = ((num2 <= (uint)18) ? 5 : 4);
							continue;
						}
						IL_0105:
						num = 0;
						continue;
						IL_01a7:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
