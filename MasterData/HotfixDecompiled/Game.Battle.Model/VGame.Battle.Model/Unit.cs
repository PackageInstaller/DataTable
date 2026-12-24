namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class Unit : Entity, IAwake<int>, IDestroy, IPreDispose, ITransform, IUniAgent, IPauseState, IViewMirrorSource, IMemoryPackable<Unit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class UnitFormatter : MemoryPackFormatter<Unit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Unit value)
			{
				Unit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Unit value)
			{
				Unit.Deserialize(ref reader, ref value);
			}
		}

		private static FP MaxDistance;

		public static int DistanceLimitUnlock;

		public static TSVector CurCenter;

		private TSVector position;

		private TSQuaternion rotation;

		public TSVector localScale;

		public bool editorPause;

		private HashSet<EPauseFlag> battlePause;

		private int m_freezeFrames;

		public bool _bHost;

		public int LogicId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (120180315));
						goto IL_0050;
					case 2:
						{
							unit.<LogicId>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool bLogicActive
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 2:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (166778228));
						goto IL_004a;
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 0:
						{
							unit.<bLogicActive>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						unit = unit2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool bSetLogicActive
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (52294687));
						goto IL_0050;
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 2:
						{
							unit.<bSetLogicActive>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		[LogTrackIgnore]
		int IViewMirrorSource.ViewId => ((Unit)(this)).LogicId;

		public int ConfigId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (172450684));
						goto IL_004a;
					case 1:
						{
							unit.<ConfigId>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						unit = unit2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool AgainstWinPriority
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 1:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (98023089));
						goto IL_0050;
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							unit.<AgainstWinPriority>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool EffectSuppressed
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (83917827));
						goto IL_0050;
					case 1:
						{
							unit.<EffectSuppressed>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 1;
						break;
					}
				}
			}
		}

		[MemoryPackIgnore]
		public int ChangeDefOverrideId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 1:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (119285159));
						goto IL_004a;
					default:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 2:
						{
							unit.<ChangeDefOverrideId>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		[MemoryPackIgnore]
		public ChangeDefSkillInfo ChangeDefSkillInfo
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Unit unit = default;
				ChangeDefSkillInfo changeDefSkillInfo = default;
				while (true)
				{
					Unit unit2;
					ChangeDefSkillInfo changeDefSkillInfo2;
					switch (num)
					{
					case 2:
						unit2 = unit;
						changeDefSkillInfo2 = changeDefSkillInfo;
						TraceRt.WO((changeDefSkillInfo2), (60393371));
						goto IL_0051;
					default:
						unit2 = this;
						changeDefSkillInfo2 = value;
						if (TraceRt.On)
						{
							changeDefSkillInfo = changeDefSkillInfo2;
							unit = unit2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 0:
						{
							unit.<ChangeDefSkillInfo>k__BackingField = changeDefSkillInfo;
							return;
						}
						IL_0051:
						changeDefSkillInfo = changeDefSkillInfo2;
						unit = unit2;
						num = 0;
						break;
					}
				}
			}
		}

		public cfg.unit.CUnit Config
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((Unit)(this)).ConfigId));
				}
				TraceRt.E0((371937767));
				goto IL_0018;
			}
		}

		public new long Id => ((Unit)(this)).LogicId;

		public string Identifier
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Unit unit = default;
				object obj = default;
				while (true)
				{
					Unit unit2;
					object obj2;
					switch (num)
					{
					case 1:
						unit2 = unit;
						obj2 = obj;
						TraceRt.WO((obj2), (0x770C5C1A ^ 1625284651));
						goto IL_0051;
					default:
						unit2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 2:
						{
							unit.<Identifier>k__BackingField = (string)obj;
							return;
						}
						IL_0051:
						obj = obj2;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		public EEntityType Type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (68612122));
						goto IL_004a;
					case 2:
						{
							unit.<Type>k__BackingField = (EEntityType)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		public int TeamCode
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 1:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (98411925));
						goto IL_004a;
					default:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 0:
						{
							unit.<TeamCode>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						unit = unit2;
						num = 0;
						break;
					}
				}
			}
		}

		public int Style
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (128540095));
						goto IL_004a;
					case 1:
						{
							unit.<Style>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						unit = unit2;
						num = 1;
						break;
					}
				}
			}
		}

		public Unit RootUnit
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Unit unit = default;
				Unit unit2 = default;
				while (true)
				{
					Unit unit3;
					Unit unit4;
					switch (num)
					{
					case 1:
						unit3 = unit;
						unit4 = unit2;
						TraceRt.WO((unit4), (384877584));
						goto IL_004b;
					default:
						unit3 = this;
						unit4 = value;
						if (TraceRt.On)
						{
							unit2 = unit4;
							unit = unit3;
							num = 1;
							break;
						}
						goto IL_004b;
					case 2:
						{
							unit.<RootUnit>k__BackingField = unit2;
							return;
						}
						IL_004b:
						unit2 = unit4;
						unit = unit3;
						num = 2;
						break;
					}
				}
			}
		}

		public Unit FollowUnit
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Unit unit2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit3;
					Unit unit4;
					switch (num)
					{
					default:
						unit3 = this;
						unit4 = value;
						if (TraceRt.On)
						{
							unit2 = unit4;
							unit = unit3;
							num = 0;
							break;
						}
						goto IL_005a;
					case 0:
						unit3 = unit;
						unit4 = unit2;
						TraceRt.WO((unit4), (ExprUtility.Xor((1426858493), (1091400279))));
						goto IL_005a;
					case 2:
						{
							unit.<FollowUnit>k__BackingField = unit2;
							return;
						}
						IL_005a:
						unit2 = unit4;
						unit = unit3;
						num = 2;
						break;
					}
				}
			}
		}

		public unsafe TSVector Position_NoCheck
		{
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 6;
					goto IL_0008;
				}
				goto IL_0081;
				IL_0081:
				num = 3;
				goto IL_0008;
				IL_0008:
				BattleLogicWriteDigest battleLogicWriteDigest = default;
				Unit unit = default;
				TSVector tSVector = default;
				while (true)
				{
					Unit unit2;
					TSVector tSVector2;
					switch (num)
					{
					case 3:
					{
						BattleLogicWriteDigest battleLogicWriteDigest2 = BattleLogicWriteDigest.Current;
						if (battleLogicWriteDigest2 == null)
						{
							battleLogicWriteDigest = battleLogicWriteDigest2;
							num = 0;
						}
						else
						{
							battleLogicWriteDigest = battleLogicWriteDigest2;
							num = 5;
						}
						continue;
					}
					case 4:
						unit2 = unit;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (57654366));
						goto IL_00ed;
					case 0:
						num = 1;
						continue;
					case 1:
						unit2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							unit = unit2;
							num = 4;
							continue;
						}
						goto IL_00ed;
					case 5:
						((BattleLogicWriteDigest)(battleLogicWriteDigest)).Position((((Unit)(this)).LogicId), in *(TSVector*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref position)), in *(TSVector*)((UIntPtr)(&value)));
						goto case 0;
					case 2:
						{
							unit.position = tSVector;
							return;
						}
						IL_00ed:
						tSVector = tSVector2;
						unit = unit2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((203278175));
				goto IL_0081;
			}
		}

		public FP lastDistance
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Unit unit = default;
				FP fP = default;
				while (true)
				{
					Unit unit2;
					FP fP2;
					switch (num)
					{
					case 0:
						unit2 = unit;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((2120740471), (-1889436660))));
						goto IL_0059;
					default:
						unit2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 2:
						{
							unit.<lastDistance>k__BackingField = fP;
							return;
						}
						IL_0059:
						fP = fP2;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		public unsafe TSVector Position
		{
			get
			{
				return position;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_000b;
				}
				goto IL_0207;
				IL_0207:
				num = 11;
				goto IL_000b;
				IL_000b:
				TSVector tSVector2 = default;
				TSVector tSVector = default;
				Unit unit = default;
				BattleLogicWriteDigest battleLogicWriteDigest = default;
				FP fP = default;
				while (true)
				{
					TSVector tSVector3;
					Unit unit2;
					TSVector tSVector4;
					switch (num)
					{
					case 2:
						num = 12;
						continue;
					case 3:
						num = ((!(((Unit)(this)).lastDistance) > (MaxDistance)) ? 14 : 0);
						continue;
					case 14:
						tSVector3 = (tSVector2) - (CurCenter);
						tSVector2 = ((((TSVector*)((nint)(&tSVector3)))->normalized) * (MaxDistance)) + (CurCenter);
						goto IL_00de;
					case 12:
						unit2 = this;
						tSVector4 = tSVector2;
						if (TraceRt.On)
						{
							tSVector = tSVector4;
							unit = unit2;
							num = 8;
							continue;
						}
						goto IL_02f3;
					case 1:
					{
						BattleLogicWriteDigest battleLogicWriteDigest2 = BattleLogicWriteDigest.Current;
						if (battleLogicWriteDigest2 == null)
						{
							battleLogicWriteDigest = battleLogicWriteDigest2;
							num = 2;
						}
						else
						{
							battleLogicWriteDigest = battleLogicWriteDigest2;
							num = 6;
						}
						continue;
					}
					case 7:
						if ((((Unit)(this)).lastDistance) >= ((FP)(0)))
						{
							num = 9;
							continue;
						}
						goto IL_00de;
					case 5:
						tSVector3 = (tSVector2) - (CurCenter);
						tSVector2 = ((((TSVector*)((nint)(&tSVector3)))->normalized) * (((Unit)(this)).lastDistance)) + (CurCenter);
						goto IL_00de;
					case 9:
						if (DistanceLimitUnlock <= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 13;
							continue;
						}
						goto IL_00de;
					case 0:
						if ((((Unit)(this)).lastDistance) < (fP))
						{
							num = 5;
							continue;
						}
						goto IL_00de;
					case 8:
						unit2 = unit;
						tSVector4 = __TraceHelpers.W_TSVector((tSVector), (79468455));
						goto IL_02f3;
					case 11:
						tSVector2 = value;
						if (((Unit)(this)).Type == (EEntityType)(1))
						{
							num = 7;
							continue;
						}
						goto IL_00de;
					case 13:
						tSVector3 = (tSVector2) - (CurCenter);
						fP = ((TSVector*)((nint)(&tSVector3)))->magnitude2D;
						if ((fP) > (MaxDistance))
						{
							num = 3;
							continue;
						}
						goto IL_00de;
					case 6:
						((BattleLogicWriteDigest)(battleLogicWriteDigest)).Position((((Unit)(this)).LogicId), in *(TSVector*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref position)), in *(TSVector*)((UIntPtr)(&tSVector2)));
						goto case 2;
					case 10:
						{
							unit.position = tSVector;
							return;
						}
						IL_02f3:
						tSVector = tSVector4;
						unit = unit2;
						num = 10;
						continue;
						IL_00de:
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((116474785));
				goto IL_0207;
			}
		}

		public bool LockX
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (473231537));
						goto IL_0050;
					case 0:
						{
							unit.<LockX>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool LockZ
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (116015990));
						goto IL_004a;
					case 2:
						{
							unit.<LockZ>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		public TSVector Forward
		{
			get
			{
				return (((Unit)(this)).Rotation) * (TSVector.forward);
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((Unit)(this)).Rotation = (TSQuaternion.LookRotation((value), (TSVector.up)));
					return;
				}
				TraceRt.E0((287636551));
				goto IL_0037;
			}
		}

		public unsafe TSQuaternion Rotation
		{
			get
			{
				return rotation;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 6;
					goto IL_000b;
				}
				goto IL_007e;
				IL_007e:
				num = 1;
				goto IL_000b;
				IL_000b:
				Unit unit = default;
				TSQuaternion tSQuaternion = default;
				BattleLogicWriteDigest battleLogicWriteDigest2 = default;
				while (true)
				{
					Unit unit2;
					TSQuaternion tSQuaternion2;
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 3:
						unit2 = unit;
						tSQuaternion2 = __TraceHelpers.W_TSQuaternion((tSQuaternion), (99914495));
						goto IL_00e1;
					case 5:
						((BattleLogicWriteDigest)(battleLogicWriteDigest2)).Rotation((((Unit)(this)).LogicId), in *(TSQuaternion*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rotation)), in *(TSQuaternion*)((UIntPtr)(&value)));
						goto case 0;
					case 2:
						unit2 = this;
						tSQuaternion2 = value;
						if (TraceRt.On)
						{
							tSQuaternion = tSQuaternion2;
							unit = unit2;
							num = 3;
							continue;
						}
						goto IL_00e1;
					case 1:
					{
						BattleLogicWriteDigest battleLogicWriteDigest = BattleLogicWriteDigest.Current;
						if (battleLogicWriteDigest == null)
						{
							battleLogicWriteDigest2 = battleLogicWriteDigest;
							num = 0;
						}
						else
						{
							battleLogicWriteDigest2 = battleLogicWriteDigest;
							num = 5;
						}
						continue;
					}
					case 4:
						{
							unit.rotation = tSQuaternion;
							return;
						}
						IL_00e1:
						tSQuaternion = tSQuaternion2;
						unit = unit2;
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((164840479));
				goto IL_007e;
			}
		}

		public TSVector LocalScale
		{
			get
			{
				return localScale;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0050;
				IL_0050:
				num = 3;
				goto IL_0008;
				IL_0008:
				Unit unit = default;
				TSVector tSVector = default;
				while (true)
				{
					Unit unit2;
					TSVector tSVector2;
					switch (num)
					{
					case 0:
						unit2 = unit;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (205966350));
						goto IL_0079;
					case 3:
						unit2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							unit = unit2;
							num = 0;
							continue;
						}
						goto IL_0079;
					case 1:
						{
							unit.localScale = tSVector;
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(this)).DomainScene()), (new ChangeScale
							{
								Unit = this
							}));
							return;
						}
						IL_0079:
						tSVector = tSVector2;
						unit = unit2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((213667217));
				goto IL_0050;
			}
		}

		private TSMatrix4x4 matrix4x4 => TSMatrix4x4.TRS((((Unit)(this)).Position), (((Unit)(this)).Rotation), (((Unit)(this)).LocalScale));

		public int Group
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (233901428));
						goto IL_0050;
					case 1:
						{
							unit.<Group>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool EditorPause
		{
			get
			{
				return editorPause;
			}
			set
			{
				if (TraceRt.On)
				{
					switch (0)
					{
					}
					TraceRt.E1((5434643), (value ? 1 : 0));
				}
			}
		}

		public bool BattlePause => ((HashSet<EPauseFlag>)(battlePause)).Count > 0;

		public bool Pause
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Unit)(this)).EditorPause;
					case 1:
						return (byte)(1) != 0;
					}
					num = (((Unit)(this)).BattlePause ? 1 : 2);
				}
			}
		}

		public bool Freeze => ((Unit)(this)).FreezeFrames > 0;

		public bool PauseOrFreeze
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Unit)(this)).Freeze;
					case 2:
						return (byte)(1) != 0;
					}
					num = ((!((Unit)(this)).Pause) ? 1 : 2);
				}
			}
		}

		public bool WillFreeze
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (158462133));
						goto IL_0050;
					case 2:
						{
							unit.<WillFreeze>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		public int WillFreezeFrames
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					default:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (378137006));
						goto IL_0050;
					case 2:
						{
							unit.<WillFreezeFrames>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool InForceTick
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 1:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (319405430));
						goto IL_0050;
					default:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							unit.<InForceTick>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						unit = unit2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool bHost
		{
			get
			{
				return _bHost;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0066;
				IL_0066:
				num = 4;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 1:
						unit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							continue;
						}
						goto IL_00b5;
					case 3:
						unit._bHost = (byte)num2 != 0;
						((FSMComponent)(((Entity)(this)).GetComponent<FSMComponent>())).SetHostState(((_bHost ? ((byte)1) : ((byte)0))) != 0);
						return;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (63800434));
						goto IL_00b5;
					case 4:
						{
							if (_bHost != value)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_00b5:
						num2 = num3;
						unit = unit2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((403361426), (value ? 1 : 0));
				goto IL_0066;
			}
		}

		public int FreezeFrames
		{
			get
			{
				return m_freezeFrames;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0034;
				IL_0034:
				num = 3;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					Unit unit2;
					int num3;
					switch (num)
					{
					case 3:
						unit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unit = unit2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 0:
						unit2 = unit;
						num3 = TraceRt.WI((num2), (127981796));
						goto IL_007a;
					case 1:
						{
							unit.m_freezeFrames = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						unit = unit2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((272125163), (value));
				goto IL_0034;
			}
		}

		protected override string ViewName => $"{GetType().Name} ({((Unit)(this)).Id})";

		public override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Unit)(this)).Config != null) ? 1 : 3);
					continue;
				case 1:
					return ((Unit)(this)).Config.ToString();
				case 3:
					return ((Unit)(this)).Identifier;
				}
				break;
			}
			TraceRt.E0((283488893));
			goto IL_0041;
		}

		public int GetTypeId()
		{
			return (int)((Unit)(this)).Id;
		}

		public unsafe TSVector TransformPoint(TSVector p)
		{
			TSMatrix4x4 tSMatrix4x = ((Unit)(this)).matrix4x4;
			return ((TSMatrix4x4*)((nint)(&tSMatrix4x)))->MultiplyPoint3x4((p));
		}

		public unsafe TSVector InverseTransformPoint(TSVector p)
		{
			TSMatrix4x4 tSMatrix4x = TSMatrix4x4.Inverse((((Unit)(this)).matrix4x4));
			return ((TSMatrix4x4*)((nint)(&tSMatrix4x)))->MultiplyPoint3x4((p));
		}

		public void LerpTransform(TSVector pos, TSQuaternion rot, TSVector scale)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00b0;
			IL_00b0:
			num = 0;
			goto IL_000b;
			IL_000b:
			TSQuaternion tSQuaternion2 = default;
			Unit unit4 = default;
			TSVector tSVector = default;
			Unit unit = default;
			while (true)
			{
				Unit unit3;
				TSQuaternion tSQuaternion;
				Unit unit2;
				TSVector tSVector2;
				switch (num)
				{
				case 0:
					((Unit)(this)).Position = (pos);
					unit3 = this;
					tSQuaternion = rot;
					if (TraceRt.On)
					{
						tSQuaternion2 = tSQuaternion;
						unit4 = unit3;
						num = 2;
						continue;
					}
					goto IL_00d1;
				case 5:
					unit4.rotation = tSQuaternion2;
					unit2 = this;
					tSVector2 = scale;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						unit = unit2;
						num = 1;
						continue;
					}
					goto IL_00ec;
				case 2:
					unit3 = unit4;
					tSQuaternion = __TraceHelpers.W_TSQuaternion((tSQuaternion2), (169222249));
					goto IL_00d1;
				case 1:
					unit2 = unit;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (43244833));
					goto IL_00ec;
				case 3:
					{
						unit.localScale = tSVector;
						return;
					}
					IL_00d1:
					tSQuaternion2 = tSQuaternion;
					unit4 = unit3;
					num = 5;
					continue;
					IL_00ec:
					tSVector = tSVector2;
					unit = unit2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((267000741));
			goto IL_00b0;
		}

		public void TeleportTransform(TSVector pos, TSQuaternion rot)
		{
			TSVector beforePosition = ((Unit)(this)).Position;
			((Entity)(this)).GetComponent<PhysicsComponent>();
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(this)).DomainScene()), (new Evt_UnitWrap
			{
				Unit = this,
				BeforePosition = beforePosition,
				AfterPosition = pos
			}));
		}

		public unsafe void SetBattlePause(bool value, EPauseFlag flag = EPauseFlag.common)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0120;
			IL_0120:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			HashSet<EPauseFlag> hashSet = default;
			bool flag2 = default;
			int num4 = default;
			HashSet<EPauseFlag> hashSet3 = default;
			while (true)
			{
				HashSet<EPauseFlag> hashSet4;
				int num5;
				HashSet<EPauseFlag> hashSet2;
				int num3;
				switch (num)
				{
				case 7:
					hashSet4 = battlePause;
					num5 = (int)flag;
					if (TraceRt.On)
					{
						num2 = num5;
						hashSet = hashSet4;
						num = 9;
						continue;
					}
					goto IL_01ae;
				case 1:
					((HashSet<EPauseFlag>)(hashSet)).Add((EPauseFlag)(num2));
					goto IL_005c;
				case 5:
					if (((Unit)(this)).BattlePause != flag2)
					{
						num = 8;
						continue;
					}
					return;
				case 4:
					hashSet2 = battlePause;
					num3 = (int)flag;
					if (TraceRt.On)
					{
						num4 = num3;
						hashSet3 = hashSet2;
						num = 0;
						continue;
					}
					goto IL_01cb;
				case 9:
					hashSet4 = hashSet;
					num5 = num2;
					TraceRt.WS((205240403));
					goto IL_01ae;
				case 8:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(this)).DomainScene();
					Evt_ViewUnitPause evt_ViewUnitPause = new Evt_ViewUnitPause
					{
						LogicId = ((Unit)(this)).LogicId,
						Pause = ((Unit)(this)).BattlePause
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ViewUnitPause*)((UIntPtr)(&evt_ViewUnitPause)));
					return;
				}
				case 6:
					((HashSet<EPauseFlag>)(hashSet3)).Remove((EPauseFlag)(num4));
					goto IL_005c;
				case 0:
					hashSet2 = hashSet3;
					num3 = num4;
					TraceRt.WS((ExprUtility.Xor((-1910415075), (-1968281641))));
					goto IL_01cb;
				case 2:
					{
						flag2 = ((Unit)(this)).BattlePause;
						num = ((!value) ? 4 : 7);
						continue;
					}
					IL_005c:
					num = 5;
					continue;
					IL_01cb:
					num4 = num3;
					hashSet3 = hashSet2;
					num = 6;
					continue;
					IL_01ae:
					num2 = num5;
					hashSet = hashSet4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((88296709), (value ? 1 : 0));
			goto IL_0120;
		}

		public void ResetPauseFlag(bool bPause)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_003c;
			IL_003c:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			int num2 = default;
			while (true)
			{
				Unit unit2;
				int num3;
				switch (num)
				{
				case 1:
					unit2 = unit;
					num3 = TraceRt.WI((num2), (116073221));
					goto IL_00a1;
				case 2:
					((Unit)(this)).ResetBattlePauseFlags(((bPause ? ((byte)1) : ((byte)0))) != 0, (EPauseFlag)(0));
					unit2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						unit = unit2;
						num = 1;
						continue;
					}
					goto IL_00a1;
				case 3:
					{
						unit.editorPause = (byte)num2 != 0;
						return;
					}
					IL_00a1:
					num2 = num3;
					unit = unit2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((477908930), (bPause ? 1 : 0));
			goto IL_003c;
		}

		public void ResetBattlePauseFlags(bool paused, EPauseFlag flag)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0097;
			IL_0097:
			num = 4;
			goto IL_000b;
			IL_000b:
			HashSet<EPauseFlag> hashSet2 = default;
			int num3 = default;
			HashSet<EPauseFlag> hashSet3 = default;
			while (true)
			{
				HashSet<EPauseFlag> hashSet;
				int num2;
				HashSet<EPauseFlag> hashSet4;
				switch (num)
				{
				case 6:
					hashSet = hashSet2;
					num2 = num3;
					TraceRt.WS((ExprUtility.Xor((-1681946268), (-1804765713))));
					goto IL_0112;
				case 4:
					hashSet4 = battlePause;
					if (TraceRt.On)
					{
						hashSet3 = hashSet4;
						num = 2;
						continue;
					}
					goto IL_00f9;
				case 3:
					((HashSet<EPauseFlag>)(hashSet3)).Clear();
					if (paused)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					hashSet4 = hashSet3;
					TraceRt.WS((211810542));
					goto IL_00f9;
				case 0:
					((HashSet<EPauseFlag>)(hashSet2)).Add((EPauseFlag)(num3));
					return;
				case 1:
					{
						hashSet = battlePause;
						num2 = (int)flag;
						if (TraceRt.On)
						{
							num3 = num2;
							hashSet2 = hashSet;
							num = 6;
							continue;
						}
						goto IL_0112;
					}
					IL_00f9:
					hashSet3 = hashSet4;
					num = 3;
					continue;
					IL_0112:
					num3 = num2;
					hashSet2 = hashSet;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((294049255), (paused ? 1 : 0));
			goto IL_0097;
		}

		public bool IsLogicActive(bool bActive)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((Unit)(this)).bSetLogicActive;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((((Unit)(this)).bLogicActive != bActive) ? 1 : 0);
			}
		}

		public void SetLogicActive(bool bActive)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Unit)(this)).bSetLogicActive = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((Unit)(this)).bLogicActive = ((bActive ? ((byte)1) : ((byte)0))) != 0;
				return;
			}
			TraceRt.E1((231416847), (bActive ? 1 : 0));
			goto IL_0039;
		}

		static Unit()
		{
			MaxDistance = (FP)(0x7FE0CA88 ^ 2145438343);
			DistanceLimitUnlock = 0;
			CurCenter = TSVector.zero;
			Unit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2518_default;
			__obf_state_2518_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Unit>)(new UnitFormatter()));
				goto IL_0074;
			__obf_state_2518_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Unit>())
				{
					goto __obf_state_2518_3;
				}
				goto IL_0074;
			__obf_state_2518_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Unit[]>())
				{
					goto __obf_state_2518_1;
				}
				return;
			__obf_state_2518_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Unit[]>)(new ArrayFormatter<Unit>()));
					return;
				}
			IL_0074:
				goto __obf_state_2518_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Unit? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Unit? value)
		{
			int num = 0;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 1 : 5);
					}
					else
					{
						num = 6;
					}
					break;
				case 7:
					if (value == null)
					{
						goto IL_00d7;
					}
					return;
				case 4:
					num = ((b2 <= b) ? 3 : 9);
					break;
				case 2:
					value = new Unit();
					_ = MemoryPackSerializer.release;
					return;
				case 3:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				case 1:
					num2 = 0;
					goto IL_013c;
				case 10:
					b = (byte)num3;
					num = ((b2 != b) ? 4 : 7);
					break;
				case 5:
					num2 = 0;
					goto IL_013c;
				case 8:
					if (value == null)
					{
						goto IL_00d7;
					}
					return;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(Unit)), ((b)), ((b2)));
					return;
				case 6:
					{
						value = null;
						return;
					}
					IL_00d7:
					num = 2;
					break;
					IL_013c:
					num3 = num2;
					num = 10;
					break;
				}
			}
		}

		public Unit()
		{
			bLogicActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			Identifier = string.Empty;
			Style = 1;
			lastDistance = (FP)(-1);
			localScale = TSVector.one;
			battlePause = new HashSet<EPauseFlag>();
			base..ctor();
		}
	}
}
