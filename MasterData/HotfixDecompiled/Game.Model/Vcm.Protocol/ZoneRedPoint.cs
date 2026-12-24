namespace Vcm.Protocol
{
	public sealed class ZoneRedPoint : IMessage<ZoneRedPoint>, IMessage, IEquatable<ZoneRedPoint>, IDeepCloneable<ZoneRedPoint>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRedPoint> _parser = new MessageParser<ZoneRedPoint>(() => new ZoneRedPoint());

		private UnknownFieldSet _unknownFields;

		public const int RedPointIdFieldNumber = 1;

		private int redPointId_;

		public const int RedFlagFieldNumber = 2;

		private int redFlag_;

		public const int PriorityFieldNumber = 3;

		private int priority_;

		public const int RedSysListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_redSysList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> redSysList_;

		public const int RedTipsFieldNumber = 5;

		private ZoneRedPointTips redTips_;

		public const int TsFieldNumber = 6;

		private long ts_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRedPoint> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRedPoint.Descriptor;

		[DebuggerNonUserCode]
		public int RedPointId
		{
			get
			{
				return redPointId_;
			}
			set
			{
				redPointId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RedFlag
		{
			get
			{
				return redFlag_;
			}
			set
			{
				redFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> RedSysList => redSysList_;

		[DebuggerNonUserCode]
		public ZoneRedPointTips RedTips
		{
			get
			{
				return redTips_;
			}
			set
			{
				redTips_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Ts
		{
			get
			{
				return ts_;
			}
			set
			{
				ts_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRedPoint()
		{
			redSysList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneRedPoint(ZoneRedPoint other)
		{
			int num = 0;
			ZoneRedPoint zoneRedPoint3 = default;
			ZoneRedPoint zoneRedPoint = default;
			object obj = default;
			while (true)
			{
				ZoneRedPoint zoneRedPoint2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneRedPoint2 = zoneRedPoint3;
					obj2 = null;
					goto IL_00a6;
				case 3:
					zoneRedPoint2 = zoneRedPoint3;
					obj2 = ((ZoneRedPointTips)(other.redTips_)).Clone();
					goto IL_00a6;
				case 1:
					{
						zoneRedPoint.redTips_ = (ZoneRedPointTips)obj;
						ts_ = other.ts_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a6:
					obj = obj2;
					zoneRedPoint = zoneRedPoint2;
					num = 1;
					continue;
				}
				this..ctor();
				redPointId_ = other.redPointId_;
				redFlag_ = other.redFlag_;
				priority_ = other.priority_;
				redSysList_ = ((RepeatedField<int>)(other.redSysList_)).Clone();
				if (other.redTips_ == null)
				{
					zoneRedPoint3 = this;
					num = 2;
				}
				else
				{
					zoneRedPoint3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRedPoint Clone()
		{
			return new ZoneRedPoint(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRedPoint)(this)).Equals((ZoneRedPoint)(other as ZoneRedPoint));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRedPoint other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneRedPoint)(this)).Ts != ((ZoneRedPoint)(other)).Ts) ? 9 : 10);
					break;
				case 15:
					num = (((RepeatedField<int>)(redSysList_)).Equals((RepeatedField<int>)(other.redSysList_)) ? 12 : 2);
					break;
				case 12:
					num = (object.Equals(((ZoneRedPoint)(this)).RedTips, ((ZoneRedPoint)(other)).RedTips) ? 3 : 5);
					break;
				case 4:
					num = ((((ZoneRedPoint)(this)).Priority == ((ZoneRedPoint)(other)).Priority) ? 15 : 11);
					break;
				case 7:
					num = ((((ZoneRedPoint)(this)).RedFlag == ((ZoneRedPoint)(other)).RedFlag) ? 4 : 13);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneRedPoint)(this)).RedPointId == ((ZoneRedPoint)(other)).RedPointId) ? 7 : 8);
					break;
				case 9:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 14 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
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
				case 11:
					if (((ZoneRedPoint)(this)).RedFlag != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01ce;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneRedPoint)(this)).Ts.GetHashCode()));
					goto IL_01c3;
				case 8:
					num2 ^= ((ZoneRedPoint)(this)).RedTips.GetHashCode();
					goto IL_0141;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneRedPoint)(this)).RedFlag.GetHashCode()));
					goto IL_01ce;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneRedPoint)(this)).Priority.GetHashCode()));
					goto IL_0110;
				case 10:
					num2 ^= redSysList_.GetHashCode();
					if (redTips_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0141;
				case 0:
					if (((ZoneRedPoint)(this)).Priority != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0110;
				case 1:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneRedPoint)(this)).RedPointId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01d9;
				case 9:
					if (((ZoneRedPoint)(this)).Ts != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_01c3;
				case 5:
					{
						num2 ^= ((ZoneRedPoint)(this)).RedPointId.GetHashCode();
						goto IL_01d9;
					}
					IL_0141:
					num = 9;
					continue;
					IL_01d9:
					num = 11;
					continue;
					IL_01c3:
					num = 1;
					continue;
					IL_01ce:
					num = 0;
					continue;
					IL_0110:
					num = 10;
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 11:
					((RepeatedField<int>)(redSysList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_redSysList_codec));
					if (redTips_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0216;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRedPoint)(this)).Priority));
					goto IL_0084;
				case 6:
					if (((ZoneRedPoint)(this)).Ts != 0L)
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRedPoint)(this)).RedFlag));
					goto IL_008f;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRedPoint)(this)).RedTips));
					goto IL_0216;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 8:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneRedPoint)(this)).Ts));
					break;
				default:
					if (((ZoneRedPoint)(this)).RedPointId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_022c;
				case 2:
					if (((ZoneRedPoint)(this)).Priority != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0084;
				case 10:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRedPoint)(this)).RedPointId));
					goto IL_022c;
				case 9:
					{
						if (((ZoneRedPoint)(this)).RedFlag != 0)
						{
							num = 7;
							continue;
						}
						goto IL_008f;
					}
					IL_0084:
					num = 11;
					continue;
					IL_022c:
					num = 9;
					continue;
					IL_008f:
					num = 2;
					continue;
					IL_0216:
					num = 6;
					continue;
				}
				num = 5;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((ZoneRedPoint)(this)).RedFlag != 0)
					{
						num = 0;
						continue;
					}
					goto IL_022b;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneRedPoint)(this)).Ts));
					goto IL_0158;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneRedPoint)(this)).RedFlag))));
					goto IL_022b;
				case 11:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRedPoint)(this)).RedTips));
					goto IL_0163;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneRedPoint)(this)).RedPointId))));
					goto IL_005e;
				case 3:
					if (((ZoneRedPoint)(this)).Ts != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0158;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneRedPoint)(this)).RedPointId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005e;
				case 9:
					if (((ZoneRedPoint)(this)).Priority != 0)
					{
						num = 5;
						continue;
					}
					goto IL_020a;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneRedPoint)(this)).Priority));
					goto IL_020a;
				case 1:
					{
						num2 += ((RepeatedField<int>)(redSysList_)).CalculateSize((FieldCodec<int>)(_repeated_redSysList_codec));
						if (redTips_ != null)
						{
							num = 7;
							continue;
						}
						goto IL_0163;
					}
					IL_020a:
					num = 1;
					continue;
					IL_0158:
					num = 11;
					continue;
					IL_005e:
					num = 10;
					continue;
					IL_0163:
					num = 3;
					continue;
					IL_022b:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRedPoint other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_512_default;
			__obf_state_512_10:
				if (((ZoneRedPoint)(other)).Ts != 0L)
				{
					goto __obf_state_512_9;
				}
				goto IL_01a7;
			__obf_state_512_6:
				((ZoneRedPoint)(this)).RedFlag = (((ZoneRedPoint)(other)).RedFlag);
				goto IL_00e2;
			__obf_state_512_11:
				if (redTips_ == null)
				{
					goto __obf_state_512_7;
				}
				goto IL_004a;
			__obf_state_512_7:
				((ZoneRedPoint)(this)).RedTips = (ZoneRedPointTips)(new ZoneRedPointTips());
				goto IL_004a;
			__obf_state_512_5:
				((ZoneRedPoint)(this)).Priority = (((ZoneRedPoint)(other)).Priority);
				goto IL_01b2;
			__obf_state_512_default:
				if (((ZoneRedPoint)(other)).RedPointId != 0)
				{
					goto __obf_state_512_3;
				}
				goto IL_01cc;
			__obf_state_512_9:
				((ZoneRedPoint)(this)).Ts = (((ZoneRedPoint)(other)).Ts);
				goto IL_01a7;
			__obf_state_512_4:
				if (((ZoneRedPoint)(other)).RedFlag != 0)
				{
					goto __obf_state_512_6;
				}
				goto IL_00e2;
			__obf_state_512_0:
				((RepeatedField<int>)(redSysList_)).Add((IEnumerable<int>)(other.redSysList_));
				if (other.redTips_ != null)
				{
					goto __obf_state_512_11;
				}
				goto IL_0184;
			__obf_state_512_12:
				((ZoneRedPointTips)(((ZoneRedPoint)(this)).RedTips)).MergeFrom((ZoneRedPointTips)(((ZoneRedPoint)(other)).RedTips));
				goto IL_0184;
			__obf_state_512_3:
				((ZoneRedPoint)(this)).RedPointId = (((ZoneRedPoint)(other)).RedPointId);
				goto IL_01cc;
			__obf_state_512_1:
				if (((ZoneRedPoint)(other)).Priority != 0)
				{
					goto __obf_state_512_5;
				}
				goto IL_01b2;
			__obf_state_512_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_512_12;
			IL_0184:
				goto __obf_state_512_10;
			IL_00e2:
				goto __obf_state_512_1;
			IL_01cc:
				goto __obf_state_512_4;
			IL_01b2:
				goto __obf_state_512_0;
			IL_01a7:
				goto __obf_state_512_2;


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
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 11 : 6);
						continue;
					case 18:
						((ZoneRedPoint)(this)).RedPointId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((ZoneRedPoint)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneRedPoint)(this)).RedFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((RepeatedField<int>)(redSysList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_redSysList_codec));
						break;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRedPoint)(this)).RedTips));
						break;
					case 11:
						num = ((num2 != (uint)8) ? 14 : 18);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 12:
						if (redTips_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_0091;
					case 3:
						if (num2 != (uint)34)
						{
							goto IL_022a;
						}
						goto IL_02ca;
					case 14:
						num = ((num2 == (uint)16) ? 1 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_022a;
						}
						num = 16;
						continue;
					case 0:
						if (num2 != (uint)32)
						{
							num = 3;
							continue;
						}
						goto IL_02ca;
					case 6:
						num = ((num2 <= (uint)34) ? 0 : 7);
						continue;
					case 5:
						((ZoneRedPoint)(this)).Ts = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 17:
						((ZoneRedPoint)(this)).RedTips = (ZoneRedPointTips)(new ZoneRedPointTips());
						goto IL_0091;
					case 8:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 5;
							continue;
						}
						goto IL_022a;
					case 7:
						{
							num = ((num2 == (uint)(42)) ? 12 : 8);
							continue;
						}
						IL_0091:
						num = 13;
						continue;
						IL_022a:
						num = 2;
						continue;
						IL_02ca:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}
