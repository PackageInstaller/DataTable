namespace Vcm.Protocol
{
	public sealed class TssLogBattleActorFlow : IMessage<TssLogBattleActorFlow>, IMessage, IEquatable<TssLogBattleActorFlow>, IDeepCloneable<TssLogBattleActorFlow>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<TssLogBattleActorFlow> _parser = new MessageParser<TssLogBattleActorFlow>(() => new TssLogBattleActorFlow());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int GroupIdFieldNumber = 2;

		private int groupId_;

		public const int InitHpFieldNumber = 3;

		private long initHp_;

		public const int InitMaxhpFieldNumber = 4;

		private long initMaxhp_;

		public const int AvgRttFieldNumber = 30;

		private int avgRtt_;

		public const int QosFieldNumber = 31;

		private int qos_;

		public const int ActorIdFieldNumber = 32;

		private int actorId_;

		[DebuggerNonUserCode]
		public static MessageParser<TssLogBattleActorFlow> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[61];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TssLogBattleActorFlow.Descriptor;

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GroupId
		{
			get
			{
				return groupId_;
			}
			set
			{
				groupId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long InitHp
		{
			get
			{
				return initHp_;
			}
			set
			{
				initHp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long InitMaxhp
		{
			get
			{
				return initMaxhp_;
			}
			set
			{
				initMaxhp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AvgRtt
		{
			get
			{
				return avgRtt_;
			}
			set
			{
				avgRtt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Qos
		{
			get
			{
				return qos_;
			}
			set
			{
				qos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ActorId
		{
			get
			{
				return actorId_;
			}
			set
			{
				actorId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TssLogBattleActorFlow()
		{
		}

		[DebuggerNonUserCode]
		public TssLogBattleActorFlow(TssLogBattleActorFlow other)
			: this()
		{
			gid_ = other.gid_;
			groupId_ = other.groupId_;
			initHp_ = other.initHp_;
			initMaxhp_ = other.initMaxhp_;
			avgRtt_ = other.avgRtt_;
			qos_ = other.qos_;
			actorId_ = other.actorId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TssLogBattleActorFlow Clone()
		{
			return new TssLogBattleActorFlow(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TssLogBattleActorFlow)(this)).Equals((TssLogBattleActorFlow)(other as TssLogBattleActorFlow));
		}

		[DebuggerNonUserCode]
		public bool Equals(TssLogBattleActorFlow other)
		{
			int num = ((other != null) ? 8 : 11);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((((TssLogBattleActorFlow)(this)).ActorId == ((TssLogBattleActorFlow)(other)).ActorId) ? 15 : 17);
					break;
				case 17:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((((TssLogBattleActorFlow)(this)).InitMaxhp == ((TssLogBattleActorFlow)(other)).InitMaxhp) ? 5 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 16:
					num = ((((TssLogBattleActorFlow)(this)).Gid != ((TssLogBattleActorFlow)(other)).Gid) ? 10 : 7);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((TssLogBattleActorFlow)(this)).AvgRtt == ((TssLogBattleActorFlow)(other)).AvgRtt) ? 3 : 0);
					break;
				case 7:
					num = ((((TssLogBattleActorFlow)(this)).GroupId != ((TssLogBattleActorFlow)(other)).GroupId) ? 12 : 1);
					break;
				case 12:
					return (byte)(0) != 0;
				case 1:
					num = ((((TssLogBattleActorFlow)(this)).InitHp == ((TssLogBattleActorFlow)(other)).InitHp) ? 2 : 4);
					break;
				case 3:
					num = ((((TssLogBattleActorFlow)(this)).Qos != ((TssLogBattleActorFlow)(other)).Qos) ? 6 : 13);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 14:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					num = ((other == this) ? 14 : 16);
					break;
				case 15:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((TssLogBattleActorFlow)(this)).AvgRtt != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00b3;
				case 4:
					num2 = ExprUtility.Xor((num2), (((TssLogBattleActorFlow)(this)).InitMaxhp.GetHashCode()));
					goto IL_0077;
				case 3:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 8:
					if (((TssLogBattleActorFlow)(this)).GroupId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_019f;
				case 15:
					if (((TssLogBattleActorFlow)(this)).Qos != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01f0;
				case 12:
					if (((TssLogBattleActorFlow)(this)).InitMaxhp != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0077;
				case 10:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 13:
					num2 = ExprUtility.Xor((num2), (((TssLogBattleActorFlow)(this)).AvgRtt.GetHashCode()));
					goto IL_00b3;
				case 2:
					num2 ^= ((TssLogBattleActorFlow)(this)).ActorId.GetHashCode();
					goto IL_0169;
				case 7:
					if (((TssLogBattleActorFlow)(this)).ActorId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0169;
				case 0:
					num2 ^= ((TssLogBattleActorFlow)(this)).InitHp.GetHashCode();
					goto IL_01e4;
				case 11:
					num2 = ExprUtility.Xor((num2), (((TssLogBattleActorFlow)(this)).Qos.GetHashCode()));
					goto IL_01f0;
				default:
					num2 = 1;
					if (((TssLogBattleActorFlow)(this)).Gid != 0L)
					{
						num = 14;
						continue;
					}
					goto IL_011a;
				case 14:
					num2 = ExprUtility.Xor((num2), (((TssLogBattleActorFlow)(this)).Gid.GetHashCode()));
					goto IL_011a;
				case 5:
					num2 ^= ((TssLogBattleActorFlow)(this)).GroupId.GetHashCode();
					goto IL_019f;
				case 1:
					{
						if (((TssLogBattleActorFlow)(this)).InitHp != 0L)
						{
							num = 0;
							continue;
						}
						goto IL_01e4;
					}
					IL_019f:
					num = 1;
					continue;
					IL_011a:
					num = 8;
					continue;
					IL_01e4:
					num = 12;
					continue;
					IL_00b3:
					num = 15;
					continue;
					IL_0169:
					num = 3;
					continue;
					IL_0077:
					num = 9;
					continue;
					IL_01f0:
					num = 7;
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
						goto __obf_state_138_default;
			__obf_state_138_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TssLogBattleActorFlow)(this)).ActorId));
				goto IL_0285;
			__obf_state_138_15:
				if (((TssLogBattleActorFlow)(this)).Qos != 0)
				{
					goto __obf_state_138_4;
				}
				goto IL_021f;
			__obf_state_138_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((TssLogBattleActorFlow)(this)).InitMaxhp));
				goto IL_0051;
			__obf_state_138_3:
				if (_unknownFields != null)
				{
					goto __obf_state_138_9;
				}
				return;
			__obf_state_138_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TssLogBattleActorFlow)(this)).AvgRtt));
				goto IL_02e0;
			__obf_state_138_7:
				if (((TssLogBattleActorFlow)(this)).InitMaxhp != 0L)
				{
					goto __obf_state_138_5;
				}
				goto IL_0051;
			__obf_state_138_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((TssLogBattleActorFlow)(this)).Gid));
				goto IL_027a;
			__obf_state_138_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((429175163), (-429174915)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TssLogBattleActorFlow)(this)).Qos));
				goto IL_021f;
			__obf_state_138_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_138_10:
				if (((TssLogBattleActorFlow)(this)).ActorId != 0)
				{
					goto __obf_state_138_6;
				}
				goto IL_0285;
			__obf_state_138_12:
				if (((TssLogBattleActorFlow)(this)).AvgRtt != 0)
				{
					goto __obf_state_138_1;
				}
				goto IL_02e0;
			__obf_state_138_8:
				if (((TssLogBattleActorFlow)(this)).GroupId != 0)
				{
					goto __obf_state_138_11;
				}
				goto IL_0214;
			__obf_state_138_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((TssLogBattleActorFlow)(this)).InitHp));
				goto IL_0145;
			__obf_state_138_default:
				if (((TssLogBattleActorFlow)(this)).Gid != 0L)
				{
					goto __obf_state_138_13;
				}
				goto IL_027a;
			__obf_state_138_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TssLogBattleActorFlow)(this)).GroupId));
				goto IL_0214;
			__obf_state_138_0:
				{
					if (((TssLogBattleActorFlow)(this)).InitHp != 0L)
					{
						goto __obf_state_138_14;
					}
					goto IL_0145;
				}
			IL_0145:
				goto __obf_state_138_7;
			IL_0051:
				goto __obf_state_138_12;
			IL_0214:
				goto __obf_state_138_0;
			IL_0285:
				goto __obf_state_138_3;
			IL_027a:
				goto __obf_state_138_8;
			IL_021f:
				goto __obf_state_138_10;
			IL_02e0:
				goto __obf_state_138_15;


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
				case 15:
					if (((TssLogBattleActorFlow)(this)).InitMaxhp != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_02b4;
				case 4:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((TssLogBattleActorFlow)(this)).ActorId));
					goto IL_01a9;
				case 12:
					if (((TssLogBattleActorFlow)(this)).ActorId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01a9;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((TssLogBattleActorFlow)(this)).Qos))))));
					goto IL_0076;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((TssLogBattleActorFlow)(this)).InitMaxhp));
					goto IL_02b4;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TssLogBattleActorFlow)(this)).GroupId))));
					goto IL_0167;
				case 9:
					if (((TssLogBattleActorFlow)(this)).InitHp != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_007e;
				case 14:
					if (((TssLogBattleActorFlow)(this)).GroupId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0167;
				case 6:
					if (((TssLogBattleActorFlow)(this)).Qos != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0076;
				case 8:
					if (((TssLogBattleActorFlow)(this)).AvgRtt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0188;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TssLogBattleActorFlow)(this)).Gid != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0193;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((TssLogBattleActorFlow)(this)).Gid));
					goto IL_0193;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((TssLogBattleActorFlow)(this)).AvgRtt))))));
					goto IL_0188;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					{
						num2 += (1) + CodedOutputStream.ComputeInt64Size((((TssLogBattleActorFlow)(this)).InitHp));
						goto IL_007e;
					}
					IL_0076:
					num = 12;
					continue;
					IL_0193:
					num = 14;
					continue;
					IL_02b4:
					num = 8;
					continue;
					IL_0188:
					num = 6;
					continue;
					IL_01a9:
					num = 7;
					continue;
					IL_007e:
					num = 15;
					continue;
					IL_0167:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TssLogBattleActorFlow other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_139_default;
			__obf_state_139_3:
				if (((TssLogBattleActorFlow)(other)).ActorId != 0)
				{
					goto __obf_state_139_10;
				}
				goto IL_0052;
			__obf_state_139_7:
				if (((TssLogBattleActorFlow)(other)).GroupId != 0)
				{
					goto __obf_state_139_14;
				}
				goto IL_00b0;
			__obf_state_139_1:
				if (((TssLogBattleActorFlow)(other)).InitMaxhp != 0L)
				{
					goto __obf_state_139_9;
				}
				goto IL_0063;
			__obf_state_139_13:
				if (((TssLogBattleActorFlow)(other)).InitHp != 0L)
				{
					goto __obf_state_139_11;
				}
				goto IL_01ff;
			__obf_state_139_9:
				((TssLogBattleActorFlow)(this)).InitMaxhp = (((TssLogBattleActorFlow)(other)).InitMaxhp);
				goto IL_0063;
			__obf_state_139_0:
				((TssLogBattleActorFlow)(this)).Qos = (((TssLogBattleActorFlow)(other)).Qos);
				goto IL_021f;
			__obf_state_139_default:
				if (((TssLogBattleActorFlow)(other)).Gid != 0L)
				{
					goto __obf_state_139_12;
				}
				goto IL_017e;
			__obf_state_139_14:
				((TssLogBattleActorFlow)(this)).GroupId = (((TssLogBattleActorFlow)(other)).GroupId);
				goto IL_00b0;
			__obf_state_139_2:
				((TssLogBattleActorFlow)(this)).AvgRtt = (((TssLogBattleActorFlow)(other)).AvgRtt);
				goto IL_005b;
			__obf_state_139_8:
				if (((TssLogBattleActorFlow)(other)).Qos != 0)
				{
					goto __obf_state_139_0;
				}
				goto IL_021f;
			__obf_state_139_11:
				((TssLogBattleActorFlow)(this)).InitHp = (((TssLogBattleActorFlow)(other)).InitHp);
				goto IL_01ff;
			__obf_state_139_12:
				((TssLogBattleActorFlow)(this)).Gid = (((TssLogBattleActorFlow)(other)).Gid);
				goto IL_017e;
			__obf_state_139_10:
				((TssLogBattleActorFlow)(this)).ActorId = (((TssLogBattleActorFlow)(other)).ActorId);
				goto IL_0052;
			__obf_state_139_4:
				if (((TssLogBattleActorFlow)(other)).AvgRtt != 0)
				{
					goto __obf_state_139_2;
				}
				goto IL_005b;
			__obf_state_139_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0063:
				goto __obf_state_139_4;
			IL_005b:
				goto __obf_state_139_8;
			IL_0052:
				goto __obf_state_139_6;
			IL_017e:
				goto __obf_state_139_7;
			IL_021f:
				goto __obf_state_139_3;
			IL_00b0:
				goto __obf_state_139_13;
			IL_01ff:
				goto __obf_state_139_1;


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
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 8:
						num = ((num2 != (uint)32) ? 4 : 2);
						continue;
					case 5:
						if (num2 != (uint)(24))
						{
							goto IL_005e;
						}
						num = 12;
						continue;
					case 11:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					case 12:
						((TssLogBattleActorFlow)(this)).InitHp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 2:
						((TssLogBattleActorFlow)(this)).InitMaxhp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 0:
						((TssLogBattleActorFlow)(this)).GroupId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((TssLogBattleActorFlow)(this)).ActorId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 <= (uint)240) ? 8 : 13);
						continue;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 1:
						((TssLogBattleActorFlow)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 4:
						if (num2 == (uint)240)
						{
							num = 3;
							continue;
						}
						goto IL_005e;
					case 3:
						((TssLogBattleActorFlow)(this)).AvgRtt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 17 : 9);
						continue;
					case 10:
						if (num2 == (uint)(256))
						{
							num = 15;
							continue;
						}
						goto IL_005e;
					case 13:
						num = ((num2 != (uint)(248)) ? 10 : 6);
						continue;
					case 9:
						num = ((num2 != (uint)8) ? 11 : 1);
						continue;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						{
							((TssLogBattleActorFlow)(this)).Qos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_005e:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}
