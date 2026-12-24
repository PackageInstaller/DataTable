namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySlotMemberBriefMsg : IMessage<ZoneGloryMemorySlotMemberBriefMsg>, IMessage, IEquatable<ZoneGloryMemorySlotMemberBriefMsg>, IDeepCloneable<ZoneGloryMemorySlotMemberBriefMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemorySlotMemberBriefMsg> _parser = new MessageParser<ZoneGloryMemorySlotMemberBriefMsg>(() => new ZoneGloryMemorySlotMemberBriefMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int IsLeaderFieldNumber = 2;

		private bool isLeader_;

		public const int IsChampionColorFieldNumber = 3;

		private bool isChampionColor_;

		public const int VtypeFieldNumber = 4;

		private int vtype_;

		public const int DancePerformanceFieldNumber = 5;

		private int dancePerformance_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySlotMemberBriefMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySlotMemberBriefMsg.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsLeader
		{
			get
			{
				return isLeader_;
			}
			set
			{
				isLeader_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsChampionColor
		{
			get
			{
				return isChampionColor_;
			}
			set
			{
				isChampionColor_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Vtype
		{
			get
			{
				return vtype_;
			}
			set
			{
				vtype_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DancePerformance
		{
			get
			{
				return dancePerformance_;
			}
			set
			{
				dancePerformance_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotMemberBriefMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotMemberBriefMsg(ZoneGloryMemorySlotMemberBriefMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			isLeader_ = other.isLeader_;
			isChampionColor_ = other.isChampionColor_;
			vtype_ = other.vtype_;
			dancePerformance_ = other.dancePerformance_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotMemberBriefMsg Clone()
		{
			return new ZoneGloryMemorySlotMemberBriefMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySlotMemberBriefMsg)(this)).Equals((ZoneGloryMemorySlotMemberBriefMsg)(other as ZoneGloryMemorySlotMemberBriefMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySlotMemberBriefMsg other)
		{
			int num = ((other == null) ? 9 : 2);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype == ((ZoneGloryMemorySlotMemberBriefMsg)(other)).Vtype) ? 13 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 10 : 11);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor != ((ZoneGloryMemorySlotMemberBriefMsg)(other)).IsChampionColor) ? 8 : 12);
					break;
				case 1:
					num = ((((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader != ((ZoneGloryMemorySlotMemberBriefMsg)(other)).IsLeader) ? 4 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId == ((ZoneGloryMemorySlotMemberBriefMsg)(other)).IpId) ? 1 : 6);
					break;
				case 10:
					return (byte)(1) != 0;
				case 13:
					num = ((((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance != ((ZoneGloryMemorySlotMemberBriefMsg)(other)).DancePerformance) ? 3 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					num2 ^= ((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance.GetHashCode();
					goto IL_009b;
				case 6:
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance != 0)
					{
						num = 8;
						continue;
					}
					goto IL_009b;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype.GetHashCode()));
					goto IL_00b9;
				case 3:
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b9;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0178;
				case 7:
					num2 ^= ((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId.GetHashCode();
					goto IL_0178;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor.GetHashCode()));
					goto IL_00f4;
				case 0:
					num2 ^= ((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader.GetHashCode();
					goto IL_013e;
				case 10:
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader)
					{
						num = 0;
						continue;
					}
					goto IL_013e;
				case 9:
					{
						if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor)
						{
							num = 5;
							continue;
						}
						goto IL_00f4;
					}
					IL_013e:
					num = 9;
					continue;
					IL_00f4:
					num = 3;
					continue;
					IL_0178:
					num = 10;
					continue;
					IL_009b:
					num = 4;
					continue;
					IL_00b9:
					num = 6;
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
						goto __obf_state_894_default;
			__obf_state_894_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_894_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor ? ((byte)1) : ((byte)0))) != 0);
				goto IL_005f;
			__obf_state_894_6:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor)
				{
					goto __obf_state_894_1;
				}
				goto IL_005f;
			__obf_state_894_8:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader)
				{
					goto __obf_state_894_4;
				}
				goto IL_0142;
			__obf_state_894_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance));
				goto IL_0067;
			__obf_state_894_default:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId != 0)
				{
					goto __obf_state_894_10;
				}
				goto IL_01cc;
			__obf_state_894_7:
				if (_unknownFields != null)
				{
					goto __obf_state_894_0;
				}
				return;
			__obf_state_894_2:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype != 0)
				{
					goto __obf_state_894_5;
				}
				goto IL_012a;
			__obf_state_894_9:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance != 0)
				{
					goto __obf_state_894_3;
				}
				goto IL_0067;
			__obf_state_894_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0142;
			__obf_state_894_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId));
				goto IL_01cc;
			__obf_state_894_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype));
					goto IL_012a;
				}
			IL_0142:
				goto __obf_state_894_6;
			IL_012a:
				goto __obf_state_894_9;
			IL_01cc:
				goto __obf_state_894_8;
			IL_0067:
				goto __obf_state_894_7;
			IL_005f:
				goto __obf_state_894_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006b;
				case 8:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader)
					{
						num = 1;
						continue;
					}
					goto IL_0053;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance));
					goto IL_006b;
				case 9:
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor)
					{
						num = 10;
						continue;
					}
					goto IL_005b;
				default:
					num2 = 0;
					if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0174;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId))));
					goto IL_0174;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype));
					goto IL_01d0;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0053;
				case 10:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_005b;
				case 5:
					{
						if (((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype != 0)
						{
							num = 2;
							continue;
						}
						goto IL_01d0;
					}
					IL_0053:
					num = 9;
					continue;
					IL_01d0:
					num = 7;
					continue;
					IL_0174:
					num = 3;
					continue;
					IL_006b:
					num = 8;
					continue;
					IL_005b:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySlotMemberBriefMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_895_default;
			__obf_state_895_1:
				((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype = (((ZoneGloryMemorySlotMemberBriefMsg)(other)).Vtype);
				goto IL_0103;
			__obf_state_895_2:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(other)).IsLeader)
				{
					goto __obf_state_895_0;
				}
				goto IL_0065;
			__obf_state_895_3:
				((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor = ((((ZoneGloryMemorySlotMemberBriefMsg)(other)).IsChampionColor ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00f8;
			__obf_state_895_4:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(other)).Vtype != 0)
				{
					goto __obf_state_895_1;
				}
				goto IL_0103;
			__obf_state_895_7:
				((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance = (((ZoneGloryMemorySlotMemberBriefMsg)(other)).DancePerformance);
				goto IL_0134;
			__obf_state_895_9:
				((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId = (((ZoneGloryMemorySlotMemberBriefMsg)(other)).IpId);
				goto IL_00a3;
			__obf_state_895_0:
				((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader = ((((ZoneGloryMemorySlotMemberBriefMsg)(other)).IsLeader ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0065;
			__obf_state_895_default:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(other)).IpId != 0)
				{
					goto __obf_state_895_9;
				}
				goto IL_00a3;
			__obf_state_895_10:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(other)).IsChampionColor)
				{
					goto __obf_state_895_3;
				}
				goto IL_00f8;
			__obf_state_895_6:
				if (((ZoneGloryMemorySlotMemberBriefMsg)(other)).DancePerformance != 0)
				{
					goto __obf_state_895_7;
				}
				goto IL_0134;
			__obf_state_895_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0103:
				goto __obf_state_895_6;
			IL_0065:
				goto __obf_state_895_10;
			IL_00a3:
				goto __obf_state_895_2;
			IL_0134:
				goto __obf_state_895_8;
			IL_00f8:
				goto __obf_state_895_4;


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
					case 11:
						num = ((num2 == (uint)8) ? 3 : 6);
						continue;
					case 4:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_01c6;
						}
						num = 9;
						continue;
					case 9:
						((ZoneGloryMemorySlotMemberBriefMsg)(this)).DancePerformance = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_01c6;
						}
						num = 5;
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsLeader = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 12:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 8);
						continue;
					case 7:
						((ZoneGloryMemorySlotMemberBriefMsg)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneGloryMemorySlotMemberBriefMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 11 : 12);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 != (uint)32) ? 4 : 7);
						continue;
					case 2:
						{
							((ZoneGloryMemorySlotMemberBriefMsg)(this)).IsChampionColor = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_01c6:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
