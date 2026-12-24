namespace Vcm.Protocol
{
	public sealed class DungeonSyncCmd : IMessage<DungeonSyncCmd>, IMessage, IEquatable<DungeonSyncCmd>, IDeepCloneable<DungeonSyncCmd>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DungeonSyncCmd> _parser = new MessageParser<DungeonSyncCmd>(() => new DungeonSyncCmd());

		private UnknownFieldSet _unknownFields;

		public const int VkeyFieldNumber = 1;

		private int vkey_;

		public const int PlayerIdFieldNumber = 2;

		private int playerId_;

		public const int ClientFrameIdFieldNumber = 3;

		private int clientFrameId_;

		public const int ArgsFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_args_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> args_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<DungeonSyncCmd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Vcm.Protocol.DungeonSyncCmd.Descriptor;

		[DebuggerNonUserCode]
		public int Vkey
		{
			get
			{
				return vkey_;
			}
			set
			{
				vkey_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlayerId
		{
			get
			{
				return playerId_;
			}
			set
			{
				playerId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ClientFrameId
		{
			get
			{
				return clientFrameId_;
			}
			set
			{
				clientFrameId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> Args => args_;

		[DebuggerNonUserCode]
		public DungeonSyncCmd()
		{
		}

		[DebuggerNonUserCode]
		public DungeonSyncCmd(DungeonSyncCmd other)
			: this()
		{
			vkey_ = other.vkey_;
			playerId_ = other.playerId_;
			clientFrameId_ = other.clientFrameId_;
			args_ = ((RepeatedField<int>)(other.args_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DungeonSyncCmd Clone()
		{
			return new DungeonSyncCmd(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Vcm.Protocol.DungeonSyncCmd)(this)).Equals((Vcm.Protocol.DungeonSyncCmd)(other as DungeonSyncCmd));
		}

		[DebuggerNonUserCode]
		public bool Equals(DungeonSyncCmd other)
		{
			int num = ((other != null) ? 9 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId != ((Vcm.Protocol.DungeonSyncCmd)(other)).ClientFrameId) ? 10 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId != ((Vcm.Protocol.DungeonSyncCmd)(other)).PlayerId) ? 3 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other != this) ? 0 : 7);
					break;
				case 10:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<int>)(args_)).Equals((RepeatedField<int>)(other.args_))) ? 8 : 11);
					break;
				case 0:
					num = ((((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey == ((Vcm.Protocol.DungeonSyncCmd)(other)).Vkey) ? 2 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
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
					num2 = ExprUtility.Xor((num2), (args_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId.GetHashCode();
					goto IL_00d6;
				case 1:
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0075;
				case 5:
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d6;
				case 4:
					num2 ^= ((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey.GetHashCode();
					goto IL_0065;
				default:
					num2 = 1;
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0065;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					{
						num2 ^= ((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId.GetHashCode();
						goto IL_0075;
					}
					IL_0065:
					num = 1;
					continue;
					IL_00d6:
					num = 3;
					continue;
					IL_0075:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RepeatedField<int>)(args_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_args_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId));
					goto IL_0110;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId));
					goto IL_0031;
				case 0:
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 6:
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0110;
				default:
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey));
						break;
					}
					IL_0110:
					num = 0;
					continue;
					IL_0031:
					num = 1;
					continue;
				}
				num = 6;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((RepeatedField<int>)(args_)).CalculateSize((FieldCodec<int>)(_repeated_args_codec));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey));
					goto IL_0184;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId))));
					goto IL_013e;
				default:
					num2 = 0;
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0184;
				case 5:
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b2;
				case 0:
					if (((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_013e;
				case 3:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId))));
						goto IL_00b2;
					}
					IL_0184:
					num = 5;
					continue;
					IL_00b2:
					num = 0;
					continue;
					IL_013e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DungeonSyncCmd other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_16_default;
			__obf_state_16_5:
				((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey = (((Vcm.Protocol.DungeonSyncCmd)(other)).Vkey);
				goto IL_002f;
			__obf_state_16_4:
				if (((Vcm.Protocol.DungeonSyncCmd)(other)).PlayerId != 0)
				{
					goto __obf_state_16_1;
				}
				goto IL_00be;
			__obf_state_16_3:
				if (((Vcm.Protocol.DungeonSyncCmd)(other)).ClientFrameId != 0)
				{
					goto __obf_state_16_6;
				}
				goto IL_00c9;
			__obf_state_16_6:
				((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId = (((Vcm.Protocol.DungeonSyncCmd)(other)).ClientFrameId);
				goto IL_00c9;
			__obf_state_16_1:
				((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId = (((Vcm.Protocol.DungeonSyncCmd)(other)).PlayerId);
				goto IL_00be;
			__obf_state_16_default:
				if (((Vcm.Protocol.DungeonSyncCmd)(other)).Vkey != 0)
				{
					goto __obf_state_16_5;
				}
				goto IL_002f;
			__obf_state_16_2:
				{
					((RepeatedField<int>)(args_)).Add((IEnumerable<int>)(other.args_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00be:
				goto __obf_state_16_3;
			IL_00c9:
				goto __obf_state_16_2;
			IL_002f:
				goto __obf_state_16_4;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_01a4;
						}
						num = 2;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 8 : 3);
						continue;
					case 7:
						((Vcm.Protocol.DungeonSyncCmd)(this)).Vkey = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 == (uint)34)
						{
							goto IL_0181;
						}
						goto IL_01a4;
					case 8:
						num = ((num2 == (uint)8) ? 7 : 11);
						continue;
					case 1:
						((RepeatedField<int>)(args_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_args_codec));
						break;
					case 6:
						if (num2 != (uint)32)
						{
							num = 9;
							continue;
						}
						goto IL_0181;
					case 10:
						((Vcm.Protocol.DungeonSyncCmd)(this)).ClientFrameId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)(24)) ? 10 : 6);
						continue;
					case 2:
						{
							((Vcm.Protocol.DungeonSyncCmd)(this)).PlayerId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0181:
						num = 1;
						continue;
						IL_01a4:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
