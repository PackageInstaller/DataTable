namespace Cfg.Cultivation
{
	public sealed class ScriptDifficultyItem : IMessage<ScriptDifficultyItem>, IMessage, IEquatable<ScriptDifficultyItem>, IDeepCloneable<ScriptDifficultyItem>, IBufferMessage
	{
		private static readonly MessageParser<ScriptDifficultyItem> _parser = new MessageParser<ScriptDifficultyItem>(() => new ScriptDifficultyItem());

		private UnknownFieldSet _unknownFields;

		public const int DifficultyFieldNumber = 1;

		private int difficulty_;

		public const int CommissionDurationFieldNumber = 2;

		private int commissionDuration_;

		public const int MemoryCardPointThresholdFieldNumber = 3;

		private int memoryCardPointThreshold_;

		public const int AdditionTimesFieldNumber = 4;

		private int additionTimes_;

		public const int PointsFieldNumber = 5;

		private int points_;

		public const int ScoreMatchPassThresholdFieldNumber = 6;

		private int scoreMatchPassThreshold_;

		public const int FansFieldNumber = 7;

		private int fans_;

		public const int ShopLevelFieldNumber = 8;

		private int shopLevel_;

		public const int TxtContentFieldNumber = 9;

		private int txtContent_;

		public const int TxtTipsFieldNumber = 10;

		private int txtTips_;

		public const int TxtPopupTipsFieldNumber = 11;

		private int txtPopupTips_;

		public const int LockScheduleIDFieldNumber = 12;

		private int lockScheduleID_;

		public const int LockTextIDFieldNumber = 13;

		private int lockTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<ScriptDifficultyItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((-890109571), (890109613))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.ScriptDifficultyItem.Descriptor;

		[DebuggerNonUserCode]
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CommissionDuration
		{
			get
			{
				return commissionDuration_;
			}
			set
			{
				commissionDuration_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MemoryCardPointThreshold
		{
			get
			{
				return memoryCardPointThreshold_;
			}
			set
			{
				memoryCardPointThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AdditionTimes
		{
			get
			{
				return additionTimes_;
			}
			set
			{
				additionTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Points
		{
			get
			{
				return points_;
			}
			set
			{
				points_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreMatchPassThreshold
		{
			get
			{
				return scoreMatchPassThreshold_;
			}
			set
			{
				scoreMatchPassThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShopLevel
		{
			get
			{
				return shopLevel_;
			}
			set
			{
				shopLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TxtContent
		{
			get
			{
				return txtContent_;
			}
			set
			{
				txtContent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TxtTips
		{
			get
			{
				return txtTips_;
			}
			set
			{
				txtTips_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TxtPopupTips
		{
			get
			{
				return txtPopupTips_;
			}
			set
			{
				txtPopupTips_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockScheduleID
		{
			get
			{
				return lockScheduleID_;
			}
			set
			{
				lockScheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockTextID
		{
			get
			{
				return lockTextID_;
			}
			set
			{
				lockTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScriptDifficultyItem()
		{
		}

		[DebuggerNonUserCode]
		public ScriptDifficultyItem(ScriptDifficultyItem other)
			: this()
		{
			difficulty_ = other.difficulty_;
			commissionDuration_ = other.commissionDuration_;
			memoryCardPointThreshold_ = other.memoryCardPointThreshold_;
			additionTimes_ = other.additionTimes_;
			points_ = other.points_;
			scoreMatchPassThreshold_ = other.scoreMatchPassThreshold_;
			fans_ = other.fans_;
			shopLevel_ = other.shopLevel_;
			txtContent_ = other.txtContent_;
			txtTips_ = other.txtTips_;
			txtPopupTips_ = other.txtPopupTips_;
			lockScheduleID_ = other.lockScheduleID_;
			lockTextID_ = other.lockTextID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScriptDifficultyItem Clone()
		{
			return new ScriptDifficultyItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.ScriptDifficultyItem)(this)).Equals((Cfg.Cultivation.ScriptDifficultyItem)(other as ScriptDifficultyItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScriptDifficultyItem other)
		{
			int num = ((other == null) ? 9 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 20:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).LockTextID) ? 29 : 6);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold != ((Cfg.Cultivation.ScriptDifficultyItem)(other)).MemoryCardPointThreshold) ? 7 : 12);
					break;
				case 17:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtTips) ? 19 : 27);
					break;
				default:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 21:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).ScoreMatchPassThreshold) ? 15 : 22);
					break;
				case 16:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).Fans) ? 1 : 14);
					break;
				case 22:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 3 : 0);
					break;
				case 18:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).ShopLevel) ? 25 : 16);
					break;
				case 24:
					return (byte)(0) != 0;
				case 26:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).CommissionDuration) ? 5 : 10);
					break;
				case 28:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points != ((Cfg.Cultivation.ScriptDifficultyItem)(other)).Points) ? 24 : 21);
					break;
				case 25:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtContent) ? 17 : 23);
					break;
				case 0:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty != ((Cfg.Cultivation.ScriptDifficultyItem)(other)).Difficulty) ? 11 : 26);
					break;
				case 13:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).LockScheduleID) ? 20 : 4);
					break;
				case 12:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes != ((Cfg.Cultivation.ScriptDifficultyItem)(other)).AdditionTimes) ? 18 : 28);
					break;
				case 4:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips == ((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtPopupTips) ? 13 : 8);
					break;
				case 29:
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
				case 21:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0255;
				case 24:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0464;
				case 3:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration != 0)
					{
						num = 20;
						continue;
					}
					goto IL_00c8;
				case 18:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0308;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID.GetHashCode()));
					goto IL_0459;
				case 19:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes.GetHashCode();
					goto IL_0096;
				case 2:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips.GetHashCode();
					goto IL_0260;
				case 11:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0459;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00de;
				case 22:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0260;
				case 6:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID.GetHashCode();
					goto IL_0178;
				case 14:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel != 0)
					{
						num = 12;
						continue;
					}
					goto IL_026b;
				case 12:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel.GetHashCode();
					goto IL_026b;
				case 23:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips.GetHashCode();
					goto IL_0313;
				case 26:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold.GetHashCode();
					goto IL_02fd;
				case 16:
					if (_unknownFields != null)
					{
						num = 15;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent.GetHashCode()));
					goto IL_0308;
				case 0:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0096;
				case 17:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0178;
				case 25:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans.GetHashCode()));
					goto IL_0464;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold.GetHashCode()));
					goto IL_0255;
				case 13:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0158;
				case 27:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points.GetHashCode();
					goto IL_0158;
				case 1:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold != 0)
					{
						num = 26;
						continue;
					}
					goto IL_02fd;
				case 15:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration.GetHashCode()));
					goto IL_00c8;
				case 8:
					num2 ^= ((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty.GetHashCode();
					goto IL_00de;
				case 10:
					{
						if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips != 0)
						{
							num = 23;
							continue;
						}
						goto IL_0313;
					}
					IL_0459:
					num = 17;
					continue;
					IL_0158:
					num = 21;
					continue;
					IL_0464:
					num = 14;
					continue;
					IL_0308:
					num = 10;
					continue;
					IL_02fd:
					num = 0;
					continue;
					IL_0313:
					num = 22;
					continue;
					IL_026b:
					num = 18;
					continue;
					IL_0178:
					num = 16;
					continue;
					IL_00c8:
					num = 1;
					continue;
					IL_00de:
					num = 3;
					continue;
					IL_0255:
					num = 24;
					continue;
					IL_0260:
					num = 11;
					continue;
					IL_0096:
					num = 13;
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
						goto __obf_state_985_default;
			__obf_state_985_13:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans != 0)
				{
					goto __obf_state_985_14;
				}
				goto IL_0312;
			__obf_state_985_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty));
				goto IL_0307;
			__obf_state_985_8:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID != 0)
				{
					goto __obf_state_985_25;
				}
				goto IL_02fc;
			__obf_state_985_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips));
				goto IL_0276;
			__obf_state_985_1:
				if (_unknownFields != null)
				{
					goto __obf_state_985_9;
				}
				return;
			__obf_state_985_26:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold != 0)
				{
					goto __obf_state_985_23;
				}
				goto IL_037f;
			__obf_state_985_default:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty != 0)
				{
					goto __obf_state_985_27;
				}
				goto IL_0307;
			__obf_state_985_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold));
				goto IL_042e;
			__obf_state_985_16:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel != 0)
				{
					goto __obf_state_985_4;
				}
				goto IL_02d0;
			__obf_state_985_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel));
				goto IL_02d0;
			__obf_state_985_21:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes != 0)
				{
					goto __obf_state_985_5;
				}
				goto IL_008c;
			__obf_state_985_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID));
				goto IL_02fc;
			__obf_state_985_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans));
				goto IL_0312;
			__obf_state_985_10:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips != 0)
				{
					goto __obf_state_985_18;
				}
				goto IL_0276;
			__obf_state_985_20:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points != 0)
				{
					goto __obf_state_985_15;
				}
				goto IL_051f;
			__obf_state_985_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_985_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold));
				goto IL_037f;
			__obf_state_985_24:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold != 0)
				{
					goto __obf_state_985_6;
				}
				goto IL_042e;
			__obf_state_985_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes));
				goto IL_008c;
			__obf_state_985_17:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID != 0)
				{
					goto __obf_state_985_19;
				}
				goto IL_0497;
			__obf_state_985_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points));
				goto IL_051f;
			__obf_state_985_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent));
				goto IL_0168;
			__obf_state_985_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID));
				goto IL_0497;
			__obf_state_985_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration));
				goto IL_01fa;
			__obf_state_985_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips));
				goto IL_00a2;
			__obf_state_985_3:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration != 0)
				{
					goto __obf_state_985_11;
				}
				goto IL_01fa;
			__obf_state_985_2:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips != 0)
				{
					goto __obf_state_985_22;
				}
				goto IL_00a2;
			__obf_state_985_12:
				{
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent != 0)
					{
						goto __obf_state_985_0;
					}
					goto IL_0168;
				}
			IL_0307:
				goto __obf_state_985_3;
			IL_037f:
				goto __obf_state_985_13;
			IL_00a2:
				goto __obf_state_985_10;
			IL_01fa:
				goto __obf_state_985_24;
			IL_0168:
				goto __obf_state_985_2;
			IL_0497:
				goto __obf_state_985_1;
			IL_0276:
				goto __obf_state_985_8;
			IL_051f:
				goto __obf_state_985_26;
			IL_0312:
				goto __obf_state_985_16;
			IL_008c:
				goto __obf_state_985_20;
			IL_02fc:
				goto __obf_state_985_17;
			IL_02d0:
				goto __obf_state_985_12;
			IL_042e:
				goto __obf_state_985_21;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0251;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID));
					goto IL_02f8;
				case 26:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes));
					goto IL_0246;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID));
					goto IL_0251;
				case 22:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel))))));
					goto IL_0543;
				case 4:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points != 0)
					{
						num = 2;
						continue;
					}
					goto IL_043e;
				case 21:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01fb;
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold))));
					goto IL_013d;
				case 24:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0081;
				case 8:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0543;
				case 27:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips))));
					goto IL_0148;
				case 15:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0148;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration));
					goto IL_0351;
				case 3:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0351;
				case 6:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0246;
				case 14:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 20:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01b5;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty != 0)
					{
						num = 9;
						continue;
					}
					goto IL_04b6;
				case 11:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02f8;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty));
					goto IL_04b6;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold))))));
					goto IL_01fb;
				case 25:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans));
					goto IL_04cc;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent));
					goto IL_0081;
				case 17:
					if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans != 0)
					{
						num = 25;
						continue;
					}
					goto IL_04cc;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips));
					goto IL_01b5;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points));
					goto IL_043e;
				case 19:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 7:
					{
						if (((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold != 0)
						{
							num = 18;
							continue;
						}
						goto IL_013d;
					}
					IL_01fb:
					num = 17;
					continue;
					IL_0251:
					num = 11;
					continue;
					IL_04cc:
					num = 8;
					continue;
					IL_043e:
					num = 21;
					continue;
					IL_04b6:
					num = 3;
					continue;
					IL_0543:
					num = 24;
					continue;
					IL_01b5:
					num = 15;
					continue;
					IL_0351:
					num = 7;
					continue;
					IL_0246:
					num = 4;
					continue;
					IL_0148:
					num = 1;
					continue;
					IL_02f8:
					num = 19;
					continue;
					IL_0081:
					num = 20;
					continue;
					IL_013d:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScriptDifficultyItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_986_default;
			__obf_state_986_18:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).ShopLevel != 0)
				{
					goto __obf_state_986_15;
				}
				goto IL_011a;
			__obf_state_986_1:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).LockTextID != 0)
				{
					goto __obf_state_986_17;
				}
				goto IL_0104;
			__obf_state_986_16:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).Fans != 0)
				{
					goto __obf_state_986_19;
				}
				goto IL_010f;
			__obf_state_986_3:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).AdditionTimes);
				goto IL_036e;
			__obf_state_986_10:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).MemoryCardPointThreshold);
				goto IL_01dc;
			__obf_state_986_24:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).ScoreMatchPassThreshold);
				goto IL_0208;
			__obf_state_986_5:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).CommissionDuration);
				goto IL_0222;
			__obf_state_986_9:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).Points != 0)
				{
					goto __obf_state_986_14;
				}
				goto IL_0268;
			__obf_state_986_17:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).LockTextID);
				goto IL_0104;
			__obf_state_986_26:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).AdditionTimes != 0)
				{
					goto __obf_state_986_3;
				}
				goto IL_036e;
			__obf_state_986_11:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).Difficulty);
				goto IL_0394;
			__obf_state_986_25:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtPopupTips != 0)
				{
					goto __obf_state_986_7;
				}
				goto IL_0273;
			__obf_state_986_21:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtTips != 0)
				{
					goto __obf_state_986_12;
				}
				goto IL_0323;
			__obf_state_986_8:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).MemoryCardPointThreshold != 0)
				{
					goto __obf_state_986_10;
				}
				goto IL_01dc;
			__obf_state_986_23:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtContent != 0)
				{
					goto __obf_state_986_13;
				}
				goto IL_03ae;
			__obf_state_986_6:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).LockScheduleID);
				goto IL_02f2;
			__obf_state_986_14:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).Points);
				goto IL_0268;
			__obf_state_986_7:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtPopupTips);
				goto IL_0273;
			__obf_state_986_12:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtTips);
				goto IL_0323;
			__obf_state_986_15:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).ShopLevel);
				goto IL_011a;
			__obf_state_986_0:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).CommissionDuration != 0)
				{
					goto __obf_state_986_5;
				}
				goto IL_0222;
			__obf_state_986_13:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).TxtContent);
				goto IL_03ae;
			__obf_state_986_19:
				((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans = (((Cfg.Cultivation.ScriptDifficultyItem)(other)).Fans);
				goto IL_010f;
			__obf_state_986_default:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).Difficulty != 0)
				{
					goto __obf_state_986_11;
				}
				goto IL_0394;
			__obf_state_986_4:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).ScoreMatchPassThreshold != 0)
				{
					goto __obf_state_986_24;
				}
				goto IL_0208;
			__obf_state_986_20:
				if (((Cfg.Cultivation.ScriptDifficultyItem)(other)).LockScheduleID != 0)
				{
					goto __obf_state_986_6;
				}
				goto IL_02f2;
			__obf_state_986_22:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01dc:
				goto __obf_state_986_26;
			IL_036e:
				goto __obf_state_986_9;
			IL_02f2:
				goto __obf_state_986_1;
			IL_03ae:
				goto __obf_state_986_21;
			IL_010f:
				goto __obf_state_986_18;
			IL_0323:
				goto __obf_state_986_25;
			IL_0273:
				goto __obf_state_986_20;
			IL_0394:
				goto __obf_state_986_0;
			IL_011a:
				goto __obf_state_986_23;
			IL_0104:
				goto __obf_state_986_22;
			IL_0268:
				goto __obf_state_986_4;
			IL_0222:
				goto __obf_state_986_8;
			IL_0208:
				goto __obf_state_986_16;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 18:
						num = ((num2 != (uint)ExprUtility.Xor((537900291), (537900387))) ? 29 : 24);
						continue;
					case 1:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_028f;
						}
						num = 28;
						continue;
					case 5:
						if (num2 != (uint)72)
						{
							goto IL_028f;
						}
						num = 0;
						continue;
					case 20:
						num = ((num2 <= (uint)72) ? 23 : 30);
						continue;
					case 26:
						num = ((num2 != (uint)64) ? 5 : 31);
						continue;
					case 15:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						num = ((num2 > (uint)(88)) ? 18 : 12);
						continue;
					case 16:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 == (uint)8) ? 4 : 25);
						continue;
					case 3:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 != (uint)(40)) ? 1 : 22);
						continue;
					case 0:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 == (uint)56) ? 15 : 26);
						continue;
					case 22:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).Points = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 20 : 21);
						continue;
					case 12:
						num = ((num2 != (uint)80) ? 7 : 6);
						continue;
					case 21:
						num = ((num2 > (uint)(24)) ? 2 : 14);
						continue;
					case 2:
						num = ((num2 == (uint)32) ? 16 : 17);
						continue;
					case 24:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						num = ((num2 != (uint)16) ? 9 : 13);
						continue;
					case 7:
						if (num2 != (uint)(88))
						{
							goto IL_028f;
						}
						num = 27;
						continue;
					case 29:
						if (num2 == (uint)104)
						{
							num = 3;
							continue;
						}
						goto IL_028f;
					case 10:
						((Cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)(24))
						{
							goto IL_028f;
						}
						num = 10;
						continue;
					case 4:
						{
							((Cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_028f:
						num = 19;
						continue;
					}
					break;
				}
			}
		}
	}
}
