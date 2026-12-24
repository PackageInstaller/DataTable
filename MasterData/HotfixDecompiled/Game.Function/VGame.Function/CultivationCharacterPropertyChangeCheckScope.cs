namespace VGame.Function
{
	public class CultivationCharacterPropertyChangeCheckScope : IDisposable
	{
		private readonly CultivationCheckerComponent _owner;

		private readonly int _notifyCmdID;

		private readonly CultivationEffectInspector _effectInspector;

		private readonly List<ECultivationCharacterPropertyType> _properties;

		private cfg.ip_character.IPCharacterEnum _cacheEditingIP;

		private int _cacheEditingPosition;

		public CultivationCharacterPropertyChangeCheckScope(CultivationCheckerComponent owner, int notifyCmdID, CultivationEffectInspector effectInspector, ECultivationCharacterPropertyType properties = ECultivationCharacterPropertyType.All)
		{
			_owner = owner;
			_notifyCmdID = notifyCmdID;
			_effectInspector = effectInspector;
			_properties = ((CultivationCharacterPropertyChangeCheckScope)(this)).GetSingleProperties((ECultivationCharacterPropertyType)((int)properties));
			((CultivationCharacterPropertyChangeCheckScope)(this)).Prepare();
		}

		private List<ECultivationCharacterPropertyType> GetSingleProperties(ECultivationCharacterPropertyType properties)
		{
			switch (0)
			{
			default:
			{
				List<ECultivationCharacterPropertyType> list = new List<ECultivationCharacterPropertyType>();
				IEnumerator enumerator = Enum.GetValues(typeof(ECultivationCharacterPropertyType)).GetEnumerator();
				try
				{
					ECultivationCharacterPropertyType eCultivationCharacterPropertyType = default;
					object current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (eCultivationCharacterPropertyType != (ECultivationCharacterPropertyType)-1)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (properties.HasFlag(eCultivationCharacterPropertyType))
								{
									num = 4;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current is ECultivationCharacterPropertyType)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								eCultivationCharacterPropertyType = (ECultivationCharacterPropertyType)current;
								if (eCultivationCharacterPropertyType != ECultivationCharacterPropertyType.None)
								{
									num = 5;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return list;
							case 4:
								list.Add(eCultivationCharacterPropertyType);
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		public unsafe void Prepare()
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			ICultivationCharacterPropertyChecker cultivationCharacterPropertyChecker = default;
			ICultivationEffectInspectorBinder cultivationEffectInspectorBinder = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationCheckerComponent)(_owner)).ScriptComp())).GetEditingCharacter();
					num = ((cultivationCharacterData == null) ? 3 : 1);
					break;
				case 3:
					_cacheEditingIP = (cfg.ip_character.IPCharacterEnum)(0);
					_cacheEditingPosition = -1;
					goto IL_0079;
				case 1:
					_cacheEditingIP = cultivationCharacterData.IP;
					_cacheEditingPosition = cultivationCharacterData.Position;
					goto IL_0079;
				case 0:
					{
						List<ECultivationCharacterPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									default:
									{
										ECultivationCharacterPropertyType current = enumerator.Current;
										if (((CultivationCheckerComponent)(_owner)).TryGetCharacterChecker((ECultivationCharacterPropertyType)((int)current), out *(ICultivationCharacterPropertyChecker*)((UIntPtr)(&cultivationCharacterPropertyChecker))))
										{
											num = 2;
											continue;
										}
										break;
									}
									case 2:
										((ICultivationCharacterPropertyChecker)(cultivationCharacterPropertyChecker)).Prepare();
										cultivationEffectInspectorBinder = cultivationCharacterPropertyChecker as ICultivationEffectInspectorBinder;
										if (cultivationEffectInspectorBinder != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										((ICultivationEffectInspectorBinder)(cultivationEffectInspectorBinder)).EffectInspector = (ICultivationEffectInspector)(_effectInspector);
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
					IL_0079:
					num = 0;
					break;
				}
			}
		}

		public unsafe void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			switch (0)
			{
			default:
			{
				List<ECultivationCharacterPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
				try
				{
					ICultivationCharacterPropertyChecker cultivationCharacterPropertyChecker = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ECultivationCharacterPropertyType current = enumerator.Current;
								if (((CultivationCheckerComponent)(_owner)).TryGetCharacterChecker((ECultivationCharacterPropertyType)((int)current), out *(ICultivationCharacterPropertyChecker*)((UIntPtr)(&cultivationCharacterPropertyChecker))))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 0:
								((ICultivationCharacterPropertyChecker)(cultivationCharacterPropertyChecker)).CheckAndApply((CultivationCharacterData)(prevCharacter), (ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter));
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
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

		public unsafe void Notify()
		{
			switch (0)
			{
			default:
			{
				List<ECultivationCharacterPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
				try
				{
					ICultivationCharacterPropertyChecker cultivationCharacterPropertyChecker = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ECultivationCharacterPropertyType current = enumerator.Current;
								if (((CultivationCheckerComponent)(_owner)).TryGetCharacterChecker((ECultivationCharacterPropertyType)((int)current), out *(ICultivationCharacterPropertyChecker*)((UIntPtr)(&cultivationCharacterPropertyChecker))))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 0:
								((ICultivationCharacterPropertyChecker)(cultivationCharacterPropertyChecker)).Notify((_notifyCmdID));
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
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

		public void CustomNotify()
		{
			int num = 6;
			CultivationComponent cultivationComponent = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			List<CultivationCharacterBriefData> list = default;
			CultivationCharacterData current2 = default;
			CultivationCharacterData cultivationCharacterData2 = default;
			int isScheduleConfirmed = default;
			CultivationCharacterData cultivationCharacterData4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((CultivationCharacterPropertyChangeCheckScope)(this)).IsPropertyChanged((ECultivationCharacterPropertyType)(4)))
					{
						break;
					}
					goto IL_0137;
				default:
					cultivationComponent = ((CultivationCheckerComponent)(_owner)).CultivationComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					if (((CultivationCharacterPropertyChangeCheckScope)(this)).IsPropertyChanged((ECultivationCharacterPropertyType)(2)))
					{
						num = 7;
						continue;
					}
					goto IL_012b;
				case 4:
					if (!((CultivationCharacterPropertyChangeCheckScope)(this)).IsPropertyChanged((ECultivationCharacterPropertyType)(2)))
					{
						num = 0;
						continue;
					}
					goto IL_0137;
				case 2:
					if (!((CultivationCharacterPropertyChangeCheckScope)(this)).IsPropertyChanged((ECultivationCharacterPropertyType)(1)))
					{
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 7:
					((CultivationScriptComponent)(cultivationScriptComponent)).RebuildCharacters();
					goto IL_012b;
				case 3:
					if (((CultivationCharacterPropertyChangeCheckScope)(this)).IsPropertyChanged((ECultivationCharacterPropertyType)(2)))
					{
						goto IL_00a5;
					}
					goto IL_0256;
				case 1:
					((CultivationScheduleComponent)(cultivationScheduleComponent)).ValidateEditingCharacter((cfg.ip_character.IPCharacterEnum)((int)_cacheEditingIP), (_cacheEditingPosition));
					break;
				case 5:
					{
						list = new List<CultivationCharacterBriefData>();
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
						{
							while (true)
							{
								IL_019b:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_017d;
										}
										num = 1;
										continue;
									}
									CultivationCharacterData current = enumerator.Current;
									list.Add(((CultivationCharacterData)(current)).ToBriefData());
									goto IL_019b;
									continue;
									end_IL_017d:
									break;
								}
								break;
							}
						}
						num = 3;
						goto IL_01e3;
					}
					IL_0256:
					num = 0;
					goto IL_01e3;
					IL_01e3:
					while (true)
					{
						switch (num)
						{
						case 1:
							if (((CultivationCharacterPropertyChangeCheckScope)(this)).IsPropertyChanged((ECultivationCharacterPropertyType)(1024)))
							{
								goto IL_023f;
							}
							goto IL_0367;
						case 0:
							if (!((CultivationCharacterPropertyChangeCheckScope)(this)).IsPropertyChanged((ECultivationCharacterPropertyType)(512)))
							{
								num = 1;
								continue;
							}
							goto IL_023f;
						case 2:
							{
								using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
								{
									while (true)
									{
										IL_02e4:
										num = 3;
										while (true)
										{
											CultivationCharacterData cultivationCharacterData;
											int num2;
											switch (num)
											{
											case 3:
												if (!enumerator.MoveNext())
												{
													goto end_IL_027b;
												}
												num = 1;
												continue;
											case 2:
												goto IL_02af;
											default:
											{
												current2 = enumerator.Current;
												CultivationCharacterData cultivationCharacterData3 = current2;
												if (!((CultivationCharacterData)(current2)).IsScheduledAny())
												{
													cultivationCharacterData2 = cultivationCharacterData3;
													num = 4;
												}
												else
												{
													cultivationCharacterData2 = cultivationCharacterData3;
													num = 0;
												}
												continue;
											}
											case 0:
												cultivationCharacterData = cultivationCharacterData2;
												num2 = 1;
												break;
											case 4:
												cultivationCharacterData = cultivationCharacterData2;
												num2 = (((((CultivationCharacterData)(current2)).CanSelectSchedule() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
												break;
											}
											isScheduleConfirmed = num2;
											cultivationCharacterData4 = cultivationCharacterData;
											num = 2;
											continue;
											IL_02af:
											cultivationCharacterData4.IsScheduleConfirmed = (byte)isScheduleConfirmed != 0;
											goto IL_02e4;
											continue;
											end_IL_027b:
											break;
										}
										break;
									}
								}
								goto IL_0367;
							}
							IL_0367:
							switch (0)
							{
							}
							((CultivationCharacterPropertyChangeCheckScope)(this)).Notify();
							return;
							IL_023f:
							num = 2;
							continue;
						}
						break;
					}
					((CultivationComponent)(cultivationComponent)).SyncFromCultivateNotify((List<CultivationCharacterBriefData>)(list));
					goto IL_0256;
					IL_0137:
					num = 1;
					continue;
					IL_012b:
					num = 4;
					continue;
					IL_00a5:
					num = 5;
					continue;
				}
				num = 2;
			}
		}

		private unsafe bool IsPropertyChanged(ECultivationCharacterPropertyType propertyType)
		{
			int num = 1;
			ICultivationCharacterPropertyChecker cultivationCharacterPropertyChecker = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ((ICultivationCharacterPropertyChecker)(cultivationCharacterPropertyChecker)).Changed;
				}
				num = (((CultivationCheckerComponent)(_owner)).TryGetCharacterChecker((ECultivationCharacterPropertyType)((int)propertyType), out *(ICultivationCharacterPropertyChecker*)((UIntPtr)(&cultivationCharacterPropertyChecker))) ? 0 : 2);
			}
		}

		private unsafe void Notify(ECultivationCharacterPropertyType propertyType)
		{
			int num = 0;
			ICultivationCharacterPropertyChecker cultivationCharacterPropertyChecker = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CultivationCheckerComponent)(_owner)).TryGetCharacterChecker((ECultivationCharacterPropertyType)((int)propertyType), out *(ICultivationCharacterPropertyChecker*)((UIntPtr)(&cultivationCharacterPropertyChecker))))
					{
						return;
					}
					break;
				case 1:
					((ICultivationCharacterPropertyChecker)(cultivationCharacterPropertyChecker)).Notify((_notifyCmdID));
					return;
				}
				num = 1;
			}
		}

		public unsafe void Dispose()
		{
			switch (0)
			{
			default:
			{
				List<ECultivationCharacterPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
				try
				{
					ICultivationCharacterPropertyChecker cultivationCharacterPropertyChecker = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									goto IL_007a;
								}
								return;
							}
							break;
							IL_007a:
							num = 1;
						}
						ECultivationCharacterPropertyType current = enumerator.Current;
						if (((CultivationCheckerComponent)(_owner)).TryGetCharacterChecker((ECultivationCharacterPropertyType)((int)current), out *(ICultivationCharacterPropertyChecker*)((UIntPtr)(&cultivationCharacterPropertyChecker))))
						{
							cultivationCharacterPropertyChecker.Dispose();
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
	}
}
