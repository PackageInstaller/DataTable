namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class CultivationChangeLiveHostEvent : AEvent<Evt_CultivationChangeLiveHost>
	{
		protected unsafe override void Run(Scene scene, Evt_CultivationChangeLiveHost evt)
		{
			int num = 1;
			CultivationComponent cultivationComponent = default;
			IEnumerable<CultivationCharacterData> enumerable = default;
			CultivationCharacterData current = default;
			bool isScheduleConfirmed2 = default;
			CultivationCharacterScheduleChangeInfo item2 = default;
			bool isScheduleConfirmed = default;
			int num2 = default;
			CultivationCharacterScheduleChangeInfo item = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationComponent = ((Entity)(scene)).CultivationComp();
					enumerable = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetScheduledCharacters((cfg.Cultivation.ECharacterScheduleType)(2));
					if (enumerable == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<CultivationCharacterScheduleChangeInfo> list = new List<CultivationCharacterScheduleChangeInfo>();
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					using (IEnumerator<CultivationCharacterData> enumerator = enumerable.GetEnumerator())
					{
						while (true)
						{
							IL_0107:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 2:
									current.IsScheduleConfirmed = isScheduleConfirmed2;
									list.Add(item2);
									break;
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007a;
									}
									num = 1;
									continue;
								case 5:
									isScheduleConfirmed = current.IsScheduleConfirmed;
									if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(current), (num2), (((byte)(1))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
									{
										num = 6;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									num2 = ((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
									num = ((current.IP == evt.HostCharacterIP) ? 0 : 3);
									continue;
								case 7:
									isScheduleConfirmed2 = current.IsScheduleConfirmed;
									if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(current), (num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item2))))
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (!((CultivationCharacterData)(current)).GetLiveHostFlag())
									{
										num = 5;
										continue;
									}
									break;
								case 3:
									if (((CultivationCharacterData)(current)).GetLiveHostFlag())
									{
										num = 7;
										continue;
									}
									break;
								case 6:
									current.IsScheduleConfirmed = isScheduleConfirmed;
									list.Add(item);
									break;
								}
								goto IL_0107;
								continue;
								end_IL_007a:
								break;
							}
							break;
						}
					}
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if (list.Count == 0)
							{
								return;
							}
							break;
						case 1:
						{
							EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
							Evt_CultivationCharacterScheduleChanged evt_CultivationCharacterScheduleChanged = default;
							((Evt_CultivationCharacterScheduleChanged*)((nint)(&evt_CultivationCharacterScheduleChanged)))->ChangeInfos = (List<CultivationCharacterScheduleChangeInfo>)(list);
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_CultivationCharacterScheduleChanged));
							return;
						}
						}
						num = 1;
					}
				}
				}
				num = 0;
			}
		}
	}
}
