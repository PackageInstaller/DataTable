namespace VGame.Battle.Model
{
	[Serializable]
	public sealed class CSubSkillParamOverride : IMemoryPackFormatterRegister
	{
		private const byte ReplaceMode = 1;

		private const int MaxFieldOrder = 12;

		private readonly ulong[] maskWords = new ulong[1];

		internal byte Mode { get; private set; }

		internal CSubSkillParam Values { get; private set; } = new CSubSkillParam();

		public bool HasValues
		{
			get
			{
				int num = 5;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num2 += 1;
						goto IL_00b3;
					case 2:
						return (byte)(1) != 0;
					case 0:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00b3;
					case 4:
						num = ((maskWords[num2] != 0L) ? 3 : 1);
						break;
					case 3:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 7:
						num = ((num2 >= maskWords.Length) ? 6 : 4);
						break;
					default:
						num = ((((CSubSkillParamOverride)(this)).Mode == (1)) ? 2 : 0);
						break;
					case 6:
						{
							return (byte)(0) != 0;
						}
						IL_00b3:
						num = 7;
						break;
					}
				}
			}
		}

		internal bool Has(int order)
		{
						goto __obf_state_2520_default;
			__obf_state_2520_default:
				if (order >= 0)
				{
					goto __obf_state_2520_1;
				}
				goto IL_0026;
			__obf_state_2520_3:
				return (ulong)ExprUtility.And(((long)maskWords[order >> 6]), (ExprUtility.ShiftLeft((ExprUtility.Xor((-2097817526), (-2097817525))), (order & (63) & ExprUtility.Add((575908696), (-575908633)))))) > (ulong)(0);
			__obf_state_2520_1:
				if (order <= (12))
				{
					goto __obf_state_2520_3;
				}
				goto IL_0026;
			__obf_state_2520_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0026:
				goto __obf_state_2520_0;


		}

		internal void Set(int order)
		{
						goto __obf_state_2521_default;
			__obf_state_2521_0:
				throw new ArgumentOutOfRangeException("order");
			__obf_state_2521_default:
				if (order >= 0)
				{
					goto __obf_state_2521_1;
				}
				goto IL_0049;
			__obf_state_2521_1:
				if (order > ExprUtility.Xor((-2121671537), (-2121671549)))
				{
					goto IL_0049;
				}
				goto __obf_state_2521_2;
			__obf_state_2521_2:
				{
					ref ulong reference = ref maskWords[order >> 6];
					reference = (ulong)ExprUtility.Or(((long)reference), ((long)(1) << (ExprUtility.And((order), (63)) & (63))));
					return;
				}
			IL_0049:
				goto __obf_state_2521_0;


		}

		internal void Reset()
		{
			Array.Clear(maskWords, ExprUtility.Multiply((-1691519837), (0)), maskWords.Length);
			((CSubSkillParamOverride)(this)).Mode = (((byte)ExprUtility.Multiply((-1691519837), (0))));
			((CSubSkillParamOverride)(this)).Values = (CSubSkillParam)(new CSubSkillParam());
		}

		internal void SetReplaceMode()
		{
			((CSubSkillParamOverride)(this)).Mode = (((byte)(1)));
		}

		internal void SetMode(byte mode)
		{
			int num = 3;
			CSubSkillParamOverride cSubSkillParamOverride3 = default;
			CSubSkillParamOverride cSubSkillParamOverride = default;
			int num2 = default;
			while (true)
			{
				CSubSkillParamOverride cSubSkillParamOverride2;
				int num3;
				switch (num)
				{
				case 2:
					cSubSkillParamOverride2 = cSubSkillParamOverride3;
					num3 = 1;
					goto IL_006e;
				case 1:
					cSubSkillParamOverride2 = cSubSkillParamOverride3;
					num3 = 0;
					goto IL_006e;
				case 0:
					{
						((CSubSkillParamOverride)(cSubSkillParamOverride)).Mode = (((byte)num2));
						return;
					}
					IL_006e:
					num2 = num3;
					cSubSkillParamOverride = cSubSkillParamOverride2;
					num = 0;
					continue;
				}
				if (mode != ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					cSubSkillParamOverride3 = this;
					num = 1;
				}
				else
				{
					cSubSkillParamOverride3 = this;
					num = 2;
				}
			}
		}

		public static CSubSkillParamOverride Create(CSubSkillParam baseValue, CSubSkillParam targetValue)
		{
			if (targetValue != null)
			{
				int num = 23;
				CSubSkillParam cSubSkillParam = default;
				CSubSkillParamOverride cSubSkillParamOverride2 = default;
				CSubSkillParamOverride cSubSkillParamOverride4 = default;
				CSubSkillParamOverride cSubSkillParamOverride5 = default;
				bool flag = default;
				CSubSkillParam cSubSkillParam2 = default;
				CSubSkillParamOverride cSubSkillParamOverride8 = default;
				CSubSkillParamOverride cSubSkillParamOverride9 = default;
				int num3 = default;
				while (true)
				{
					CSubSkillParamOverride cSubSkillParamOverride;
					CSubSkillParamOverride cSubSkillParamOverride3;
					int num2;
					CSubSkillParam cSubSkillParam3;
					switch (num)
					{
					case 3:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).PowerXz, ((CSubSkillParam)(targetValue)).PowerXz))
						{
							num = 19;
							break;
						}
						goto IL_039c;
					case 8:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).AttackPoint, ((CSubSkillParam)(targetValue)).AttackPoint))
						{
							num = 1;
							break;
						}
						goto IL_05ea;
					case 28:
						cSubSkillParamOverride = cSubSkillParamOverride2;
						cSubSkillParamOverride3 = cSubSkillParamOverride4;
						num2 = 0;
						goto IL_06f1;
					case 14:
						if (!EqualityComparer<cfg.skill.EAttackType>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).AttackType, ((CSubSkillParam)(targetValue)).AttackType))
						{
							num = 24;
							break;
						}
						goto IL_04c8;
					case 18:
						cSubSkillParam3 = new CSubSkillParam();
						goto IL_06c6;
					case 2:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((9));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).AttackFreezeFrames = (((CSubSkillParam)(targetValue)).AttackFreezeFrames);
						goto IL_01ca;
					case 10:
						if (!((CSubSkillParamOverride)(cSubSkillParamOverride5)).HasValues)
						{
							return null;
						}
						return cSubSkillParamOverride5;
					case 5:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((6));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).PowerY = (((CSubSkillParam)(targetValue)).PowerY);
						goto IL_063e;
					default:
						flag = baseValue == null;
						cSubSkillParam3 = baseValue;
						if (cSubSkillParam3 == null)
						{
							cSubSkillParam2 = cSubSkillParam3;
							num = 18;
							break;
						}
						goto IL_06c6;
					case 1:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((4));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).AttackPoint = (((CSubSkillParam)(targetValue)).AttackPoint);
						goto IL_05ea;
					case 13:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((1));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).SubSkillType = (cfg.skill.ESubSkillType)((int)((CSubSkillParam)(targetValue)).SubSkillType);
						goto IL_0406;
					case 27:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((8));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).HurtPosCorrect = (((CSubSkillParam)(targetValue)).HurtPosCorrect);
						goto IL_02fa;
					case 21:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).AttackFreezeFrames, ((CSubSkillParam)(targetValue)).AttackFreezeFrames))
						{
							num = 2;
							break;
						}
						goto IL_01ca;
					case 0:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).HurtFreezeFrames, ((CSubSkillParam)(targetValue)).HurtFreezeFrames))
						{
							num = 15;
							break;
						}
						goto IL_04b2;
					case 6:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((11));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).StiffRate = (((CSubSkillParam)(targetValue)).StiffRate);
						goto IL_010c;
					case 12:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).PowerY, ((CSubSkillParam)(targetValue)).PowerY))
						{
							num = 5;
							break;
						}
						goto IL_063e;
					case 24:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((2));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).AttackType = (cfg.skill.EAttackType)((int)((CSubSkillParam)(targetValue)).AttackType);
						goto IL_04c8;
					case 9:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).CameraShakeId, ((CSubSkillParam)(targetValue)).CameraShakeId))
						{
							num = 11;
							break;
						}
						goto IL_0272;
					case 4:
					{
						CSubSkillParamOverride cSubSkillParamOverride7 = cSubSkillParamOverride8;
						((CSubSkillParamOverride)(cSubSkillParamOverride9)).Mode = (((byte)num3));
						cSubSkillParamOverride5 = cSubSkillParamOverride7;
						if (!EqualityComparer<cfg.skill.ESubSkillType>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).SubSkillType, ((CSubSkillParam)(targetValue)).SubSkillType))
						{
							num = 13;
							break;
						}
						goto IL_0406;
					}
					case 17:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).DefenderFrictionAcceleration, ((CSubSkillParam)(targetValue)).DefenderFrictionAcceleration))
						{
							num = 7;
							break;
						}
						goto IL_0575;
					case 11:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((12));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).CameraShakeId = (((CSubSkillParam)(targetValue)).CameraShakeId);
						goto IL_0272;
					case 7:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((7));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).DefenderFrictionAcceleration = (((CSubSkillParam)(targetValue)).DefenderFrictionAcceleration);
						goto IL_0575;
					case 20:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).HurtPosCorrect, ((CSubSkillParam)(targetValue)).HurtPosCorrect))
						{
							num = 27;
							break;
						}
						goto IL_02fa;
					case 15:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((10));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).HurtFreezeFrames = (((CSubSkillParam)(targetValue)).HurtFreezeFrames);
						goto IL_04b2;
					case 25:
						if (!EqualityComparer<cfg.skill.EAttackDirType>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).AttackDir, ((CSubSkillParam)(targetValue)).AttackDir))
						{
							num = 26;
							break;
						}
						goto IL_0099;
					case 19:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((5));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).PowerXz = (((CSubSkillParam)(targetValue)).PowerXz);
						goto IL_039c;
					case 22:
					{
						cSubSkillParam = cSubSkillParam2;
						CSubSkillParamOverride cSubSkillParamOverride6 = new CSubSkillParamOverride();
						if (!flag)
						{
							cSubSkillParamOverride4 = cSubSkillParamOverride6;
							cSubSkillParamOverride2 = cSubSkillParamOverride6;
							num = 28;
						}
						else
						{
							cSubSkillParamOverride4 = cSubSkillParamOverride6;
							cSubSkillParamOverride2 = cSubSkillParamOverride6;
							num = 29;
						}
						break;
					}
					case 16:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(cSubSkillParam)).StiffRate, ((CSubSkillParam)(targetValue)).StiffRate))
						{
							num = 6;
							break;
						}
						goto IL_010c;
					case 26:
						((CSubSkillParamOverride)(cSubSkillParamOverride5)).Set((3));
						((CSubSkillParam)(((CSubSkillParamOverride)(cSubSkillParamOverride5)).Values)).AttackDir = (cfg.skill.EAttackDirType)((int)((CSubSkillParam)(targetValue)).AttackDir);
						goto IL_0099;
					case 29:
						{
							cSubSkillParamOverride = cSubSkillParamOverride2;
							cSubSkillParamOverride3 = cSubSkillParamOverride4;
							num2 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_06f1;
						}
						IL_039c:
						num = 12;
						break;
						IL_05ea:
						num = 3;
						break;
						IL_01ca:
						num = 0;
						break;
						IL_0099:
						num = 8;
						break;
						IL_06c6:
						cSubSkillParam2 = cSubSkillParam3;
						num = 22;
						break;
						IL_0575:
						num = 20;
						break;
						IL_0272:
						num = 10;
						break;
						IL_04c8:
						num = 25;
						break;
						IL_010c:
						num = 9;
						break;
						IL_04b2:
						num = 16;
						break;
						IL_06f1:
						num3 = num2;
						cSubSkillParamOverride9 = cSubSkillParamOverride3;
						cSubSkillParamOverride8 = cSubSkillParamOverride;
						num = 4;
						break;
						IL_02fa:
						num = 21;
						break;
						IL_0406:
						num = 14;
						break;
						IL_063e:
						num = 17;
						break;
					}
				}
			}
			return null;
		}

		public CSubSkillParam ApplyTo(CSubSkillParam target)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 18:
					((CSubSkillParam)(target)).DefenderFrictionAcceleration = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).DefenderFrictionAcceleration);
					goto IL_040c;
				case 12:
					if (((CSubSkillParamOverride)(this)).Has((10)))
					{
						num = 17;
						continue;
					}
					goto IL_03d3;
				case 23:
					((CSubSkillParam)(target)).AttackFreezeFrames = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).AttackFreezeFrames);
					goto IL_01b5;
				case 6:
					if (((CSubSkillParamOverride)(this)).Has((11)))
					{
						num = 21;
						continue;
					}
					goto IL_009b;
				case 4:
					if (((CSubSkillParamOverride)(this)).Has((5)))
					{
						num = 10;
						continue;
					}
					goto IL_0393;
				case 3:
					((CSubSkillParam)(target)).SubSkillType = (cfg.skill.ESubSkillType)((int)((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).SubSkillType);
					goto IL_00eb;
				case 0:
					((CSubSkillParam)(target)).HurtPosCorrect = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).HurtPosCorrect);
					goto IL_0388;
				case 1:
					if (((CSubSkillParamOverride)(this)).Has((8)))
					{
						num = 0;
						continue;
					}
					goto IL_0388;
				case 10:
					((CSubSkillParam)(target)).PowerXz = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).PowerXz);
					goto IL_0393;
				case 11:
					if (((CSubSkillParamOverride)(this)).Has((2)))
					{
						num = 22;
						continue;
					}
					goto IL_01aa;
				case 21:
					((CSubSkillParam)(target)).StiffRate = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).StiffRate);
					goto IL_009b;
				default:
					if (((CSubSkillParamOverride)(this)).Mode == (1) || target == null)
					{
						target = new CSubSkillParam();
					}
					num = 14;
					continue;
				case 5:
					if (((CSubSkillParamOverride)(this)).Has((3)))
					{
						num = 19;
						continue;
					}
					goto IL_01ff;
				case 9:
					((CSubSkillParam)(target)).AttackPoint = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).AttackPoint);
					goto IL_0447;
				case 14:
					if (((CSubSkillParamOverride)(this)).Has((1)))
					{
						num = 3;
						continue;
					}
					goto IL_00eb;
				case 17:
					((CSubSkillParam)(target)).HurtFreezeFrames = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).HurtFreezeFrames);
					goto IL_03d3;
				case 15:
					((CSubSkillParam)(target)).CameraShakeId = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).CameraShakeId);
					break;
				case 20:
					if (((CSubSkillParamOverride)(this)).Has((6)))
					{
						num = 2;
						continue;
					}
					goto IL_03bd;
				case 19:
					((CSubSkillParam)(target)).AttackDir = (cfg.skill.EAttackDirType)((int)((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).AttackDir);
					goto IL_01ff;
				case 24:
					if (((CSubSkillParamOverride)(this)).Has((7)))
					{
						num = 18;
						continue;
					}
					goto IL_040c;
				case 8:
					if (((CSubSkillParamOverride)(this)).Has((ExprUtility.Add((2018297415), (-2018297411)))))
					{
						num = 9;
						continue;
					}
					goto IL_0447;
				case 13:
					if (((CSubSkillParamOverride)(this)).Has((9)))
					{
						num = 23;
						continue;
					}
					goto IL_01b5;
				case 16:
					if (((CSubSkillParamOverride)(this)).Has((12)))
					{
						num = 15;
						continue;
					}
					break;
				case 2:
					((CSubSkillParam)(target)).PowerY = (((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).PowerY);
					goto IL_03bd;
				case 22:
					{
						((CSubSkillParam)(target)).AttackType = (cfg.skill.EAttackType)((int)((CSubSkillParam)(((CSubSkillParamOverride)(this)).Values)).AttackType);
						goto IL_01aa;
					}
					IL_00eb:
					num = 11;
					continue;
					IL_03d3:
					num = 6;
					continue;
					IL_0393:
					num = 20;
					continue;
					IL_03bd:
					num = 24;
					continue;
					IL_0447:
					num = 4;
					continue;
					IL_01ff:
					num = 8;
					continue;
					IL_01b5:
					num = 12;
					continue;
					IL_009b:
					num = 16;
					continue;
					IL_01aa:
					num = 5;
					continue;
					IL_040c:
					num = 1;
					continue;
					IL_0388:
					num = 13;
					continue;
				}
				break;
			}
			return target;
		}

		public static bool AreEqual(CSubSkillParam left, CSubSkillParam right)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(left)).StiffRate, ((CSubSkillParam)(right)).StiffRate))
					{
						num = 11;
						break;
					}
					goto IL_02ca;
				case 4:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(left)).DefenderFrictionAcceleration, ((CSubSkillParam)(right)).DefenderFrictionAcceleration))
					{
						num = 15;
						break;
					}
					goto IL_02ca;
				case 12:
					if (EqualityComparer<cfg.skill.EAttackDirType>.Default.Equals(((CSubSkillParam)(left)).AttackDir, ((CSubSkillParam)(right)).AttackDir))
					{
						num = 0;
						break;
					}
					goto IL_02ca;
				case 3:
					if (EqualityComparer<int>.Default.Equals(((CSubSkillParam)(left)).AttackFreezeFrames, ((CSubSkillParam)(right)).AttackFreezeFrames))
					{
						num = 13;
						break;
					}
					goto IL_02ca;
				case 13:
					if (EqualityComparer<int>.Default.Equals(((CSubSkillParam)(left)).HurtFreezeFrames, ((CSubSkillParam)(right)).HurtFreezeFrames))
					{
						num = 6;
						break;
					}
					goto IL_02ca;
				case 10:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(left)).PowerXz, ((CSubSkillParam)(right)).PowerXz))
					{
						num = 8;
						break;
					}
					goto IL_02ca;
				case 0:
					if (EqualityComparer<int>.Default.Equals(((CSubSkillParam)(left)).AttackPoint, ((CSubSkillParam)(right)).AttackPoint))
					{
						num = 10;
						break;
					}
					goto IL_02ca;
				case 15:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(left)).HurtPosCorrect, ((CSubSkillParam)(right)).HurtPosCorrect))
					{
						num = 3;
						break;
					}
					goto IL_02ca;
				case 8:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkillParam)(left)).PowerY, ((CSubSkillParam)(right)).PowerY))
					{
						num = 4;
						break;
					}
					goto IL_02ca;
				case 7:
					return (byte)(1) != 0;
				case 5:
					if (EqualityComparer<cfg.skill.ESubSkillType>.Default.Equals(((CSubSkillParam)(left)).SubSkillType, ((CSubSkillParam)(right)).SubSkillType))
					{
						num = 9;
						break;
					}
					goto IL_02ca;
				case 11:
					return EqualityComparer<int>.Default.Equals(((CSubSkillParam)(left)).CameraShakeId, ((CSubSkillParam)(right)).CameraShakeId);
				default:
					if (left != right)
					{
						num = ((left != null && right != null) ? 5 : 14);
					}
					else
					{
						num = 7;
					}
					break;
				case 9:
					if (EqualityComparer<cfg.skill.EAttackType>.Default.Equals(((CSubSkillParam)(left)).AttackType, ((CSubSkillParam)(right)).AttackType))
					{
						num = 12;
						break;
					}
					goto IL_02ca;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_02ca:
					num = 1;
					break;
				}
			}
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CSubSkillParamOverride>)(new CSubSkillParamOverrideMemoryPackFormatter()));
					return;
				}
				if (!MemoryPackFormatterProvider.IsRegistered<CSubSkillParamOverride>())
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
