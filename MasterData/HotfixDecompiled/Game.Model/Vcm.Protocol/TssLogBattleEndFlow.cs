namespace Vcm.Protocol
{
	public sealed class TssLogBattleEndFlow : IMessage<TssLogBattleEndFlow>, IMessage, IEquatable<TssLogBattleEndFlow>, IDeepCloneable<TssLogBattleEndFlow>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<TssLogBattleEndFlow> _parser = new MessageParser<TssLogBattleEndFlow>(() => new TssLogBattleEndFlow());

		private UnknownFieldSet _unknownFields;

		public const int IsWinFieldNumber = 1;

		private bool isWin_;

		public const int ActorsFieldNumber = 2;

		private static readonly FieldCodec<TssLogBattleActorFlow> _repeated_actors_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<TssLogBattleActorFlow>)(TssLogBattleActorFlow.Parser));

		private readonly RepeatedField<TssLogBattleActorFlow> actors_ = new RepeatedField<TssLogBattleActorFlow>();

		public const int IsRamModifyFieldNumber = 3;

		private bool isRamModify_;

		public const int GameSidFieldNumber = 4;

		private ulong gameSid_;

		public const int HashCodeFieldNumber = 5;

		private ulong hashCode_;

		[DebuggerNonUserCode]
		public static MessageParser<TssLogBattleEndFlow> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((982239153), (-982239091))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TssLogBattleEndFlow.Descriptor;

		[DebuggerNonUserCode]
		public bool IsWin
		{
			get
			{
				return isWin_;
			}
			set
			{
				isWin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<TssLogBattleActorFlow> Actors => actors_;

		[DebuggerNonUserCode]
		public bool IsRamModify
		{
			get
			{
				return isRamModify_;
			}
			set
			{
				isRamModify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong GameSid
		{
			get
			{
				return gameSid_;
			}
			set
			{
				gameSid_ = value;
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
		public TssLogBattleEndFlow()
		{
		}

		[DebuggerNonUserCode]
		public TssLogBattleEndFlow(TssLogBattleEndFlow other)
			: this()
		{
			isWin_ = other.isWin_;
			actors_ = ((RepeatedField<TssLogBattleActorFlow>)(other.actors_)).Clone();
			isRamModify_ = other.isRamModify_;
			gameSid_ = other.gameSid_;
			hashCode_ = other.hashCode_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TssLogBattleEndFlow Clone()
		{
			return new TssLogBattleEndFlow(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TssLogBattleEndFlow)(this)).Equals((TssLogBattleEndFlow)(other as TssLogBattleEndFlow));
		}

		[DebuggerNonUserCode]
		public bool Equals(TssLogBattleEndFlow other)
		{
			int num = ((other == null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((TssLogBattleEndFlow)(this)).HashCode != ((TssLogBattleEndFlow)(other)).HashCode) ? 10 : 3);
					break;
				case 9:
					num = (((RepeatedField<TssLogBattleActorFlow>)(actors_)).Equals((RepeatedField<TssLogBattleActorFlow>)(other.actors_)) ? 8 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 12:
					num = ((((TssLogBattleEndFlow)(this)).IsWin == ((TssLogBattleEndFlow)(other)).IsWin) ? 9 : 11);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other == this) ? 5 : 12);
					break;
				case 5:
					return (byte)(1) != 0;
				case 8:
					num = ((((TssLogBattleEndFlow)(this)).IsRamModify == ((TssLogBattleEndFlow)(other)).IsRamModify) ? 4 : 0);
					break;
				case 11:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 4:
					num = ((((TssLogBattleEndFlow)(this)).GameSid == ((TssLogBattleEndFlow)(other)).GameSid) ? 7 : 13);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 ^= ((TssLogBattleEndFlow)(this)).GameSid.GetHashCode();
					goto IL_0052;
				default:
					num2 = 1;
					if (((TssLogBattleEndFlow)(this)).IsWin)
					{
						num = 2;
						continue;
					}
					goto IL_016c;
				case 4:
					num2 = ExprUtility.Xor((num2), (actors_.GetHashCode()));
					if (((TssLogBattleEndFlow)(this)).IsRamModify)
					{
						num = 7;
						continue;
					}
					goto IL_0182;
				case 3:
					if (((TssLogBattleEndFlow)(this)).GameSid != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_0052;
				case 1:
					num2 = ExprUtility.Xor((num2), (((TssLogBattleEndFlow)(this)).HashCode.GetHashCode()));
					goto IL_0126;
				case 8:
					if (((TssLogBattleEndFlow)(this)).HashCode != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0126;
				case 6:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					num2 ^= ((TssLogBattleEndFlow)(this)).IsRamModify.GetHashCode();
					goto IL_0182;
				case 2:
					{
						num2 ^= ((TssLogBattleEndFlow)(this)).IsWin.GetHashCode();
						goto IL_016c;
					}
					IL_016c:
					num = 4;
					continue;
					IL_0126:
					num = 6;
					continue;
					IL_0052:
					num = 8;
					continue;
					IL_0182:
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
						goto __obf_state_140_default;
			__obf_state_140_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((TssLogBattleEndFlow)(this)).HashCode));
				goto IL_00fc;
			__obf_state_140_0:
				if (((TssLogBattleEndFlow)(this)).HashCode != 0L)
				{
					goto __obf_state_140_9;
				}
				goto IL_00fc;
			__obf_state_140_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((TssLogBattleEndFlow)(this)).GameSid));
				goto IL_0124;
			__obf_state_140_5:
				if (((TssLogBattleEndFlow)(this)).GameSid != 0L)
				{
					goto __obf_state_140_2;
				}
				goto IL_0124;
			__obf_state_140_8:
				((RepeatedField<TssLogBattleActorFlow>)(actors_)).WriteTo(ref output, (FieldCodec<TssLogBattleActorFlow>)(_repeated_actors_codec));
				if (((TssLogBattleEndFlow)(this)).IsRamModify)
				{
					goto __obf_state_140_7;
				}
				goto IL_0072;
			__obf_state_140_default:
				if (((TssLogBattleEndFlow)(this)).IsWin)
				{
					goto __obf_state_140_4;
				}
				goto IL_006a;
			__obf_state_140_3:
				if (_unknownFields != null)
				{
					goto __obf_state_140_1;
				}
				return;
			__obf_state_140_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((TssLogBattleEndFlow)(this)).IsRamModify ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0072;
			__obf_state_140_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((TssLogBattleEndFlow)(this)).IsWin ? ((byte)1) : ((byte)0))) != 0);
				goto IL_006a;
			__obf_state_140_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0124:
				goto __obf_state_140_0;
			IL_006a:
				goto __obf_state_140_8;
			IL_00fc:
				goto __obf_state_140_3;
			IL_0072:
				goto __obf_state_140_5;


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
					if (((TssLogBattleEndFlow)(this)).HashCode != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_018c;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((TssLogBattleEndFlow)(this)).GameSid))))));
					goto IL_0103;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (((RepeatedField<TssLogBattleActorFlow>)(actors_)).CalculateSize((FieldCodec<TssLogBattleActorFlow>)(_repeated_actors_codec))));
					if (((TssLogBattleEndFlow)(this)).IsRamModify)
					{
						num = 1;
						continue;
					}
					goto IL_008e;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((TssLogBattleEndFlow)(this)).HashCode));
					goto IL_018c;
				case 2:
					num2 += 2;
					goto IL_0126;
				default:
					num2 = 0;
					if (((TssLogBattleEndFlow)(this)).IsWin)
					{
						num = 2;
						continue;
					}
					goto IL_0126;
				case 1:
					num2 += 2;
					goto IL_008e;
				case 6:
					{
						if (((TssLogBattleEndFlow)(this)).GameSid != 0L)
						{
							num = 4;
							continue;
						}
						goto IL_0103;
					}
					IL_0103:
					num = 3;
					continue;
					IL_0126:
					num = 8;
					continue;
					IL_018c:
					num = 5;
					continue;
					IL_008e:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TssLogBattleEndFlow other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_141_default;
			__obf_state_141_4:
				((RepeatedField<TssLogBattleActorFlow>)(actors_)).Add((IEnumerable<TssLogBattleActorFlow>)(other.actors_));
				if (((TssLogBattleEndFlow)(other)).IsRamModify)
				{
					goto __obf_state_141_1;
				}
				goto IL_0122;
			__obf_state_141_1:
				((TssLogBattleEndFlow)(this)).IsRamModify = ((((TssLogBattleEndFlow)(other)).IsRamModify ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0122;
			__obf_state_141_3:
				if (((TssLogBattleEndFlow)(other)).GameSid != 0L)
				{
					goto __obf_state_141_8;
				}
				goto IL_006d;
			__obf_state_141_8:
				((TssLogBattleEndFlow)(this)).GameSid = (((TssLogBattleEndFlow)(other)).GameSid);
				goto IL_006d;
			__obf_state_141_5:
				((TssLogBattleEndFlow)(this)).IsWin = ((((TssLogBattleEndFlow)(other)).IsWin ? ((byte)1) : ((byte)0))) != 0;
				goto IL_012d;
			__obf_state_141_default:
				if (((TssLogBattleEndFlow)(other)).IsWin)
				{
					goto __obf_state_141_5;
				}
				goto IL_012d;
			__obf_state_141_2:
				if (((TssLogBattleEndFlow)(other)).HashCode != 0L)
				{
					goto __obf_state_141_7;
				}
				goto IL_00c2;
			__obf_state_141_7:
				((TssLogBattleEndFlow)(this)).HashCode = (((TssLogBattleEndFlow)(other)).HashCode);
				goto IL_00c2;
			__obf_state_141_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c2:
				goto __obf_state_141_0;
			IL_012d:
				goto __obf_state_141_4;
			IL_0122:
				goto __obf_state_141_3;
			IL_006d:
				goto __obf_state_141_2;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((TssLogBattleEndFlow)(this)).IsWin = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 11:
						num = ((num2 != (uint)8) ? 6 : 3);
						continue;
					case 10:
						((RepeatedField<TssLogBattleActorFlow>)(actors_)).AddEntriesFrom(ref input, (FieldCodec<TssLogBattleActorFlow>)(_repeated_actors_codec));
						break;
					case 4:
						((TssLogBattleEndFlow)(this)).HashCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 1:
						((TssLogBattleEndFlow)(this)).IsRamModify = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						((TssLogBattleEndFlow)(this)).GameSid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 12:
						num = ((num2 != (uint)(24)) ? 8 : 1);
						continue;
					case 8:
						num = ((num2 == (uint)32) ? 0 : 2);
						continue;
					case 6:
						if (num2 != (uint)18)
						{
							goto IL_0066;
						}
						num = 10;
						continue;
					default:
						num = ((num2 > (uint)18) ? 12 : 11);
						continue;
					case 2:
						if (num2 == (uint)(40))
						{
							num = 4;
							continue;
						}
						goto IL_0066;
					case 9:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 5;
								continue;
							}
							return;
						}
						IL_0066:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
