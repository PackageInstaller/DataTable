namespace VGame.Function.NewbieGuide
{
	public sealed class GuideIndexSource
	{
		private readonly Dictionary<int, GuideIndexEntry> _entries = new Dictionary<int, GuideIndexEntry>();

		private readonly List<GuideIndexEntry> _list = new List<GuideIndexEntry>();

		private bool _built;

		public void Rebuild()
		{
			int num = 0;
			Tables tables2 = default;
			TbNewbieGuideConf tbNewbieGuideConf = default;
			object obj4 = default;
			object obj = default;
			GuideIndexEntry guideIndexEntry = default;
			CNewbieGuideConf current = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 1:
					obj2 = ((Tables)(tables2)).TbNewbieGuideConf;
					goto IL_00c3;
				case 4:
					obj3 = ((TbNewbieGuideConf)(tbNewbieGuideConf)).DataList;
					goto IL_00d1;
				case 5:
					if (obj4 != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					obj2 = null;
					goto IL_00c3;
				case 3:
					tbNewbieGuideConf = (TbNewbieGuideConf)obj;
					if (tbNewbieGuideConf == null)
					{
						obj3 = null;
						goto IL_00d1;
					}
					num = 4;
					continue;
				default:
				{
					_entries.Clear();
					_list.Clear();
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 2;
					}
					else
					{
						tables2 = tables;
						num = 1;
					}
					continue;
				}
				case 6:
					{
						List<CNewbieGuideConf>.Enumerator enumerator = ((TbNewbieGuideConf)(tbNewbieGuideConf)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0177:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										guideIndexEntry = GuideIndexSource.Build((CNewbieGuideConf)(current));
										if (_entries.TryAdd(guideIndexEntry.GuideId, guideIndexEntry))
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										_list.Add(guideIndexEntry);
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00f9;
									}
									goto IL_0177;
									continue;
									end_IL_00f9:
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
						break;
					}
					IL_00c3:
					obj = obj2;
					num = 3;
					continue;
					IL_00d1:
					obj4 = obj3;
					num = 5;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			_built = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public IReadOnlyList<GuideIndexEntry> GetAllEntries()
		{
						goto __obf_state_186_default;
			__obf_state_186_default:
				if (!_built)
				{
					goto __obf_state_186_2;
				}
				goto IL_0024;
			__obf_state_186_2:
				((GuideIndexSource)(this)).Rebuild();
				goto IL_0024;
			__obf_state_186_1:
				{
					return _list;
				}
			IL_0024:
				goto __obf_state_186_1;


		}

		public GuideIndexEntry GetEntry(int guideId)
		{
						goto __obf_state_187_default;
			__obf_state_187_2:
				{
					if (!_entries.TryGetValue(guideId, out var value))
					{
						return null;
					}
					return value;
				}
			__obf_state_187_default:
				if (!_built)
				{
					goto __obf_state_187_0;
				}
				goto IL_0022;
			__obf_state_187_0:
				{
					((GuideIndexSource)(this)).Rebuild();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_187_2;


		}

		private static GuideIndexEntry Build(CNewbieGuideConf cfg)
		{
			int num = 0;
			GuideIndexEntry guideIndexEntry = default;
			EGuideTriggerType key = default;
			GuideTriggerBase current = default;
			while (true)
			{
				switch (num)
				{
				default:
					guideIndexEntry = new GuideIndexEntry
					{
						GuideId = ((CNewbieGuideConf)(cfg)).GuideId,
						Priority = ((CNewbieGuideConf)(cfg)).Priority,
						MutexGroup = ((CNewbieGuideConf)(cfg)).MutexGroup,
						BitSet = ((CNewbieGuideConf)(cfg)).BitSet,
						Desc = ((CNewbieGuideConf)(cfg)).Desc
					};
					if (((CNewbieGuideConf)(cfg)).TriggerList != null)
					{
						goto IL_0021;
					}
					break;
				case 1:
				{
					List<GuideTriggerBase>.Enumerator enumerator = ((CNewbieGuideConf)(cfg)).TriggerList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_010b:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 2:
									key = GuideIndexSource.TypeOf((GuideTriggerBase)(current));
									num = (guideIndexEntry.TriggerMap.ContainsKey(key) ? 0 : 1);
									continue;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_00b1;
								case 1:
									guideIndexEntry.TriggerMap.Add(key, current);
									break;
								case 0:
									guideIndexEntry.TriggerMap[key] = current;
									break;
								}
								goto IL_010b;
								continue;
								end_IL_00b1:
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
					break;
				}
				}
				break;
				IL_0021:
				num = 1;
			}
			return guideIndexEntry;
		}

		public static EGuideTriggerType TypeOf(GuideTriggerBase trigger)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!(trigger is GuideNotifyTrigger)) ? 6 : 5);
					break;
				default:
					num = ((trigger is StoryFinishedTrigger) ? 7 : 4);
					break;
				case 7:
					return (EGuideTriggerType)(1);
				case 4:
					if (!(trigger is UIOpenTweenFinishedTrigger))
					{
						num = 8;
						break;
					}
					return (EGuideTriggerType)2;
				case 0:
					if (trigger is FunctionUnlockTrigger)
					{
						return (EGuideTriggerType)6;
					}
					num = 1;
					break;
				case 5:
					return (EGuideTriggerType)ExprUtility.Add((2018297415), (-2018297411));
				case 1:
					if (!(trigger is GuideFinishedTrigger))
					{
						num = 2;
						break;
					}
					return (EGuideTriggerType)3;
				case 8:
					if (!(trigger is UICloseTweenFinishedTrigger))
					{
						num = 0;
						break;
					}
					return (EGuideTriggerType)5;
				case 6:
					return (EGuideTriggerType)(0);
				}
			}
		}
	}
}
