namespace VGame.Battle.Model
{
	public sealed class EffectDescContext
	{
		public const string DefaultMissingDesc = "暂无描述";

		private static readonly PropertyInfo[] _wrappedInfoMembers = EffectDescContext.BuildWrappedInfoMembers();

		public string EffectType { get; private set; }

		public cfg.CommonEffect.CultivationEffectBase SourceEffect { get; private set; }

		public cfg.CommonEffect.CCultivationEffectInfo WrappedInfo { get; private set; }

		public cfg.CommonEffect.CultivationEffectBase InnerEffect { get; private set; }

		public cfg.Assist.CAssistEffectTriggerCfg Trigger { get; private set; }

		public List<EffectDescContext> OverrideContexts { get; private set; }

		public bool IsOverrideMode => ((EffectDescContext)(this)).OverrideContexts != null;

		public static EffectDescContext Normalize(cfg.CommonEffect.CultivationEffectBase effect, cfg.Assist.CAssistEffectTriggerCfg trigger = null)
		{
			int num = 0;
			EffectDescContext effectDescContext4 = default;
			cfg.CommonEffect.AddStatusEffetInfo addStatusEffetInfo = default;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo = default;
			EffectDescContext effectDescContext2 = default;
			EffectDescContext effectDescContext6 = default;
			object obj2 = default;
			while (true)
			{
				EffectDescContext effectDescContext;
				object obj;
				switch (num)
				{
				case 6:
				{
					((EffectDescContext)(effectDescContext4)).WrappedInfo = (cfg.CommonEffect.CCultivationEffectInfo)(EffectDescContext.ResolveWrappedInfo((cfg.CommonEffect.AddStatusEffetInfo)(addStatusEffetInfo), (0)));
					EffectDescContext effectDescContext5 = effectDescContext4;
					cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo2 = ((EffectDescContext)(effectDescContext4)).WrappedInfo;
					if (cCultivationEffectInfo2 == null)
					{
						cCultivationEffectInfo = cCultivationEffectInfo2;
						effectDescContext2 = effectDescContext5;
						num = 1;
					}
					else
					{
						cCultivationEffectInfo = cCultivationEffectInfo2;
						effectDescContext2 = effectDescContext5;
						num = 3;
					}
					continue;
				}
				case 2:
					((EffectDescContext)(effectDescContext4)).InnerEffect = (cfg.CommonEffect.CultivationEffectBase)(effect);
					((EffectDescContext)(effectDescContext4)).EffectType = (string)(EffectDescContext.GetEffectTypeName((cfg.CommonEffect.CultivationEffectBase)(effect)));
					break;
				case 4:
					addStatusEffetInfo = effect as cfg.CommonEffect.AddStatusEffetInfo;
					num = ((addStatusEffetInfo == null) ? 2 : 6);
					continue;
				case 5:
					((EffectDescContext)(effectDescContext6)).InnerEffect = (cfg.CommonEffect.CultivationEffectBase)(obj2);
					((EffectDescContext)(effectDescContext4)).EffectType = (string)(EffectDescContext.GetEffectTypeName((cfg.CommonEffect.CultivationEffectBase)(((EffectDescContext)(effectDescContext4)).InnerEffect)));
					break;
				case 1:
					effectDescContext = effectDescContext2;
					obj = null;
					goto IL_014e;
				default:
				{
					EffectDescContext effectDescContext3 = new EffectDescContext();
					((EffectDescContext)(effectDescContext3)).SourceEffect = (cfg.CommonEffect.CultivationEffectBase)(effect);
					((EffectDescContext)(effectDescContext3)).Trigger = (cfg.Assist.CAssistEffectTriggerCfg)(trigger);
					effectDescContext4 = effectDescContext3;
					if (effect != null)
					{
						num = 4;
						continue;
					}
					return effectDescContext4;
				}
				case 3:
					{
						effectDescContext = effectDescContext2;
						obj = ((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).Effect;
						goto IL_014e;
					}
					IL_014e:
					obj2 = obj;
					effectDescContext6 = effectDescContext;
					num = 5;
					continue;
				}
				break;
			}
			return effectDescContext4;
		}

		public static EffectDescContext NormalizeOverride(List<cfg.CommonEffect.CultivationEffectBase> effects, cfg.Assist.CAssistEffectTriggerCfg trigger = null)
		{
			int num = 0;
			EffectDescContext effectDescContext = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EffectDescContext effectDescContext2 = new EffectDescContext();
					((EffectDescContext)(effectDescContext2)).OverrideContexts = (List<EffectDescContext>)(new List<EffectDescContext>());
					((EffectDescContext)(effectDescContext2)).Trigger = (cfg.Assist.CAssistEffectTriggerCfg)(trigger);
					effectDescContext = effectDescContext2;
					if (effects == null)
					{
						return effectDescContext;
					}
					break;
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
									return effectDescContext;
								}
								break;
							}
							cfg.CommonEffect.CultivationEffectBase current = enumerator.Current;
							((EffectDescContext)(effectDescContext)).OverrideContexts.Add(EffectDescContext.Normalize((cfg.CommonEffect.CultivationEffectBase)(current), (cfg.Assist.CAssistEffectTriggerCfg)(trigger)));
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

		public unsafe object ResolvePath(string path)
		{
			EffectDescContext effectDescContext = default;
			return ((EffectDescContext)(this)).ResolvePath((string)(path), out effectDescContext);
		}

		public unsafe object ResolvePath(string path, out EffectDescContext resolvedContext)
		{
			int num = 9;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					return ((EffectDescContext)(this)).Trigger;
				case 7:
					return ((EffectDescContext)(this)).WrappedInfo;
				case 14:
					return ((EffectDescContext)(this)).ResolveIndexPath((string)(path), out resolvedContext);
				case 3:
					if (!path.StartsWith("effect[", (StringComparison)(4)))
					{
						num = 12;
						continue;
					}
					goto IL_01e9;
				case 6:
					if (path.StartsWith("effect.", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 2;
						continue;
					}
					return null;
				case 10:
					num = ((!(path == "trigger")) ? 1 : 11);
					continue;
				case 2:
					text = path.Substring("effect.".Length);
					num = (text.StartsWith("Effect.", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) ? 17 : 5);
					continue;
				case 1:
					num = ((!path.StartsWith("trigger.", (StringComparison)(4))) ? 15 : 13);
					continue;
				case 15:
					num = ((!path.StartsWith("info.", (StringComparison)(4))) ? 6 : 16);
					continue;
				case 13:
					return ((EffectDescContext)(this)).ResolveMemberPath((((EffectDescContext)(this)).Trigger), (string)(path.Substring("trigger.".Length)));
				case 4:
					num = ((path == "info") ? 7 : 10);
					continue;
				case 16:
					return ((EffectDescContext)(this)).ResolveMemberPath((((EffectDescContext)(this)).WrappedInfo), (string)(path.Substring("info.".Length)));
				case 8:
					num = ((!(path == "effect")) ? 4 : 0);
					continue;
				case 5:
					return ((EffectDescContext)(this)).ResolveMemberPath((((EffectDescContext)(this)).FindFieldHost((string)(text))), (string)(text));
				case 12:
					if (!path.StartsWith("info[", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 8;
						continue;
					}
					goto IL_01e9;
				case 0:
					return ((EffectDescContext)(this)).InnerEffect;
				case 17:
					{
						return ((EffectDescContext)(this)).ResolveMemberPath((((EffectDescContext)(this)).InnerEffect), (string)(text.Substring("Effect.".Length)));
					}
					IL_01e9:
					num = 14;
					continue;
				}
				resolvedContext = this;
				if (!string.IsNullOrEmpty(path))
				{
					num = 3;
					continue;
				}
				return null;
			}
		}

		private unsafe object ResolveIndexPath(string path, out EffectDescContext resolvedContext)
		{
			int num = 0;
			int num2 = default;
			object obj = default;
			EffectDescContext effectDescContext = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 != path.Length)
					{
						num = 5;
						continue;
					}
					return obj;
				case 1:
					obj = ((EffectDescContext)(effectDescContext)).InnerEffect;
					goto IL_008d;
				case 2:
					obj = ((EffectDescContext)(effectDescContext)).WrappedInfo;
					goto IL_008d;
				case 3:
					num = (path.StartsWith("info[", (StringComparison)(4)) ? 2 : 1);
					continue;
				case 5:
					{
						return ((EffectDescContext)(this)).ResolveMemberPath((obj), (string)(path.Substring(num2 + (1))));
					}
					IL_008d:
					num = 4;
					continue;
				}
				effectDescContext = (resolvedContext = ((EffectDescContext)(this)).ResolveIndexedContext((string)(path), out num2));
				if (effectDescContext != null)
				{
					num = 3;
					continue;
				}
				return null;
			}
		}

		private unsafe EffectDescContext ResolveIndexedContext(string path, out int suffixStart)
		{
			int num = 1;
			int num4 = default;
			cfg.CommonEffect.AddStatusEffetInfo addStatusEffetInfo = default;
			ref int reference2 = default;
			int num5 = default;
			ref int reference3 = default;
			int num3 = default;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo = default;
			EffectDescContext effectDescContext = default;
			while (true)
			{
				ref int reference;
				int num2;
				switch (num)
				{
				case 16:
					if (path[suffixStart] == ExprUtility.Multiply((1411663061), (-10385297)))
					{
						num = 18;
						continue;
					}
					goto IL_038b;
				case 9:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 下标路径后缀非法: {0}"), (string)(path))));
					return null;
				case 19:
					if (num4 >= EffectDescContext.GetWrappedInfoCount((cfg.CommonEffect.AddStatusEffetInfo)(addStatusEffetInfo)))
					{
						goto IL_0171;
					}
					num = 20;
					continue;
				case 0:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 外层下标非法或未处于 override 模式: {0}"), (string)(path))));
					return null;
				case 18:
					if (EffectDescContext.ConsumeIndex((string)(path), ref suffixStart, out num4))
					{
						num = 21;
						continue;
					}
					goto IL_0171;
				default:
					if (!path.StartsWith("info[", (StringComparison)(4)))
					{
						reference2 = ref suffixStart;
						num = 4;
					}
					else
					{
						reference2 = ref suffixStart;
						num = 15;
					}
					continue;
				case 14:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 套壳内部效果不存在: {0}"), (string)(path))));
					return null;
				case 4:
					reference = ref reference2;
					num2 = 6;
					goto IL_041a;
				case 10:
					if (EffectDescContext.ConsumeIndex((string)(path), ref suffixStart, out num5))
					{
						num = 8;
						continue;
					}
					goto IL_017d;
				case 3:
					reference3 = num3;
					if (((EffectDescContext)(this)).OverrideContexts != null)
					{
						num = 10;
						continue;
					}
					goto IL_017d;
				case 6:
					if (suffixStart < path.Length)
					{
						num = 11;
						continue;
					}
					break;
				case 8:
					if (num5 >= ((EffectDescContext)(this)).OverrideContexts.Count)
					{
						goto IL_017d;
					}
					num = 5;
					continue;
				case 7:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 套壳内部效果不存在: {0}"), (string)(path))));
					return null;
				case 23:
				{
					EffectDescContext effectDescContext2 = new EffectDescContext();
					((EffectDescContext)(effectDescContext2)).SourceEffect = (cfg.CommonEffect.CultivationEffectBase)(addStatusEffetInfo);
					((EffectDescContext)(effectDescContext2)).WrappedInfo = (cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo);
					((EffectDescContext)(effectDescContext2)).InnerEffect = (cfg.CommonEffect.CultivationEffectBase)(((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).Effect);
					((EffectDescContext)(effectDescContext2)).EffectType = (string)(EffectDescContext.GetEffectTypeName((cfg.CommonEffect.CultivationEffectBase)(((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).Effect)));
					effectDescContext = effectDescContext2;
					goto IL_01d2;
				}
				case 2:
					if (((EffectDescContext)(effectDescContext)).InnerEffect == null)
					{
						goto IL_010b;
					}
					goto IL_038b;
				case 5:
					effectDescContext = ((EffectDescContext)(this)).OverrideContexts[num5];
					if (suffixStart < path.Length)
					{
						num = 16;
						continue;
					}
					goto IL_038b;
				case 17:
					Log.Error((string)(ZString.Format((string)("[EffectDesc] 套壳内部下标非法或目标不是套壳: {0}"), (string)(path))));
					return null;
				case 21:
					addStatusEffetInfo = ((EffectDescContext)(effectDescContext)).SourceEffect as cfg.CommonEffect.AddStatusEffetInfo;
					if (addStatusEffetInfo != null)
					{
						num = 19;
						continue;
					}
					goto IL_0171;
				case 15:
					reference = ref reference2;
					num2 = 4;
					goto IL_041a;
				case 12:
					if (((EffectDescContext)(effectDescContext)).WrappedInfo != null)
					{
						num = 2;
						continue;
					}
					goto IL_010b;
				case 22:
					cCultivationEffectInfo = EffectDescContext.ResolveWrappedInfo((cfg.CommonEffect.AddStatusEffetInfo)(addStatusEffetInfo), (num4));
					if (cCultivationEffectInfo != null)
					{
						num = 13;
						continue;
					}
					goto IL_03d3;
				case 20:
					if (num4 > 0)
					{
						num = 22;
						continue;
					}
					goto IL_01d2;
				case 11:
					if (path[suffixStart] != (46))
					{
						num = 9;
						continue;
					}
					break;
				case 13:
					{
						if (((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).Effect != null)
						{
							num = 23;
							continue;
						}
						goto IL_03d3;
					}
					IL_041a:
					num3 = num2;
					reference3 = ref reference;
					num = 3;
					continue;
					IL_03d3:
					num = 7;
					continue;
					IL_038b:
					num = 6;
					continue;
					IL_010b:
					num = 14;
					continue;
					IL_01d2:
					num = 12;
					continue;
					IL_0171:
					num = 17;
					continue;
					IL_017d:
					num = 0;
					continue;
				}
				break;
			}
			return effectDescContext;
		}

		private static bool ConsumeIndex(string path, ref int pos, out int index)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num2 < path.Length)
					{
						num = 13;
						break;
					}
					goto IL_0165;
				case 8:
					num = (((num3 += ExprUtility.Xor((-2097817526), (-2097817525))) > 6) ? 1 : 12);
					break;
				default:
					index = ExprUtility.Multiply((-1691519837), (0));
					if (pos < path.Length)
					{
						num = 10;
						break;
					}
					goto IL_005f;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					if (path[num2] >= (2107430259 ^ 0x7D9CD543))
					{
						num = 4;
						break;
					}
					goto IL_0165;
				case 1:
					return (byte)(0) != 0;
				case 11:
					if (num2 < path.Length)
					{
						num = 3;
						break;
					}
					goto IL_011f;
				case 2:
					return (byte)(0) != 0;
				case 10:
					if (path[pos] != 91)
					{
						goto IL_005f;
					}
					num = 9;
					break;
				case 9:
					num2 = ExprUtility.Add((pos), (ExprUtility.Xor((-2097817526), (-2097817525))));
					num3 = 0;
					goto IL_01af;
				case 3:
					if (path[num2] == 93)
					{
						num = 5;
						break;
					}
					goto IL_011f;
				case 4:
					if (path[num2] <= 57)
					{
						num = 8;
						break;
					}
					goto IL_0165;
				case 12:
					index = ExprUtility.Add((index * ExprUtility.Add((-201418147), (201418157))), (ExprUtility.Subtract((path[num2]), (ExprUtility.Xor((2107430259), (2107430211))))));
					num2 += 1;
					goto IL_01af;
				case 5:
					{
						pos = ExprUtility.Add((num2), (1));
						return (byte)(1) != 0;
					}
					IL_005f:
					num = 7;
					break;
					IL_01af:
					num = 6;
					break;
					IL_011f:
					num = 2;
					break;
					IL_0165:
					if (num3 != 0)
					{
						num = 11;
						break;
					}
					goto IL_011f;
				}
			}
		}

		private object ResolveMemberPath(object root, string path)
		{
			if (root != null)
			{
				int num = 5;
				string text = default;
				int result = default;
				IList list = default;
				object obj = default;
				int num3 = default;
				string[] array = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						Log.Error((string)(ZString.Format((string)("[EffectDesc] 段内下标非法: {0}"), (string)(text))));
						return null;
					case 8:
						num = ((text[text.Length - (1)] != 93) ? 10 : 14);
						continue;
					case 0:
						if (result >= 0)
						{
							num = 6;
							continue;
						}
						goto IL_0227;
					case 6:
						if (result >= list.Count)
						{
							goto IL_0227;
						}
						num = 9;
						continue;
					case 9:
						obj = list[result];
						goto IL_00b2;
					case 2:
						Log.Error((string)(ZString.Format((string)("[EffectDesc] 段内下标越界或目标不是 list: {0}"), (string)(text))));
						return null;
					case 11:
						if (num3 < array.Length)
						{
							num = 7;
							continue;
						}
						return obj;
					case 4:
						obj = EffectDescContext.GetMemberValue((obj), (string)(text.Substring(ExprUtility.Multiply((-1691519837), (0)), num2)));
						list = obj as IList;
						if (list != null)
						{
							num = 0;
							continue;
						}
						goto IL_0227;
					case 12:
						obj = EffectDescContext.GetMemberValue((obj), (string)(text));
						goto IL_00b2;
					case 7:
						text = array[num3];
						num2 = text.IndexOf((char)(91));
						num = ((num2 > 0) ? 8 : 12);
						continue;
					case 13:
						obj = root;
						array = path.Split((char)ExprUtility.Xor((-1358065151), (-1358065105)), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
						num3 = 0;
						goto IL_01b0;
					case 3:
						num3 += 1;
						goto IL_01b0;
					case 10:
						Log.Error((string)(ZString.Format((string)("[EffectDesc] 段内下标未闭合: {0}"), (string)(text))));
						return null;
					case 14:
						{
							num = (int.TryParse(text.Substring(ExprUtility.Add((num2), (1)), text.Length - num2 - 2), out result) ? 4 : 1);
							continue;
						}
						IL_00b2:
						if (obj != null)
						{
							num = 3;
							continue;
						}
						return null;
						IL_01b0:
						num = 11;
						continue;
						IL_0227:
						num = 2;
						continue;
					}
					if (string.IsNullOrEmpty(path))
					{
						break;
					}
					num = 13;
				}
			}
			return null;
		}

		public bool HasChangeFrom(EffectDescContext other)
		{
			int num = ((other == null) ? 22 : 10);
			int num2 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase3 = default;
			object obj7 = default;
			object obj10 = default;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo2 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase5 = default;
			object obj12 = default;
			cfg.CommonEffect.AddStatusEffetInfo addStatusEffetInfo2 = default;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo = default;
			cfg.CommonEffect.AddStatusEffetInfo addStatusEffetInfo = default;
			int num3 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase2 = default;
			object obj17 = default;
			object obj18 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase7 = default;
			object obj3 = default;
			object obj6 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj15;
				object obj16;
				object obj8;
				object obj13;
				object obj14;
				switch (num)
				{
				case 25:
					num2 = 1;
					goto IL_0253;
				case 8:
				{
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase8 = ((EffectDescContext)(this)).InnerEffect;
					if (cultivationEffectBase8 == null)
					{
						cultivationEffectBase3 = cultivationEffectBase8;
						num = 17;
					}
					else
					{
						cultivationEffectBase3 = cultivationEffectBase8;
						num = 2;
					}
					break;
				}
				case 10:
					num = ((!(((EffectDescContext)(this)).EffectType != ((EffectDescContext)(other)).EffectType)) ? 30 : 11);
					break;
				case 16:
					obj4 = null;
					goto IL_03bc;
				case 30:
					num = (EffectDescContext.IsSameWrappedInfo((cfg.CommonEffect.CCultivationEffectInfo)(((EffectDescContext)(this)).WrappedInfo), (cfg.CommonEffect.CCultivationEffectInfo)(((EffectDescContext)(other)).WrappedInfo)) ? 4 : 18);
					break;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					obj15 = obj7;
					obj16 = null;
					goto IL_0460;
				case 28:
				{
					object obj11 = obj10;
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase4 = ((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo2)).Effect;
					if (cultivationEffectBase4 == null)
					{
						cultivationEffectBase5 = cultivationEffectBase4;
						obj12 = obj11;
						num = 9;
					}
					else
					{
						cultivationEffectBase5 = cultivationEffectBase4;
						obj12 = obj11;
						num = 20;
					}
					break;
				}
				case 2:
					obj8 = cultivationEffectBase3.ToString();
					goto IL_0432;
				case 21:
					addStatusEffetInfo2 = ((EffectDescContext)(other)).SourceEffect as cfg.CommonEffect.AddStatusEffetInfo;
					if (addStatusEffetInfo2 != null)
					{
						num = 24;
						break;
					}
					goto IL_01d9;
				case 14:
					obj13 = obj10;
					obj14 = null;
					goto IL_0406;
				case 23:
					cCultivationEffectInfo = EffectDescContext.ResolveWrappedInfo((cfg.CommonEffect.AddStatusEffetInfo)(addStatusEffetInfo), (num2));
					cCultivationEffectInfo2 = EffectDescContext.ResolveWrappedInfo((cfg.CommonEffect.AddStatusEffetInfo)(addStatusEffetInfo2), (num2));
					if (cCultivationEffectInfo != null)
					{
						num = 13;
						break;
					}
					obj4 = null;
					goto IL_03bc;
				default:
					return (byte)(1) != 0;
				case 9:
					obj13 = obj12;
					obj14 = null;
					goto IL_0406;
				case 24:
					num3 = EffectDescContext.GetWrappedInfoCount((cfg.CommonEffect.AddStatusEffetInfo)(addStatusEffetInfo));
					num = ((num3 == EffectDescContext.GetWrappedInfoCount((cfg.CommonEffect.AddStatusEffetInfo)(addStatusEffetInfo2))) ? 25 : 19);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					if (num2 < num3)
					{
						num = 23;
						break;
					}
					goto IL_01d9;
				case 5:
					obj15 = obj7;
					obj16 = cultivationEffectBase2.ToString();
					goto IL_0460;
				case 29:
					if (!((System.Type)obj17 != (System.Type)obj18))
					{
						num = 15;
						break;
					}
					goto IL_01cd;
				case 4:
					addStatusEffetInfo = ((EffectDescContext)(this)).SourceEffect as cfg.CommonEffect.AddStatusEffetInfo;
					if (addStatusEffetInfo != null)
					{
						num = 21;
						break;
					}
					goto IL_01d9;
				case 26:
					obj4 = cultivationEffectBase7.GetType();
					goto IL_03bc;
				case 13:
				{
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase6 = ((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).Effect;
					if (cultivationEffectBase6 == null)
					{
						cultivationEffectBase7 = cultivationEffectBase6;
						num = 16;
					}
					else
					{
						cultivationEffectBase7 = cultivationEffectBase6;
						num = 26;
					}
					break;
				}
				case 18:
					return (byte)(1) != 0;
				case 17:
					obj8 = null;
					goto IL_0432;
				case 20:
					obj13 = obj12;
					obj14 = cultivationEffectBase5.GetType();
					goto IL_0406;
				case 19:
					return (byte)(1) != 0;
				case 7:
				{
					object obj9 = obj3;
					if (cCultivationEffectInfo2 == null)
					{
						obj10 = obj9;
						num = 14;
					}
					else
					{
						obj10 = obj9;
						num = 28;
					}
					break;
				}
				case 0:
				{
					object obj5 = obj6;
					cfg.CommonEffect.CultivationEffectBase cultivationEffectBase = ((EffectDescContext)(other)).InnerEffect;
					if (cultivationEffectBase == null)
					{
						cultivationEffectBase2 = cultivationEffectBase;
						obj7 = obj5;
						num = 6;
					}
					else
					{
						cultivationEffectBase2 = cultivationEffectBase;
						obj7 = obj5;
						num = 5;
					}
					break;
				}
				case 15:
					if (EffectDescContext.IsSameWrappedInfo((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo), (cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo2)))
					{
						num = 27;
						break;
					}
					goto IL_01cd;
				case 27:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0253;
				case 12:
					{
						return (string)obj != (string)obj2;
					}
					IL_03bc:
					obj3 = obj4;
					num = 7;
					break;
					IL_01d9:
					num = 8;
					break;
					IL_0432:
					obj6 = obj8;
					num = 0;
					break;
					IL_0460:
					obj2 = obj16;
					obj = obj15;
					num = 12;
					break;
					IL_01cd:
					num = 3;
					break;
					IL_0253:
					num = 1;
					break;
					IL_0406:
					obj18 = obj14;
					obj17 = obj13;
					num = 29;
					break;
				}
			}
		}

		private static bool IsSameWrappedInfo(cfg.CommonEffect.CCultivationEffectInfo cur, cfg.CommonEffect.CCultivationEffectInfo next)
		{
			int num = ((cur != null && next != null) ? 0 : 1);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 0:
					num2 = 0;
					goto IL_0069;
				default:
					return cur == next;
				case 4:
					num = ((num2 >= _wrappedInfoMembers.Length) ? 2 : 6);
					break;
				case 6:
				{
					PropertyInfo propertyInfo = _wrappedInfoMembers[num2];
					num = ((!EffectDescContext.IsSameValue((propertyInfo.GetValue(cur)), (propertyInfo.GetValue(next)))) ? 3 : 5);
					break;
				}
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0069;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_0069:
					num = 4;
					break;
				}
			}
		}

		private static bool IsSameValue(object cur, object next)
		{
			int num = ((cur == null || next == null) ? 5 : 4);
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return cur.Equals(next);
				case 6:
					if (!type2.IsValueType)
					{
						num = 0;
						break;
					}
					goto IL_004b;
				case 0:
					if (!(cur is string))
					{
						num = 3;
						break;
					}
					goto IL_004b;
				case 2:
					return (byte)(0) != 0;
				default:
					return cur == next;
				case 4:
					type2 = cur.GetType();
					num = ((!(type2 != next.GetType())) ? 6 : 2);
					break;
				case 3:
					{
						return cur.ToString() == next.ToString();
					}
					IL_004b:
					num = 1;
					break;
				}
			}
		}

		private static PropertyInfo[] BuildWrappedInfoMembers()
		{
			int num = 5;
			PropertyInfo propertyInfo = default;
			PropertyInfo[] array = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					propertyInfo = array[num3];
					if (!(propertyInfo.Name == "Id"))
					{
						num = 6;
						break;
					}
					goto IL_005e;
				default:
					array = typeof(cfg.CommonEffect.CCultivationEffectInfo).GetProperties((BindingFlags)(20));
					num2 = 0;
					num3 = 0;
					goto IL_0067;
				case 6:
					if (!(propertyInfo.Name == "ConditionListSrc"))
					{
						num = 7;
						break;
					}
					goto IL_005e;
				case 7:
					if (!(propertyInfo.Name == "ConditionListSelf"))
					{
						num = 0;
						break;
					}
					goto IL_005e;
				case 4:
					num = ((num3 >= array.Length) ? 8 : 1);
					break;
				case 2:
					num3 += 1;
					goto IL_0067;
				case 0:
					if (propertyInfo.GetIndexParameters().Length == 0)
					{
						num = 3;
						break;
					}
					goto IL_005e;
				case 3:
					array[num2] = propertyInfo;
					num2 += 1;
					goto IL_005e;
				case 8:
					{
						Array.Resize(ref array, num2);
						return array;
					}
					IL_005e:
					num = 2;
					break;
					IL_0067:
					num = 4;
					break;
				}
			}
		}

		public static string GetEffectTypeName(cfg.CommonEffect.CultivationEffectBase effect)
		{
			if (effect == null)
			{
				return string.Empty;
			}
			int num = 2;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ZString.Format((string)("Assist.{0}"), (string)(type2.Name));
				case 1:
					return type2.Name;
				}
				type2 = effect.GetType();
				num = ((!(type2.Namespace == "cfg.Assist")) ? 1 : 0);
			}
		}

		private object FindFieldHost(string fieldName)
		{
			int num = 6;
			int num2 = default;
			object[] array = default;
			int num4 = default;
			string text2 = default;
			int num3 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 7:
					text = fieldName.Substring(0, num2);
					goto IL_01d1;
				case 4:
				{
					object[] array2 = new object[2];
					array2[0] = ((EffectDescContext)(this)).InnerEffect;
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = ((EffectDescContext)(this)).SourceEffect;
					array = array2;
					num4 = 0;
					goto IL_00bf;
				}
				case 1:
					text2 = text2.Substring(0, num3);
					goto IL_00f8;
				case 2:
					obj2 = array[num4];
					if (obj2 != null)
					{
						num = 3;
						break;
					}
					goto IL_00b3;
				case 3:
					if (EffectDescContext.HasMember((obj2), (string)(text2)))
					{
						return obj2;
					}
					goto IL_00b3;
				case 0:
					if (num4 < array.Length)
					{
						num = 2;
						break;
					}
					return null;
				case 8:
					text2 = (string)obj;
					num3 = text2.IndexOf((char)ExprUtility.Multiply((1411663061), (-10385297)));
					if (num3 > 0)
					{
						num = 1;
						break;
					}
					goto IL_00f8;
				case 5:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00bf;
				default:
					{
						num2 = fieldName.IndexOf((char)ExprUtility.Xor((-1358065151), (-1358065105)));
						if (num2 >= 0)
						{
							num = 7;
							break;
						}
						text = fieldName;
						goto IL_01d1;
					}
					IL_00b3:
					num = 5;
					break;
					IL_00f8:
					num = 4;
					break;
					IL_00bf:
					num = 0;
					break;
					IL_01d1:
					obj = text;
					num = 8;
					break;
				}
			}
		}

		private static bool HasMember(object target, string memberName)
		{
			int num = ((target != null) ? 0 : 3);
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					type2 = target.GetType();
					num = ((!(type2.GetProperty(memberName, (BindingFlags)(20)) != null)) ? 1 : 2);
					break;
				case 1:
					return type2.GetField(memberName, (BindingFlags)(20)) != null;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private static int GetWrappedInfoCount(cfg.CommonEffect.AddStatusEffetInfo wrapper)
		{
			int num = 4;
			List<cfg.CommonEffect.CCultivationEffectInfo> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return list2.Count;
				case 0:
					if (((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId.Count <= 0)
					{
						goto IL_004c;
					}
					num = 5;
					break;
				case 2:
					return 0;
				default:
					if (((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId != null)
					{
						num = 0;
						break;
					}
					goto IL_004c;
				case 3:
				{
					List<cfg.CommonEffect.CCultivationEffectInfo> list = ((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId_Ref;
					if (list == null)
					{
						list2 = list;
						num = 2;
					}
					else
					{
						list2 = list;
						num = 1;
					}
					break;
				}
				case 5:
					{
						return ((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId.Count;
					}
					IL_004c:
					num = 3;
					break;
				}
			}
		}

		private static cfg.CommonEffect.CCultivationEffectInfo ResolveWrappedInfo(cfg.CommonEffect.AddStatusEffetInfo wrapper, int index = 0)
		{
			int num = 1;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo3 = default;
			cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo2 = default;
			while (true)
			{
				cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo4;
				cfg.CommonEffect.CCultivationEffectInfo cCultivationEffectInfo;
				switch (num)
				{
				case 0:
					cCultivationEffectInfo4 = ((cfg.CommonEffect.TbCultivationEffectInfo)(((Tables)(CfgManager.tables)).TbCultivationEffectInfo)).GetOrDefault((((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId[index]));
					if (cCultivationEffectInfo4 == null)
					{
						cCultivationEffectInfo3 = cCultivationEffectInfo4;
						num = 5;
						continue;
					}
					goto IL_0194;
				case 2:
					if (index < ((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId.Count)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					return cCultivationEffectInfo2;
				case 4:
					if (((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					return cCultivationEffectInfo3;
				case 5:
					cCultivationEffectInfo4 = cCultivationEffectInfo3;
					Log.Error((string)(ZString.Format((string)("[EffectDesc] TbCultivationEffectInfo 未找到 id={0}"), (((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId[index]))));
					goto IL_0194;
				case 7:
					cCultivationEffectInfo = ((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId_Ref[index];
					if (cCultivationEffectInfo == null)
					{
						cCultivationEffectInfo2 = cCultivationEffectInfo;
						num = 9;
						continue;
					}
					goto IL_017c;
				default:
					if (((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId_Ref != null)
					{
						num = 8;
						continue;
					}
					goto IL_0165;
				case 8:
					if (index < ((cfg.CommonEffect.AddStatusEffetInfo)(wrapper)).EffectId_Ref.Count)
					{
						num = 7;
						continue;
					}
					goto IL_0165;
				case 9:
					{
						cCultivationEffectInfo = cCultivationEffectInfo2;
						Log.Error((string)(ZString.Format((string)("[EffectDesc] 套壳引用效果缺失，内部下标: {0}"), (index))));
						goto IL_017c;
					}
					IL_0165:
					num = 4;
					continue;
					IL_0194:
					cCultivationEffectInfo3 = cCultivationEffectInfo4;
					num = 6;
					continue;
					IL_017c:
					cCultivationEffectInfo2 = cCultivationEffectInfo;
					num = 3;
					continue;
				}
				break;
			}
			return null;
		}

		private static object GetMemberValue(object target, string memberName)
		{
			if (target != null)
			{
				int num = 3;
				System.Type type2 = default;
				FieldInfo fieldInfo = default;
				PropertyInfo property = default;
				while (true)
				{
					switch (num)
					{
					case 1:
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
							num = 2;
						}
						continue;
					}
					case 5:
						return property.GetValue(target);
					case 4:
						return null;
					case 0:
						type2 = target.GetType();
						property = type2.GetProperty(memberName, (BindingFlags)(20));
						num = ((!(property != null)) ? 1 : 5);
						continue;
					case 2:
						return fieldInfo.GetValue(target);
					}
					if (string.IsNullOrEmpty(memberName))
					{
						break;
					}
					num = 0;
				}
			}
			return null;
		}
	}
}
