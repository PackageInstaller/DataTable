namespace VGame.Function
{
	public static class CultivationUtil
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> <>9__24_0;

			public static Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> <>9__25_0;

			public static Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> <>9__26_0;

			public static Func<cfg.Cultivation.CCultivationPressureGrade, cfg.Cultivation.EPressureGradeType> <>9__28_0;

			public static Comparison<cfg.ip_character.CCharacterFavorLevel> <>9__46_0;

			public static Comparison<(int priority, CCultivateLoading cfg)> <>9__52_0;

			internal cfg.Cultivation.EAttributeGradeType <GetUpgradeAttributeGrades>b__24_0(cfg.Cultivation.AttributeGrade x)
			{
				return ((cfg.Cultivation.AttributeGrade)(x)).GradeType;
			}

			internal cfg.Cultivation.EAttributeGradeType <TryGetAttributeGrade>b__25_0(cfg.Cultivation.AttributeGrade x)
			{
				return ((cfg.Cultivation.AttributeGrade)(x)).GradeType;
			}

			internal cfg.Cultivation.EAttributeGradeType <TryGetNextAttributeGrade>b__26_0(cfg.Cultivation.AttributeGrade x)
			{
				return ((cfg.Cultivation.AttributeGrade)(x)).GradeType;
			}

			internal cfg.Cultivation.EPressureGradeType <TryGetPressureGradeType>b__28_0(cfg.Cultivation.CCultivationPressureGrade x)
			{
				return ((cfg.Cultivation.CCultivationPressureGrade)(x)).ID;
			}

			internal int <GetLevelByFavorValue>b__46_0(cfg.ip_character.CCharacterFavorLevel a, cfg.ip_character.CCharacterFavorLevel b)
			{
				return ((cfg.ip_character.CCharacterFavorLevel)(a)).LevelID.CompareTo(((cfg.ip_character.CCharacterFavorLevel)(b)).LevelID);
			}

			internal int <GetCultivationLoadingConfig>b__52_0((int priority, CCultivateLoading cfg) lhs, (int priority, CCultivateLoading cfg) rhs)
			{
				return rhs.priority.CompareTo(lhs.priority);
			}
		}

		public static bool IsValidScheduleStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			return ((scheduleStage == (cfg.Cultivation.EScheduleStageType)-1) ? 1 : 0) == 0;
		}

		public static bool IsStandbyStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return CultivationUtil.IsChatArrangeStage((cfg.Cultivation.EScheduleStageType)((int)scheduleStage));
				case 1:
					return (byte)(1) != 0;
				}
				num = (CultivationUtil.IsScheduleArrangeStage((cfg.Cultivation.EScheduleStageType)((int)scheduleStage)) ? 1 : 0);
			}
		}

		public static bool IsScheduleArrangeStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			return scheduleStage == (cfg.Cultivation.EScheduleStageType)(20);
		}

		public static bool IsScheduleUpdateAvailable(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			return (((int)scheduleStage > 20) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsChatArrangeStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			return scheduleStage == (cfg.Cultivation.EScheduleStageType)90;
		}

		public static bool IsScheduleArrangeReady(int scheduleStage)
		{
			return scheduleStage > ExprUtility.Multiply((-875938825), (1760768908));
		}

		public static bool IsPhoneStoryStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
						goto __obf_state_51_default;
			__obf_state_51_default:
				eScheduleStageType = scheduleStage;
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(20))
				{
					goto __obf_state_51_1;
				}
				goto IL_0038;
			__obf_state_51_3:
				return (byte)(1) != 0;
			__obf_state_51_1:
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)90)
				{
					goto __obf_state_51_0;
				}
				goto IL_0038;
			__obf_state_51_0:
				{
					return (byte)(0) != 0;
				}
			IL_0038:
				goto __obf_state_51_3;


		}

		public static bool IsBubbleStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
						goto __obf_state_52_default;
			__obf_state_52_0:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_52_default:
				eScheduleStageType = scheduleStage;
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(20))
				{
					goto __obf_state_52_3;
				}
				goto IL_005d;
			__obf_state_52_3:
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)90)
				{
					goto __obf_state_52_2;
				}
				goto IL_005d;
			__obf_state_52_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_005d:
				goto __obf_state_52_0;


		}

		public static bool IsMatchStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			int num = 5;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					eScheduleStageType = scheduleStage;
					num = (((int)eScheduleStageType > 510) ? 0 : 4);
					break;
				case 1:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)530)
					{
						goto IL_002a;
					}
					goto IL_007d;
				case 0:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)520)
					{
						num = 1;
						break;
					}
					goto IL_002a;
				case 4:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)500)
					{
						num = 6;
						break;
					}
					goto IL_002a;
				case 6:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(510))
					{
						goto IL_002a;
					}
					goto IL_007d;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_002a:
					num = 3;
					break;
					IL_007d:
					num = 2;
					break;
				}
			}
		}

		public static bool ShouldStashTips(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((scheduleStage == (cfg.Cultivation.EScheduleStageType)(0x23965891 ^ 597055631)) ? 1 : 0);
			}
		}

		public static cfg.Cultivation.EActionStage GetActionStage(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			int num = 7;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((-171522565), (171522685)))
					{
						goto IL_007e;
					}
					goto IL_00ab;
				case 4:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)110)
					{
						num = 6;
						break;
					}
					goto IL_007e;
				case 0:
					num = (((int)eScheduleStageType > 100) ? 4 : 8);
					break;
				case 3:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)60)
					{
						num = 5;
						break;
					}
					goto IL_007e;
				case 8:
					if ((uint)(eScheduleStageType - 90) > (uint)(1))
					{
						num = 2;
						break;
					}
					goto IL_007e;
				case 1:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)80)
					{
						goto IL_007e;
					}
					goto IL_00ab;
				case 5:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(70))
					{
						num = 1;
						break;
					}
					goto IL_007e;
				default:
					eScheduleStageType = scheduleStage;
					num = (((int)eScheduleStageType <= 80) ? 3 : 0);
					break;
				case 2:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((-2060908889), (2060908989)))
					{
						goto IL_007e;
					}
					goto IL_00ab;
				case 9:
					{
						return (cfg.Cultivation.EActionStage)(1);
					}
					IL_007e:
					return (cfg.Cultivation.EActionStage)2;
					IL_00ab:
					num = 9;
					break;
				}
			}
		}

		public static cfg.Cultivation.EActionStage GetActionStage(cfg.Cultivation.EScheduleMomentType moment)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((uint)(moment - 3) <= (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return (cfg.Cultivation.EActionStage)2;
					}
					break;
				case 1:
					return (cfg.Cultivation.EActionStage)(1);
				}
				num = 1;
			}
		}

		public static cfg.Cultivation.EWeatherType GetWeatherType(int weatherID)
		{
			int num = 3;
			cfg.Cultivation.CWeather cWeather = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((weatherID > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
					break;
				case 2:
				{
					cfg.Cultivation.CWeather cWeather2 = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((weatherID));
					if (cWeather2 == null)
					{
						cWeather = cWeather2;
						num = 4;
					}
					else
					{
						cWeather = cWeather2;
						num = 1;
					}
					break;
				}
				case 4:
					return (cfg.Cultivation.EWeatherType)(1);
				case 0:
					return (cfg.Cultivation.EWeatherType)(1);
				case 1:
					return ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
				}
			}
		}

		public static cfg.Cultivation.EScheduleMomentType GetScheduleMoment(cfg.Cultivation.EScheduleStageType scheduleStage)
		{
			int num = 13;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((2093228793), (-2093228723)))
					{
						num = 26;
						break;
					}
					goto IL_01f0;
				case 20:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)990)
					{
						goto IL_02bb;
					}
					goto IL_0456;
				case 6:
					return (cfg.Cultivation.EScheduleMomentType)(1);
				case 26:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)80)
					{
						goto IL_01f0;
					}
					goto IL_02bb;
				case 21:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(10))
					{
						goto IL_02b0;
					}
					goto IL_02bb;
				case 27:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)520)
					{
						goto IL_02bb;
					}
					goto IL_0456;
				case 0:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((1441111153), (-1441110643)))
					{
						num = 27;
						break;
					}
					goto IL_0456;
				case 29:
					num = (((int)eScheduleStageType > 500) ? 18 : 12);
					break;
				case 17:
					num = (((int)eScheduleStageType > ExprUtility.Add((-201418147), (201418157))) ? 28 : 10);
					break;
				case 9:
					return (cfg.Cultivation.EScheduleMomentType)(4);
				case 3:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((-2060908889), (2060908989)))
					{
						goto IL_01f0;
					}
					goto IL_02bb;
				case 10:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(1))
					{
						num = 21;
						break;
					}
					goto IL_02b0;
				case 2:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(33))
					{
						goto IL_02bb;
					}
					goto IL_03e0;
				case 19:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)110)
					{
						num = 1;
						break;
					}
					goto IL_0383;
				case 15:
					if ((uint)(eScheduleStageType - 90) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_01f0;
				case 11:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Multiply((204414885), (71198922)))
					{
						goto IL_02bb;
					}
					goto IL_03e0;
				case 16:
					if ((uint)ExprUtility.Subtract(((int)eScheduleStageType), (ExprUtility.Xor((597055633), (597055631)))) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_03e0;
				case 24:
					num = (((int)eScheduleStageType <= 33) ? 17 : 5);
					break;
				case 5:
					num = (((int)eScheduleStageType <= ExprUtility.Multiply((204414885), (71198922))) ? 4 : 25);
					break;
				case 7:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)980)
					{
						num = 20;
						break;
					}
					goto IL_0456;
				case 25:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)60)
					{
						num = 23;
						break;
					}
					goto IL_01f0;
				case 12:
					num = (((int)eScheduleStageType > ExprUtility.Add((-2060908889), (2060908989))) ? 19 : 15);
					break;
				case 28:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(20))
					{
						num = 16;
						break;
					}
					goto IL_02b0;
				case 4:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((878968331), (-878968291)))
					{
						num = 11;
						break;
					}
					goto IL_03e0;
				default:
					eScheduleStageType = scheduleStage;
					num = (((int)eScheduleStageType > 80) ? 29 : 24);
					break;
				case 18:
					num = (((int)eScheduleStageType > 520) ? 22 : 0);
					break;
				case 14:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)500)
					{
						goto IL_02bb;
					}
					goto IL_0456;
				case 1:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(120))
					{
						num = 14;
						break;
					}
					goto IL_0383;
				case 22:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)530)
					{
						num = 7;
						break;
					}
					goto IL_0456;
				case 8:
					{
						return (cfg.Cultivation.EScheduleMomentType)(0);
					}
					IL_0383:
					num = 9;
					break;
					IL_03e0:
					return (cfg.Cultivation.EScheduleMomentType)2;
					IL_02bb:
					num = 8;
					break;
					IL_0456:
					return (cfg.Cultivation.EScheduleMomentType)2;
					IL_01f0:
					return (cfg.Cultivation.EScheduleMomentType)3;
					IL_02b0:
					num = 6;
					break;
				}
			}
		}

		public static bool IsScheduleChanged(cfg.Cultivation.EScheduleStageType prevStage, cfg.Cultivation.EScheduleStageType nextStage)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (CultivationUtil.IsMatchStage((cfg.Cultivation.EScheduleStageType)((int)nextStage)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((nextStage < prevStage) ? 2 : 1);
			}
		}

		public static bool IsDayNightSwitched(cfg.Cultivation.EScheduleStageType prevStage, cfg.Cultivation.EScheduleStageType nextStage)
		{
			int num = 1;
			cfg.Cultivation.EActionStage eActionStage2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					cfg.Cultivation.EActionStage eActionStage = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)prevStage));
					eActionStage2 = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)nextStage));
					num = ((eActionStage == (cfg.Cultivation.EActionStage)(1)) ? 3 : 2);
					break;
				}
				default:
					num = ((prevStage == (cfg.Cultivation.EScheduleStageType)60) ? 5 : 0);
					break;
				case 3:
					return eActionStage2 == (cfg.Cultivation.EActionStage)2;
				case 5:
					return (byte)(1) != 0;
				case 0:
					num = ((nextStage == (cfg.Cultivation.EScheduleStageType)60) ? 6 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool IsMemoryCardStatus(CultivationCharacterStatusData status)
		{
			return ((status == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => status.ID == ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MEMORYCARDSTATUSID, 
			};
		}

		public static bool IsValidScriptState(EnumCultivateScriptState scriptState)
		{
						goto __obf_state_53_default;
			__obf_state_53_1:
				return ((scriptState == (EnumCultivateScriptState)2) ? 1 : 0) == 0;
			__obf_state_53_default:
				if (scriptState != (EnumCultivateScriptState)3)
				{
					goto __obf_state_53_2;
				}
				goto IL_0034;
			__obf_state_53_2:
				if (scriptState != (EnumCultivateScriptState)(1))
				{
					goto __obf_state_53_1;
				}
				goto IL_0034;
			__obf_state_53_0:
				{
					return (byte)(0) != 0;
				}
			IL_0034:
				goto __obf_state_53_0;


		}

		public static bool IsCycleScriptType(cfg.Cultivation.EScriptType scriptType)
		{
			return scriptType == (cfg.Cultivation.EScriptType)(0);
		}

		public static bool IsMatchScheduleType(cfg.Cultivation.EScheduleType scheduleType)
		{
						goto __obf_state_54_default;
			__obf_state_54_default:
				if (scheduleType != (cfg.Cultivation.EScheduleType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_54_3;
				}
				goto IL_005d;
			__obf_state_54_3:
				if (scheduleType == (cfg.Cultivation.EScheduleType)3)
				{
					goto IL_005d;
				}
				goto __obf_state_54_0;
			__obf_state_54_2:
				return (byte)(1) != 0;
			__obf_state_54_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_005d:
				goto __obf_state_54_2;


		}

		public static bool IsKnockOutMatchScheduleType(cfg.Cultivation.EScheduleType scheduleType)
		{
			return scheduleType == (cfg.Cultivation.EScheduleType)(1);
		}

		public static bool IsFriendlyMatchScheduleType(cfg.Cultivation.EScheduleType scheduleType)
		{
			return scheduleType == (cfg.Cultivation.EScheduleType)3;
		}

		public static bool IsLiveSpecialitySatisfied(Dictionary<int, int> scheduledSpecialities, Dictionary<int, int> requiredSpecialities)
		{
			switch ((requiredSpecialities != null) ? 0 : 1)
			{
			default:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			case 0:
			{
				Dictionary<int, int>.Enumerator enumerator = requiredSpecialities.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00cf:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0056;
								}
								num = 2;
								continue;
							}
							var (num4, num5) = enumerator.Current;
							if (!CultivationUtil.IsLiveSpecialitySatisfied((Dictionary<int, int>)(scheduledSpecialities), (num4), (num5)))
							{
								num = 0;
								continue;
							}
							goto IL_00cf;
							continue;
							end_IL_0056:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		public static bool IsLiveSpecialitySatisfied(Dictionary<int, int> scheduledSpecialities, int type, int requiredLevel)
		{
			int value = default;
						goto __obf_state_55_default;
			__obf_state_55_4:
				if (scheduledSpecialities.TryGetValue(type, out value))
				{
					goto __obf_state_55_1;
				}
				goto IL_005e;
			__obf_state_55_1:
				return ((value < requiredLevel) ? 1 : 0) == 0;
			__obf_state_55_default:
				if (requiredLevel > 0)
				{
					if (scheduledSpecialities != null)
					{
						goto __obf_state_55_4;
					}
					goto IL_005e;
				}
				goto __obf_state_55_0;
			__obf_state_55_0:
				return (byte)(1) != 0;
			__obf_state_55_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_005e:
				goto __obf_state_55_2;


		}

		public static List<cfg.Cultivation.AttributeGrade> GetUpgradeAttributeGrades(cfg.Cultivation.EAttributeType type, int originValue, int targetValue)
		{
			int num = 6;
			List<cfg.Cultivation.AttributeGrade> list2 = default;
			cfg.Cultivation.CCultivationAttributeGrade cCultivationAttributeGrade = default;
			Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> func = default;
			List<cfg.Cultivation.AttributeGrade> list = default;
			int num2 = default;
			int num3 = default;
			cfg.Cultivation.AttributeGrade current = default;
			while (true)
			{
				List<cfg.Cultivation.AttributeGrade> list3;
				Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> func2;
				switch (num)
				{
				case 5:
					num = ((originValue < targetValue) ? 1 : 2);
					break;
				case 4:
					list2 = new List<cfg.Cultivation.AttributeGrade>();
					list3 = ((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)).GradeList;
					func2 = <>c.<>9__24_0;
					if (func2 == null)
					{
						func = func2;
						list = list3;
						num = 3;
						break;
					}
					goto IL_00f6;
				case 3:
					list3 = list;
					func2 = (<>c.<>9__24_0 = (cfg.Cultivation.AttributeGrade x) => ((cfg.Cultivation.AttributeGrade)(x)).GradeType);
					goto IL_00f6;
				default:
					cCultivationAttributeGrade = ((cfg.Cultivation.TbCultivationAttributeGrade)(((Tables)(CfgManager.tables)).TbCultivationAttributeGrade)).GetOrDefault((cfg.Cultivation.EAttributeType)((int)type));
					if (cCultivationAttributeGrade == null)
					{
						return new List<cfg.Cultivation.AttributeGrade>();
					}
					num = 5;
					break;
				case 2:
					num2 = targetValue;
					num3 = originValue;
					goto IL_0044;
				case 1:
					num2 = originValue;
					num3 = targetValue;
					goto IL_0044;
				case 0:
					{
						using (IEnumerator<cfg.Cultivation.AttributeGrade> enumerator = ((IEnumerable<cfg.Cultivation.AttributeGrade>)(list)).OrderByDescending((Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_014a:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 2:
										list2.Add(current);
										goto end_IL_0124;
									case 1:
										num = ((num2 < ((cfg.Cultivation.AttributeGrade)(current)).Limit) ? 3 : 2);
										continue;
									default:
										current = enumerator.Current;
										if (num3 >= ((cfg.Cultivation.AttributeGrade)(current)).Limit)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										list2.Add(current);
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0124;
									}
									goto IL_014a;
									continue;
									end_IL_0124:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							if (originValue < targetValue)
							{
								list2.Reverse();
							}
							return list2;
						}
					}
					IL_0044:
					num = 4;
					break;
					IL_00f6:
					func = func2;
					list = list3;
					num = 0;
					break;
				}
			}
		}

		public static bool TryGetAttributeGrade(cfg.Cultivation.EAttributeType type, int attribute, out cfg.Cultivation.AttributeGrade target)
		{
			int num = 3;
			cfg.Cultivation.CCultivationAttributeGrade cCultivationAttributeGrade = default;
			Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> func = default;
			List<cfg.Cultivation.AttributeGrade> list = default;
			cfg.Cultivation.AttributeGrade current = default;
			while (true)
			{
				List<cfg.Cultivation.AttributeGrade> list2;
				Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> func2;
				switch (num)
				{
				default:
					target = null;
					cCultivationAttributeGrade = ((cfg.Cultivation.TbCultivationAttributeGrade)(((Tables)(CfgManager.tables)).TbCultivationAttributeGrade)).GetOrDefault((cfg.Cultivation.EAttributeType)((int)type));
					num = ((cCultivationAttributeGrade == null) ? 2 : 4);
					break;
				case 4:
					list2 = ((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)).GradeList;
					func2 = <>c.<>9__25_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_00b5;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__25_0 = (cfg.Cultivation.AttributeGrade x) => ((cfg.Cultivation.AttributeGrade)(x)).GradeType);
					goto IL_00b5;
				case 2:
					return (byte)(0) != 0;
				case 0:
					{
						using (IEnumerator<cfg.Cultivation.AttributeGrade> enumerator = ((IEnumerable<cfg.Cultivation.AttributeGrade>)(list)).OrderByDescending((Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_0134:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00e2;
									case 1:
										target = current;
										return (byte)(1) != 0;
									}
									current = enumerator.Current;
									if (attribute >= ((cfg.Cultivation.AttributeGrade)(current)).Limit)
									{
										num = 1;
										continue;
									}
									goto IL_0134;
									continue;
									end_IL_00e2:
									break;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_00b5:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public static bool TryGetNextAttributeGrade(cfg.Cultivation.EAttributeType type, cfg.Cultivation.EAttributeGradeType gradeType, out cfg.Cultivation.AttributeGrade target)
		{
			int num = 2;
			cfg.Cultivation.CCultivationAttributeGrade cCultivationAttributeGrade = default;
			List<cfg.Cultivation.AttributeGrade> list = default;
			Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> func = default;
			cfg.Cultivation.AttributeGrade current = default;
			while (true)
			{
				List<cfg.Cultivation.AttributeGrade> list2;
				Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType> func2;
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					target = null;
					cCultivationAttributeGrade = ((cfg.Cultivation.TbCultivationAttributeGrade)(((Tables)(CfgManager.tables)).TbCultivationAttributeGrade)).GetOrDefault((cfg.Cultivation.EAttributeType)((int)type));
					num = ((cCultivationAttributeGrade != null) ? 3 : 0);
					break;
				case 4:
					list2 = list;
					func2 = (<>c.<>9__26_0 = (cfg.Cultivation.AttributeGrade x) => ((cfg.Cultivation.AttributeGrade)(x)).GradeType);
					goto IL_00c1;
				case 3:
					list2 = ((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)).GradeList;
					func2 = <>c.<>9__26_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 4;
						break;
					}
					goto IL_00c1;
				case 1:
					{
						using (IEnumerator<cfg.Cultivation.AttributeGrade> enumerator = ((IEnumerable<cfg.Cultivation.AttributeGrade>)(list)).OrderBy((Func<cfg.Cultivation.AttributeGrade, cfg.Cultivation.EAttributeGradeType>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_0140:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										target = current;
										return (byte)(1) != 0;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00ee;
										}
										num = 2;
										continue;
									}
									current = enumerator.Current;
									if (((cfg.Cultivation.AttributeGrade)(current)).GradeType > gradeType)
									{
										num = 1;
										continue;
									}
									goto IL_0140;
									continue;
									end_IL_00ee:
									break;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_00c1:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public static bool TryGetAttributeGrowthLevelType(cfg.Cultivation.EAttributeType type, cfg.Cultivation.EAttributeGradeType gradeType, int growthValue, out cfg.Cultivation.EAttributeGrowthLevelType target)
		{
			int num = 4;
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					target = (cfg.Cultivation.EAttributeGrowthLevelType)ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)(1) != 0;
				case 5:
					attributeGrade = CultivationUtil.GetAttributeGradeCfg((cfg.Cultivation.EAttributeType)((int)type), (cfg.Cultivation.EAttributeGradeType)((int)gradeType));
					num = ((attributeGrade != null) ? 0 : 8);
					break;
				default:
					target = (cfg.Cultivation.EAttributeGrowthLevelType)ExprUtility.Multiply((-1691519837), (0));
					num = ((growthValue > 0) ? 5 : 1);
					break;
				case 10:
					target = (cfg.Cultivation.EAttributeGrowthLevelType)2;
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((growthValue < ((cfg.Cultivation.AttributeGrade)(attributeGrade)).GrowthMidLimit) ? 3 : 2);
					break;
				case 3:
					num = ((growthValue >= ((cfg.Cultivation.AttributeGrade)(attributeGrade)).GrowthSmallLimit) ? 9 : 6);
					break;
				case 0:
					num = ((growthValue < ((cfg.Cultivation.AttributeGrade)(attributeGrade)).GrowthLargeLimit) ? 7 : 10);
					break;
				case 9:
					target = (cfg.Cultivation.EAttributeGrowthLevelType)ExprUtility.Multiply((-1691519837), (0));
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool TryGetPressureGradeType(float pressurePercent, out cfg.Cultivation.EPressureGradeType target)
		{
			int num = 0;
			Func<cfg.Cultivation.CCultivationPressureGrade, cfg.Cultivation.EPressureGradeType> func = default;
			List<cfg.Cultivation.CCultivationPressureGrade> list = default;
			cfg.Cultivation.CCultivationPressureGrade current = default;
			while (true)
			{
				List<cfg.Cultivation.CCultivationPressureGrade> list2;
				Func<cfg.Cultivation.CCultivationPressureGrade, cfg.Cultivation.EPressureGradeType> func2;
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					target = (cfg.Cultivation.EPressureGradeType)(0);
					num = ((!(pressurePercent < 1913848805)) ? 1 : 3);
					break;
				case 1:
					list2 = ((cfg.Cultivation.TbCultivationPressureGrade)(((Tables)(CfgManager.tables)).TbCultivationPressureGrade)).DataList;
					func2 = <>c.<>9__28_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_00bd;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__28_0 = (cfg.Cultivation.CCultivationPressureGrade x) => ((cfg.Cultivation.CCultivationPressureGrade)(x)).ID);
					goto IL_00bd;
				case 4:
					{
						using (IEnumerator<cfg.Cultivation.CCultivationPressureGrade> enumerator = ((IEnumerable<cfg.Cultivation.CCultivationPressureGrade>)(list)).OrderByDescending((Func<cfg.Cultivation.CCultivationPressureGrade, cfg.Cultivation.EPressureGradeType>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_00fc:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										target = ((cfg.Cultivation.CCultivationPressureGrade)(current)).ID;
										return (byte)(1) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00e8;
									}
									current = enumerator.Current;
									if (!(pressurePercent < (float)((cfg.Cultivation.CCultivationPressureGrade)(current)).Limit / -1148162845))
									{
										num = 0;
										continue;
									}
									goto IL_00fc;
									continue;
									end_IL_00e8:
									break;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_00bd:
					func = func2;
					list = list2;
					num = 4;
					break;
				}
			}
		}

		public static bool IsTeamReward(cfg.Cultivation.ERewardType rewardType)
		{
			return ((rewardType == cfg.Cultivation.ERewardType.Fans) ? 1 : 0) switch
			{
				1 => (byte)(1) != 0, 
				_ => rewardType == (cfg.Cultivation.ERewardType)(1), 
			};
		}

		public static bool IsAttributeReward(cfg.Cultivation.ERewardType rewardType)
		{
						goto __obf_state_56_default;
			__obf_state_56_3:
				if (rewardType != (cfg.Cultivation.ERewardType)3)
				{
					goto __obf_state_56_2;
				}
				goto IL_0038;
			__obf_state_56_default:
				if (rewardType != (cfg.Cultivation.ERewardType)2)
				{
					goto __obf_state_56_3;
				}
				goto IL_0038;
			__obf_state_56_2:
				return rewardType == (cfg.Cultivation.ERewardType)ExprUtility.Add((2018297415), (-2018297411));
			__obf_state_56_0:
				{
					return (byte)(1) != 0;
				}
			IL_0038:
				goto __obf_state_56_0;


		}

		public static bool IsSpecialReward(cfg.Cultivation.ERewardType rewardType)
		{
			return rewardType == (cfg.Cultivation.ERewardType)5;
		}

		public static bool IsExperienceCardReward(cfg.Cultivation.ERewardType rewardType)
		{
			return rewardType == (cfg.Cultivation.ERewardType)6;
		}

		public static bool IsMemoryCardInitEffect(StateEffectType effectType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (((uint)ExprUtility.Subtract(((int)effectType), (1)) <= (uint)(4)) ? 2 : 1);
			}
		}

		public static bool TryConvertRewardTypeToAttributeType(cfg.Cultivation.ERewardType rewardType, out cfg.Cultivation.EAttributeType attributeType)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					attributeType = (cfg.Cultivation.EAttributeType)(0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					attributeType = (cfg.Cultivation.EAttributeType)2;
					return (byte)(1) != 0;
				case 0:
					attributeType = (cfg.Cultivation.EAttributeType)(1);
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				}
				attributeType = (cfg.Cultivation.EAttributeType)(0);
				num = (rewardType - 2) switch
				{
					cfg.Cultivation.ERewardType.Fans => 2, 
					cfg.Cultivation.ERewardType.Points => 0, 
					cfg.Cultivation.ERewardType.Willpower => 1, 
					_ => 4, 
				};
			}
		}

		public static bool TryConvertMemoryCardEffectTypeToRewardType(StateEffectType cardEffectType, out cfg.Cultivation.ERewardType rewardType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
					rewardType = (cfg.Cultivation.ERewardType)2;
					return (byte)(1) != 0;
				case 4:
					rewardType = (cfg.Cultivation.ERewardType)(1);
					return (byte)(1) != 0;
				case 3:
					rewardType = (cfg.Cultivation.ERewardType)(0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					rewardType = (cfg.Cultivation.ERewardType)3;
					return (byte)(1) != 0;
				case 0:
					rewardType = (cfg.Cultivation.ERewardType)(4);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				rewardType = (cfg.Cultivation.ERewardType)(0);
				num = (cardEffectType - 6) switch
				{
					StateEffectType.LogicInit => 0, 
					StateEffectType.WillpowerInit => 6, 
					StateEffectType.FansInit => 4, 
					StateEffectType.PointsInit => 5, 
					StateEffectType.None => 3, 
					_ => 1, 
				};
			}
		}

		public static int GetNextScheduleID(int scriptID, int scheduleID)
		{
			int num = 0;
			cfg.Cultivation.CCultivationSchedule current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((scheduleID)) == null)
					{
						return -1;
					}
					break;
				case 1:
				{
					bool flag = (byte)(0) != 0;
					List<cfg.Cultivation.CCultivationSchedule>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0104:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_008f;
									}
									num = 2;
									continue;
								default:
									current = enumerator.Current;
									if (((cfg.Cultivation.CCultivationSchedule)(current)).ScriptID == scriptID)
									{
										num = 1;
										continue;
									}
									break;
								case 4:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								case 0:
									return ((cfg.Cultivation.CCultivationSchedule)(current)).ID;
								case 1:
									if (((cfg.Cultivation.CCultivationSchedule)(current)).ID != scheduleID)
									{
										if (flag)
										{
											num = 0;
											continue;
										}
										break;
									}
									num = 4;
									continue;
								}
								goto IL_0104;
								continue;
								end_IL_008f:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return -1;
				}
				}
				num = 1;
			}
		}

		public static cfg.Cultivation.EScheduleType GetScheduleType(int scheduleID)
		{
			int num = 2;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.Cultivation.EScheduleType)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Type;
				}
				cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((scheduleID));
				num = ((cCultivationSchedule != null) ? 1 : 0);
			}
		}

		public static bool IsLastPlayableMatchSchedule(int scriptID, int difficulty, int scheduleID)
		{
			int num = 5;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Type)) ? 3 : 2);
					break;
				case 6:
					num = ((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ScriptID != scriptID) ? 4 : 0);
					break;
				case 4:
					Log.LogWarning((string)("[Cultivation] 判断最后一场比赛时日程不属于当前剧本 ScheduleID={0}, ScheduleScriptID={1}, ScriptID={2}"), (scheduleID), (((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ScriptID), (scriptID));
					return (byte)(0) != 0;
				case 2:
					Log.LogWarning((string)("[Cultivation] 判断最后一场比赛时传入的不是比赛日 ScheduleID={0}, Type={1}"), (scheduleID), (cfg.Cultivation.EScheduleType)((int)((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Type));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					Log.LogWarning((string)("[Cultivation] 判断最后一场比赛时日程配置不存在 ScheduleID={0}"), (scheduleID));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((scheduleID));
					num = ((cCultivationSchedule != null) ? 6 : 1);
					break;
				case 3:
					return scheduleID == CultivationUtil.GetLastPlayableMatchScheduleID((scriptID), (difficulty));
				}
			}
		}

		public static int GetLastPlayableMatchScheduleID(int scriptID, int difficulty)
		{
			switch (0)
			{
			default:
			{
				int num = CultivationUtil.GetDifficultyLockScheduleID((scriptID), (difficulty));
				int result = -1;
				List<cfg.Cultivation.CCultivationSchedule>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).DataList.GetEnumerator();
				int num2;
				try
				{
					cfg.Cultivation.CCultivationSchedule current = default;
					while (true)
					{
						IL_013b:
						num2 = 6;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (num > 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 3:
								if (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((cfg.Cultivation.CCultivationSchedule)(current)).Type)))
								{
									num2 = 5;
									continue;
								}
								goto IL_0147;
							case 6:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0060;
								}
								num2 = 1;
								continue;
							default:
								current = enumerator.Current;
								if (((cfg.Cultivation.CCultivationSchedule)(current)).ScriptID == scriptID)
								{
									num2 = 3;
									continue;
								}
								break;
							case 5:
								result = ((cfg.Cultivation.CCultivationSchedule)(current)).ID;
								goto IL_0147;
							case 4:
								return result;
							case 0:
								{
									if (((cfg.Cultivation.CCultivationSchedule)(current)).ID == num)
									{
										num2 = 4;
										continue;
									}
									break;
								}
								IL_0147:
								num2 = 2;
								continue;
							}
							goto IL_013b;
							continue;
							end_IL_0060:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num2 = 0;
				while (true)
				{
					switch (num2)
					{
					default:
						if (num > 0)
						{
							goto IL_01be;
						}
						break;
					case 1:
						Log.LogError((string)("[Cultivation] 难度锁定日程不属于该剧本 ScriptID={0}, Difficulty={1}, LockScheduleID={2}"), (scriptID), (difficulty), (num));
						break;
					}
					break;
					IL_01be:
					num2 = 1;
				}
				return result;
			}
			}
		}

		public static int GetPlayableScheduleCount(int scriptID, int difficulty, int fallbackCount)
		{
			int num = 0;
			int num3 = default;
			cfg.Cultivation.CCultivationSchedule current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = CultivationUtil.GetDifficultyLockScheduleID((scriptID), (difficulty));
					if (num3 <= 0)
					{
						return fallbackCount;
					}
					break;
				case 1:
				{
					int num2 = 0;
					List<cfg.Cultivation.CCultivationSchedule>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return fallbackCount;
								case 1:
									return num2;
								default:
									current = enumerator.Current;
									if (((cfg.Cultivation.CCultivationSchedule)(current)).ScriptID == scriptID)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									if (((cfg.Cultivation.CCultivationSchedule)(current)).ID == num3)
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private static int GetDifficultyLockScheduleID(int scriptID, int difficulty)
		{
			int num = 1;
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = default;
			List<cfg.Cultivation.ScriptDifficultyItem> list = default;
			object obj = default;
			cfg.Cultivation.ScriptDifficultyItem current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					obj2 = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList;
					goto IL_00b7;
				default:
				{
					cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty2 = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((scriptID));
					if (cCultivationScriptDifficulty2 == null)
					{
						cCultivationScriptDifficulty = cCultivationScriptDifficulty2;
						num = 0;
					}
					else
					{
						cCultivationScriptDifficulty = cCultivationScriptDifficulty2;
						num = 2;
					}
					break;
				}
				case 5:
					list = (List<cfg.Cultivation.ScriptDifficultyItem>)obj;
					num = ((list == null) ? 4 : 3);
					break;
				case 0:
					obj2 = null;
					goto IL_00b7;
				case 3:
					{
						List<cfg.Cultivation.ScriptDifficultyItem>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0125:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d5;
										}
										num = 2;
										continue;
									case 3:
										if (((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty == difficulty)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										return ((cfg.Cultivation.ScriptDifficultyItem)(current)).LockScheduleID;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_0125;
									continue;
									end_IL_00d5:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => 0, 
						};
					}
					IL_00b7:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		public static bool SkipNightHealingStory(int scheduleID)
		{
			int num = 1;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).NightHealingFinishType == (cfg.Cultivation.ENightHealingFinishType)2;
				}
				cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((scheduleID));
				num = ((cCultivationSchedule == null) ? 0 : 2);
			}
		}

		public static bool SkipNightHealingSettlement(int scheduleID)
		{
			int num = 4;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).NightHealingFinishType == (cfg.Cultivation.ENightHealingFinishType)2;
				case 3:
					num = ((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).NightHealingFinishType == (cfg.Cultivation.ENightHealingFinishType)(1)) ? 0 : 1);
					break;
				default:
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((scheduleID));
					num = ((cCultivationSchedule == null) ? 2 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static cfg.Cultivation.BubbleStory GetBubbleStoryCfg(int poolID, int rowID)
		{
			int num = 0;
			cfg.Cultivation.CCultivationBubbleStory cCultivationBubbleStory = default;
			cfg.Cultivation.BubbleStory current = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationBubbleStory = ((cfg.Cultivation.TbCultivationBubbleStory)(((Tables)(CfgManager.tables)).TbCultivationBubbleStory)).GetOrDefault((poolID));
					if (cCultivationBubbleStory == null)
					{
						return null;
					}
					break;
				case 1:
				{
					List<cfg.Cultivation.BubbleStory>.Enumerator enumerator = ((cfg.Cultivation.CCultivationBubbleStory)(cCultivationBubbleStory)).BubbleStoryList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00bb:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_006b;
								case 1:
									return current;
								}
								current = enumerator.Current;
								if (((cfg.Cultivation.BubbleStory)(current)).RowID == rowID)
								{
									num = 1;
									continue;
								}
								goto IL_00bb;
								continue;
								end_IL_006b:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return null;
				}
				}
				num = 1;
			}
		}

		public static cfg.Cultivation.AttributeGrade GetAttributeGradeCfg(cfg.Cultivation.EAttributeType type, cfg.Cultivation.EAttributeGradeType gradeType)
		{
			int num = 0;
			cfg.Cultivation.CCultivationAttributeGrade cCultivationAttributeGrade = default;
			cfg.Cultivation.AttributeGrade current = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationAttributeGrade = ((cfg.Cultivation.TbCultivationAttributeGrade)(((Tables)(CfgManager.tables)).TbCultivationAttributeGrade)).GetOrDefault((cfg.Cultivation.EAttributeType)((int)type));
					if (cCultivationAttributeGrade == null)
					{
						return null;
					}
					break;
				case 1:
				{
					List<cfg.Cultivation.AttributeGrade>.Enumerator enumerator = ((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)).GradeList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0089:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									return current;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_006b;
								}
								current = enumerator.Current;
								if (((cfg.Cultivation.AttributeGrade)(current)).GradeType == gradeType)
								{
									num = 1;
									continue;
								}
								goto IL_0089;
								continue;
								end_IL_006b:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return null;
				}
				}
				num = 1;
			}
		}

		public unsafe static int GetLevelByFavorValue(int favorValue)
		{
			int num = 3;
			List<cfg.ip_character.CCharacterFavorLevel> list5 = default;
			List<cfg.ip_character.CCharacterFavorLevel> list = default;
			Comparison<cfg.ip_character.CCharacterFavorLevel> comparison = default;
			List<cfg.ip_character.CCharacterFavorLevel> list2 = default;
			cfg.ip_character.CCharacterFavorLevel current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 1;
				default:
					list5 = ((cfg.ip_character.TbCharacterFavorLevel)(((Tables)(CfgManager.tables)).TbCharacterFavorLevel)).DataList;
					if (list5 != null)
					{
						num = 1;
						break;
					}
					goto IL_002c;
				case 1:
					if (list5.Count != 0)
					{
						num = 2;
						break;
					}
					goto IL_002c;
				case 2:
					{
						PooledObject<List<cfg.ip_character.CCharacterFavorLevel>> pooledObject = ListPool<cfg.ip_character.CCharacterFavorLevel>.Get(out *(List<cfg.ip_character.CCharacterFavorLevel>*)((UIntPtr)(&list)));
						try
						{
							num = 1;
							while (true)
							{
								List<cfg.ip_character.CCharacterFavorLevel> list4;
								Comparison<cfg.ip_character.CCharacterFavorLevel> comparison2;
								switch (num)
								{
								default:
									list.AddRange(list5);
									list4 = list;
									comparison2 = <>c.<>9__46_0;
									if (comparison2 == null)
									{
										comparison = comparison2;
										list2 = list4;
										num = 0;
										break;
									}
									goto IL_00ec;
								case 0:
									list4 = list2;
									comparison2 = (<>c.<>9__46_0 = (cfg.ip_character.CCharacterFavorLevel a, cfg.ip_character.CCharacterFavorLevel b) => ((cfg.ip_character.CCharacterFavorLevel)(a)).LevelID.CompareTo(((cfg.ip_character.CCharacterFavorLevel)(b)).LevelID));
									goto IL_00ec;
								case 2:
									{
										list2.Sort(comparison);
										List<cfg.ip_character.CCharacterFavorLevel>.Enumerator enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0188:
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 0:
														return ((cfg.ip_character.CCharacterFavorLevel)(current)).LevelID - ExprUtility.Xor((-2097817526), (-2097817525));
													case 2:
														if (enumerator.MoveNext())
														{
															num = 1;
															continue;
														}
														goto end_IL_0112;
													}
													current = enumerator.Current;
													if (favorValue < ((cfg.ip_character.CCharacterFavorLevel)(current)).Experience)
													{
														num = 0;
														continue;
													}
													goto IL_0188;
													continue;
													end_IL_0112:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										switch (0)
										{
										default:
										{
											List<cfg.ip_character.CCharacterFavorLevel> list3 = list;
											return ((cfg.ip_character.CCharacterFavorLevel)(list3[list3.Count - (1)])).LevelID;
										}
										}
									}
									IL_00ec:
									comparison = comparison2;
									list2 = list4;
									num = 2;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_002c:
					num = 0;
					break;
				}
			}
		}

		public static (string Name, string Icon) GetTeamNameConfig(int teamNameID)
		{
			int num = 1;
			CTeamsNameConf cTeamsNameConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (Name: string.Empty, Icon: string.Empty);
				case 2:
					return (Name: ((CTeamsNameConf)(cTeamsNameConf)).Name, Icon: ((CTeamsNameConf)(cTeamsNameConf)).IconSmall);
				}
				cTeamsNameConf = ((TBTeamsNameConf)(((Tables)(CfgManager.tables)).TBTeamsNameConf)).GetOrDefault((cfg.TeamName.TeamID)(teamNameID));
				num = ((cTeamsNameConf != null) ? 2 : 0);
			}
		}

		public static int GetTeamNameID(List<IPCharacterData> characters, bool excludeNarrateOnly = false)
		{
			if (characters != null)
			{
				int num = 1;
				CTeamsNameConf current = default;
				int num3 = default;
				int num4 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						int num2 = -1;
						List<CTeamsNameConf>.Enumerator enumerator = ((TBTeamsNameConf)(((Tables)(CfgManager.tables)).TBTeamsNameConf)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 9;
								while (true)
								{
									bool flag;
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										flag = CultivationUtil.IsCompleteMatch((List<IPCharacterData>)(characters), (((CTeamsNameConf)(current)).TeamMember));
										goto IL_01d7;
									case 7:
										flag = CultivationUtil.IsMatchAtLeast3((List<IPCharacterData>)(characters), (((CTeamsNameConf)(current)).TeamMember));
										goto IL_01d7;
									case 0:
										if (((CTeamsNameConf)(current)).NarrateOnly)
										{
											break;
										}
										goto IL_01cb;
									case 1:
										if (((CTeamsNameConf)(current)).IsStoryScriptOnly != 0)
										{
											break;
										}
										if (excludeNarrateOnly)
										{
											num = 0;
											continue;
										}
										goto IL_01cb;
									case 3:
										if (num3 != 0)
										{
											num = 5;
											continue;
										}
										break;
									case 8:
										if (num4 >= num2)
										{
											break;
										}
										goto IL_0162;
									case 5:
										num4 = (int)((CTeamsNameConf)(current)).Id;
										if (num2 >= 0)
										{
											num = 8;
											continue;
										}
										goto IL_0162;
									case 9:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return num2;
									case 6:
										{
											num = ((!((CTeamsNameConf)(current)).NarrateOnly) ? 7 : 4);
											continue;
										}
										IL_01d7:
										num3 = (flag ? 1 : 0);
										num = 3;
										continue;
										IL_01cb:
										num = 6;
										continue;
										IL_0162:
										num2 = num4;
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
					if (characters.Count != 0)
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return -1;
		}

		public static bool HitsSmallerNonNarrateTeam(List<IPCharacterData> characters, int selfID)
		{
			int num;
			if (characters != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			CTeamsNameConf current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
				{
					List<CTeamsNameConf>.Enumerator enumerator = ((TBTeamsNameConf)(((Tables)(CfgManager.tables)).TBTeamsNameConf)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00eb:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 3:
									return (byte)(1) != 0;
								case 0:
									if (!((CTeamsNameConf)(current)).NarrateOnly)
									{
										num = 1;
										continue;
									}
									break;
								case 4:
									if (CultivationUtil.IsMatchAtLeast3((List<IPCharacterData>)(characters), (((CTeamsNameConf)(current)).TeamMember)))
									{
										num = 3;
										continue;
									}
									break;
								case 5:
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									goto end_IL_007b;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (((CTeamsNameConf)(current)).IsStoryScriptOnly == 0)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if ((int)((CTeamsNameConf)(current)).Id < selfID)
									{
										num = 4;
										continue;
									}
									break;
								}
								goto IL_00eb;
								continue;
								end_IL_007b:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
				if (characters.Count != 0)
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_003b;
		}

		private unsafe static bool IsCompleteMatch(List<IPCharacterData> characters, cfg.ip_character.IPCharacterEnum[] teamMember)
		{
			int num = 2;
			HashSet<int> hashSet = default;
			int num3 = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			cfg.ip_character.IPCharacterEnum[] array = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((characters.Count != teamMember.Length) ? 0 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
				{
					PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
					try
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 10:
								if (characters[num3].IP != iPCharacterEnum)
								{
									goto IL_010d;
								}
								goto IL_01ac;
							case 3:
								iPCharacterEnum = array[num2];
								flag = (byte)(0) != 0;
								num3 = 0;
								goto IL_00c4;
							case 6:
								if (iPCharacterEnum != (cfg.ip_character.IPCharacterEnum)-1)
								{
									num = 10;
									break;
								}
								goto IL_01ac;
							case 7:
								num3 += 1;
								goto IL_00c4;
							case 0:
								((HashSet<int>)(hashSet)).Add((num3));
								flag = (byte)(1) != 0;
								goto IL_01c4;
							case 11:
								if (!((HashSet<int>)(hashSet)).Contains((num3)))
								{
									num = 6;
									break;
								}
								goto IL_010d;
							case 9:
								if (num3 >= characters.Count)
								{
									goto IL_01c4;
								}
								num = 11;
								break;
							case 4:
								return (byte)(0) != 0;
							case 8:
								num = ((num2 < array.Length) ? 3 : 2);
								break;
							default:
								array = teamMember;
								num2 = 0;
								goto IL_00a9;
							case 1:
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_00a9;
							case 2:
								{
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								IL_00a9:
								num = 8;
								break;
								IL_010d:
								num = 7;
								break;
								IL_00c4:
								num = 9;
								break;
								IL_01c4:
								num = ((!flag) ? 4 : 1);
								break;
								IL_01ac:
								num = 0;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private static bool IsMatchAtLeast3(List<IPCharacterData> characters, cfg.ip_character.IPCharacterEnum[] teamMember)
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				List<IPCharacterData>.Enumerator enumerator = characters.GetEnumerator();
				try
				{
					IPCharacterData current = default;
					cfg.ip_character.IPCharacterEnum[] array = default;
					int num3 = default;
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					while (true)
					{
						IL_00d9:
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0045;
								}
								num2 = 4;
								continue;
							case 7:
								break;
							default:
								current = enumerator.Current;
								array = teamMember;
								num3 = 0;
								goto IL_0153;
							case 5:
								if (current.IP != iPCharacterEnum)
								{
									num2 = 0;
									continue;
								}
								goto IL_0084;
							case 0:
								num3 += 1;
								goto IL_0153;
							case 6:
								if (num3 >= array.Length)
								{
									goto IL_00e5;
								}
								num2 = 8;
								continue;
							case 3:
								num += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_00e5;
							case 8:
								iPCharacterEnum = array[num3];
								if (iPCharacterEnum != (cfg.ip_character.IPCharacterEnum)-1)
								{
									num2 = 5;
									continue;
								}
								goto IL_0084;
							case 1:
								{
									return (byte)(1) != 0;
								}
								IL_00e5:
								num2 = 7;
								continue;
								IL_0153:
								num2 = 6;
								continue;
								IL_0084:
								num2 = 3;
								continue;
							}
							if (num >= 3)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d9;
							continue;
							end_IL_0045:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => ((num < 3) ? 1 : 0) == 0, 
				};
			}
			}
		}

		public static LoadingConfig GetCultivationLoadingConfig(CultivationStageSwitchContext context)
		{
			switch (0)
			{
			default:
			{
				List<(int, CCultivateLoading)> list = new List<(int, CCultivateLoading)>();
				List<CCultivateLoading>.Enumerator enumerator = ((TBCultivateLoading)(((Tables)(CfgManager.tables)).TBCultivateLoading)).DataList.GetEnumerator();
				int num;
				try
				{
					CCultivateLoading current = default;
					while (true)
					{
						IL_00ac:
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (CultivationUtil.IsCultivationLoadingConfigMatch((CCultivateLoading)(current), (context)))
								{
									num = 1;
									continue;
								}
								break;
							case 1:
							{
								int item = CultivationUtil.GetCultivationLoadingConfigPriority((CCultivateLoading)(current));
								list.Add((item, current));
								break;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0050;
							}
							goto IL_00ac;
							continue;
							end_IL_0050:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 2;
				Comparison<(int, CCultivateLoading)> comparison = default;
				List<(int, CCultivateLoading)> list2 = default;
				while (true)
				{
					List<(int, CCultivateLoading)> list3;
					Comparison<(int priority, CCultivateLoading cfg)> comparison2;
					switch (num)
					{
					case 3:
						if (list.Count > (1))
						{
							num = 5;
							break;
						}
						goto IL_017f;
					default:
						if (list.Count == 0)
						{
							return LoadingConfig.Default;
						}
						num = 3;
						break;
					case 5:
						list3 = list;
						comparison2 = <>c.<>9__52_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list2 = list3;
							num = 1;
							break;
						}
						goto IL_01ab;
					case 1:
						list3 = list2;
						comparison2 = (<>c.<>9__52_0 = ((int priority, CCultivateLoading cfg) lhs, (int priority, CCultivateLoading cfg) rhs) => rhs.priority.CompareTo(lhs.priority));
						goto IL_01ab;
					case 0:
						list2.Sort(Comparer<(int, CCultivateLoading)>.Create(comparison));
						goto IL_017f;
					case 4:
						{
							CCultivateLoading item2 = list[0].Item2;
							Log.LogInfo((string)("[Loading] 成功获取养成系统 Loading 配置，配置 ID：{0}, 界面名称：{1}，是否覆盖场景级别：{2}，是否覆盖系统级别：{3}"), (((CCultivateLoading)(item2)).LoadingID), (string)(((CCultivateLoading)(item2)).UIPath), ((((uint)((CCultivateLoading)(item2)).OverrideSceneLoading > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0, ((((uint)((CCultivateLoading)(item2)).OverrideSystemLoading > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
							return new LoadingConfig
							{
								UIPath = ((CCultivateLoading)(item2)).UIPath,
								OverrideSceneLevel = ((uint)((CCultivateLoading)(item2)).OverrideSceneLoading > (uint)ExprUtility.Multiply((-1691519837), (0))),
								OverrideSystemLevel = ((uint)((CCultivateLoading)(item2)).OverrideSystemLoading > (uint)ExprUtility.Multiply((-1691519837), (0)))
							};
						}
						IL_017f:
						num = 4;
						break;
						IL_01ab:
						comparison = comparison2;
						list2 = list3;
						num = 0;
						break;
					}
				}
			}
			}
		}

		private static bool IsCultivationLoadingConfigMatch(CCultivateLoading cfg, CultivationStageSwitchContext context)
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((CCultivateLoading)(cfg)).ScriptID != 0)
					{
						num = 15;
						break;
					}
					goto IL_0103;
				case 1:
					if (((CCultivateLoading)(cfg)).PrevStage != context.PrevStageType)
					{
						num = 3;
						break;
					}
					goto IL_01a3;
				case 13:
					return (byte)(0) != 0;
				case 4:
					if (((CCultivateLoading)(cfg)).PrevStage != (global::cfg.Cultivation.EScheduleStageType)-1)
					{
						num = 1;
						break;
					}
					goto IL_01a3;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 6:
					if (((CCultivateLoading)(cfg)).NextStage != context.NextStageType)
					{
						num = 5;
						break;
					}
					goto IL_0123;
				case 15:
					if (((CCultivateLoading)(cfg)).ScriptID != context.ScriptID)
					{
						num = 13;
						break;
					}
					goto IL_0103;
				case 12:
					num = ((((CCultivateLoading)(cfg)).ScheduleID == 0) ? 11 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					if (((CCultivateLoading)(cfg)).NextStage != (global::cfg.Cultivation.EScheduleStageType)-1)
					{
						num = 6;
						break;
					}
					goto IL_0123;
				case 7:
					if (((CCultivateLoading)(cfg)).ScheduleID != context.PrevScheduleID)
					{
						num = 0;
						break;
					}
					goto IL_0103;
				case 9:
					if (((CCultivateLoading)(cfg)).AvailableEnterType != context.EnterType)
					{
						num = 14;
						break;
					}
					goto IL_00ca;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (((CCultivateLoading)(cfg)).AvailableEnterType != (global::cfg.Cultivation.EScheduleStageEnterType)-1)
					{
						num = 9;
						break;
					}
					goto IL_00ca;
				case 10:
					{
						return (byte)(1) != 0;
					}
					IL_00ca:
					num = 10;
					break;
					IL_0103:
					num = 2;
					break;
					IL_01a3:
					num = 12;
					break;
					IL_0123:
					num = 4;
					break;
				}
			}
		}

		private static int GetCultivationLoadingConfigPriority(CCultivateLoading cfg)
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((CCultivateLoading)(cfg)).PrevStage != (global::cfg.Cultivation.EScheduleStageType)-1)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					if (((CCultivateLoading)(cfg)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a2;
				case 0:
					num2 += 1;
					break;
				case 1:
					if (((CCultivateLoading)(cfg)).NextStage != (global::cfg.Cultivation.EScheduleStageType)-1)
					{
						num = 4;
						continue;
					}
					goto IL_005c;
				case 3:
					num2 = ExprUtility.Add((num2), (20));
					goto IL_00d1;
				case 2:
					if (((CCultivateLoading)(cfg)).ScheduleID == 0)
					{
						num = 7;
						continue;
					}
					goto IL_00a2;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_005c;
				default:
					num2 = 0;
					if (((CCultivateLoading)(cfg)).ScheduleID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d1;
				case 5:
					{
						num2 += ExprUtility.Add((-201418147), (201418157));
						goto IL_00a2;
					}
					IL_00d1:
					num = 2;
					continue;
					IL_00a2:
					num = 1;
					continue;
					IL_005c:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}
	}
}
