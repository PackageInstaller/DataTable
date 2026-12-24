namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Status)]
	public class CultivationCharacterStatusChecker : CultivationCharacterPropertyChecker<CultivationCharacterStatusChangeInfo, Evt_CultivationCharacterStatusesChanged>, ICultivationEffectInspectorBinder
	{
		private readonly List<cfg.ip_character.IPCharacterEnum> ChangedCharacters = new List<cfg.ip_character.IPCharacterEnum>();

		public ICultivationEffectInspector EffectInspector { get; set; }

		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 2;
			Dictionary<int, CultivationCharacterStatusData> dictionary = default;
			HashSet<int> hashSet = default;
			ICultivationEffectInspector cultivationEffectInspector = default;
			CultivationCharacterStatusData current3 = default;
			CultivationCharacterStatusData value = default;
			CultivationCharacterStatusData current4 = default;
			ICultivationEffectInspector cultivationEffectInspector3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).StatusList == null)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasStatus)
					{
						return;
					}
					num = 0;
					break;
				case 1:
				{
					List<CultivationCharacterStatusData> list = ServerDataConverter.ToSortedList((IEnumerable<ZoneCultivateCharacterStatusInfo>)(((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).StatusList), (Func<ZoneCultivateCharacterStatusInfo, CultivationCharacterStatusData>)(new Func<ZoneCultivateCharacterStatusInfo, CultivationCharacterStatusData>(CultivationScriptComponentSystem.GetStatusDataFromServer)), (Comparer<CultivationCharacterStatusData>)(CultivationScriptComponentSystem.GetDefaultStatusComparer()));
					List<CultivationCharacterStatusData> list2 = new List<CultivationCharacterStatusData>();
					List<CultivationCharacterStatusData> list3 = new List<CultivationCharacterStatusData>();
					List<CultivationCharacterStatusData> list4 = new List<CultivationCharacterStatusData>();
					PooledObject<Dictionary<int, CultivationCharacterStatusData>> pooledObject = DictionaryPool<int, CultivationCharacterStatusData>.Get(out *(Dictionary<int, CultivationCharacterStatusData>*)((UIntPtr)(&dictionary)));
					try
					{
						switch (0)
						{
						}
						PooledObject<HashSet<int>> pooledObject2 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
						try
						{
							switch (0)
							{
							}
							List<CultivationCharacterStatusData>.Enumerator enumerator = prevCharacter.Statuses.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0126:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0101;
											}
											num = 1;
											continue;
										}
										CultivationCharacterStatusData current = enumerator.Current;
										dictionary[current.ID] = current;
										goto IL_0126;
										continue;
										end_IL_0101:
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
							}
							enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01b8:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_01a7;
											}
											num = 0;
											continue;
										}
										CultivationCharacterStatusData current2 = enumerator.Current;
										((HashSet<int>)(hashSet)).Add((current2.ID));
										goto IL_01b8;
										continue;
										end_IL_01a7:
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
							}
							enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02bd:
									num = 6;
									while (true)
									{
										switch (num)
										{
										case 2:
											((ICultivationEffectInspector)(cultivationEffectInspector)).Validate((CultivationEffectSourceType)(1), (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP), (IEnumerable<CultivationEffectData>)(current3.EffectList));
											break;
										case 4:
											if (!((CultivationCharacterStatusData)(value)).Equals((CultivationCharacterStatusData)(current3)))
											{
												num = 3;
												continue;
											}
											break;
										case 0:
											break;
										case 3:
											list4.Add(current3);
											break;
										case 5:
										{
											list2.Add(current3);
											ICultivationEffectInspector cultivationEffectInspector2 = ((CultivationCharacterStatusChecker)(this)).EffectInspector;
											if (cultivationEffectInspector2 == null)
											{
												cultivationEffectInspector = cultivationEffectInspector2;
												num = 0;
											}
											else
											{
												cultivationEffectInspector = cultivationEffectInspector2;
												num = 2;
											}
											continue;
										}
										case 6:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0254;
											}
											num = 1;
											continue;
										default:
											current3 = enumerator.Current;
											num = ((!dictionary.TryGetValue(current3.ID, out value)) ? 5 : 4);
											continue;
										}
										goto IL_02bd;
										continue;
										end_IL_0254:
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
							}
							enumerator = prevCharacter.Statuses.GetEnumerator();
							try
							{
								while (true)
								{
									IL_041f:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
										{
											list3.Add(current4);
											ICultivationEffectInspector cultivationEffectInspector4 = ((CultivationCharacterStatusChecker)(this)).EffectInspector;
											if (cultivationEffectInspector4 == null)
											{
												cultivationEffectInspector3 = cultivationEffectInspector4;
												num = 2;
											}
											else
											{
												cultivationEffectInspector3 = cultivationEffectInspector4;
												num = 3;
											}
											continue;
										}
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_03b7;
											}
											num = 4;
											continue;
										default:
											current4 = enumerator.Current;
											if (!((HashSet<int>)(hashSet)).Contains((current4.ID)))
											{
												num = 0;
												continue;
											}
											break;
										case 2:
											break;
										case 3:
											((ICultivationEffectInspector)(cultivationEffectInspector3)).Validate((CultivationEffectSourceType)(1), (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP), (IEnumerable<CultivationEffectData>)(current4.EffectList));
											break;
										}
										goto IL_041f;
										continue;
										end_IL_03b7:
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
							}
							List<CultivationCharacterStatusChangeInfo> changeInfos = ChangeInfos;
							CultivationCharacterStatusChangeInfo item = default;
							((CultivationCharacterStatusChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
							((CultivationCharacterStatusChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
							((CultivationCharacterStatusChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
							item.AddedStatuses = list2;
							item.RemovedStatuses = list3;
							item.UpdatedStatuses = list4;
							changeInfos.Add(item);
							ChangedCharacters.Add(prevCharacter.IP);
							prevCharacter.Statuses = list;
							((DungeonComponent)(((Entity)(((CultivationCharacterPropertyChecker<CultivationCharacterStatusChangeInfo, Evt_CultivationCharacterStatusesChanged>)(this)).Owner)).DungeonComp())).UpdateCharacterStatusSkills((cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP), (List<CultivationStatusDungeonData>)(CultivationBattleComponentSystem.GetCultivationStatusDungeonData((List<CultivationCharacterStatusData>)(list))));
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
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

		public override void Dispose()
		{
			((CultivationCharacterPropertyChecker<CultivationCharacterStatusChangeInfo, Evt_CultivationCharacterStatusesChanged>)(this)).Dispose();
			ChangedCharacters.Clear();
			((CultivationCharacterStatusChecker)(this)).EffectInspector = (ICultivationEffectInspector)(null);
		}
	}
}
