namespace Vcm.Protocol
{
	public sealed class ZoneCultivateExplosionPointDetailInfo : IMessage<ZoneCultivateExplosionPointDetailInfo>, IMessage, IEquatable<ZoneCultivateExplosionPointDetailInfo>, IDeepCloneable<ZoneCultivateExplosionPointDetailInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateExplosionPointDetailInfo> _parser = new MessageParser<ZoneCultivateExplosionPointDetailInfo>(() => new ZoneCultivateExplosionPointDetailInfo());

		private UnknownFieldSet _unknownFields;

		public const int RoundFieldNumber = 1;

		private int round_;

		public const int ExplosionPointIdFieldNumber = 2;

		private int explosionPointId_;

		public const int UnlockedFieldNumber = 3;

		private int unlocked_;

		public const int ScheduleIdFieldNumber = 4;

		private int scheduleId_;

		public const int ScheduleStageFieldNumber = 5;

		private int scheduleStage_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateExplosionPointDetailInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[73];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateExplosionPointDetailInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Round
		{
			get
			{
				return round_;
			}
			set
			{
				round_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExplosionPointId
		{
			get
			{
				return explosionPointId_;
			}
			set
			{
				explosionPointId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Unlocked
		{
			get
			{
				return unlocked_;
			}
			set
			{
				unlocked_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleStage
		{
			get
			{
				return scheduleStage_;
			}
			set
			{
				scheduleStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointDetailInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointDetailInfo(ZoneCultivateExplosionPointDetailInfo other)
			: this()
		{
			round_ = other.round_;
			explosionPointId_ = other.explosionPointId_;
			unlocked_ = other.unlocked_;
			scheduleId_ = other.scheduleId_;
			scheduleStage_ = other.scheduleStage_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointDetailInfo Clone()
		{
			return new ZoneCultivateExplosionPointDetailInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateExplosionPointDetailInfo)(this)).Equals((ZoneCultivateExplosionPointDetailInfo)(other as ZoneCultivateExplosionPointDetailInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateExplosionPointDetailInfo other)
		{
			int num = ((other == null) ? 2 : 10);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage == ((ZoneCultivateExplosionPointDetailInfo)(other)).ScheduleStage) ? 11 : 3);
					break;
				case 6:
					num = ((((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked == ((ZoneCultivateExplosionPointDetailInfo)(other)).Unlocked) ? 1 : 13);
					break;
				case 8:
					num = ((((ZoneCultivateExplosionPointDetailInfo)(this)).Round != ((ZoneCultivateExplosionPointDetailInfo)(other)).Round) ? 7 : 0);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((other != this) ? 8 : 5);
					break;
				case 0:
					num = ((((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId == ((ZoneCultivateExplosionPointDetailInfo)(other)).ExplosionPointId) ? 6 : 12);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId != ((ZoneCultivateExplosionPointDetailInfo)(other)).ScheduleId) ? 9 : 4);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).Round != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00bc;
				case 0:
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0106;
				case 3:
					num2 ^= ((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage.GetHashCode();
					goto IL_0188;
				case 11:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId.GetHashCode()));
					goto IL_01be;
				case 4:
					num2 ^= ((ZoneCultivateExplosionPointDetailInfo)(this)).Round.GetHashCode();
					goto IL_00bc;
				case 5:
					num2 ^= ((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId.GetHashCode();
					goto IL_0106;
				case 10:
					num2 ^= ((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked.GetHashCode();
					goto IL_0051;
				case 2:
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01be;
				case 6:
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0188;
				case 1:
					{
						if (((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked != 0)
						{
							num = 10;
							continue;
						}
						goto IL_0051;
					}
					IL_00bc:
					num = 0;
					continue;
					IL_0106:
					num = 1;
					continue;
					IL_0051:
					num = 2;
					continue;
					IL_01be:
					num = 6;
					continue;
					IL_0188:
					num = 11;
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
						goto __obf_state_720_default;
			__obf_state_720_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked));
				goto IL_00de;
			__obf_state_720_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage));
				goto IL_006f;
			__obf_state_720_0:
				if (_unknownFields != null)
				{
					goto __obf_state_720_4;
				}
				return;
			__obf_state_720_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_720_11:
				if (((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId != 0)
				{
					goto __obf_state_720_2;
				}
				goto IL_0077;
			__obf_state_720_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId));
				goto IL_0077;
			__obf_state_720_8:
				if (((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId != 0)
				{
					goto __obf_state_720_7;
				}
				goto IL_0156;
			__obf_state_720_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId));
				goto IL_0156;
			__obf_state_720_default:
				if (((ZoneCultivateExplosionPointDetailInfo)(this)).Round != 0)
				{
					goto __obf_state_720_5;
				}
				goto IL_00ad;
			__obf_state_720_3:
				if (((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage != 0)
				{
					goto __obf_state_720_10;
				}
				goto IL_006f;
			__obf_state_720_9:
				if (((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked != 0)
				{
					goto __obf_state_720_1;
				}
				goto IL_00de;
			__obf_state_720_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateExplosionPointDetailInfo)(this)).Round));
					goto IL_00ad;
				}
			IL_00de:
				goto __obf_state_720_8;
			IL_00ad:
				goto __obf_state_720_11;
			IL_006f:
				goto __obf_state_720_0;
			IL_0156:
				goto __obf_state_720_3;
			IL_0077:
				goto __obf_state_720_9;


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
				case 10:
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00e3;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).Round != 0)
					{
						num = 1;
						continue;
					}
					goto IL_003e;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId))));
					goto IL_0114;
				case 11:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId));
					goto IL_00e3;
				case 4:
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c8;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateExplosionPointDetailInfo)(this)).Round));
					goto IL_003e;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked))));
					goto IL_0221;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage));
					goto IL_00c8;
				case 8:
					if (((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0221;
				case 9:
					{
						if (((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0114;
					}
					IL_00e3:
					num = 8;
					continue;
					IL_003e:
					num = 10;
					continue;
					IL_0221:
					num = 9;
					continue;
					IL_00c8:
					num = 11;
					continue;
					IL_0114:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateExplosionPointDetailInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_721_default;
			__obf_state_721_1:
				((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage = (((ZoneCultivateExplosionPointDetailInfo)(other)).ScheduleStage);
				goto IL_00c4;
			__obf_state_721_5:
				((ZoneCultivateExplosionPointDetailInfo)(this)).Round = (((ZoneCultivateExplosionPointDetailInfo)(other)).Round);
				goto IL_0072;
			__obf_state_721_6:
				if (((ZoneCultivateExplosionPointDetailInfo)(other)).ScheduleStage != 0)
				{
					goto __obf_state_721_1;
				}
				goto IL_00c4;
			__obf_state_721_9:
				if (((ZoneCultivateExplosionPointDetailInfo)(other)).ExplosionPointId != 0)
				{
					goto __obf_state_721_0;
				}
				goto IL_014c;
			__obf_state_721_4:
				((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked = (((ZoneCultivateExplosionPointDetailInfo)(other)).Unlocked);
				goto IL_009c;
			__obf_state_721_10:
				if (((ZoneCultivateExplosionPointDetailInfo)(other)).ScheduleId != 0)
				{
					goto __obf_state_721_8;
				}
				goto IL_00b9;
			__obf_state_721_8:
				((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId = (((ZoneCultivateExplosionPointDetailInfo)(other)).ScheduleId);
				goto IL_00b9;
			__obf_state_721_3:
				if (((ZoneCultivateExplosionPointDetailInfo)(other)).Unlocked != 0)
				{
					goto __obf_state_721_4;
				}
				goto IL_009c;
			__obf_state_721_0:
				((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId = (((ZoneCultivateExplosionPointDetailInfo)(other)).ExplosionPointId);
				goto IL_014c;
			__obf_state_721_default:
				if (((ZoneCultivateExplosionPointDetailInfo)(other)).Round != 0)
				{
					goto __obf_state_721_5;
				}
				goto IL_0072;
			__obf_state_721_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c4:
				goto __obf_state_721_2;
			IL_0072:
				goto __obf_state_721_9;
			IL_00b9:
				goto __obf_state_721_6;
			IL_009c:
				goto __obf_state_721_10;
			IL_014c:
				goto __obf_state_721_3;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_0164;
						}
						num = 10;
						continue;
					case 9:
						((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((ZoneCultivateExplosionPointDetailInfo)(this)).ExplosionPointId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneCultivateExplosionPointDetailInfo)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_0164;
						}
						num = 9;
						continue;
					case 7:
						num = ((num2 == (uint)32) ? 4 : 8);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 12:
						num = ((num2 != (uint)(24)) ? 7 : 6);
						continue;
					case 6:
						((ZoneCultivateExplosionPointDetailInfo)(this)).Unlocked = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)8) ? 0 : 3);
						continue;
					case 3:
						((ZoneCultivateExplosionPointDetailInfo)(this)).Round = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 2 : 12);
						continue;
					case 1:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0164:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
