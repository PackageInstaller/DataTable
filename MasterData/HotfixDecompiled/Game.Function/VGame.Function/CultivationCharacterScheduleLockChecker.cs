namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.ScheduleLock)]
	public class CultivationCharacterScheduleLockChecker : CultivationCharacterPropertyChecker<CultivationCharacterScheduleLockChangeInfo, Evt_CultivationCharacterScheduleLockChanged>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType ScheduleType, int SubScheduleType)> <>9__0_0;

			internal (cfg.Cultivation.ECharacterScheduleType ScheduleType, int SubScheduleType) <CheckAndApply>b__0_0(CultivationCharacterScheduleLockData x)
			{
				return (ScheduleType: x.ScheduleType, SubScheduleType: x.SubScheduleType);
			}
		}

		public override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 3;
			RepeatedField<ZoneCultivateScheduleLockStateInfo> repeatedField = default;
			Func<ZoneCultivateScheduleLockStateInfo, CultivationCharacterScheduleLockData> func = default;
			Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType, int)> func2 = default;
			while (true)
			{
				RepeatedField<ZoneCultivateScheduleLockStateInfo> repeatedField2;
				Func<ZoneCultivateScheduleLockStateInfo, CultivationCharacterScheduleLockData> func3;
				Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType ScheduleType, int SubScheduleType)> func4;
				switch (num)
				{
				case 0:
					repeatedField2 = repeatedField;
					func3 = func;
					func4 = (<>c.<>9__0_0 = (CultivationCharacterScheduleLockData x) => (ScheduleType: x.ScheduleType, SubScheduleType: x.SubScheduleType));
					goto IL_00a9;
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasScheduleLockState)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).ScheduleLockStateList != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					repeatedField2 = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).ScheduleLockStateList;
					func3 = CultivationScriptComponentSystem.GetScheduleLockDataFromServer;
					func4 = <>c.<>9__0_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						repeatedField = repeatedField2;
						num = 0;
						break;
					}
					goto IL_00a9;
				case 1:
					{
						Dictionary<(cfg.Cultivation.ECharacterScheduleType, int), CultivationCharacterScheduleLockData> dictionary = ServerDataConverter.ToMap((IEnumerable<ZoneCultivateScheduleLockStateInfo>)(repeatedField), (Func<ZoneCultivateScheduleLockStateInfo, CultivationCharacterScheduleLockData>)(func), (Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType, int)>)(func2));
						ChangeInfos.Add(new CultivationCharacterScheduleLockChangeInfo
						{
							NextScheduleLocks = dictionary
						});
						prevCharacter.ServerScheduleIDs = new Dictionary<int, int>
						{
							{
								2,
								((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LiveId
							},
							{
								4,
								((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).TrainId
							},
							{
								8,
								((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).RestId
							},
							{
								16,
								prevCharacter.ServerScheduleIDs[16]
							}
						};
						prevCharacter.ScheduleLocks = dictionary;
						return;
					}
					IL_00a9:
					func2 = func4;
					func = func3;
					repeatedField = repeatedField2;
					num = 1;
					break;
				}
			}
		}
	}
}
