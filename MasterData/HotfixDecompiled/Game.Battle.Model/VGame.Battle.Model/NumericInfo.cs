namespace VGame.Battle.Model
{
	public class NumericInfo
	{
		private FP value;

		private FP min;

		private FP max;

		private readonly FP tokenHoldCap;

		private FP add;

		private FP pct;

		private FP finalAdd;

		private FP finalPct;

		private FP final;

		private FP valPct;

		public Entity entityTemp;

		private NumericComponent numericComponent;

		public int nid;

		public int nType;

		public Func<NumericComponent, FP> valueBinder;

		private ModifierList[] modifierLists;

		public ModifierList[] ModifierList => modifierLists;

		public FP Value
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				Func<NumericComponent, FP> func = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return value;
					case 3:
					{
						Func<NumericComponent, FP> func2 = valueBinder;
						if (func2 == null)
						{
							func = func2;
							num = 1;
						}
						else
						{
							func = func2;
							num = 2;
						}
						continue;
					}
					case 2:
						return func(numericComponent);
					}
					break;
				}
				TraceRt.E0((254839757));
				goto IL_0020;
			}
			internal set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0096;
				IL_0096:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((valueBinder == null) ? 1 : 2);
						continue;
					case 1:
						((NumericInfo)(this)).ApplyPart((1), (value));
						((NumericInfo)(this)).RecalculateFinal();
						return;
					case 2:
						Log.Error((string)(ZString.Concat((string)("公式值"), (cfg.numeric.ENumericId)(nid), (string)("不能Set"))));
						return;
					}
					break;
				}
				int num2 = 268483804;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0096;
			}
		}

		public FP Min => min;

		public FP Max => max;

		private FP EffectiveMin
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return TSMath.Min((min), (max));
					case 0:
						return min;
					}
					num = ((!(tokenHoldCap) == (FP.MaxValue)) ? 1 : 0);
				}
			}
		}

		public FP Add => add;

		public FP Pct => pct;

		public FP FinalAdd => finalAdd;

		public FP FinalPct => finalPct;

		public unsafe FP Final
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
				{
					FP result = default;
					FP fP = default;
					((NumericInfo)(this)).RecalculateFinalReadOnly(out result, out fP);
					return result;
				}
				}
				TraceRt.E0((0x47248F1F ^ 1298347235));
				goto IL_002f;
			}
		}

		public FP CurrentPercent
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0044;
				IL_0044:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						return (((NumericInfo)(this)).Final) / (max);
					case 2:
						if (!(max) == (FP.Zero))
						{
							goto IL_0068;
						}
						return FP.Zero;
					}
					break;
					IL_0068:
					num = 0;
				}
				TraceRt.E0((131877280));
				goto IL_0044;
			}
		}

		public NumericInfo(Entity temp, int id, int type, Func<NumericComponent, FP> binder = null, FP defaultValue = default(FP), int holdCap = -1)
		{
			int num = 2;
			NumericInfo numericInfo3 = default;
			NumericInfo numericInfo = default;
			FP fP = default;
			while (true)
			{
				NumericInfo numericInfo2;
				FP fP2;
				switch (num)
				{
				case 0:
					numericInfo2 = numericInfo3;
					fP2 = FP.MaxValue;
					goto IL_0109;
				case 1:
					numericInfo2 = numericInfo3;
					fP2 = (FP)(holdCap);
					goto IL_0109;
				case 3:
					{
						numericInfo.tokenHoldCap = fP;
						max = tokenHoldCap;
						value = TSMath.Min((defaultValue), (max));
						modifierLists = new ModifierList[9];
						return;
					}
					IL_0109:
					fP = fP2;
					numericInfo = numericInfo2;
					num = 3;
					continue;
				}
				value = FP.Zero;
				min = FP.MinValue;
				max = FP.MaxValue;
				add = FP.Zero;
				pct = FP.Zero;
				finalAdd = FP.Zero;
				finalPct = FP.Zero;
				final = FP.Zero;
				valPct = FP.Zero;
				base..ctor();
				valueBinder = binder;
				entityTemp = temp;
				numericComponent = ((Entity)(entityTemp)).GetComponent<NumericComponent>();
				nid = id;
				nType = type;
				if (holdCap < 0)
				{
					numericInfo3 = this;
					num = 0;
				}
				else
				{
					numericInfo3 = this;
					num = 1;
				}
			}
		}

		public void SetBase(FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((NumericInfo)(this)).Value = (value);
				return;
			}
			int num2 = 351450873;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0029;
		}

		public void ForceClearValue()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_008b;
			IL_008b:
			num = 2;
			goto IL_000b;
			IL_000b:
			FP fP5 = default;
			NumericInfo numericInfo5 = default;
			FP fP2 = default;
			NumericInfo numericInfo2 = default;
			NumericInfo numericInfo8 = default;
			FP fP8 = default;
			NumericInfo numericInfo4 = default;
			FP fP4 = default;
			while (true)
			{
				NumericInfo numericInfo6;
				FP fP6;
				NumericInfo numericInfo;
				FP fP;
				NumericInfo numericInfo3;
				FP fP3;
				NumericInfo numericInfo7;
				FP fP7;
				switch (num)
				{
				case 2:
					((NumericInfo)(this)).RestorePart((2));
					((NumericInfo)(this)).RestorePart((ExprUtility.Add((2018297415), (-2018297411))));
					numericInfo6 = this;
					fP6 = FP.Zero;
					if (TraceRt.On)
					{
						fP5 = fP6;
						numericInfo5 = numericInfo6;
						num = 8;
						continue;
					}
					goto IL_01f3;
				case 3:
					numericInfo5.value = fP5;
					numericInfo = this;
					fP = FP.Zero;
					if (TraceRt.On)
					{
						fP2 = fP;
						numericInfo2 = numericInfo;
						num = 4;
						continue;
					}
					goto IL_020e;
				case 8:
					numericInfo6 = numericInfo5;
					fP6 = __TraceHelpers.W_FP((fP5), (ExprUtility.Multiply((1104407033), (1312397558))));
					goto IL_01f3;
				case 1:
					numericInfo8.min = fP8;
					goto IL_015e;
				case 11:
					numericInfo3 = numericInfo4;
					fP3 = __TraceHelpers.W_FP((fP4), (1199966));
					goto IL_022b;
				case 7:
					((NumericInfo)(this)).RestorePart((6));
					numericInfo7 = this;
					fP7 = FP.Zero;
					if (TraceRt.On)
					{
						fP8 = fP7;
						numericInfo8 = numericInfo7;
						num = 6;
						continue;
					}
					goto IL_0249;
				case 9:
					numericInfo4.finalAdd = fP4;
					if ((min) > (FP.Zero))
					{
						num = 7;
						continue;
					}
					goto IL_015e;
				case 6:
					numericInfo7 = numericInfo8;
					fP7 = __TraceHelpers.W_FP((fP8), (408490621));
					goto IL_0249;
				case 0:
					numericInfo2.add = fP2;
					numericInfo3 = this;
					fP3 = FP.Zero;
					if (TraceRt.On)
					{
						fP4 = fP3;
						numericInfo4 = numericInfo3;
						num = 11;
						continue;
					}
					goto IL_022b;
				case 4:
					numericInfo = numericInfo2;
					fP = __TraceHelpers.W_FP((fP2), (526584681));
					goto IL_020e;
				case 10:
					{
						((NumericInfo)(this)).RecalculateFinal();
						return;
					}
					IL_01f3:
					fP5 = fP6;
					numericInfo5 = numericInfo6;
					num = 3;
					continue;
					IL_020e:
					fP2 = fP;
					numericInfo2 = numericInfo;
					num = 0;
					continue;
					IL_0249:
					fP8 = fP7;
					numericInfo8 = numericInfo7;
					num = 1;
					continue;
					IL_022b:
					fP4 = fP3;
					numericInfo4 = numericInfo3;
					num = 9;
					continue;
					IL_015e:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1014120697), (-843695076))));
			goto IL_008b;
		}

		public void ForceReduceValue(FP amount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			NumericInfo numericInfo = default;
			while (true)
			{
				NumericInfo numericInfo2;
				FP fP2;
				switch (num)
				{
				case 5:
					numericInfo2 = this;
					fP2 = (value) - (amount);
					if (TraceRt.On)
					{
						fP = fP2;
						numericInfo = numericInfo2;
						num = 0;
						continue;
					}
					goto IL_0112;
				case 1:
					if ((amount) <= (FP.Zero))
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					num = ((amount) >= (((NumericInfo)(this)).Final) ? 2 : 5);
					continue;
				case 0:
					numericInfo2 = numericInfo;
					fP2 = __TraceHelpers.W_FP((fP), (283557818));
					goto IL_0112;
				case 2:
					((NumericInfo)(this)).ForceClearValue();
					return;
				case 4:
					{
						numericInfo.value = fP;
						((NumericInfo)(this)).RecalculateFinal();
						return;
					}
					IL_0112:
					fP = fP2;
					numericInfo = numericInfo2;
					num = 4;
					continue;
				}
				break;
			}
			int num2 = 516161936;
			long serializedValue = amount._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0039;
		}

		private void RecalculateFinalReadOnly(out FP finalNew, out FP pctNew)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0275;
			IL_0275:
			num = 8;
			goto IL_000b;
			IL_000b:
			FP fP = default;
			FP fP2 = default;
			FP fP3 = default;
			while (true)
			{
				FP fP4;
				switch (num)
				{
				case 10:
					fP4 = (fP) / (max);
					goto IL_02a4;
				case 6:
					if ((max) == (FP.Zero))
					{
						fP4 = FP.Zero;
						goto IL_02a4;
					}
					num = 10;
					continue;
				case 8:
					fP = ((((((NumericInfo)(this)).Value) + (add)) * (((FP)(1)) + (pct))) + (finalAdd)) * (((FP)(ExprUtility.Xor((-2097817526), (-2097817525)))) + (finalPct));
					fP = TSMath.Clamp((fP), (((NumericInfo)(this)).EffectiveMin), (max));
					if (nid != 110)
					{
						num = 9;
						continue;
					}
					goto IL_004b;
				case 1:
					fP2 = fP3;
					if ((fP) == (final))
					{
						num = 3;
						continue;
					}
					goto IL_01cf;
				case 9:
					if (nid != 112)
					{
						num = 5;
						continue;
					}
					goto IL_004b;
				case 7:
					fP = TSMath.Floor((TSMath.Min((FP.OverflowAdd((fP), (FP.EN6))), (max))));
					goto IL_01c4;
				case 0:
					finalNew = final;
					pctNew = valPct;
					return;
				case 5:
					if (nid != 114)
					{
						num = 11;
						continue;
					}
					goto IL_004b;
				case 3:
					if ((fP2) == (valPct))
					{
						num = 0;
						continue;
					}
					goto IL_01cf;
				case 11:
					if (nid == ExprUtility.Multiply((279410775), (1201556140)))
					{
						goto IL_004b;
					}
					goto IL_01c4;
				case 4:
					{
						finalNew = fP;
						pctNew = fP2;
						return;
					}
					IL_02a4:
					fP3 = fP4;
					num = 1;
					continue;
					IL_004b:
					num = 7;
					continue;
					IL_01c4:
					num = 6;
					continue;
					IL_01cf:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((106391302));
			goto IL_0275;
		}

		public unsafe bool RecalculateFinal()
		{
			int num;
			if (TraceRt.On)
			{
				num = 19;
				goto IL_000c;
			}
			goto IL_00ab;
			IL_00ab:
			num = 2;
			goto IL_000c;
			IL_000c:
			FP fP4 = default;
			FP fP9 = default;
			NumericInfo numericInfo4 = default;
			FP fP2 = default;
			FP fP6 = default;
			NumericInfo numericInfo2 = default;
			FP fP = default;
			FP fP3 = default;
			BattleLogicWriteDigest battleLogicWriteDigest = default;
			int num3 = default;
			Action<Entity, int, FP, FP, FP, FP> action = default;
			while (true)
			{
				NumericInfo numericInfo3;
				FP fP8;
				NumericInfo numericInfo;
				FP fP7;
				int num2;
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					numericInfo3 = this;
					fP8 = fP4;
					if (TraceRt.On)
					{
						fP9 = fP8;
						numericInfo4 = numericInfo3;
						num = 0;
						continue;
					}
					goto IL_0397;
				case 4:
					num = 15;
					continue;
				case 16:
					numericInfo = this;
					fP7 = fP2;
					if (TraceRt.On)
					{
						fP6 = fP7;
						numericInfo2 = numericInfo;
						num = 14;
						continue;
					}
					goto IL_035b;
				case 17:
					fP = final;
					fP3 = valPct;
					((NumericInfo)(this)).RecalculateFinalReadOnly(out fP2, out fP4);
					num = ((!(fP) != (fP2)) ? 12 : 10);
					continue;
				case 0:
					numericInfo3 = numericInfo4;
					fP8 = __TraceHelpers.W_FP((fP9), (462892842));
					goto IL_0397;
				case 14:
				{
					numericInfo = numericInfo2;
					FP fP5 = fP6;
					TraceRt.NumericWrite((fP5._serializedValue), (final._serializedValue), (BattleTraceNumericOwner.Key((Entity)(entityTemp))), (nid), (ExprUtility.Xor((1691643206), (1757903323))));
					fP7 = __TraceHelpers.W_FP((fP5), (202577053));
					goto IL_035b;
				}
				case 2:
					num = (((NumericComponent)(numericComponent)).Locked ? 3 : 17);
					continue;
				case 11:
				{
					numericInfo2.final = fP6;
					BattleLogicWriteDigest battleLogicWriteDigest2 = BattleLogicWriteDigest.Current;
					if (battleLogicWriteDigest2 == null)
					{
						battleLogicWriteDigest = battleLogicWriteDigest2;
						num = 6;
					}
					else
					{
						battleLogicWriteDigest = battleLogicWriteDigest2;
						num = 18;
					}
					continue;
				}
				case 1:
					num = ((num3 != 0) ? 16 : 8);
					continue;
				case 6:
					num = 7;
					continue;
				case 5:
					action(entityTemp, nid, fP, fP2, fP3, fP4);
					goto case 4;
				case 9:
					numericInfo4.valPct = fP9;
					if (nType != 2)
					{
						num = 13;
						continue;
					}
					goto case 4;
				case 10:
					num2 = 1;
					goto IL_033d;
				case 13:
				{
					((NumericWatcherComponent)(NumericWatcherComponent.Instance)).Run((Entity)(entityTemp), (new NumericChange
					{
						Entity = entityTemp,
						Old = fP,
						New = fP2,
						NumericType = nid
					}));
					Action<Entity, int, FP, FP, FP, FP> onNumericFinalChanged = NumericComponent.OnNumericFinalChanged;
					if (onNumericFinalChanged == null)
					{
						action = onNumericFinalChanged;
						num = 4;
					}
					else
					{
						action = onNumericFinalChanged;
						num = 5;
					}
					continue;
				}
				case 12:
					num2 = ((fP3) != (fP4) ? 1 : 0);
					goto IL_033d;
				case 15:
					return (byte)(1) != 0;
				case 18:
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Numeric((Entity)(entityTemp), (nid), (((FP*)((nint)(&fP)))->RawValue), (((FP*)((nint)(&fP2)))->RawValue));
					goto case 6;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_033d:
					num3 = num2;
					num = 1;
					continue;
					IL_0397:
					fP9 = fP8;
					numericInfo4 = numericInfo3;
					num = 9;
					continue;
					IL_035b:
					fP6 = fP7;
					numericInfo2 = numericInfo;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((24972078));
			goto IL_00ab;
		}

		private ModifierList GetList(int part)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0078;
			IL_0078:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				ModifierList modifierList;
				switch (num)
				{
				case 1:
					modifierList = new ModifierList(4);
					modifierLists[part] = modifierList;
					goto IL_0080;
				case 2:
					{
						modifierList = modifierLists[part];
						if (modifierList == null)
						{
							goto IL_001c;
						}
						goto IL_0080;
					}
					IL_0080:
					return modifierList;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E1((208306665), (part));
			goto IL_0078;
		}

		public ModifierHandle AddModifier(cfg.numeric.ENumericPart part, FP value, object owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0058;
			IL_0058:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				ModifierList modifierList = ((NumericInfo)(this)).GetList(((int)part));
				ModifierHandle result = ((ModifierList)(modifierList)).Add((nid), ((int)part), (value), (owner));
				((NumericInfo)(this)).ApplyPart(((int)part), (((ModifierList)(modifierList)).Total));
				return result;
			}
			}
			int num2 = 355746265;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0058;
		}

		public void RemoveModifier(ModifierHandle handle)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			byte part = default;
			ModifierList modifierList = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					part = handle.Part;
					modifierList = modifierLists[part];
					if (modifierList != null)
					{
						goto IL_0043;
					}
					return;
				case 1:
					((ModifierList)(modifierList)).RemoveByHandle((handle));
					((NumericInfo)(this)).ApplyPart((part), (((ModifierList)(modifierList)).Total));
					return;
				}
				break;
				IL_0043:
				num = 1;
			}
			TraceRt.E0((193469630));
			goto IL_001c;
		}

		public void ModifyModifier(ModifierHandle handle, FP newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 2;
			goto IL_0008;
			IL_0008:
			byte part = default;
			ModifierList modifierList = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					part = handle.Part;
					modifierList = modifierLists[part];
					if (modifierList != null)
					{
						goto IL_001c;
					}
					return;
				case 0:
					((ModifierList)(modifierList)).ModifyByHandle((handle), (newValue));
					((NumericInfo)(this)).ApplyPart((part), (((ModifierList)(modifierList)).Total));
					return;
				}
				break;
				IL_001c:
				num = 0;
			}
			int num2 = 162851623;
			long serializedValue = newValue._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_005c;
		}

		public FP GetModifierValueByHandle(ModifierHandle handle)
		{
			int num = 0;
			ModifierList modifierList = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					byte part = handle.Part;
					modifierList = modifierLists[part];
					if (modifierList == null)
					{
						return FP.Zero;
					}
					break;
				}
				case 1:
					return ((ModifierList)(modifierList)).GetByHandle((handle));
				}
				num = 1;
			}
		}

		public FP GetPartTotal(cfg.numeric.ENumericPart part)
		{
			int num = 3;
			ModifierList modifierList = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (part == (cfg.numeric.ENumericPart)7)
					{
						num = 0;
						break;
					}
					goto IL_0098;
				case 0:
					if ((tokenHoldCap) != (FP.MaxValue))
					{
						num = 6;
						break;
					}
					goto IL_0098;
				default:
					num = ((part != (cfg.numeric.ENumericPart)(1)) ? 1 : 4);
					break;
				case 6:
					return max;
				case 2:
					modifierList = modifierLists[(int)part];
					if (modifierList != null)
					{
						num = 5;
						break;
					}
					return FP.Zero;
				case 4:
					return value;
				case 5:
					{
						return ((ModifierList)(modifierList)).Total;
					}
					IL_0098:
					num = 2;
					break;
				}
			}
		}

		public void RestorePart(int part)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			ModifierList modifierList = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ModifierList)(modifierList)).Clear();
					return;
				case 1:
					modifierList = modifierLists[part];
					if (modifierList != null)
					{
						goto IL_0051;
					}
					return;
				}
				break;
				IL_0051:
				num = 2;
			}
			TraceRt.E1((83571775), (part));
			goto IL_001c;
		}

		private void ApplyPart(int part, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_0350;
			IL_0350:
			num = 10;
			goto IL_000b;
			IL_000b:
			FP fP12 = default;
			NumericInfo numericInfo13 = default;
			NumericInfo numericInfo4 = default;
			FP fP4 = default;
			NumericInfo numericInfo8 = default;
			FP fP7 = default;
			FP fP8 = default;
			NumericInfo numericInfo9 = default;
			FP fP15 = default;
			NumericInfo numericInfo16 = default;
			FP fP14 = default;
			NumericInfo numericInfo15 = default;
			NumericInfo numericInfo6 = default;
			NumericInfo numericInfo2 = default;
			FP fP2 = default;
			NumericInfo numericInfo12 = default;
			FP fP11 = default;
			FP fP5 = default;
			NumericInfo numericInfo5 = default;
			while (true)
			{
				NumericInfo numericInfo14;
				FP fP13;
				NumericInfo numericInfo7;
				FP fP6;
				NumericInfo numericInfo3;
				FP fP3;
				NumericInfo numericInfo19;
				FP fP18;
				NumericInfo numericInfo18;
				FP fP17;
				NumericInfo numericInfo17;
				FP fP16;
				NumericInfo numericInfo;
				FP fP;
				NumericInfo numericInfo10;
				FP fP9;
				NumericInfo numericInfo11;
				FP fP10;
				switch (num)
				{
				case 28:
					numericInfo14 = this;
					fP13 = TSMath.Min((this.value), (max));
					if (TraceRt.On)
					{
						fP12 = fP13;
						numericInfo13 = numericInfo14;
						num = 21;
						continue;
					}
					goto IL_04bb;
				case 15:
					numericInfo4.finalPct = fP4;
					goto IL_01a9;
				case 21:
					numericInfo14 = numericInfo13;
					fP13 = __TraceHelpers.W_FP((fP12), (204115398));
					goto IL_04bb;
				case 9:
					numericInfo7 = numericInfo8;
					fP6 = fP7;
					if (TraceRt.On)
					{
						fP8 = fP6;
						numericInfo9 = numericInfo7;
						num = 24;
						continue;
					}
					goto IL_049d;
				case 4:
					numericInfo3 = numericInfo4;
					fP3 = __TraceHelpers.W_FP((fP4), (209669047));
					goto IL_0533;
				case 19:
					numericInfo19 = this;
					fP18 = value;
					if (TraceRt.On)
					{
						fP15 = fP18;
						numericInfo16 = numericInfo19;
						num = 14;
						continue;
					}
					goto IL_04d9;
				case 30:
					numericInfo13.value = fP12;
					goto IL_01a9;
				case 12:
					numericInfo9.max = fP8;
					if ((tokenHoldCap) != (FP.MaxValue))
					{
						num = 28;
						continue;
					}
					goto IL_01a9;
				case 14:
					numericInfo19 = numericInfo16;
					fP18 = __TraceHelpers.W_FP((fP15), (67309686));
					goto IL_04d9;
				case 27:
					numericInfo18 = this;
					fP17 = value;
					if (TraceRt.On)
					{
						fP14 = fP17;
						numericInfo15 = numericInfo18;
						num = 8;
						continue;
					}
					goto IL_0456;
				case 13:
					numericInfo17 = numericInfo6;
					fP16 = value;
					goto IL_047f;
				case 8:
					numericInfo18 = numericInfo15;
					fP17 = __TraceHelpers.W_FP((fP14), (441813024));
					goto IL_0456;
				case 29:
					numericInfo3 = this;
					fP3 = value;
					if (TraceRt.On)
					{
						fP4 = fP3;
						numericInfo4 = numericInfo3;
						num = 4;
						continue;
					}
					goto IL_0533;
				case 17:
					numericInfo = numericInfo2;
					fP = __TraceHelpers.W_FP((fP2), (0x387A1611 ^ 917091471));
					goto IL_04f7;
				case 3:
					numericInfo17 = numericInfo6;
					fP16 = TSMath.Clamp((value), (FP.Zero), (tokenHoldCap));
					goto IL_047f;
				case 18:
					numericInfo12.finalAdd = fP11;
					goto IL_01a9;
				case 23:
					numericInfo16.add = fP15;
					goto IL_01a9;
				case 5:
					numericInfo15.min = fP14;
					goto IL_01a9;
				case 2:
					numericInfo2.pct = fP2;
					goto IL_01a9;
				case 0:
					numericInfo10 = this;
					fP9 = TSMath.Clamp((value), (((NumericInfo)(this)).EffectiveMin), (max));
					if (TraceRt.On)
					{
						fP5 = fP9;
						numericInfo5 = numericInfo10;
						num = 22;
						continue;
					}
					goto IL_043a;
				case 24:
					numericInfo7 = numericInfo9;
					fP6 = __TraceHelpers.W_FP((fP8), (268736590));
					goto IL_049d;
				case 16:
					Log.Error((string)(ZString.Format((string)("Invalid ENumericPart: {0}"), (part))));
					goto IL_01a9;
				case 7:
					numericInfo11 = numericInfo12;
					fP10 = __TraceHelpers.W_FP((fP11), (199906739));
					goto IL_0515;
				case 1:
					numericInfo11 = this;
					fP10 = value;
					if (TraceRt.On)
					{
						fP11 = fP10;
						numericInfo12 = numericInfo11;
						num = 7;
						continue;
					}
					goto IL_0515;
				case 22:
					numericInfo10 = numericInfo5;
					fP9 = __TraceHelpers.W_FP((fP5), (201465446));
					goto IL_043a;
				case 6:
					if (!(tokenHoldCap) == (FP.MaxValue))
					{
						numericInfo6 = this;
						num = 3;
					}
					else
					{
						numericInfo6 = this;
						num = 13;
					}
					continue;
				case 20:
					numericInfo5.value = fP5;
					goto IL_01a9;
				case 10:
					num = ExprUtility.Subtract((part), (ExprUtility.Xor((-2097817526), (-2097817525)))) switch
					{
						4 => 29, 
						3 => 1, 
						0 => 0, 
						6 => 6, 
						2 => 25, 
						5 => 27, 
						1 => 19, 
						_ => 16, 
					};
					continue;
				case 25:
					numericInfo = this;
					fP = value;
					if (TraceRt.On)
					{
						fP2 = fP;
						numericInfo2 = numericInfo;
						num = 17;
						continue;
					}
					goto IL_04f7;
				case 26:
					{
						((NumericInfo)(this)).RecalculateFinal();
						return;
					}
					IL_0533:
					fP4 = fP3;
					numericInfo4 = numericInfo3;
					num = 15;
					continue;
					IL_04bb:
					fP12 = fP13;
					numericInfo13 = numericInfo14;
					num = 30;
					continue;
					IL_0515:
					fP11 = fP10;
					numericInfo12 = numericInfo11;
					num = 18;
					continue;
					IL_049d:
					fP8 = fP6;
					numericInfo9 = numericInfo7;
					num = 12;
					continue;
					IL_043a:
					fP5 = fP9;
					numericInfo5 = numericInfo10;
					num = 20;
					continue;
					IL_04f7:
					fP2 = fP;
					numericInfo2 = numericInfo;
					num = 2;
					continue;
					IL_047f:
					fP7 = fP16;
					numericInfo8 = numericInfo17;
					num = 9;
					continue;
					IL_0456:
					fP14 = fP17;
					numericInfo15 = numericInfo18;
					num = 5;
					continue;
					IL_01a9:
					num = 26;
					continue;
					IL_04d9:
					fP15 = fP18;
					numericInfo16 = numericInfo19;
					num = 23;
					continue;
				}
				break;
			}
			int num2 = ExprUtility.Xor((-1629704191), (-2098176465));
			long serializedValue = value._serializedValue;
			TraceRt.E2((num2), (part), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0350;
		}
	}
}
