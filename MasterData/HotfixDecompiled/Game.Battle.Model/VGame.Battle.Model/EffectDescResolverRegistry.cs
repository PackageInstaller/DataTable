namespace VGame.Battle.Model
{
	public static class EffectDescResolverRegistry
	{
		public delegate string ResolverFunc(EffectDescContext ctx, object arg);

		public static string Resolve(string name, EffectDescContext ctx, object arg)
		{
			int num = 11;
			uint num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((num2 != (uint)-2063491910) ? 39 : 40);
					break;
				case 30:
					if (!(name == "objName"))
					{
						goto IL_0371;
					}
					goto IL_0551;
				case 35:
					num = ((num2 == (uint)ExprUtility.Multiply((-1064627459), (-17493441))) ? 24 : 32);
					break;
				case 17:
					return EffectDescResolverRegistry.ResolveSignedModifier((EffectDescContext)(ctx), (arg));
				case 3:
					if (num2 != (uint)-173940617)
					{
						goto IL_0371;
					}
					num = 20;
					break;
				case 1:
					return EffectDescResolverRegistry.ResolveSchedule((arg));
				case 26:
					if (!(name == "negPressure"))
					{
						goto IL_0371;
					}
					num = 18;
					break;
				case 16:
					num = ((num2 == (uint)(1465527077)) ? 33 : 35);
					break;
				case 10:
					if (name == "attributeType")
					{
						num = 7;
						break;
					}
					goto IL_0371;
				case 21:
					return EffectDescResolverRegistry.ResolveTrainingType((arg));
				case 39:
					num = ((num2 != (uint)-1787905658) ? 34 : 26);
					break;
				case 23:
					return EffectDescResolverRegistry.ResolveTeamRewardType((arg));
				case 7:
					return EffectDescResolverRegistry.ResolveAttributeType((arg));
				case 34:
					if (num2 != (uint)(-1440297012))
					{
						goto IL_0371;
					}
					num = 14;
					break;
				case 13:
					if (num2 != (uint)(-975116617))
					{
						goto IL_0371;
					}
					num = 10;
					break;
				case 19:
					if (!(name == "signedModifier"))
					{
						goto IL_0371;
					}
					num = 17;
					break;
				case 27:
					num = ((num2 != (uint)102280161) ? 9 : 30);
					break;
				case 40:
					if (!(name == "rewardType"))
					{
						goto IL_0371;
					}
					num = 2;
					break;
				case 41:
					return EffectDescResolverRegistry.FormatAbs((EffectDescResolverRegistry.ConvertToInt((arg))));
				case 42:
					num = ((num2 <= (uint)(-1440297012)) ? 15 : 37);
					break;
				case 5:
					if (name == "percentModifier")
					{
						num = 31;
						break;
					}
					goto IL_0371;
				case 24:
					if (name == "teamRewardType")
					{
						num = 23;
						break;
					}
					goto IL_0371;
				default:
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(name));
					num = ((num2 <= (uint)(1922502448)) ? 12 : 42);
					break;
				case 4:
					return EffectDescResolverRegistry.ResolveBoardName((arg));
				case 8:
					num = ((num2 == (uint)-355130697) ? 5 : 3);
					break;
				case 37:
					num = ((num2 > (uint)(-975116617)) ? 8 : 28);
					break;
				case 0:
					if (name == "boardName")
					{
						num = 4;
						break;
					}
					goto IL_0371;
				case 20:
					if (!(name == "liveType"))
					{
						goto IL_0371;
					}
					num = 25;
					break;
				case 2:
					return EffectDescResolverRegistry.ResolveRewardType((arg));
				case 38:
					return EffectDescResolverRegistry.ResolveItemName((arg));
				case 31:
					return EffectDescResolverRegistry.ResolvePercentModifier((EffectDescContext)(ctx), (arg));
				case 33:
					if (!(name == "itemName"))
					{
						goto IL_0371;
					}
					goto IL_0551;
				case 18:
					return EffectDescResolverRegistry.FormatNegPressure((EffectDescResolverRegistry.ConvertToInt((arg))));
				case 28:
					num = ((num2 != (uint)-1428740785) ? 13 : 22);
					break;
				case 9:
					if (num2 != (uint)ExprUtility.Add((133401524), (575960711)))
					{
						goto IL_0371;
					}
					num = 36;
					break;
				case 12:
					num = ((num2 <= (uint)(709362235)) ? 29 : 16);
					break;
				case 29:
					num = ((num2 == (uint)ExprUtility.Xor((-658659325), (-641897117))) ? 19 : 27);
					break;
				case 25:
					return EffectDescResolverRegistry.ResolveLiveType((arg));
				case 14:
					if (!(name == "schedule"))
					{
						goto IL_0371;
					}
					num = 1;
					break;
				case 36:
					if (name == "abs")
					{
						num = 41;
						break;
					}
					goto IL_0371;
				case 32:
					if (num2 != (uint)(1922502448))
					{
						goto IL_0371;
					}
					num = 0;
					break;
				case 22:
					if (!(name == "trainingType"))
					{
						goto IL_0371;
					}
					num = 21;
					break;
				case 6:
					{
						Log.Error((string)(ZString.Format((string)("[EffectDesc] 未注册的解析器: {0}"), (string)(name))));
						return null;
					}
					IL_0551:
					num = 38;
					break;
					IL_0371:
					num = 6;
					break;
				}
			}
		}

		public static string ResolveSignedModifierDiff(EffectDescContext ctx, int diff)
		{
			if (diff != 0)
			{
				int num = 0;
				cfg.Cultivation.EValueModifierType eValueModifierType = default;
				while (true)
				{
					switch (num)
					{
					default:
						eValueModifierType = EffectDescResolverRegistry.GetModifierType((EffectDescContext)(ctx));
						num = ((eValueModifierType != (cfg.Cultivation.EValueModifierType)(1)) ? 4 : 2);
						break;
					case 3:
						return EffectDescResolverRegistry.FormatSignedNumber((diff), (diff), (string)(string.Empty));
					case 4:
						num = (((uint)(eValueModifierType - 2) > (uint)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 3);
						break;
					case 2:
						return EffectDescResolverRegistry.FormatSignedNumber((diff), (diff / (100)), (string)("%"));
					case 1:
						return EffectDescResolverRegistry.FormatSignedNumber((diff), (diff), (string)(string.Empty));
					}
				}
			}
			return string.Empty;
		}

		public static string ResolvePercentModifierDiff(int diff)
		{
			if (diff != 0)
			{
				return 0 switch
				{
					_ => EffectDescResolverRegistry.FormatSignedNumber((diff), (diff / (100)), (string)("%")), 
				};
			}
			return string.Empty;
		}

		public static string ResolveNegPressureDiff(int diff)
		{
			return EffectDescResolverRegistry.FormatNegPressure((diff));
		}

		public static string FormatSignedInt(int diff)
		{
			if (diff == 0)
			{
				return string.Empty;
			}
			int num = 0;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 1:
					obj3 = obj4;
					text = "+";
					goto IL_0073;
				case 2:
					obj3 = obj4;
					text = "-";
					goto IL_0073;
				case 3:
					{
						return ZString.Format((string)(obj), (string)(obj2), (Math.Abs(diff)));
					}
					IL_0073:
					obj2 = text;
					obj = obj3;
					num = 3;
					continue;
				}
				if (diff <= ExprUtility.Multiply((-1691519837), (0)))
				{
					obj4 = "{0}{1}";
					num = 2;
				}
				else
				{
					obj4 = "{0}{1}";
					num = 1;
				}
			}
		}

		public static string ResolveLink(string linkValue, string content)
		{
			return ZString.Format((string)("<u><color=#4D80E6><b><link={0}>{1}</link></b></color></u>"), (string)(linkValue), (string)(content));
		}

		private static string ResolveSchedule(object arg)
		{
			int num = 0;
			cfg.CommonEffect.ModifyScheduleReward modifyScheduleReward = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return EffectDescResolverRegistry.ResolveScheduleText((cfg.Cultivation.ECharacterScheduleType)((int)((cfg.CommonEffect.ModifyScheduleReward)(modifyScheduleReward)).ScheduleType), (((cfg.CommonEffect.ModifyScheduleReward)(modifyScheduleReward)).ScheduleSubType));
				}
				modifyScheduleReward = arg as cfg.CommonEffect.ModifyScheduleReward;
				if (modifyScheduleReward != null)
				{
					num = 1;
					continue;
				}
				return string.Empty;
			}
		}

		private static string ResolveScheduleText(cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (scheduleSubType - -1) switch
					{
						3 => "才艺回直播", 
						4 => "特殊直播", 
						2 => "游戏回直播", 
						1 => "杂谈回直播", 
						_ => "直播", 
					};
				default:
					if (scheduleType != (cfg.Cultivation.ECharacterScheduleType)-1)
					{
						num = 0;
						break;
					}
					return "任意日程";
				case 3:
					if (scheduleType == (cfg.Cultivation.ECharacterScheduleType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					return string.Empty;
				case 0:
					num = ((scheduleType == (cfg.Cultivation.ECharacterScheduleType)2) ? 2 : 3);
					break;
				case 1:
					return ExprUtility.Subtract((scheduleSubType), (-1)) switch
					{
						3 => "策略训练", 
						1 => "体能训练", 
						0 => "训练", 
						2 => "表演训练", 
						_ => "训练", 
					};
				}
			}
		}

		private static string ResolveRewardType(object arg)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (arg is cfg.Cultivation.ERewardType)
					{
						break;
					}
					return string.Empty;
				case 1:
				{
					cfg.Cultivation.ERewardType eRewardType = (cfg.Cultivation.ERewardType)arg;
					switch (eRewardType - -1)
					{
					case cfg.Cultivation.ERewardType.Willpower:
						return "积分收益";
					case cfg.Cultivation.ERewardType.Perception:
						return "逻辑收益";
					default:
						return "默认收益";
					case cfg.Cultivation.ERewardType.Special:
					case cfg.Cultivation.ERewardType.PreviewExperienceCard:
						return "感知收益";
					case cfg.Cultivation.ERewardType.Logic:
						return "意志收益";
					case cfg.Cultivation.ERewardType.Points:
						return "粉丝收益";
					case cfg.Cultivation.ERewardType.Fans:
						return "收益";
					}
				}
				}
				num = 1;
			}
		}

		private static string ResolveTeamRewardType(object arg)
		{
			int num = 2;
			cfg.Cultivation.ERewardType eRewardType = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] teamRewardType 不支持的资源类型: {0}"), (cfg.Cultivation.ERewardType)((int)eRewardType))));
					return null;
				case 1:
					eRewardType = (cfg.Cultivation.ERewardType)arg;
					switch (eRewardType)
					{
					default:
						num = 0;
						break;
					case cfg.Cultivation.ERewardType.Willpower:
						return "意志";
					case cfg.Cultivation.ERewardType.Points:
						return "积分";
					case cfg.Cultivation.ERewardType.Fans:
						return "粉丝";
					case cfg.Cultivation.ERewardType.Logic:
						return "逻辑";
					case cfg.Cultivation.ERewardType.Perception:
						return "感知";
					}
					break;
				default:
					num = ((arg is cfg.Cultivation.ERewardType) ? 1 : 3);
					break;
				case 3:
					Log.Error((string)("[EffectDesc] teamRewardType 参数必须是 ERewardType 枚举"));
					return null;
				}
			}
		}

		private static string ResolveAttributeType(object arg)
		{
			int num = 0;
			cfg.Cultivation.EAttributeType eAttributeType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] attributeType 不支持的属性类型: {0}"), (cfg.Cultivation.EAttributeType)((int)eAttributeType))));
					return null;
				case 1:
					eAttributeType = (cfg.Cultivation.EAttributeType)arg;
					switch (eAttributeType)
					{
					case cfg.Cultivation.EAttributeType.Logic:
						return "逻辑";
					case cfg.Cultivation.EAttributeType.Willpower:
						return "意志";
					default:
						num = 2;
						break;
					case cfg.Cultivation.EAttributeType.Perception:
						return "感知";
					}
					break;
				default:
					num = ((arg is cfg.Cultivation.EAttributeType) ? 1 : 3);
					break;
				case 3:
					Log.Error((string)("[EffectDesc] attributeType 参数必须是 EAttributeType 枚举"));
					return null;
				}
			}
		}

		private static string ResolveSignedModifier(EffectDescContext ctx, object arg)
		{
			int num = 0;
			object obj7 = default;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo = default;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo2 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase2 = default;
			object obj8 = default;
			object obj9 = default;
			int num2 = default;
			object obj4 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase = default;
			cfg.Cultivation.EValueModifierType eValueModifierType = default;
			int num5 = default;
			int num3 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj6;
				string text2;
				cfg.Cultivation.EValueModifierType eValueModifierType2;
				object obj10;
				object obj5;
				int num4;
				object obj3;
				string text;
				switch (num)
				{
				case 14:
					obj6 = obj7;
					text2 = "+";
					goto IL_02e9;
				case 2:
					eValueModifierType2 = ((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).ModificationType;
					goto IL_02b1;
				case 16:
					cCultivationEffectInfo = cCultivationEffectInfo2;
					obj10 = arg as cfg.CommonEffect.CultivationEffectBase;
					if (obj10 == null)
					{
						cultivationEffectBase2 = (cfg.CommonEffect.CultivationEffectBase)obj10;
						num = 18;
						break;
					}
					goto IL_02a3;
				case 10:
					eValueModifierType2 = EffectDescResolverRegistry.GetModifierType((EffectDescContext)(ctx));
					goto IL_02b1;
				case 18:
					obj10 = ((EffectDescContext)(ctx)).InnerEffect;
					goto IL_02a3;
				case 1:
					return ZString.Format((string)(obj8), (string)(obj9), (Math.Abs(num2 / (100))));
				case 6:
					if (num2 >= 0)
					{
						obj4 = "{0}{1}";
						num = 19;
					}
					else
					{
						obj4 = "{0}{1}";
						num = 5;
					}
					break;
				case 3:
					obj6 = obj7;
					text2 = "-";
					goto IL_02e9;
				case 17:
					obj5 = ((EffectDescContext)(ctx)).WrappedInfo;
					goto IL_0287;
				case 8:
				{
					int num6 = (int)arg;
					num4 = num6;
					goto IL_02bf;
				}
				case 5:
					obj3 = obj4;
					text = "-";
					goto IL_0315;
				case 4:
					num4 = EffectDescResolverRegistry.GetIntMember((cultivationEffectBase), (string)("Value"));
					goto IL_02bf;
				case 11:
					cultivationEffectBase = cultivationEffectBase2;
					if (cCultivationEffectInfo == null && cultivationEffectBase == null)
					{
						return string.Empty;
					}
					num = ((cCultivationEffectInfo == null) ? 10 : 2);
					break;
				case 12:
					if (num2 >= 0)
					{
						obj7 = "{0}{1}%";
						num = 14;
					}
					else
					{
						obj7 = "{0}{1}%";
						num = 3;
					}
					break;
				default:
					obj5 = arg as cfg.CommonEffect.CCultivationEffectInfo;
					if (obj5 == null)
					{
						cCultivationEffectInfo2 = (cfg.CommonEffect.CCultivationEffectInfo)obj5;
						num = 17;
						break;
					}
					goto IL_0287;
				case 13:
					return ZString.Format((string)("变为{0}"), (num2));
				case 15:
					eValueModifierType = (cfg.Cultivation.EValueModifierType)num5;
					if (arg is int)
					{
						num = 8;
					}
					else
					{
						num = ((cCultivationEffectInfo == null) ? 4 : 20);
					}
					break;
				case 20:
					num4 = ((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).ModificationValue;
					goto IL_02bf;
				case 7:
					num2 = num3;
					num = ExprUtility.Subtract(((int)eValueModifierType), (1)) switch
					{
						0 => 12, 
						2 => 13, 
						_ => 6, 
					};
					break;
				case 19:
					obj3 = obj4;
					text = "+";
					goto IL_0315;
				case 9:
					{
						return ZString.Format((string)(obj), (string)(obj2), (Math.Abs(num2)));
					}
					IL_0287:
					cCultivationEffectInfo2 = (cfg.CommonEffect.CCultivationEffectInfo)obj5;
					num = 16;
					break;
					IL_02b1:
					num5 = (int)eValueModifierType2;
					num = 15;
					break;
					IL_02e9:
					obj9 = text2;
					obj8 = obj6;
					num = 1;
					break;
					IL_02a3:
					cultivationEffectBase2 = (cfg.CommonEffect.CultivationEffectBase)obj10;
					num = 11;
					break;
					IL_0315:
					obj2 = text;
					obj = obj3;
					num = 9;
					break;
					IL_02bf:
					num3 = num4;
					num = 7;
					break;
				}
			}
		}

		private static string ResolvePercentModifier(EffectDescContext ctx, object arg)
		{
			int num = 3;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase = default;
			int num2 = default;
			int num5 = default;
			object obj6 = default;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				int num3;
				object obj5;
				string text;
				object obj3;
				switch (num)
				{
				case 9:
					num3 = ((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).ModificationValue;
					goto IL_0193;
				case 2:
				{
					int num4 = (int)arg;
					num3 = num4;
					goto IL_0193;
				}
				case 10:
					num3 = EffectDescResolverRegistry.GetIntMember((cultivationEffectBase), (string)("Value"));
					goto IL_0193;
				case 8:
					num2 = num5;
					if (num2 >= 0)
					{
						obj6 = "{0}{1}%";
						num = 12;
					}
					else
					{
						obj6 = "{0}{1}%";
						num = 7;
					}
					break;
				case 12:
					obj5 = obj6;
					text = "+";
					goto IL_01bd;
				default:
					num = ((arg is int) ? 2 : 0);
					break;
				case 4:
					cultivationEffectBase = arg as cfg.CommonEffect.CultivationEffectBase;
					num = ((cultivationEffectBase != null) ? 10 : 6);
					break;
				case 7:
					obj5 = obj6;
					text = "-";
					goto IL_01bd;
				case 0:
					cCultivationEffectInfo = arg as cfg.CommonEffect.CCultivationEffectInfo;
					if (cCultivationEffectInfo == null)
					{
						if (ctx != null)
						{
							num = 1;
							break;
						}
						obj3 = null;
						goto IL_0185;
					}
					num = 9;
					break;
				case 6:
					num3 = EffectDescResolverRegistry.ConvertToInt((arg));
					goto IL_0193;
				case 5:
					num = ((obj4 == null) ? 4 : 13);
					break;
				case 1:
					obj3 = ((EffectDescContext)(ctx)).WrappedInfo;
					goto IL_0185;
				case 13:
					num3 = ((cfg.CommonEffect.CCultivationEffectInfo)(((EffectDescContext)(ctx)).WrappedInfo)).ModificationValue;
					goto IL_0193;
				case 11:
					{
						return ZString.Format((string)(obj), (string)(obj2), (Math.Abs(num2 / ExprUtility.Add((-2060908889), (2060908989)))));
					}
					IL_01bd:
					obj2 = text;
					obj = obj5;
					num = 11;
					break;
					IL_0185:
					obj4 = obj3;
					num = 5;
					break;
					IL_0193:
					num5 = num3;
					num = 8;
					break;
				}
			}
		}

		private static string ResolveTrainingType(object arg)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (arg is cfg.Cultivation.ETrainingType)
					{
						break;
					}
					return string.Empty;
				case 1:
				{
					cfg.Cultivation.ETrainingType eTrainingType = (cfg.Cultivation.ETrainingType)arg;
					return (eTrainingType - -1) switch
					{
						cfg.Cultivation.ETrainingType.Physical => "训练", 
						cfg.Cultivation.ETrainingType.Performance => "体能训练", 
						cfg.Cultivation.ETrainingType.Strategy => "表演训练", 
						(cfg.Cultivation.ETrainingType)3 => "策略训练", 
						_ => "训练", 
					};
				}
				}
				num = 1;
			}
		}

		private static string ResolveLiveType(object arg)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(arg is cfg.Cultivation.ELiveType)) ? 0 : 1);
					break;
				case 1:
				{
					cfg.Cultivation.ELiveType eLiveType = (cfg.Cultivation.ELiveType)arg;
					return EffectDescResolverRegistry.ResolveScheduleText((cfg.Cultivation.ECharacterScheduleType)(2), ((int)eLiveType));
				}
				case 0:
					Log.Error((string)("[EffectDesc] liveType 参数必须是 ELiveType 枚举"));
					return null;
				}
			}
		}

		private static string FormatNegPressure(int pressure)
		{
			int num = 3;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			long num2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 0:
					obj3 = obj4;
					text = "-";
					goto IL_006b;
				case 1:
					obj3 = obj4;
					text = "+";
					goto IL_006b;
				case 2:
					{
						return ZString.Format((string)(obj), (string)(obj2), (Math.Abs(num2)));
					}
					IL_006b:
					obj2 = text;
					obj = obj3;
					num = 2;
					continue;
				}
				num2 = ExprUtility.Negate((pressure));
				if (num2 >= 0)
				{
					obj4 = "{0}{1}";
					num = 1;
				}
				else
				{
					obj4 = "{0}{1}";
					num = 0;
				}
			}
		}

		private static string FormatAbs(int value)
		{
			return ZString.Format((string)("{0}"), (Math.Abs((long)value)));
		}

		public static string ResolveAbsDiff(int diff)
		{
			return EffectDescResolverRegistry.FormatAbs((diff));
		}

		public static string ResolveDirDiff(int diff)
		{
			switch (0)
			{
			default:
				if (diff <= 0)
				{
					return "降低";
				}
				return "提升";
			}
		}

		private static string ResolveItemName(object arg)
		{
			int num = 2;
			cfg.item.CItemConf cItemConf = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((cfg.item.CItemConf)(cItemConf)).Name;
				case 0:
					Log.Warning((string)(ZString.Format((string)("[EffectDesc] TbItemConf 未找到 id={0}"), (num2))));
					return num2.ToString();
				}
				num2 = EffectDescResolverRegistry.ConvertToInt((arg));
				cItemConf = ((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((num2));
				num = ((cItemConf != null) ? 1 : 0);
			}
		}

		private static string ResolveBoardName(object arg)
		{
			int num = 1;
			cfg.Board.CBoard cBoard = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((cfg.Board.CBoard)(cBoard)).BoardDisplayName;
				case 2:
					Log.Warning((string)(ZString.Format((string)("[EffectDesc] TbBoard 未找到 id={0}"), (num2))));
					return num2.ToString();
				}
				num2 = EffectDescResolverRegistry.ConvertToInt((arg));
				cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((num2));
				num = ((cBoard != null) ? 0 : 2);
			}
		}

		private static cfg.Cultivation.EValueModifierType GetModifierType(EffectDescContext ctx)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((cfg.CommonEffect.CCultivationEffectInfo)(((EffectDescContext)(ctx)).WrappedInfo)).ModificationType;
				case 0:
					return EffectDescResolverRegistry.GetModifierType((cfg.CommonEffect.CultivationEffectBase)(((EffectDescContext)(ctx)).InnerEffect));
				}
				num = ((((EffectDescContext)(ctx)).WrappedInfo == null) ? 0 : 1);
			}
		}

		private static cfg.Cultivation.EValueModifierType GetModifierType(cfg.CommonEffect.CultivationEffectBase host)
		{
			return (cfg.Cultivation.EValueModifierType)(0);
		}

		private static int GetIntMember(object target, string memberName)
		{
			return EffectDescResolverRegistry.ConvertToInt((EffectDescResolverRegistry.GetMemberValue((target), (string)(memberName))));
		}

		private static object GetMemberValue(object target, string memberName)
		{
			if (target != null)
			{
				int num = 2;
				System.Type type2 = default;
				FieldInfo fieldInfo = default;
				PropertyInfo property = default;
				while (true)
				{
					switch (num)
					{
					case 3:
					{
						FieldInfo field = type2.GetField(memberName, (BindingFlags)(20));
						if ((object)field == null)
						{
							fieldInfo = field;
							num = 4;
						}
						else
						{
							fieldInfo = field;
							num = 0;
						}
						break;
					}
					default:
						type2 = target.GetType();
						property = type2.GetProperty(memberName, (BindingFlags)(20));
						num = ((!(property != null)) ? 3 : 1);
						break;
					case 4:
						return null;
					case 1:
						return property.GetValue(target);
					case 0:
						return fieldInfo.GetValue(target);
					}
				}
			}
			return null;
		}

		private static int ConvertToInt(object value)
		{
			int num = ((value != null) ? 4 : 1);
			Enum obj = default;
			int result3 = default;
			int result = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					obj = value as Enum;
					num = ((obj == null) ? 2 : 6);
					continue;
				case 3:
					return result3;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 6:
					return Convert.ToInt32(obj);
				default:
					num = ((value is int) ? 7 : 8);
					continue;
				case 1:
					return 0;
				case 5:
					return result;
				case 2:
				{
					if (int.TryParse(value.ToString(), out var result2))
					{
						num2 = result2;
						break;
					}
					num = 0;
					continue;
				}
				case 7:
					result = (int)value;
					num = 5;
					continue;
				}
				result3 = num2;
				num = 3;
			}
		}

		private static string FormatSignedNumber(int rawDiff, int displayValue, string suffix)
		{
			int num = 1;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 2:
					obj3 = obj4;
					text = "-";
					goto IL_005d;
				case 3:
					obj3 = obj4;
					text = "+";
					goto IL_005d;
				case 0:
					{
						return ZString.Format((string)(obj), (string)(obj2), (Math.Abs(displayValue)), (string)(suffix));
					}
					IL_005d:
					obj2 = text;
					obj = obj3;
					num = 0;
					continue;
				}
				if (rawDiff >= 0)
				{
					obj4 = "{0}{1}{2}";
					num = 3;
				}
				else
				{
					obj4 = "{0}{1}{2}";
					num = 2;
				}
			}
		}
	}
}
