namespace VGame.Battle.Model
{
	public static class EffectDescRenderer
	{
		private static Dictionary<string, CEffectDescByType> _byType;

		private static Dictionary<int, CEffectDescByType> _byOverride;

		private const char CLAUSE_SEPARATOR = '|';

		private const char CLAUSE_JOINER = '/';

		private static void EnsureIndex()
		{
			if (_byType != null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				_byType = new Dictionary<string, CEffectDescByType>();
				_byOverride = new Dictionary<int, CEffectDescByType>();
				List<CEffectDescByType>.Enumerator enumerator = ((TbEffectDescByType)(((Tables)(CfgManager.tables)).TbEffectDescByType)).DataList.GetEnumerator();
				try
				{
					CEffectDescByType current = default;
					while (true)
					{
						int num = 5;
						while (true)
						{
							switch (num)
							{
							case 3:
								Log.Error((string)(ZString.Format((string)("[EffectDesc] 重复兜底 EffectType={0}，后者覆盖前者"), (string)(((CEffectDescByType)(current)).EffectType))));
								goto IL_00dd;
							default:
								current = enumerator.Current;
								num = ((((CEffectDescByType)(current)).AssistEffectId == 0) ? 6 : 2);
								continue;
							case 4:
								if (_byType.ContainsKey(((CEffectDescByType)(current)).EffectType))
								{
									num = 3;
									continue;
								}
								goto IL_00dd;
							case 7:
								_byOverride[((CEffectDescByType)(current)).AssistEffectId] = current;
								break;
							case 5:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 2:
								if (_byOverride.ContainsKey(((CEffectDescByType)(current)).AssistEffectId))
								{
									num = 8;
									continue;
								}
								goto IL_0189;
							case 1:
								_byType[((CEffectDescByType)(current)).EffectType] = current;
								break;
							case 8:
								Log.Error((string)(ZString.Format((string)("[EffectDesc] 重复 override AssistEffectId={0}，后者覆盖前者"), (((CEffectDescByType)(current)).AssistEffectId))));
								goto IL_0189;
							case 6:
								{
									if (!string.IsNullOrEmpty(((CEffectDescByType)(current)).EffectType))
									{
										num = 4;
										continue;
									}
									break;
								}
								IL_00dd:
								num = 1;
								continue;
								IL_0189:
								num = 7;
								continue;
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
		}

		private static CEffectDescByType GetByType(string effectType)
		{
			switch (0)
			{
			default:
			{
				EffectDescRenderer.EnsureIndex();
				if (!_byType.TryGetValue(effectType, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		private static CEffectDescByType GetByOverride(int assistEffectId)
		{
			switch (0)
			{
			default:
			{
				EffectDescRenderer.EnsureIndex();
				if (!_byOverride.TryGetValue(assistEffectId, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static string RenderDesc(cfg.CommonEffect.CultivationEffectBase effect, cfg.Assist.CAssistEffectTriggerCfg trigger = null)
		{
			CEffectDescByType cEffectDescByType = default;
			EffectDescContext effectDescContext = default;
						goto __obf_state_2411_default;
			__obf_state_2411_2:
				if (string.IsNullOrEmpty(((CEffectDescByType)(cEffectDescByType)).DescTemplate))
				{
					goto IL_0096;
				}
				goto __obf_state_2411_3;
			__obf_state_2411_1:
				cEffectDescByType = EffectDescRenderer.GetByType((string)(((EffectDescContext)(effectDescContext)).EffectType));
				if (cEffectDescByType != null)
				{
					goto __obf_state_2411_2;
				}
				goto IL_0096;
			__obf_state_2411_4:
				Log.Warning((string)(ZString.Format((string)("[EffectDesc] 缺少模板: {0}"), (string)(((EffectDescContext)(effectDescContext)).EffectType))));
				return "暂无描述";
			__obf_state_2411_default:
				effectDescContext = EffectDescContext.Normalize((cfg.CommonEffect.CultivationEffectBase)(effect), (cfg.Assist.CAssistEffectTriggerCfg)(trigger));
				if (!string.IsNullOrEmpty(((EffectDescContext)(effectDescContext)).EffectType))
				{
					goto __obf_state_2411_1;
				}
				return "暂无描述";
			__obf_state_2411_3:
				{
					return EffectDescRenderer.RenderTemplate((string)(((CEffectDescByType)(cEffectDescByType)).DescTemplate), (EffectDescContext)(effectDescContext), (EffectDescContext)(effectDescContext), (EffectDescContext)(null), (((byte)(0))) != 0);
				}
			IL_0096:
				goto __obf_state_2411_4;


		}

		public static string RenderDiff(cfg.CommonEffect.CultivationEffectBase curEffect, cfg.CommonEffect.CultivationEffectBase nextEffect, bool triggerChanged, cfg.Assist.CAssistEffectTriggerCfg curTrigger = null, cfg.Assist.CAssistEffectTriggerCfg nextTrigger = null)
		{
			int num = 5;
			EffectDescContext effectDescContext = default;
			EffectDescContext effectDescContext2 = default;
			CEffectDescByType cEffectDescByType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((EffectDescContext)(effectDescContext)).EffectType != ((EffectDescContext)(effectDescContext2)).EffectType)
					{
						goto IL_0070;
					}
					num = 4;
					break;
				case 1:
					return ((CEffectDescByType)(cEffectDescByType)).DiffFallback;
				default:
					effectDescContext = EffectDescContext.Normalize((cfg.CommonEffect.CultivationEffectBase)(curEffect), (cfg.Assist.CAssistEffectTriggerCfg)(curTrigger));
					effectDescContext2 = EffectDescContext.Normalize((cfg.CommonEffect.CultivationEffectBase)(nextEffect), (cfg.Assist.CAssistEffectTriggerCfg)(nextTrigger));
					if (!string.IsNullOrEmpty(((EffectDescContext)(effectDescContext)).EffectType))
					{
						num = 2;
						break;
					}
					goto IL_0070;
				case 7:
					num = ((!string.IsNullOrEmpty(((CEffectDescByType)(cEffectDescByType)).DiffTemplate)) ? 3 : 0);
					break;
				case 3:
				{
					string text = EffectDescRenderer.RenderTemplate((string)(((CEffectDescByType)(cEffectDescByType)).DiffTemplate), (EffectDescContext)(effectDescContext), (EffectDescContext)(effectDescContext), (EffectDescContext)(effectDescContext2), (((byte)(1))) != 0);
					if (string.IsNullOrEmpty(text))
					{
						return string.Empty;
					}
					return text;
				}
				case 6:
					if (!((EffectDescContext)(effectDescContext)).HasChangeFrom((EffectDescContext)(effectDescContext2)))
					{
						return string.Empty;
					}
					goto IL_005b;
				case 4:
					cEffectDescByType = EffectDescRenderer.GetByType((string)(((EffectDescContext)(effectDescContext)).EffectType));
					if (cEffectDescByType == null)
					{
						return string.Empty;
					}
					num = 7;
					break;
				case 0:
					{
						if (!string.IsNullOrEmpty(((CEffectDescByType)(cEffectDescByType)).DiffFallback))
						{
							if (!triggerChanged)
							{
								num = 6;
								break;
							}
							goto IL_005b;
						}
						return string.Empty;
					}
					IL_0070:
					return string.Empty;
					IL_005b:
					num = 1;
					break;
				}
			}
		}

		public static void RenderDescByAssistEffectId(int effectId, List<cfg.CommonEffect.CultivationEffectBase> effects, List<string> output, cfg.Assist.CAssistEffectTriggerCfg trigger = null)
		{
			if (output == null)
			{
				return;
			}
			int num = 3;
			CEffectDescByType cEffectDescByType = default;
			while (true)
			{
				switch (num)
				{
				default:
					cEffectDescByType = EffectDescRenderer.GetByOverride((effectId));
					if (cEffectDescByType != null)
					{
						num = 2;
						break;
					}
					goto IL_0071;
				case 2:
					if (!string.IsNullOrEmpty(((CEffectDescByType)(cEffectDescByType)).DescTemplate))
					{
						num = 0;
						break;
					}
					goto IL_0071;
				case 0:
				{
					EffectDescContext effectDescContext = EffectDescContext.NormalizeOverride((List<cfg.CommonEffect.CultivationEffectBase>)(effects), (cfg.Assist.CAssistEffectTriggerCfg)(trigger));
					output.Add(EffectDescRenderer.RenderTemplate((string)(((CEffectDescByType)(cEffectDescByType)).DescTemplate), (EffectDescContext)(effectDescContext), (EffectDescContext)(effectDescContext), (EffectDescContext)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				}
				case 1:
					{
						List<cfg.CommonEffect.CultivationEffectBase>.Enumerator enumerator = effects.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								cfg.CommonEffect.CultivationEffectBase current = enumerator.Current;
								output.Add(EffectDescRenderer.RenderDesc((cfg.CommonEffect.CultivationEffectBase)(current), (cfg.Assist.CAssistEffectTriggerCfg)(trigger)));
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
					IL_0071:
					if (effects != null)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		public static void RenderDiffByAssistEffectId(int effectId, int curLv, int nextLv, List<cfg.CommonEffect.CultivationEffectBase> curEffects, List<cfg.CommonEffect.CultivationEffectBase> nextEffects, List<string> output)
		{
			if (output == null)
			{
				return;
			}
			int num = 11;
			EffectDescContext effectDescContext2 = default;
			List<cfg.CommonEffect.CultivationEffectBase> list4 = default;
			object obj13 = default;
			cfg.Assist.CAssistEffectConf cAssistEffectConf2 = default;
			List<cfg.CommonEffect.CultivationEffectBase> list5 = default;
			CEffectDescByType cEffectDescByType = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase10 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase12 = default;
			int num9 = default;
			object obj18 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase8 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase7 = default;
			int num7 = default;
			object obj12 = default;
			int num3 = default;
			bool flag = default;
			cfg.Assist.CAssistEffectConf cAssistEffectConf = default;
			object obj14 = default;
			cfg.Assist.CAssistEffectTriggerCfg cAssistEffectTriggerCfg = default;
			List<cfg.CommonEffect.CultivationEffectBase> list = default;
			string text2 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase2 = default;
			int num4 = default;
			object obj2 = default;
			object obj3 = default;
			string text = default;
			int num2 = default;
			cfg.Assist.CAssistEffectTriggerCfg cAssistEffectTriggerCfg3 = default;
			object obj8 = default;
			object obj6 = default;
			object obj17 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase4 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase6 = default;
			int num6 = default;
			object obj11 = default;
			List<cfg.CommonEffect.CultivationEffectBase> list3 = default;
			object obj5 = default;
			while (true)
			{
				cfg.CommonEffect.CultivationEffectBase cultivationEffectBase9;
				cfg.CommonEffect.CultivationEffectBase cultivationEffectBase11;
				int num8;
				object obj15;
				object obj9;
				object obj7;
				cfg.CommonEffect.CultivationEffectBase cultivationEffectBase15;
				cfg.CommonEffect.CultivationEffectBase cultivationEffectBase16;
				int num10;
				object obj19;
				object obj20;
				List<cfg.CommonEffect.CultivationEffectBase> list6;
				object obj22;
				List<cfg.CommonEffect.CultivationEffectBase> list2;
				object obj4;
				object obj;
				switch (num)
				{
				case 8:
					effectDescContext2 = EffectDescContext.NormalizeOverride((List<cfg.CommonEffect.CultivationEffectBase>)(list4), (cfg.Assist.CAssistEffectTriggerCfg)(obj13));
					if (cAssistEffectConf2 == null)
					{
						list5 = nextEffects;
						num = 5;
					}
					else
					{
						list5 = nextEffects;
						num = 7;
					}
					continue;
				case 10:
					output.Add(((CEffectDescByType)(cEffectDescByType)).DiffFallback);
					return;
				case 22:
					cultivationEffectBase9 = cultivationEffectBase10;
					cultivationEffectBase11 = cultivationEffectBase12;
					num8 = num9;
					obj15 = null;
					goto IL_053f;
				case 4:
					obj9 = obj18;
					obj7 = null;
					goto IL_04b3;
				case 16:
					cultivationEffectBase15 = cultivationEffectBase8;
					cultivationEffectBase16 = cultivationEffectBase7;
					num10 = num7;
					obj19 = obj12;
					obj20 = null;
					break;
				case 7:
					list6 = list5;
					obj22 = ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf2)).AssistEffectTrigger;
					goto IL_050b;
				case 15:
				{
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase13 = curEffects[num3];
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase14 = nextEffects[num3];
					bool flag2 = flag;
					if (cAssistEffectConf == null)
					{
						num9 = (flag2 ? 1 : 0);
						cultivationEffectBase12 = cultivationEffectBase14;
						cultivationEffectBase10 = cultivationEffectBase13;
						num = 22;
					}
					else
					{
						num9 = (flag2 ? 1 : 0);
						cultivationEffectBase12 = cultivationEffectBase14;
						cultivationEffectBase10 = cultivationEffectBase13;
						num = 30;
					}
					continue;
				}
				case 28:
					if (string.IsNullOrEmpty(((CEffectDescByType)(cEffectDescByType)).DiffFallback))
					{
						return;
					}
					if (!flag)
					{
						num = 6;
						continue;
					}
					goto IL_00b4;
				case 17:
					obj9 = obj14;
					obj7 = cAssistEffectTriggerCfg.ToString();
					goto IL_04b3;
				case 9:
					list2 = list;
					obj4 = ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistEffectTrigger;
					goto IL_04df;
				case 26:
					text2 = EffectDescRenderer.RenderDiff((cfg.CommonEffect.CultivationEffectBase)(cultivationEffectBase), (cfg.CommonEffect.CultivationEffectBase)(cultivationEffectBase2), (((byte)num4)) != 0, (cfg.Assist.CAssistEffectTriggerCfg)(obj2), (cfg.Assist.CAssistEffectTriggerCfg)(obj3));
					if (!string.IsNullOrEmpty(text2))
					{
						num = 31;
						continue;
					}
					goto IL_032a;
				case 0:
					output.Add(text);
					return;
				case 24:
					num2 = Math.Min(curEffects.Count, nextEffects.Count);
					num3 = 0;
					goto IL_009c;
				case 21:
					num3 += 1;
					goto IL_009c;
				case 3:
					obj = cAssistEffectTriggerCfg3.ToString();
					goto IL_0469;
				case 5:
					list6 = list5;
					obj22 = null;
					goto IL_050b;
				case 27:
					flag = (string)obj8 != (string)obj6;
					cEffectDescByType = EffectDescRenderer.GetByOverride((effectId));
					if (cEffectDescByType != null)
					{
						num = 20;
						continue;
					}
					if (curEffects == null || nextEffects == null)
					{
						return;
					}
					num = 24;
					continue;
				case 19:
				{
					object obj21 = obj18;
					cfg.Assist.CAssistEffectTriggerCfg cAssistEffectTriggerCfg4 = ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf2)).AssistEffectTrigger;
					if (cAssistEffectTriggerCfg4 == null)
					{
						cAssistEffectTriggerCfg = cAssistEffectTriggerCfg4;
						obj14 = obj21;
						num = 2;
					}
					else
					{
						cAssistEffectTriggerCfg = cAssistEffectTriggerCfg4;
						obj14 = obj21;
						num = 17;
					}
					continue;
				}
				case 30:
					cultivationEffectBase9 = cultivationEffectBase10;
					cultivationEffectBase11 = cultivationEffectBase12;
					num8 = num9;
					obj15 = ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistEffectTrigger;
					goto IL_053f;
				case 6:
					if (EffectDescRenderer.HasAnyEffectChanged((List<cfg.CommonEffect.CultivationEffectBase>)(curEffects), (List<cfg.CommonEffect.CultivationEffectBase>)(nextEffects)))
					{
						goto IL_00b4;
					}
					return;
				case 32:
					cultivationEffectBase15 = cultivationEffectBase8;
					cultivationEffectBase16 = cultivationEffectBase7;
					num10 = num7;
					obj19 = obj12;
					obj20 = ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf2)).AssistEffectTrigger;
					break;
				case 2:
					obj9 = obj14;
					obj7 = null;
					goto IL_04b3;
				case 14:
					if (num3 >= num2)
					{
						return;
					}
					num = 15;
					continue;
				case 13:
				{
					object obj16 = obj17;
					if (cAssistEffectConf2 == null)
					{
						obj18 = obj16;
						num = 4;
					}
					else
					{
						obj18 = obj16;
						num = 19;
					}
					continue;
				}
				case 1:
					obj = null;
					goto IL_0469;
				case 25:
				{
					cfg.Assist.CAssistEffectTriggerCfg cAssistEffectTriggerCfg2 = ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistEffectTrigger;
					if (cAssistEffectTriggerCfg2 == null)
					{
						cAssistEffectTriggerCfg3 = cAssistEffectTriggerCfg2;
						num = 1;
					}
					else
					{
						cAssistEffectTriggerCfg3 = cAssistEffectTriggerCfg2;
						num = 3;
					}
					continue;
				}
				case 31:
					output.Add(text2);
					goto IL_032a;
				case 29:
				{
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase3 = cultivationEffectBase4;
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase5 = cultivationEffectBase6;
					int num5 = num6;
					object obj10 = obj11;
					if (cAssistEffectConf2 == null)
					{
						obj12 = obj10;
						num7 = num5;
						cultivationEffectBase7 = cultivationEffectBase5;
						cultivationEffectBase8 = cultivationEffectBase3;
						num = 16;
					}
					else
					{
						obj12 = obj10;
						num7 = num5;
						cultivationEffectBase7 = cultivationEffectBase5;
						cultivationEffectBase8 = cultivationEffectBase3;
						num = 32;
					}
					continue;
				}
				case 20:
					num = ((!string.IsNullOrEmpty(((CEffectDescByType)(cEffectDescByType)).DiffTemplate)) ? 23 : 28);
					continue;
				case 12:
				{
					EffectDescContext effectDescContext = EffectDescContext.NormalizeOverride((List<cfg.CommonEffect.CultivationEffectBase>)(list3), (cfg.Assist.CAssistEffectTriggerCfg)(obj5));
					text = EffectDescRenderer.RenderTemplate((string)(((CEffectDescByType)(cEffectDescByType)).DiffTemplate), (EffectDescContext)(effectDescContext2), (EffectDescContext)(effectDescContext2), (EffectDescContext)(effectDescContext), (((byte)(1))) != 0);
					if (!string.IsNullOrEmpty(text))
					{
						num = 0;
						continue;
					}
					return;
				}
				case 18:
					list2 = list;
					obj4 = null;
					goto IL_04df;
				case 23:
					if (cAssistEffectConf == null)
					{
						list = curEffects;
						num = 18;
					}
					else
					{
						list = curEffects;
						num = 9;
					}
					continue;
				default:
					{
						cAssistEffectConf = ((cfg.Assist.TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((effectId), (curLv));
						cAssistEffectConf2 = ((cfg.Assist.TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((effectId), (nextLv));
						if (cAssistEffectConf != null)
						{
							num = 25;
							continue;
						}
						obj = null;
						goto IL_0469;
					}
					IL_009c:
					num = 14;
					continue;
					IL_04b3:
					obj6 = obj7;
					obj8 = obj9;
					num = 27;
					continue;
					IL_032a:
					num = 21;
					continue;
					IL_04df:
					obj13 = obj4;
					list4 = list2;
					num = 8;
					continue;
					IL_053f:
					obj11 = obj15;
					num6 = num8;
					cultivationEffectBase6 = cultivationEffectBase11;
					cultivationEffectBase4 = cultivationEffectBase9;
					num = 29;
					continue;
					IL_00b4:
					num = 10;
					continue;
					IL_050b:
					obj5 = obj22;
					list3 = list6;
					num = 12;
					continue;
					IL_0469:
					obj17 = obj;
					num = 13;
					continue;
				}
				obj3 = obj20;
				obj2 = obj19;
				num4 = num10;
				cultivationEffectBase2 = cultivationEffectBase16;
				cultivationEffectBase = cultivationEffectBase15;
				num = 26;
			}
		}

		private static bool HasAnyEffectChanged(List<cfg.CommonEffect.CultivationEffectBase> curEffects, List<cfg.CommonEffect.CultivationEffectBase> nextEffects)
		{
			int num = ((curEffects == null || nextEffects == null) ? 4 : 1);
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0065;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((num3 >= num2) ? 2 : 0);
					break;
				case 0:
					num = ((!((EffectDescContext)(EffectDescContext.Normalize((cfg.CommonEffect.CultivationEffectBase)(curEffects[num3]), (cfg.Assist.CAssistEffectTriggerCfg)(null)))).HasChangeFrom((EffectDescContext)(EffectDescContext.Normalize((cfg.CommonEffect.CultivationEffectBase)(nextEffects[num3]), (cfg.Assist.CAssistEffectTriggerCfg)(null))))) ? 3 : 6);
					break;
				case 1:
					num2 = Math.Min(curEffects.Count, nextEffects.Count);
					num3 = 0;
					goto IL_0065;
				case 6:
					return (byte)(1) != 0;
				case 2:
					{
						return ((curEffects.Count == nextEffects.Count) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0065:
					num = 5;
					break;
				}
			}
		}

		private unsafe static string RenderTemplate(string template, EffectDescContext ctx, EffectDescContext curCtx, EffectDescContext nextCtx, bool isDiff)
		{
			int num = 1;
			int num10 = default;
			int num3 = default;
			int num9 = default;
			int num4 = default;
			bool flag = default;
			int num6 = default;
			int num7 = default;
			int num8 = default;
			int num13 = default;
			int num12 = default;
			int num5 = default;
			int num2 = default;
			bool flag2 = default;
			object result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (template.IndexOf((char)(124)) >= 0)
					{
						goto IL_0052;
					}
					goto IL_009a;
				case 2:
					if (template.IndexOf((char)(123)) >= 0)
					{
						goto IL_0052;
					}
					if (isDiff)
					{
						num = 0;
						break;
					}
					goto IL_009a;
				default:
					if (string.IsNullOrEmpty(template))
					{
						return string.Empty;
					}
					num = 2;
					break;
				case 3:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							num = (isDiff ? 6 : 5);
							while (true)
							{
								string text;
								switch (num)
								{
								case 7:
									((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Remove((num10), (((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length - num10));
									goto IL_0365;
								case 10:
									num3 += 1;
									goto IL_028c;
								case 14:
									if (EffectDescRenderer.IsBlank((string)(template), (num9), (num4)))
									{
										num = 11;
										break;
									}
									goto IL_02a4;
								case 12:
									num10 = ((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length;
									if (num10 > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 1;
										break;
									}
									goto IL_0371;
								case 13:
									flag = (byte)(0) != 0;
									goto IL_028c;
								default:
									EffectDescRenderer.AppendClause(ref utf16ValueStringBuilder, (string)(template), (ExprUtility.Multiply((-1691519837), (0))), (template.Length), (EffectDescContext)(ctx), (EffectDescContext)(curCtx), (EffectDescContext)(nextCtx), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, out num6, out num7);
									return utf16ValueStringBuilder.ToString();
								case 15:
									num8 = ExprUtility.Add((num8), (1));
									num = ((num13 <= 0) ? 13 : 10);
									break;
								case 2:
									if (num8 <= ExprUtility.Multiply((-1691519837), (0)) || num3 != 0)
									{
										num = 8;
										break;
									}
									text = string.Empty;
									goto IL_048e;
								case 16:
								{
									int num11 = ((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length;
									EffectDescRenderer.AppendClause(ref utf16ValueStringBuilder, (string)(template), (num9), (num4), (EffectDescContext)(ctx), (EffectDescContext)(curCtx), (EffectDescContext)(nextCtx), (((byte)(1))) != 0, out num12, out num13);
									flag = ((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length > num11;
									if (num12 > 0)
									{
										num = 15;
										break;
									}
									goto IL_028c;
								}
								case 11:
									Log.Error((string)(ZString.Format((string)("[EffectDesc] 差值模板存在空分句，已跳过: {0}"), (string)(template))));
									goto IL_0365;
								case 9:
									num5 = ((num2 >= 0) ? num2 : template.Length);
									num = 4;
									break;
								case 0:
									num9 = num2 + (1);
									num2 = EffectDescRenderer.IndexOfClauseSeparator((string)(template), (num9));
									goto IL_039c;
								case 1:
									((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)47)));
									goto IL_0371;
								case 6:
									num8 = 0;
									num3 = 0;
									num9 = 0;
									num2 = EffectDescRenderer.IndexOfClauseSeparator((string)(template), (0));
									flag2 = ((num2 < 0) ? 1 : 0) == 0;
									goto IL_039c;
								case 8:
									text = utf16ValueStringBuilder.ToString();
									goto IL_048e;
								case 4:
									num4 = num5;
									if (flag2)
									{
										num = 14;
										break;
									}
									goto IL_02a4;
								case 3:
									num = ((num2 >= 0) ? 0 : 2);
									break;
								case 17:
									{
										return (string)result;
									}
									IL_028c:
									if (!flag)
									{
										num = 7;
										break;
									}
									goto IL_0365;
									IL_039c:
									num = 9;
									break;
									IL_0365:
									num = 3;
									break;
									IL_0371:
									num = 16;
									break;
									IL_02a4:
									num = 12;
									break;
									IL_048e:
									result = text;
									num = 17;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Dispose();
								break;
							}
						}
					}
					IL_0052:
					num = 3;
					break;
					IL_009a:
					return template;
				}
			}
		}

		private static int IndexOfClauseSeparator(string template, int startIndex)
		{
			int num = 7;
			int num2 = default;
			bool flag = default;
			char c = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c3;
				case 2:
					flag = (byte)(1) != 0;
					goto IL_0092;
				case 0:
					c = template[num2];
					num = ((c != 123) ? 3 : 2);
					break;
				case 6:
					if (c == 124 && !flag)
					{
						return num2;
					}
					goto IL_0092;
				case 4:
					if (num2 < template.Length)
					{
						num = 0;
						break;
					}
					return -1;
				default:
					flag = (byte)(0) != 0;
					num2 = startIndex;
					goto IL_00c3;
				case 1:
					flag = (byte)(0) != 0;
					goto IL_0092;
				case 3:
					{
						num = ((c == 125) ? 1 : 6);
						break;
					}
					IL_0092:
					num = 5;
					break;
					IL_00c3:
					num = 4;
					break;
				}
			}
		}

		private static bool IsBlank(string text, int start, int end)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0071;
				case 3:
					num = ((num2 < end) ? 1 : 5);
					break;
				default:
					num2 = start;
					goto IL_0071;
				case 1:
					num = (char.IsWhiteSpace(text[num2]) ? 4 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0071:
					num = 3;
					break;
				}
			}
		}

		private unsafe static void AppendClause(ref Utf16ValueStringBuilder sb, string template, int start, int end, EffectDescContext ctx, EffectDescContext curCtx, EffectDescContext nextCtx, bool isDiff, out int diffCount, out int shownDiffCount)
		{
			int num = 19;
			string text2 = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					diffCount = ExprUtility.Add((diffCount), (1));
					if (text2.Length > 0)
					{
						num = 12;
						break;
					}
					goto IL_0317;
				case 16:
					if (num3 > num4)
					{
						num = 10;
						break;
					}
					goto IL_013c;
				case 13:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(template), (num4), (end - num4));
					return;
				case 20:
					if (template[num2] == 125)
					{
						num = 18;
						break;
					}
					goto IL_015d;
				case 6:
					if (template[num2] == 125)
					{
						goto IL_02ff;
					}
					num = 15;
					break;
				case 18:
					if (num2 == num3 + (1))
					{
						goto IL_015d;
					}
					num = 16;
					break;
				case 17:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0372;
				case 4:
					if (num2 < end)
					{
						num = 20;
						break;
					}
					goto IL_015d;
				case 21:
					if (num2 < end)
					{
						num = 0;
						break;
					}
					goto IL_02ff;
				default:
					diffCount = 0;
					shownDiffCount = 0;
					num4 = start;
					num3 = start;
					goto IL_0372;
				case 14:
					num3 += 1;
					goto IL_0372;
				case 12:
					shownDiffCount += 1;
					goto IL_0317;
				case 1:
					num = ((num3 >= end) ? 11 : 22);
					break;
				case 9:
					num2 = num3 + (1);
					goto IL_01dd;
				case 5:
					if (text.StartsWith("diff:", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 2;
						break;
					}
					goto IL_0317;
				case 8:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(text2));
					num3 = num2 + (1);
					num4 = num3;
					goto IL_0372;
				case 0:
					if (template[num2] != 123)
					{
						num = 6;
						break;
					}
					goto IL_02ff;
				case 10:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(template), (num4), (num3 - num4));
					goto IL_013c;
				case 7:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 占位符解析失败: {{{0}}}"), (string)(text))));
					text2 = ZString.Format((string)("[?{0}]"), (string)(text));
					goto IL_03b2;
				case 11:
					if (end > num4)
					{
						num = 13;
						break;
					}
					return;
				case 3:
					text = template.Substring(num3 + (1), num2 - num3 - (1)).Trim();
					text2 = EffectDescRenderer.EvaluateExpression((string)(text), (EffectDescContext)(ctx), (EffectDescContext)(curCtx), (EffectDescContext)(nextCtx), ((isDiff ? ((byte)1) : ((byte)0))) != 0);
					if (text2 == null)
					{
						num = 7;
						break;
					}
					goto IL_03b2;
				case 22:
					num = ((template[num3] == 123) ? 9 : 14);
					break;
				case 15:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_01dd;
					}
					IL_0372:
					num = 1;
					break;
					IL_0317:
					num = 8;
					break;
					IL_03b2:
					if (isDiff)
					{
						num = 5;
						break;
					}
					goto IL_0317;
					IL_02ff:
					num = 4;
					break;
					IL_013c:
					num = 3;
					break;
					IL_01dd:
					num = 21;
					break;
					IL_015d:
					num = 17;
					break;
				}
			}
		}

		private unsafe static string EvaluateExpression(string expr, EffectDescContext ctx, EffectDescContext curCtx, EffectDescContext nextCtx, bool isDiff)
		{
			int num = 8;
			string text = default;
			object obj = default;
			object obj2 = default;
			int? num3 = default;
			string text2 = default;
			EffectDescContext effectDescContext = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return EffectDescRenderer.EvaluateLinkExpression((string)(expr.Substring("link:".Length)), (EffectDescContext)(ctx), (EffectDescContext)(curCtx), (EffectDescContext)(nextCtx), ((isDiff ? ((byte)1) : ((byte)0))) != 0);
				case 15:
					num = ((!(text == "info")) ? 1 : 3);
					break;
				case 7:
					return EffectDescRenderer.EvaluateDiffExpression((string)(expr.Substring("diff:".Length)), (EffectDescContext)(curCtx), (EffectDescContext)(nextCtx));
				case 6:
					return obj.ToString();
				case 13:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 字段不存在: {0}"), (string)(text))));
					return null;
				case 0:
					obj2 = ((EffectDescContext)(ctx)).InnerEffect;
					goto IL_018d;
				case 9:
					return num3.Value.ToString();
				case 20:
					return EffectDescResolverRegistry.Resolve((string)(text2), (EffectDescContext)(effectDescContext), (obj2));
				case 4:
					num = (expr.StartsWith("link:", (StringComparison)(4)) ? 2 : 16);
					break;
				case 12:
					obj = ((EffectDescContext)(ctx)).ResolvePath((string)(expr));
					num = ((obj == null) ? 5 : 6);
					break;
				case 3:
					obj2 = ((EffectDescContext)(ctx)).WrappedInfo;
					goto IL_018d;
				case 5:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 字段不存在: {0}"), (string)(expr))));
					return null;
				case 10:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] diff 占位符仅可用于 DiffTemplate: {0}"), (string)(expr))));
					return null;
				case 18:
					num = ((expr.IndexOf((char)(45)) < 0) ? 12 : 17);
					break;
				case 1:
					obj2 = ((EffectDescContext)(ctx)).ResolvePath((string)(text), out effectDescContext);
					if (obj2 == null)
					{
						num = 13;
						break;
					}
					goto IL_018d;
				case 17:
					num3 = EffectDescRenderer.ResolveSubtract((string)(expr), (EffectDescContext)(ctx));
					if (!num3.HasValue)
					{
						return null;
					}
					num = 9;
					break;
				case 16:
					num2 = expr.IndexOf((char)(58));
					num = ((num2 <= 0) ? 14 : 11);
					break;
				case 11:
					text2 = expr.Substring(ExprUtility.Multiply((-1691519837), (0)), num2);
					text = expr.Substring(num2 + (1));
					effectDescContext = ctx;
					num = ((text == "effect") ? 0 : 15);
					break;
				default:
					if (expr.StartsWith("diff:", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = ((!isDiff) ? 10 : 7);
					}
					else
					{
						num = 4;
					}
					break;
				case 14:
					num = (EffectDescRenderer.IsFieldPath((string)(expr)) ? 18 : 19);
					break;
				case 19:
					{
						Log.Error((string)(ZString.Format((string)("[EffectDesc] 非法占位符: {0}"), (string)(expr))));
						return null;
					}
					IL_018d:
					num = 20;
					break;
				}
			}
		}

		private unsafe static string EvaluateDiffExpression(string expr, EffectDescContext curCtx, EffectDescContext nextCtx)
		{
			int num = 18;
			EffectDescContext effectDescContext = default;
			int? num6 = default;
			string text2 = default;
			int? num4 = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			string text = default;
			int num3 = default;
			int num7 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					effectDescContext = curCtx;
					num6 = EffectDescRenderer.ResolveSubtract((string)(text2), (EffectDescContext)(curCtx));
					num4 = EffectDescRenderer.ResolveSubtract((string)(text2), (EffectDescContext)(nextCtx));
					if (num6.HasValue)
					{
						num = 24;
						break;
					}
					goto IL_03c2;
				case 11:
					obj = ((EffectDescContext)(curCtx)).ResolvePath((string)(text2), out effectDescContext);
					obj2 = ((EffectDescContext)(nextCtx)).ResolvePath((string)(text2));
					num = ((obj == null || obj2 == null) ? 1 : 8);
					break;
				case 23:
					return EffectDescResolverRegistry.ResolvePercentModifierDiff((num2));
				case 15:
					num = ((!(text == "negPressure")) ? 6 : 2);
					break;
				case 13:
					num = ((text == "percentModifier") ? 23 : 15);
					break;
				case 10:
					num = ((text == "dir") ? 0 : 4);
					break;
				case 24:
					if (!num4.HasValue)
					{
						goto IL_03c2;
					}
					num = 17;
					break;
				case 22:
					text = expr.Substring(0, num3);
					text2 = expr.Substring(num3 + (1));
					goto IL_01ee;
				case 3:
					num = ((!(text == "changed")) ? 5 : 12);
					break;
				case 0:
					return EffectDescResolverRegistry.ResolveDirDiff((num2));
				case 9:
					num2 = num7 - num5;
					if (num2 == 0)
					{
						return string.Empty;
					}
					num = 21;
					break;
				case 8:
					num5 = EffectDescRenderer.ConvertToInt((obj));
					num7 = EffectDescRenderer.ConvertToInt((obj2));
					goto IL_02b4;
				case 21:
					num = (string.IsNullOrEmpty(text) ? 7 : 14);
					break;
				case 17:
					num5 = num6.Value;
					num7 = num4.Value;
					goto IL_02b4;
				case 12:
					return EffectDescRenderer.EvaluateChangedExpression((string)(text2), (EffectDescContext)(curCtx), (EffectDescContext)(nextCtx));
				case 16:
					return EffectDescResolverRegistry.ResolveAbsDiff((num2));
				case 19:
					return EffectDescResolverRegistry.ResolveSignedModifierDiff((EffectDescContext)(effectDescContext), (num2));
				case 1:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] diff 字段不存在: {0}"), (string)(text2))));
					return null;
				case 14:
					num = ((text == "signedModifier") ? 19 : 13);
					break;
				case 7:
					return EffectDescResolverRegistry.FormatSignedInt((num2));
				case 5:
					num = ((text2.IndexOf((char)(45)) < 0) ? 11 : 20);
					break;
				default:
					text = null;
					num3 = expr.IndexOf((char)(58));
					if (num3 > 0)
					{
						num = 22;
						break;
					}
					text2 = expr;
					goto IL_01ee;
				case 2:
					return EffectDescResolverRegistry.ResolveNegPressureDiff((num2));
				case 6:
					num = ((text == "abs") ? 16 : 10);
					break;
				case 4:
					{
						Log.Error((string)(ZString.Format((string)("[EffectDesc] diff 解析器未注册: {0}"), (string)(text))));
						return null;
					}
					IL_01ee:
					num = 3;
					break;
					IL_02b4:
					num = 9;
					break;
					IL_03c2:
					return null;
				}
			}
		}

		private static string EvaluateChangedExpression(string expr, EffectDescContext curCtx, EffectDescContext nextCtx)
		{
			int num = 7;
			System.Type type2 = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			string text = default;
			string result = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 1:
					if (!type2.IsValueType)
					{
						num = 2;
						break;
					}
					goto IL_00c3;
				case 9:
					flag = obj.Equals(obj2);
					goto IL_015f;
				case 5:
					type2 = obj.GetType();
					num = ((type2 != obj2.GetType()) ? 4 : 1);
					break;
				default:
					num2 = expr.IndexOf((char)(58));
					num = ((num2 <= 0) ? 6 : 8);
					break;
				case 3:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] changed 字段不存在: {0}"), (string)(text))));
					return null;
				case 8:
					text = expr.Substring(0, num2).Trim();
					result = expr.Substring(num2 + (1));
					obj = ((EffectDescContext)(curCtx)).ResolvePath((string)(text));
					obj2 = ((EffectDescContext)(nextCtx)).ResolvePath((string)(text));
					num = ((obj == null || obj2 == null) ? 3 : 5);
					break;
				case 0:
					flag = obj.ToString() == obj2.ToString();
					goto IL_015f;
				case 6:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] changed 格式错误（应为 changed:路径:文案）: {0}"), (string)(expr))));
					return null;
				case 2:
					if (obj is string)
					{
						goto IL_00c3;
					}
					num = 0;
					break;
				case 4:
					{
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						goto IL_015f;
					}
					IL_015f:
					if (!flag)
					{
						return result;
					}
					return string.Empty;
					IL_00c3:
					num = 9;
					break;
				}
			}
		}

		private static string EvaluateLinkExpression(string expr, EffectDescContext ctx, EffectDescContext curCtx, EffectDescContext nextCtx, bool isDiff)
		{
			int num = 7;
			string text4 = default;
			string text5 = default;
			object obj3 = default;
			EffectDescContext effectDescContext = default;
			object obj2 = default;
			string text3 = default;
			int num3 = default;
			string text2 = default;
			string[] array = default;
			int num2 = default;
			string text = default;
			object obj = default;
			while (true)
			{
				object obj5;
				EffectDescContext effectDescContext2;
				object obj6;
				string text6;
				switch (num)
				{
				case 15:
				{
					object obj4 = ((EffectDescContext)(ctx)).ResolvePath((string)(text4));
					obj5 = text5;
					effectDescContext2 = ctx;
					obj6 = obj4;
					if (obj6 == null)
					{
						obj3 = obj6;
						effectDescContext = effectDescContext2;
						obj2 = obj5;
						num = 5;
						break;
					}
					goto IL_03fb;
				}
				case 22:
					text3 = num3.ToString();
					goto IL_0223;
				case 14:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] link 等级字段不存在或非法: link:{0}"), (string)(expr))));
					return null;
				case 18:
					text2 = array[0];
					if (text2 != "chess")
					{
						num = 4;
						break;
					}
					goto IL_0199;
				case 16:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] link 类型非法（应为 chess/item/board）: link:{0}"), (string)(expr))));
					return null;
				case 9:
					text6 = ZString.Format((string)("{0}:{1}:{2}"), (string)(text2), (num2), (string)(text3));
					goto IL_040d;
				case 17:
					text3 = null;
					if (array.Length >= 4)
					{
						num = 12;
						break;
					}
					goto IL_0223;
				case 8:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] link 等级段仅 chess 可用: link:{0}"), (string)(expr))));
					return null;
				case 20:
					text = num2.ToString();
					goto IL_02ce;
				case 3:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] link 占位符格式错误（应为 link:类型:路径:文本[:等级]）: link:{0}"), (string)(expr))));
					return null;
				case 12:
					num = ((!(text2 != "chess")) ? 1 : 8);
					break;
				case 0:
					if (text2 != "board")
					{
						num = 16;
						break;
					}
					goto IL_0199;
				case 21:
					text = EffectDescRenderer.EvaluateExpression((string)(text5), (EffectDescContext)(ctx), (EffectDescContext)(curCtx), (EffectDescContext)(nextCtx), ((isDiff ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0126;
				case 10:
					if (!text5.StartsWith("info.", (StringComparison)(4)))
					{
						num = 15;
						break;
					}
					goto IL_014d;
				case 11:
					text6 = ZString.Format((string)("{0}:{1}"), (string)(text2), (num2));
					goto IL_040d;
				case 13:
					if (string.IsNullOrEmpty(text))
					{
						num = 20;
						break;
					}
					goto IL_02ce;
				default:
					array = expr.Split((char)(58), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					num = ((array.Length >= 3) ? 18 : 3);
					break;
				case 5:
					obj5 = obj2;
					effectDescContext2 = effectDescContext;
					obj6 = num2;
					goto IL_03fb;
				case 1:
					num3 = EffectDescRenderer.ConvertToInt((((EffectDescContext)(ctx)).ResolvePath((string)(array[3]))));
					num = ((num3 > 0) ? 22 : 14);
					break;
				case 6:
					text4 = array[1];
					num2 = EffectDescRenderer.ConvertToInt((((EffectDescContext)(ctx)).ResolvePath((string)(text4))));
					text5 = array[2];
					if (!text5.StartsWith("effect.", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 10;
						break;
					}
					goto IL_014d;
				case 4:
					if (text2 != "item")
					{
						num = 0;
						break;
					}
					goto IL_0199;
				case 19:
					text = EffectDescResolverRegistry.Resolve((string)(obj2), (EffectDescContext)(effectDescContext), (obj3));
					goto IL_0126;
				case 2:
					{
						return EffectDescResolverRegistry.ResolveLink((string)(obj), (string)(text));
					}
					IL_040d:
					obj = text6;
					num = 2;
					break;
					IL_03fb:
					obj3 = obj6;
					effectDescContext = effectDescContext2;
					obj2 = obj5;
					num = 19;
					break;
					IL_014d:
					num = 21;
					break;
					IL_0199:
					num = 6;
					break;
					IL_0126:
					num = 13;
					break;
					IL_0223:
					num = ((text3 == null) ? 11 : 9);
					break;
					IL_02ce:
					num = 17;
					break;
				}
			}
		}

		private static bool IsFieldPath(string expr)
		{
						goto __obf_state_2412_default;
			__obf_state_2412_default:
				if (!expr.StartsWith("effect.", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					goto __obf_state_2412_2;
				}
				goto IL_00bf;
			__obf_state_2412_5:
				if (!expr.StartsWith("effect[", (StringComparison)(4)))
				{
					goto __obf_state_2412_1;
				}
				goto IL_00bf;
			__obf_state_2412_2:
				if (!expr.StartsWith("info.", (StringComparison)(4)))
				{
					goto __obf_state_2412_5;
				}
				goto IL_00bf;
			__obf_state_2412_4:
				return expr.StartsWith("trigger.", (StringComparison)(4));
			__obf_state_2412_1:
				if (!expr.StartsWith("info[", (StringComparison)(4)))
				{
					goto __obf_state_2412_4;
				}
				goto IL_00bf;
			__obf_state_2412_0:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_00bf:
				goto __obf_state_2412_0;


		}

		private static int? ResolveSubtract(string expr, EffectDescContext ctx)
		{
			int? num3 = default;
			int num4 = default;
			int? num2 = default;
						goto __obf_state_2413_default;
			__obf_state_2413_6:
				if (!num3.HasValue)
				{
					goto IL_009a;
				}
				goto __obf_state_2413_0;
			__obf_state_2413_1:
				if (expr.IndexOf((char)(45), num4 + (1)) < ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_2413_2;
				}
				goto IL_008e;
			__obf_state_2413_2:
				num2 = EffectDescRenderer.ResolveNumericPath((string)(expr.Substring(ExprUtility.Multiply((-1691519837), (0)), num4).Trim()), (EffectDescContext)(ctx));
				num3 = EffectDescRenderer.ResolveNumericPath((string)(expr.Substring(num4 + (1)).Trim()), (EffectDescContext)(ctx));
				if (num2.HasValue)
				{
					goto __obf_state_2413_6;
				}
				goto IL_009a;
			__obf_state_2413_4:
				Log.Error((string)(ZString.Format((string)("[EffectDesc] 减法占位符格式错误（应为 路径-路径）: {0}"), (string)(expr))));
				return null;
			__obf_state_2413_3:
				return null;
			__obf_state_2413_default:
				num4 = expr.IndexOf((char)(45));
				if (num4 > 0)
				{
					goto __obf_state_2413_1;
				}
				goto IL_008e;
			__obf_state_2413_0:
				{
					return num2.Value - num3.Value;
				}
			IL_009a:
				goto __obf_state_2413_3;
			IL_008e:
				goto __obf_state_2413_4;


		}

		private static int? ResolveNumericPath(string path, EffectDescContext ctx)
		{
			int num = 3;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj = ((EffectDescContext)(ctx)).ResolvePath((string)(path));
					num = ((obj != null) ? 2 : 4);
					break;
				default:
					num = ((!EffectDescRenderer.IsFieldPath((string)(path))) ? 1 : 0);
					break;
				case 1:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 减法两侧必须是 effect./info./trigger. 路径: {0}"), (string)(path))));
					return null;
				case 4:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 字段不存在: {0}"), (string)(path))));
					return null;
				case 2:
					return EffectDescRenderer.ConvertToInt((obj));
				}
			}
		}

		private static int ConvertToInt(object value)
		{
			int num = ((value == null) ? 2 : 4);
			Enum obj = default;
			int result = default;
			int result3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					return Convert.ToInt32(obj);
				default:
					num = ((value is int) ? 0 : 6);
					continue;
				case 0:
					result = (int)value;
					num = 8;
					continue;
				case 2:
					return 0;
				case 3:
					return result3;
				case 7:
					num2 = 0;
					break;
				case 8:
					return result;
				case 5:
				{
					if (int.TryParse(value.ToString(), out var result2))
					{
						num2 = result2;
						break;
					}
					num = 7;
					continue;
				}
				case 6:
					obj = value as Enum;
					num = ((obj != null) ? 1 : 5);
					continue;
				}
				result3 = num2;
				num = 3;
			}
		}
	}
}
