namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.NoGenerate)]
	public sealed class CSubSkillOverride : IMemoryPackFormatterRegister
	{
		private const int MaxFieldOrder = 19;

		private readonly ulong[] maskWords = new ulong[ExprUtility.Xor((-2097817526), (-2097817525))];

		internal CSubSkillParamOverride Param0;

		internal CSubSkillParamOverride Param1;

		internal CSubSkillParamOverride Param2;

		internal CSubSkill Values { get; private set; } = new CSubSkill();

		public bool HasValues
		{
			get
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_004f;
					case 1:
						num = ((maskWords[num2] == 0L) ? 3 : 2);
						break;
					case 2:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					default:
						num2 = 0;
						goto IL_004f;
					case 4:
						num = ((num2 < maskWords.Length) ? 1 : 5);
						break;
					case 5:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_004f:
						num = 4;
						break;
					}
				}
			}
		}

		internal bool Has(int order)
		{
						goto __obf_state_2441_default;
			__obf_state_2441_0:
				if (order <= 19)
				{
					goto __obf_state_2441_2;
				}
				goto IL_003e;
			__obf_state_2441_default:
				if (order >= 0)
				{
					goto __obf_state_2441_0;
				}
				goto IL_003e;
			__obf_state_2441_2:
				return (maskWords[order >> 6] & (ulong)((long)(1) << ExprUtility.And((order & ExprUtility.Add((575908696), (-575908633))), (63)))) > (ulong)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_2441_3:
				{
					return (byte)(0) != 0;
				}
			IL_003e:
				goto __obf_state_2441_3;


		}

		internal void Set(int order)
		{
						goto __obf_state_2442_default;
			__obf_state_2442_2:
				throw new ArgumentOutOfRangeException("order");
			__obf_state_2442_3:
				if (order > 19)
				{
					goto IL_0059;
				}
				goto __obf_state_2442_0;
			__obf_state_2442_default:
				if (order >= 0)
				{
					goto __obf_state_2442_3;
				}
				goto IL_0059;
			__obf_state_2442_0:
				{
					maskWords[order >> 6] |= (ulong)((long)(1) << ExprUtility.And((order & (63)), (63)));
					return;
				}
			IL_0059:
				goto __obf_state_2442_2;


		}

		internal void Reset()
		{
			Array.Clear(maskWords, ExprUtility.Multiply((-1691519837), (0)), maskWords.Length);
			((CSubSkillOverride)(this)).Values = (CSubSkill)(new CSubSkill());
			Param0 = null;
			Param1 = null;
			Param2 = null;
		}

		public static CSubSkillOverride Create(CSubSkill baseSkill, CSubSkill targetSkill)
		{
			if (targetSkill != null)
			{
				if (baseSkill == null)
				{
					baseSkill = new CSubSkill();
				}
				int num = 35;
				CSubSkillOverride cSubSkillOverride2 = default;
				CSubSkillOverride cSubSkillOverride4 = default;
				CSubSkillOverride cSubSkillOverride6 = default;
				CSubSkillOverride cSubSkillOverride11 = default;
				CSubSkillOverride cSubSkillOverride12 = default;
				object param3 = default;
				CSubSkillOverride cSubSkillOverride8 = default;
				object param2 = default;
				CSubSkillOverride cSubSkillOverride = default;
				object param = default;
				while (true)
				{
					CSubSkillOverride cSubSkillOverride7;
					object obj;
					CSubSkillOverride cSubSkillOverride9;
					object obj2;
					CSubSkillOverride cSubSkillOverride10;
					object obj3;
					switch (num)
					{
					case 31:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((ExprUtility.Add((-603827156), (603827175))));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).DmgType = (((CSubSkill)(targetSkill)).DmgType);
						goto IL_04fa;
					case 6:
						cSubSkillOverride7 = cSubSkillOverride4;
						obj = CSubSkillParamOverride.Create((CSubSkillParam)(((CSubSkill)(baseSkill)).Param1), (CSubSkillParam)(((CSubSkill)(targetSkill)).Param1));
						goto IL_0afe;
					case 37:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkill)(baseSkill)).DmgType, ((CSubSkill)(targetSkill)).DmgType))
						{
							num = 31;
							break;
						}
						goto IL_04fa;
					case 28:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((17));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).EffectIgnoreHitbox = ((((CSubSkill)(targetSkill)).EffectIgnoreHitbox ? ((byte)1) : ((byte)0))) != 0;
						goto IL_093f;
					case 5:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkill)(baseSkill)).EffectAngleX, ((CSubSkill)(targetSkill)).EffectAngleX))
						{
							num = 29;
							break;
						}
						goto IL_0621;
					case 38:
						cSubSkillOverride9 = cSubSkillOverride6;
						obj2 = null;
						goto IL_0ad6;
					case 19:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((18));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).Args = (List<cfg.common.BParam>)(CSubSkillOverrideSupport.CloneBParams((List<cfg.common.BParam>)(((CSubSkill)(targetSkill)).Args)));
						goto IL_087e;
					case 15:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((8));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).EffectAngleZ = (((CSubSkill)(targetSkill)).EffectAngleZ);
						goto IL_077d;
					case 46:
						cSubSkillOverride10 = cSubSkillOverride11;
						obj3 = CSubSkillParamOverride.Create((CSubSkillParam)(((CSubSkill)(baseSkill)).Param2), (CSubSkillParam)(((CSubSkill)(targetSkill)).Param2));
						goto IL_0b27;
					case 4:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkill)(baseSkill)).EffectAngleY, ((CSubSkill)(targetSkill)).EffectAngleY))
						{
							num = 7;
							break;
						}
						goto IL_09ec;
					case 22:
						if (!EqualityComparer<bool>.Default.Equals(((CSubSkill)(baseSkill)).EffectIgnoreHitbox, ((CSubSkill)(targetSkill)).EffectIgnoreHitbox))
						{
							num = 28;
							break;
						}
						goto IL_093f;
					case 32:
					{
						((CSubSkillOverride)(cSubSkillOverride2)).Set((ExprUtility.Multiply((-1698596379), (-1555418321))));
						CSubSkillOverride cSubSkillOverride5 = cSubSkillOverride2;
						if (((CSubSkill)(targetSkill)).Param0 != null)
						{
							cSubSkillOverride6 = cSubSkillOverride5;
							num = 12;
						}
						else
						{
							cSubSkillOverride6 = cSubSkillOverride5;
							num = 38;
						}
						break;
					}
					case 27:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkill)(baseSkill)).BreakParryHitTimes, ((CSubSkill)(targetSkill)).BreakParryHitTimes))
						{
							num = 39;
							break;
						}
						goto IL_06f5;
					case 42:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((9));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).DodgeTypes = (List<cfg.skill.EDodgeType>)(CSubSkillOverrideSupport.CloneList((List<cfg.skill.EDodgeType>)(((CSubSkill)(targetSkill)).DodgeTypes)));
						goto IL_0889;
					case 25:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkill)(baseSkill)).EffectOffsetZ, ((CSubSkill)(targetSkill)).EffectOffsetZ))
						{
							num = 34;
							break;
						}
						goto IL_05cb;
					case 33:
					{
						((CSubSkillOverride)(cSubSkillOverride2)).Set((13));
						CSubSkillOverride cSubSkillOverride13 = cSubSkillOverride2;
						if (((CSubSkill)(targetSkill)).Param2 != null)
						{
							cSubSkillOverride11 = cSubSkillOverride13;
							num = 46;
						}
						else
						{
							cSubSkillOverride11 = cSubSkillOverride13;
							num = 17;
						}
						break;
					}
					case 41:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((14));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).EffectOffsetX = (((CSubSkill)(targetSkill)).EffectOffsetX);
						goto IL_04ab;
					case 23:
						if (!((CSubSkillOverride)(cSubSkillOverride2)).HasValues)
						{
							return null;
						}
						return cSubSkillOverride2;
					case 1:
						cSubSkillOverride12.Param1 = (CSubSkillParamOverride)param3;
						goto IL_0a77;
					case 2:
						if (!CSubSkillParamOverride.AreEqual((CSubSkillParam)(((CSubSkill)(baseSkill)).Param1), (CSubSkillParam)(((CSubSkill)(targetSkill)).Param1)))
						{
							num = 0;
							break;
						}
						goto IL_0a77;
					case 24:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((ExprUtility.Xor((2145438344), (2145438343))));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).EffectOffsetY = (((CSubSkill)(targetSkill)).EffectOffsetY);
						goto IL_070b;
					case 29:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((6));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).EffectAngleX = (((CSubSkill)(targetSkill)).EffectAngleX);
						goto IL_0621;
					case 9:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkill)(baseSkill)).EffectOffsetX, ((CSubSkill)(targetSkill)).EffectOffsetX))
						{
							num = 41;
							break;
						}
						goto IL_04ab;
					case 47:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((4));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).DmgPerHit = (((CSubSkill)(targetSkill)).DmgPerHit);
						goto IL_0772;
					case 11:
						if (!EqualityComparer<cfg.skill.ESkillBindType>.Default.Equals(((CSubSkill)(baseSkill)).SkillTag, ((CSubSkill)(targetSkill)).SkillTag))
						{
							num = 8;
							break;
						}
						goto IL_0a6c;
					case 34:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((16));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).EffectOffsetZ = (((CSubSkill)(targetSkill)).EffectOffsetZ);
						goto IL_05cb;
					case 20:
						if (!EqualityComparer<cfg.skill.EMoveType>.Default.Equals(((CSubSkill)(baseSkill)).MoveType, ((CSubSkill)(targetSkill)).MoveType))
						{
							num = 3;
							break;
						}
						goto IL_090e;
					case 14:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((0));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).Name = (string)(((CSubSkill)(targetSkill)).Name);
						goto IL_0406;
					case 44:
						cSubSkillOverride7 = cSubSkillOverride4;
						obj = null;
						goto IL_0afe;
					case 36:
						if (!CSubSkillParamOverride.AreEqual((CSubSkillParam)(((CSubSkill)(baseSkill)).Param0), (CSubSkillParam)(((CSubSkill)(targetSkill)).Param0)))
						{
							num = 32;
							break;
						}
						goto IL_02d6;
					case 39:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((3));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).BreakParryHitTimes = (((CSubSkill)(targetSkill)).BreakParryHitTimes);
						goto IL_06f5;
					case 30:
						if (!CSubSkillOverrideSupport.BParamListsEqual((List<cfg.common.BParam>)(((CSubSkill)(baseSkill)).Args), (List<cfg.common.BParam>)(((CSubSkill)(targetSkill)).Args)))
						{
							num = 19;
							break;
						}
						goto IL_087e;
					case 8:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((ExprUtility.Xor((-2097817526), (-2097817525))));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).SkillTag = (cfg.skill.ESkillBindType)((int)((CSubSkill)(targetSkill)).SkillTag);
						goto IL_0a6c;
					default:
						cSubSkillOverride2 = new CSubSkillOverride();
						if (!EqualityComparer<string>.Default.Equals(((CSubSkill)(baseSkill)).Name, ((CSubSkill)(targetSkill)).Name))
						{
							num = 14;
							break;
						}
						goto IL_0406;
					case 16:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((10));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).ChangeDefTypes = (List<int>)(CSubSkillOverrideSupport.CloneList((List<int>)(((CSubSkill)(targetSkill)).ChangeDefTypes)));
						goto IL_05c0;
					case 21:
						if (!EqualityComparer<FP>.Default.Equals(((CSubSkill)(baseSkill)).EffectOffsetY, ((CSubSkill)(targetSkill)).EffectOffsetY))
						{
							num = 24;
							break;
						}
						goto IL_070b;
					case 3:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((2));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).MoveType = (cfg.skill.EMoveType)((int)((CSubSkill)(targetSkill)).MoveType);
						goto IL_090e;
					case 10:
						if (!CSubSkillParamOverride.AreEqual((CSubSkillParam)(((CSubSkill)(baseSkill)).Param2), (CSubSkillParam)(((CSubSkill)(targetSkill)).Param2)))
						{
							num = 33;
							break;
						}
						goto IL_05d6;
					case 17:
						cSubSkillOverride10 = cSubSkillOverride11;
						obj3 = null;
						goto IL_0b27;
					case 12:
						cSubSkillOverride9 = cSubSkillOverride6;
						obj2 = CSubSkillParamOverride.Create((CSubSkillParam)(((CSubSkill)(baseSkill)).Param0), (CSubSkillParam)(((CSubSkill)(targetSkill)).Param0));
						goto IL_0ad6;
					case 7:
						((CSubSkillOverride)(cSubSkillOverride2)).Set((7));
						((CSubSkill)(((CSubSkillOverride)(cSubSkillOverride2)).Values)).EffectAngleY = (((CSubSkill)(targetSkill)).EffectAngleY);
						goto IL_09ec;
					case 13:
						cSubSkillOverride8.Param2 = (CSubSkillParamOverride)param2;
						goto IL_05d6;
					case 26:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkill)(baseSkill)).EffectAngleZ, ((CSubSkill)(targetSkill)).EffectAngleZ))
						{
							num = 15;
							break;
						}
						goto IL_077d;
					case 40:
						if (!CSubSkillOverrideSupport.ListEquals((List<int>)(((CSubSkill)(baseSkill)).ChangeDefTypes), (List<int>)(((CSubSkill)(targetSkill)).ChangeDefTypes)))
						{
							num = 16;
							break;
						}
						goto IL_05c0;
					case 45:
						if (!CSubSkillOverrideSupport.ListEquals((List<cfg.skill.EDodgeType>)(((CSubSkill)(baseSkill)).DodgeTypes), (List<cfg.skill.EDodgeType>)(((CSubSkill)(targetSkill)).DodgeTypes)))
						{
							num = 42;
							break;
						}
						goto IL_0889;
					case 43:
						if (!EqualityComparer<int>.Default.Equals(((CSubSkill)(baseSkill)).DmgPerHit, ((CSubSkill)(targetSkill)).DmgPerHit))
						{
							num = 47;
							break;
						}
						goto IL_0772;
					case 0:
					{
						((CSubSkillOverride)(cSubSkillOverride2)).Set((ExprUtility.Xor((-2121671537), (-2121671549))));
						CSubSkillOverride cSubSkillOverride3 = cSubSkillOverride2;
						if (((CSubSkill)(targetSkill)).Param1 != null)
						{
							cSubSkillOverride4 = cSubSkillOverride3;
							num = 6;
						}
						else
						{
							cSubSkillOverride4 = cSubSkillOverride3;
							num = 44;
						}
						break;
					}
					case 18:
						{
							cSubSkillOverride.Param0 = (CSubSkillParamOverride)param;
							goto IL_02d6;
						}
						IL_04fa:
						num = 23;
						break;
						IL_0afe:
						param3 = obj;
						cSubSkillOverride12 = cSubSkillOverride7;
						num = 1;
						break;
						IL_05d6:
						num = 9;
						break;
						IL_09ec:
						num = 26;
						break;
						IL_05c0:
						num = 36;
						break;
						IL_0b27:
						param2 = obj3;
						cSubSkillOverride8 = cSubSkillOverride10;
						num = 13;
						break;
						IL_02d6:
						num = 2;
						break;
						IL_0406:
						num = 11;
						break;
						IL_077d:
						num = 45;
						break;
						IL_090e:
						num = 27;
						break;
						IL_0a6c:
						num = 20;
						break;
						IL_0772:
						num = 5;
						break;
						IL_087e:
						num = 37;
						break;
						IL_070b:
						num = 25;
						break;
						IL_0a77:
						num = 10;
						break;
						IL_0ad6:
						param = obj2;
						cSubSkillOverride = cSubSkillOverride9;
						num = 18;
						break;
						IL_04ab:
						num = 21;
						break;
						IL_0621:
						num = 4;
						break;
						IL_05cb:
						num = 22;
						break;
						IL_0889:
						num = 40;
						break;
						IL_093f:
						num = 30;
						break;
						IL_06f5:
						num = 43;
						break;
					}
				}
			}
			return null;
		}

		public void ApplyTo(CSubSkill target)
		{
			if (target == null)
			{
				return;
			}
			int num = 24;
			CSubSkill cSubSkill9 = default;
			object obj6 = default;
			CSubSkill cSubSkill = default;
			object obj = default;
			CSubSkill cSubSkill7 = default;
			CSubSkill cSubSkill3 = default;
			CSubSkill cSubSkill5 = default;
			CSubSkill cSubSkill6 = default;
			object obj4 = default;
			while (true)
			{
				CSubSkill cSubSkill8;
				object obj5;
				CSubSkill cSubSkill4;
				object obj3;
				CSubSkill cSubSkill2;
				object obj2;
				switch (num)
				{
				case 2:
					if (((CSubSkillOverride)(this)).Has((ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						num = 29;
						break;
					}
					goto IL_05c3;
				case 1:
					if (((CSubSkillOverride)(this)).Has((3)))
					{
						num = 33;
						break;
					}
					goto IL_04ea;
				case 22:
					((CSubSkill)(target)).DodgeTypes = (List<cfg.skill.EDodgeType>)(CSubSkillOverrideSupport.CloneList((List<cfg.skill.EDodgeType>)(((CSubSkill)(((CSubSkillOverride)(this)).Values)).DodgeTypes)));
					goto IL_01b9;
				case 26:
					((CSubSkill)(cSubSkill9)).Param2 = (CSubSkillParam)(obj6);
					goto IL_0226;
				case 34:
					if (((CSubSkillOverride)(this)).Has((ExprUtility.Xor((-2121671537), (-2121671549)))))
					{
						num = 20;
						break;
					}
					goto IL_0270;
				case 35:
					if (((CSubSkillOverride)(this)).Has((9)))
					{
						num = 22;
						break;
					}
					goto IL_01b9;
				case 31:
					((CSubSkill)(target)).DmgPerHit = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).DmgPerHit);
					goto IL_05f0;
				case 27:
					if (((CSubSkillOverride)(this)).Has((14)))
					{
						num = 36;
						break;
					}
					goto IL_0747;
				case 13:
					((CSubSkill)(cSubSkill)).Param0 = (CSubSkillParam)(obj);
					goto IL_05b8;
				case 3:
					((CSubSkill)(target)).Args = (List<cfg.common.BParam>)(CSubSkillOverrideSupport.CloneBParams((List<cfg.common.BParam>)(((CSubSkill)(((CSubSkillOverride)(this)).Values)).Args)));
					goto IL_02cc;
				case 4:
					if (((CSubSkillOverride)(this)).Has((0x7FE0CA88 ^ 2145438343)))
					{
						num = 10;
						break;
					}
					goto IL_06ce;
				case 44:
					if (((CSubSkillOverride)(this)).Has((ExprUtility.Add((2018297415), (-2018297411)))))
					{
						num = 31;
						break;
					}
					goto IL_05f0;
				case 40:
					cSubSkill8 = cSubSkill7;
					obj5 = null;
					goto IL_0890;
				case 19:
					if (((CSubSkillOverride)(this)).Has((8)))
					{
						num = 5;
						break;
					}
					goto IL_02e2;
				case 8:
					if (Param0 != null)
					{
						cSubSkill3 = target;
						num = 12;
					}
					else
					{
						cSubSkill3 = target;
						num = 9;
					}
					break;
				case 30:
					((CSubSkill)(target)).DmgType = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).DmgType);
					return;
				case 18:
					if (((CSubSkillOverride)(this)).Has((0)))
					{
						num = 32;
						break;
					}
					goto IL_04c8;
				case 46:
					cSubSkill8 = cSubSkill7;
					obj5 = ((CSubSkillParamOverride)(Param2)).ApplyTo((CSubSkillParam)(((CSubSkill)(target)).Param2));
					goto IL_0890;
				case 20:
					if (Param1 != null)
					{
						cSubSkill5 = target;
						num = 17;
					}
					else
					{
						cSubSkill5 = target;
						num = 14;
					}
					break;
				case 10:
					((CSubSkill)(target)).EffectOffsetY = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).EffectOffsetY);
					goto IL_06ce;
				case 37:
					if (Param2 != null)
					{
						cSubSkill7 = target;
						num = 46;
					}
					else
					{
						cSubSkill7 = target;
						num = 40;
					}
					break;
				case 23:
					if (((CSubSkillOverride)(this)).Has((13)))
					{
						num = 37;
						break;
					}
					goto IL_0226;
				case 11:
					if (((CSubSkillOverride)(this)).Has((17)))
					{
						num = 38;
						break;
					}
					goto IL_0731;
				case 5:
					((CSubSkill)(target)).EffectAngleZ = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).EffectAngleZ);
					goto IL_02e2;
				case 28:
					if (((CSubSkillOverride)(this)).Has((6)))
					{
						num = 42;
						break;
					}
					goto IL_0345;
				case 32:
					((CSubSkill)(target)).Name = (string)(((CSubSkill)(((CSubSkillOverride)(this)).Values)).Name);
					goto IL_04c8;
				case 43:
					((CSubSkill)(cSubSkill6)).Param1 = (CSubSkillParam)(obj4);
					goto IL_0270;
				case 41:
					if (((CSubSkillOverride)(this)).Has((16)))
					{
						num = 21;
						break;
					}
					goto IL_0467;
				case 47:
					((CSubSkill)(target)).ChangeDefTypes = (List<int>)(CSubSkillOverrideSupport.CloneList((List<int>)(((CSubSkill)(((CSubSkillOverride)(this)).Values)).ChangeDefTypes)));
					goto IL_02d7;
				case 7:
					if (((CSubSkillOverride)(this)).Has((ExprUtility.Add((-201418147), (201418157)))))
					{
						num = 47;
						break;
					}
					goto IL_02d7;
				case 33:
					((CSubSkill)(target)).BreakParryHitTimes = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).BreakParryHitTimes);
					goto IL_04ea;
				case 38:
					((CSubSkill)(target)).EffectIgnoreHitbox = ((((CSubSkill)(((CSubSkillOverride)(this)).Values)).EffectIgnoreHitbox ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0731;
				case 29:
					((CSubSkill)(target)).SkillTag = (cfg.skill.ESkillBindType)((int)((CSubSkill)(((CSubSkillOverride)(this)).Values)).SkillTag);
					goto IL_05c3;
				case 42:
					((CSubSkill)(target)).EffectAngleX = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).EffectAngleX);
					goto IL_0345;
				case 15:
					((CSubSkill)(target)).EffectAngleY = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).EffectAngleY);
					goto IL_062b;
				case 14:
					cSubSkill4 = cSubSkill5;
					obj3 = null;
					goto IL_0867;
				case 17:
					cSubSkill4 = cSubSkill5;
					obj3 = ((CSubSkillParamOverride)(Param1)).ApplyTo((CSubSkillParam)(((CSubSkill)(target)).Param1));
					goto IL_0867;
				case 0:
					if (((CSubSkillOverride)(this)).Has((19)))
					{
						num = 30;
						break;
					}
					return;
				case 12:
					cSubSkill2 = cSubSkill3;
					obj2 = ((CSubSkillParamOverride)(Param0)).ApplyTo((CSubSkillParam)(((CSubSkill)(target)).Param0));
					goto IL_0840;
				case 9:
					cSubSkill2 = cSubSkill3;
					obj2 = null;
					goto IL_0840;
				case 21:
					((CSubSkill)(target)).EffectOffsetZ = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).EffectOffsetZ);
					goto IL_0467;
				case 6:
					if (((CSubSkillOverride)(this)).Has((ExprUtility.Multiply((-1698596379), (-1555418321)))))
					{
						num = 8;
						break;
					}
					goto IL_05b8;
				case 25:
					((CSubSkill)(target)).MoveType = (cfg.skill.EMoveType)((int)((CSubSkill)(((CSubSkillOverride)(this)).Values)).MoveType);
					goto IL_0304;
				case 16:
					if (((CSubSkillOverride)(this)).Has((7)))
					{
						num = 15;
						break;
					}
					goto IL_062b;
				default:
					if (((CSubSkillOverride)(this)).HasValues)
					{
						num = 18;
						break;
					}
					return;
				case 36:
					((CSubSkill)(target)).EffectOffsetX = (((CSubSkill)(((CSubSkillOverride)(this)).Values)).EffectOffsetX);
					goto IL_0747;
				case 45:
					if (((CSubSkillOverride)(this)).Has((18)))
					{
						num = 3;
						break;
					}
					goto IL_02cc;
				case 39:
					{
						if (((CSubSkillOverride)(this)).Has((2)))
						{
							num = 25;
							break;
						}
						goto IL_0304;
					}
					IL_06ce:
					num = 41;
					break;
					IL_02cc:
					num = 0;
					break;
					IL_0304:
					num = 1;
					break;
					IL_0840:
					obj = obj2;
					cSubSkill = cSubSkill2;
					num = 13;
					break;
					IL_05b8:
					num = 34;
					break;
					IL_0867:
					obj4 = obj3;
					cSubSkill6 = cSubSkill4;
					num = 43;
					break;
					IL_062b:
					num = 19;
					break;
					IL_02d7:
					num = 6;
					break;
					IL_05c3:
					num = 39;
					break;
					IL_0467:
					num = 11;
					break;
					IL_0747:
					num = 4;
					break;
					IL_0345:
					num = 16;
					break;
					IL_0731:
					num = 45;
					break;
					IL_05f0:
					num = 28;
					break;
					IL_04ea:
					num = 44;
					break;
					IL_0270:
					num = 23;
					break;
					IL_04c8:
					num = 2;
					break;
					IL_0226:
					num = 27;
					break;
					IL_02e2:
					num = 35;
					break;
					IL_0890:
					obj6 = obj5;
					cSubSkill9 = cSubSkill8;
					num = 26;
					break;
					IL_01b9:
					num = 7;
					break;
				}
			}
		}

		public static bool AreEqual(CSubSkill left, CSubSkill right)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (CSubSkillParamOverride.AreEqual((CSubSkillParam)(((CSubSkill)(left)).Param1), (CSubSkillParam)(((CSubSkill)(right)).Param1)))
					{
						num = 12;
						break;
					}
					goto IL_0446;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					if (EqualityComparer<bool>.Default.Equals(((CSubSkill)(left)).EffectIgnoreHitbox, ((CSubSkill)(right)).EffectIgnoreHitbox))
					{
						num = 16;
						break;
					}
					goto IL_0446;
				case 5:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkill)(left)).EffectOffsetZ, ((CSubSkill)(right)).EffectOffsetZ))
					{
						num = 15;
						break;
					}
					goto IL_0446;
				case 8:
					if (EqualityComparer<int>.Default.Equals(((CSubSkill)(left)).EffectAngleZ, ((CSubSkill)(right)).EffectAngleZ))
					{
						num = 18;
						break;
					}
					goto IL_0446;
				case 14:
					if (CSubSkillParamOverride.AreEqual((CSubSkillParam)(((CSubSkill)(left)).Param0), (CSubSkillParam)(((CSubSkill)(right)).Param0)))
					{
						num = 1;
						break;
					}
					goto IL_0446;
				case 21:
					if (EqualityComparer<int>.Default.Equals(((CSubSkill)(left)).DmgPerHit, ((CSubSkill)(right)).DmgPerHit))
					{
						num = 20;
						break;
					}
					goto IL_0446;
				case 20:
					if (EqualityComparer<int>.Default.Equals(((CSubSkill)(left)).EffectAngleX, ((CSubSkill)(right)).EffectAngleX))
					{
						num = 9;
						break;
					}
					goto IL_0446;
				case 18:
					if (CSubSkillOverrideSupport.ListEquals((List<cfg.skill.EDodgeType>)(((CSubSkill)(left)).DodgeTypes), (List<cfg.skill.EDodgeType>)(((CSubSkill)(right)).DodgeTypes)))
					{
						num = 19;
						break;
					}
					goto IL_0446;
				case 10:
					if (EqualityComparer<cfg.skill.ESkillBindType>.Default.Equals(((CSubSkill)(left)).SkillTag, ((CSubSkill)(right)).SkillTag))
					{
						num = 17;
						break;
					}
					goto IL_0446;
				case 17:
					if (EqualityComparer<cfg.skill.EMoveType>.Default.Equals(((CSubSkill)(left)).MoveType, ((CSubSkill)(right)).MoveType))
					{
						num = 3;
						break;
					}
					goto IL_0446;
				case 6:
					return (byte)(0) != 0;
				case 3:
					if (EqualityComparer<int>.Default.Equals(((CSubSkill)(left)).BreakParryHitTimes, ((CSubSkill)(right)).BreakParryHitTimes))
					{
						num = 21;
						break;
					}
					goto IL_0446;
				case 11:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkill)(left)).EffectOffsetY, ((CSubSkill)(right)).EffectOffsetY))
					{
						num = 5;
						break;
					}
					goto IL_0446;
				case 16:
					if (CSubSkillOverrideSupport.BParamListsEqual((List<cfg.common.BParam>)(((CSubSkill)(left)).Args), (List<cfg.common.BParam>)(((CSubSkill)(right)).Args)))
					{
						num = 13;
						break;
					}
					goto IL_0446;
				case 12:
					if (CSubSkillParamOverride.AreEqual((CSubSkillParam)(((CSubSkill)(left)).Param2), (CSubSkillParam)(((CSubSkill)(right)).Param2)))
					{
						num = 22;
						break;
					}
					goto IL_0446;
				case 0:
					if (EqualityComparer<string>.Default.Equals(((CSubSkill)(left)).Name, ((CSubSkill)(right)).Name))
					{
						num = 10;
						break;
					}
					goto IL_0446;
				default:
					if (left != right)
					{
						num = ((left == null || right == null) ? 6 : 0);
					}
					else
					{
						num = 4;
					}
					break;
				case 9:
					if (EqualityComparer<int>.Default.Equals(((CSubSkill)(left)).EffectAngleY, ((CSubSkill)(right)).EffectAngleY))
					{
						num = 8;
						break;
					}
					goto IL_0446;
				case 22:
					if (EqualityComparer<FP>.Default.Equals(((CSubSkill)(left)).EffectOffsetX, ((CSubSkill)(right)).EffectOffsetX))
					{
						num = 11;
						break;
					}
					goto IL_0446;
				case 13:
					return EqualityComparer<int>.Default.Equals(((CSubSkill)(left)).DmgType, ((CSubSkill)(right)).DmgType);
				case 19:
					if (CSubSkillOverrideSupport.ListEquals((List<int>)(((CSubSkill)(left)).ChangeDefTypes), (List<int>)(((CSubSkill)(right)).ChangeDefTypes)))
					{
						num = 14;
						break;
					}
					goto IL_0446;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_0446:
					num = 7;
					break;
				}
			}
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			CSubSkillOverride.RegisterMemoryPackFormatter();
		}

		[Preserve]
		public static void RegisterMemoryPackFormatter()
		{
						goto __obf_state_2443_default;
			__obf_state_2443_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CSubSkillOverride>>())
				{
					goto __obf_state_2443_2;
				}
				return;
			__obf_state_2443_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CSubSkillOverride>)(new CSubSkillOverrideMemoryPackFormatter()));
				goto IL_0071;
			__obf_state_2443_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CSubSkillOverride[]>)(new ArrayFormatter<CSubSkillOverride>()));
				goto IL_0050;
			__obf_state_2443_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CSubSkillOverride>())
				{
					goto __obf_state_2443_1;
				}
				goto IL_0071;
			__obf_state_2443_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CSubSkillOverride>>)(new ListFormatter<CSubSkillOverride>()));
				return;
			__obf_state_2443_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CSubSkillOverride[]>())
					{
						goto __obf_state_2443_4;
					}
					goto IL_0050;
				}
			IL_0071:
				goto __obf_state_2443_5;
			IL_0050:
				goto __obf_state_2443_3;


		}
	}
}
