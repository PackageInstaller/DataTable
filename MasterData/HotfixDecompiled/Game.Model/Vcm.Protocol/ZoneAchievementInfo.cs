namespace Vcm.Protocol
{
	public sealed class ZoneAchievementInfo : IMessage<ZoneAchievementInfo>, IMessage, IEquatable<ZoneAchievementInfo>, IDeepCloneable<ZoneAchievementInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAchievementInfo> _parser = new MessageParser<ZoneAchievementInfo>(() => new ZoneAchievementInfo());

		private UnknownFieldSet _unknownFields;

		public const int AchieveIdFieldNumber = 1;

		private int achieveId_;

		public const int ProgressFieldNumber = 2;

		private int progress_;

		public const int StateFieldNumber = 3;

		private int state_;

		public const int FinishTimeFieldNumber = 4;

		private long finishTime_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAchievementInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-481641651), (-481641513))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAchievementInfo.Descriptor;

		[DebuggerNonUserCode]
		public int AchieveId
		{
			get
			{
				return achieveId_;
			}
			set
			{
				achieveId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Progress
		{
			get
			{
				return progress_;
			}
			set
			{
				progress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long FinishTime
		{
			get
			{
				return finishTime_;
			}
			set
			{
				finishTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAchievementInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAchievementInfo(ZoneAchievementInfo other)
			: this()
		{
			achieveId_ = other.achieveId_;
			progress_ = other.progress_;
			state_ = other.state_;
			finishTime_ = other.finishTime_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAchievementInfo Clone()
		{
			return new ZoneAchievementInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAchievementInfo)(this)).Equals((ZoneAchievementInfo)(other as ZoneAchievementInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAchievementInfo other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((ZoneAchievementInfo)(this)).Progress != ((ZoneAchievementInfo)(other)).Progress) ? 6 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneAchievementInfo)(this)).AchieveId == ((ZoneAchievementInfo)(other)).AchieveId) ? 10 : 7);
					break;
				case 0:
					num = ((other != this) ? 3 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneAchievementInfo)(this)).State == ((ZoneAchievementInfo)(other)).State) ? 11 : 2);
					break;
				case 11:
					num = ((((ZoneAchievementInfo)(this)).FinishTime == ((ZoneAchievementInfo)(other)).FinishTime) ? 8 : 9);
					break;
				case 7:
					return (byte)(0) != 0;
				case 8:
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
				case 9:
					num2 ^= ((ZoneAchievementInfo)(this)).AchieveId.GetHashCode();
					goto IL_0159;
				case 3:
					if (((ZoneAchievementInfo)(this)).Progress != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 ^= ((ZoneAchievementInfo)(this)).State.GetHashCode();
					goto IL_00f5;
				default:
					num2 = 1;
					if (((ZoneAchievementInfo)(this)).AchieveId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0159;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneAchievementInfo)(this)).FinishTime.GetHashCode()));
					goto IL_0051;
				case 2:
					if (((ZoneAchievementInfo)(this)).FinishTime != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0051;
				case 0:
					num2 ^= ((ZoneAchievementInfo)(this)).Progress.GetHashCode();
					goto IL_0070;
				case 6:
					{
						if (((ZoneAchievementInfo)(this)).State != 0)
						{
							num = 8;
							continue;
						}
						goto IL_00f5;
					}
					IL_0159:
					num = 3;
					continue;
					IL_0051:
					num = 4;
					continue;
					IL_0070:
					num = 6;
					continue;
					IL_00f5:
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
						goto __obf_state_291_default;
			__obf_state_291_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneAchievementInfo)(this)).FinishTime));
				goto IL_019f;
			__obf_state_291_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementInfo)(this)).State));
				goto IL_00eb;
			__obf_state_291_4:
				if (_unknownFields != null)
				{
					goto __obf_state_291_9;
				}
				return;
			__obf_state_291_8:
				if (((ZoneAchievementInfo)(this)).Progress != 0)
				{
					goto __obf_state_291_6;
				}
				goto IL_0039;
			__obf_state_291_0:
				if (((ZoneAchievementInfo)(this)).FinishTime != 0L)
				{
					goto __obf_state_291_7;
				}
				goto IL_019f;
			__obf_state_291_default:
				if (((ZoneAchievementInfo)(this)).AchieveId != 0)
				{
					goto __obf_state_291_1;
				}
				goto IL_0041;
			__obf_state_291_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_291_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementInfo)(this)).Progress));
				goto IL_0039;
			__obf_state_291_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementInfo)(this)).AchieveId));
				goto IL_0041;
			__obf_state_291_5:
				{
					if (((ZoneAchievementInfo)(this)).State != 0)
					{
						goto __obf_state_291_3;
					}
					goto IL_00eb;
				}
			IL_019f:
				goto __obf_state_291_4;
			IL_0041:
				goto __obf_state_291_8;
			IL_00eb:
				goto __obf_state_291_0;
			IL_0039:
				goto __obf_state_291_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((ZoneAchievementInfo)(this)).State != 0)
					{
						num = 9;
						continue;
					}
					goto IL_011b;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAchievementInfo)(this)).Progress))));
					goto IL_0039;
				case 3:
					if (((ZoneAchievementInfo)(this)).Progress != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0039;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAchievementInfo)(this)).AchieveId))));
					goto IL_0041;
				case 0:
					if (((ZoneAchievementInfo)(this)).FinishTime != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0051;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneAchievementInfo)(this)).FinishTime));
					goto IL_0051;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneAchievementInfo)(this)).AchieveId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 9:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAchievementInfo)(this)).State))));
						goto IL_011b;
					}
					IL_0039:
					num = 1;
					continue;
					IL_0051:
					num = 7;
					continue;
					IL_0041:
					num = 3;
					continue;
					IL_011b:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAchievementInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_292_default;
			__obf_state_292_0:
				((ZoneAchievementInfo)(this)).FinishTime = (((ZoneAchievementInfo)(other)).FinishTime);
				goto IL_012f;
			__obf_state_292_3:
				if (((ZoneAchievementInfo)(other)).FinishTime != 0L)
				{
					goto __obf_state_292_0;
				}
				goto IL_012f;
			__obf_state_292_7:
				((ZoneAchievementInfo)(this)).AchieveId = (((ZoneAchievementInfo)(other)).AchieveId);
				goto IL_0124;
			__obf_state_292_5:
				((ZoneAchievementInfo)(this)).State = (((ZoneAchievementInfo)(other)).State);
				goto IL_005a;
			__obf_state_292_default:
				if (((ZoneAchievementInfo)(other)).AchieveId != 0)
				{
					goto __obf_state_292_7;
				}
				goto IL_0124;
			__obf_state_292_1:
				if (((ZoneAchievementInfo)(other)).Progress != 0)
				{
					goto __obf_state_292_2;
				}
				goto IL_00b6;
			__obf_state_292_6:
				if (((ZoneAchievementInfo)(other)).State != 0)
				{
					goto __obf_state_292_5;
				}
				goto IL_005a;
			__obf_state_292_2:
				((ZoneAchievementInfo)(this)).Progress = (((ZoneAchievementInfo)(other)).Progress);
				goto IL_00b6;
			__obf_state_292_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012f:
				goto __obf_state_292_4;
			IL_00b6:
				goto __obf_state_292_6;
			IL_005a:
				goto __obf_state_292_3;
			IL_0124:
				goto __obf_state_292_1;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((ZoneAchievementInfo)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 5 : 4);
						continue;
					case 8:
						((ZoneAchievementInfo)(this)).AchieveId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 6 : 9);
						continue;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_0189;
						}
						num = 7;
						continue;
					case 10:
						((ZoneAchievementInfo)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)8) ? 0 : 8);
						continue;
					case 7:
						((ZoneAchievementInfo)(this)).FinishTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 0:
						{
							if (num2 == (uint)16)
							{
								num = 10;
								continue;
							}
							goto IL_0189;
						}
						IL_0189:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
