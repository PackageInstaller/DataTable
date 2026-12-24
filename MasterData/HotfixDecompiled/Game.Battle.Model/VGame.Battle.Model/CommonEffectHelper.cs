namespace VGame.Battle.Model
{
	public static class CommonEffectHelper
	{
		public struct CardEffectEntry
		{
			public int EffectId;

			public int UnlockStar;

			public bool IsMain;
		}

		public static void CollectCardEffects(cfg.Assist.CAssistConf card, List<CardEffectEntry> output)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					output.Add(new CardEffectEntry
					{
						EffectId = ((cfg.Assist.CAssistConf)(card)).AssistEffectId,
						UnlockStar = (1),
						IsMain = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					});
					goto IL_0021;
				case 2:
					if (((cfg.Assist.CAssistConf)(card)).AssistEffectId > 0)
					{
						num = 3;
						continue;
					}
					goto IL_0021;
				case 0:
					{
						CommonEffectHelper.CollectAdditionalEffectIds((IReadOnlyList<cfg.Assist.CAssistStarCfg>)(((cfg.Assist.CAssistConf)(card)).AssistStarList), (0), (ExprUtility.Multiply((1818923289), (1456587991))), (List<CommonEffectHelper.CardEffectEntry>)(output));
						return;
					}
					IL_0021:
					num = 0;
					continue;
				}
				output.Clear();
				if (card == null)
				{
					return;
				}
				num = 2;
			}
		}

		public static void CollectAdditionalEffectIds(IReadOnlyList<cfg.Assist.CAssistStarCfg> starList, int minStar, int maxStar, List<CardEffectEntry> output)
		{
			if (starList == null)
			{
				return;
			}
			int num = 4;
			int num3 = default;
			List<int> list = default;
			int num2 = default;
			cfg.Assist.CAssistStarCfg cAssistStarCfg = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 >= starList.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					num3 += 1;
					break;
				case 7:
					if (list[num2] > 0)
					{
						num = 11;
						continue;
					}
					goto IL_0126;
				case 3:
					if (((cfg.Assist.CAssistStarCfg)(cAssistStarCfg)).Star >= minStar)
					{
						num = 8;
						continue;
					}
					goto IL_010a;
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					cAssistStarCfg = starList[num3];
					if (cAssistStarCfg != null)
					{
						num = 3;
						continue;
					}
					goto IL_010a;
				case 10:
					if (num2 < list.Count)
					{
						num = 7;
						continue;
					}
					goto IL_010a;
				case 9:
					num2 += 1;
					goto IL_0161;
				case 1:
					if (((cfg.Assist.CAssistStarCfg)(cAssistStarCfg)).AssistEffectIdList != null)
					{
						num = 6;
						continue;
					}
					goto IL_010a;
				case 6:
					list = ((cfg.Assist.CAssistStarCfg)(cAssistStarCfg)).AssistEffectIdList;
					num2 = 0;
					goto IL_0161;
				case 8:
					if (((cfg.Assist.CAssistStarCfg)(cAssistStarCfg)).Star <= maxStar)
					{
						num = 1;
						continue;
					}
					goto IL_010a;
				case 11:
					{
						output.Add(new CardEffectEntry
						{
							EffectId = list[num2],
							UnlockStar = ((cfg.Assist.CAssistStarCfg)(cAssistStarCfg)).Star,
							IsMain = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
						});
						goto IL_0126;
					}
					IL_010a:
					num = 5;
					continue;
					IL_0161:
					num = 10;
					continue;
					IL_0126:
					num = 9;
					continue;
				}
				num = 0;
			}
		}

		public static int GetFirstAdditionalEffectId(cfg.Assist.CAssistStarCfg star)
		{
			int num;
			if (star != null)
			{
				num = 6;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00fb;
			IL_0008:
			List<int> list = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return list[num2];
				case 7:
					list = (List<int>)obj2;
					num = ((list == null) ? 5 : 3);
					continue;
				case 4:
					num = ((list[num2] > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 8);
					continue;
				case 2:
					num = ((num2 < list.Count) ? 4 : 0);
					continue;
				case 5:
					return 0;
				case 8:
					num2 += 1;
					goto IL_00d8;
				case 3:
					num2 = 0;
					goto IL_00d8;
				case 0:
					{
						return 0;
					}
					IL_00d8:
					num = 2;
					continue;
				}
				break;
			}
			obj = ((cfg.Assist.CAssistStarCfg)(star)).AssistEffectIdList;
			goto IL_00fb;
			IL_00fb:
			obj2 = obj;
			num = 7;
			goto IL_0008;
		}

		public static string GetDescription(cfg.CommonEffect.CultivationEffectBase effect)
		{
			return EffectDescRenderer.RenderDesc((cfg.CommonEffect.CultivationEffectBase)(effect), (cfg.Assist.CAssistEffectTriggerCfg)(null));
		}

		public static void GetDescriptions(int effectId, int effectLv, in List<string> list)
		{
			int num = 1;
			object obj2 = default;
			cfg.Assist.CAssistEffectConf cAssistEffectConf = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					if (obj2 == null)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					obj = ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistStarEffectList;
					goto IL_0085;
				default:
					if (list == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					cAssistEffectConf = ((cfg.Assist.TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((effectId), (effectLv));
					if (cAssistEffectConf == null)
					{
						obj = null;
						goto IL_0085;
					}
					num = 4;
					break;
				case 0:
					{
						EffectDescRenderer.RenderDescByAssistEffectId((effectId), (List<cfg.CommonEffect.CultivationEffectBase>)(((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistStarEffectList), (List<string>)(list), (cfg.Assist.CAssistEffectTriggerCfg)(((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistEffectTrigger));
						return;
					}
					IL_0085:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		public static void GetDifferenceStrings(int effectId, int curEffectLv, int nextEffectLv, List<string> list)
		{
			if (list == null)
			{
				return;
			}
			int num = 0;
			cfg.Assist.CAssistEffectConf cAssistEffectConf = default;
			cfg.Assist.CAssistEffectConf cAssistEffectConf2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					cAssistEffectConf = ((cfg.Assist.TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((effectId), (curEffectLv));
					cAssistEffectConf2 = ((cfg.Assist.TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((effectId), (nextEffectLv));
					if (cAssistEffectConf == null || cAssistEffectConf2 == null)
					{
						return;
					}
					break;
				case 1:
					EffectDescRenderer.RenderDiffByAssistEffectId((effectId), (curEffectLv), (nextEffectLv), (List<cfg.CommonEffect.CultivationEffectBase>)(((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistStarEffectList), (List<cfg.CommonEffect.CultivationEffectBase>)(((cfg.Assist.CAssistEffectConf)(cAssistEffectConf2)).AssistStarEffectList), (List<string>)(list));
					return;
				}
				num = 1;
			}
		}
	}
}
