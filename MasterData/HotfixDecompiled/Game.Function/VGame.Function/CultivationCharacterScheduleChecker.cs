namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Schedule)]
	public class CultivationCharacterScheduleChecker : CultivationCharacterPropertyChecker<CultivationCharacterScheduleChangeInfo, Evt_CultivationCharacterScheduleChanged>
	{
		public override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					prevCharacter.IsScheduleConfirmed = (byte)(1) != 0;
					goto IL_0080;
				case 3:
					if (((CultivationCharacterData)(prevCharacter)).IsScheduledAny())
					{
						num = 1;
						continue;
					}
					goto IL_0080;
				case 2:
					{
						((CultivationCharacterData)(prevCharacter)).CacheServerRecord();
						return;
					}
					IL_0080:
					num = 2;
					continue;
				}
				((CultivationCharacterScheduleChecker)(this)).CheckLive((CultivationCharacterData)(prevCharacter), (ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter));
				((CultivationCharacterScheduleChecker)(this)).CheckTraining((CultivationCharacterData)(prevCharacter), (ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter));
				((CultivationCharacterScheduleChecker)(this)).CheckRest((CultivationCharacterData)(prevCharacter), (ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter));
				if (((CultivationCharacterPropertyChecker<CultivationCharacterScheduleChangeInfo, Evt_CultivationCharacterScheduleChanged>)(this)).Changed)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private unsafe void CheckLive(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 7;
			CultivationScheduleComponent cultivationScheduleComponent6 = default;
			CultivationScheduleComponent cultivationScheduleComponent4 = default;
			CultivationScheduleComponent cultivationScheduleComponent7 = default;
			int num3 = default;
			int num5 = default;
			CultivationCharacterScheduleChangeInfo item = default;
			CultivationScheduleComponent cultivationScheduleComponent2 = default;
			int num2 = default;
			while (true)
			{
				CultivationScheduleComponent cultivationScheduleComponent3;
				bool flag2;
				CultivationScheduleComponent cultivationScheduleComponent5;
				int num4;
				switch (num)
				{
				case 3:
				{
					CultivationScheduleComponent cultivationScheduleComponent9 = ((CultivationCheckerComponent)(((CultivationCharacterPropertyChecker<CultivationCharacterScheduleChangeInfo, Evt_CultivationCharacterScheduleChanged>)(this)).Owner)).ScheduleComp();
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasLiveId)
					{
						cultivationScheduleComponent6 = cultivationScheduleComponent9;
						num = 1;
					}
					else
					{
						cultivationScheduleComponent6 = cultivationScheduleComponent9;
						num = 9;
					}
					break;
				}
				case 2:
					cultivationScheduleComponent3 = cultivationScheduleComponent4;
					flag2 = ((CultivationCharacterData)(prevCharacter)).GetLiveHostFlag();
					goto IL_018e;
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasLiveId)
					{
						num = 8;
						break;
					}
					goto IL_0082;
				case 6:
				{
					CultivationScheduleComponent cultivationScheduleComponent8 = cultivationScheduleComponent7;
					num3 = num5;
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasIsHost)
					{
						cultivationScheduleComponent4 = cultivationScheduleComponent8;
						num = 2;
					}
					else
					{
						cultivationScheduleComponent4 = cultivationScheduleComponent8;
						num = 4;
					}
					break;
				}
				case 1:
					cultivationScheduleComponent5 = cultivationScheduleComponent6;
					num4 = ((CultivationCharacterData)(prevCharacter)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
					goto IL_0165;
				case 9:
					cultivationScheduleComponent5 = cultivationScheduleComponent6;
					num4 = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LiveId;
					goto IL_0165;
				case 0:
					ChangeInfos.Add(item);
					return;
				case 4:
					cultivationScheduleComponent3 = cultivationScheduleComponent4;
					flag2 = (uint)((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).IsHost > (uint)(0);
					goto IL_018e;
				case 5:
				{
					CultivationScheduleComponent cultivationScheduleComponent = cultivationScheduleComponent2;
					bool flag = (byte)num2 != 0;
					if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(prevCharacter), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
					{
						num = 0;
						break;
					}
					return;
				}
				case 8:
					{
						if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasIsHost)
						{
							return;
						}
						goto IL_0082;
					}
					IL_0082:
					num = 3;
					break;
					IL_0165:
					num5 = num4;
					cultivationScheduleComponent7 = cultivationScheduleComponent5;
					num = 6;
					break;
					IL_018e:
					num2 = (flag2 ? 1 : 0);
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					num = 5;
					break;
				}
			}
		}

		private unsafe void CheckTraining(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			CultivationCharacterScheduleChangeInfo item = default;
						goto __obf_state_41_default;
			__obf_state_41_default:
				if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasTrainId)
				{
					return;
				}
				goto __obf_state_41_0;
			__obf_state_41_0:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationCheckerComponent)(((CultivationCharacterPropertyChecker<CultivationCharacterScheduleChangeInfo, Evt_CultivationCharacterScheduleChanged>)(this)).Owner)).ScheduleComp();
					int num2 = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).TrainId;
					if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleTarget((CultivationCharacterData)(prevCharacter), (cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))), (num2), out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
					{
						goto __obf_state_41_2;
					}
					return;
				}
			__obf_state_41_2:
				ChangeInfos.Add(item);
				return;


		}

		private unsafe void CheckRest(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			CultivationCharacterScheduleChangeInfo item = default;
						goto __obf_state_42_default;
			__obf_state_42_default:
				if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasRestId)
				{
					return;
				}
				goto __obf_state_42_2;
			__obf_state_42_2:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationCheckerComponent)(((CultivationCharacterPropertyChecker<CultivationCharacterScheduleChangeInfo, Evt_CultivationCharacterScheduleChanged>)(this)).Owner)).ScheduleComp();
					int num2 = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).RestId;
					if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleTarget((CultivationCharacterData)(prevCharacter), (cfg.Cultivation.ECharacterScheduleType)(8), (num2), out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
					{
						goto __obf_state_42_0;
					}
					return;
				}
			__obf_state_42_0:
				ChangeInfos.Add(item);
				return;


		}
	}
}
