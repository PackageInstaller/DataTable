namespace VGame.Function
{
	[CultivationEffectInspect(new ECultivationEffectInspectType[] { ECultivationEffectInspectType.LiveExtraCondition })]
	public class CultivationLiveExtraConditionSnapShot : CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>
	{
		public class DataSource : CultivationEffectSnapshotDataSource
		{
			internal int RequiredSing;

			internal int RequiredDance;

			internal int RequiredGame;

			internal int RequiredTalk;
		}

		internal Dictionary<int, int> GetBonusValue(CultivationLiveData schedule, CultivationCharacterData focusedCharacter)
		{
			using DataSource dataSource = new DataSource();
			switch (0)
			{
			default:
				((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule = (IScheduleDetailData)(schedule);
				((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter = (CultivationCharacterData)(focusedCharacter);
				dataSource.RequiredSing = schedule.RequiredSpecialities.GetValueOrDefault(0);
				dataSource.RequiredDance = schedule.RequiredSpecialities.GetValueOrDefault(1);
				dataSource.RequiredGame = schedule.RequiredSpecialities.GetValueOrDefault(2);
				dataSource.RequiredTalk = schedule.RequiredSpecialities.GetValueOrDefault(3);
				((CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>)(this)).Evaluate((CultivationLiveExtraConditionSnapShot.DataSource)(dataSource));
				return new Dictionary<int, int>
				{
					{
						0,
						dataSource.RequiredSing
					},
					{
						1,
						dataSource.RequiredDance
					},
					{
						2,
						dataSource.RequiredGame
					},
					{
						3,
						dataSource.RequiredTalk
					}
				};
			}
		}

		protected unsafe override bool IsEffectMatch(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 0;
			ExtraRewardCondition extraRewardCondition = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 6:
					extraRewardCondition = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ExtraRewardCondition;
					num = ((extraRewardCondition != null) ? 2 : 3);
					break;
				default:
					num = ((((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase != (CultivationEffectBase.ValueOneofCase)9) ? 4 : 6);
					break;
				case 5:
					return ((CultivationLiveExtraConditionSnapShot)(this)).IsEffectCharacterMatch((CultivationLiveExtraConditionSnapShot.DataSource)(dataSource), (identifier));
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!CultivationEffectSnapshotUtil.IsEffectScheduleIDMatch((((ExtraRewardCondition)(extraRewardCondition)).LiveId), (IScheduleDetailData)(((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule))) ? 1 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private unsafe bool IsEffectCharacterMatch(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationCharacterData = ((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter;
					num = ((((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner != cfg.ip_character.IPCharacterEnum.None) ? 1 : 3);
					break;
				case 2:
					return ((CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>)(this)).EvaluateConditionListSelf((CultivationLiveExtraConditionSnapShot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(cultivationCharacterData));
				case 1:
					if (((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter != null)
					{
						num = 4;
						break;
					}
					goto IL_00a3;
				case 4:
					if (((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter.IP == ((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner)
					{
						num = 2;
						break;
					}
					goto IL_00a3;
				case 3:
					return ((CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>)(this)).EvaluateConditionListSelf((CultivationLiveExtraConditionSnapShot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(cultivationCharacterData));
				case 5:
					{
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>)(this)).GetTargetCharacters((CultivationLiveExtraConditionSnapShot.DataSource)(dataSource), (Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
						{
							while (true)
							{
								IL_0135:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										return ((CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>)(this)).EvaluateConditionListSelf((CultivationLiveExtraConditionSnapShot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(cultivationCharacterData));
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00e3;
									}
									if (enumerator.Current.IP == ((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner)
									{
										num = 2;
										continue;
									}
									goto IL_0135;
									continue;
									end_IL_00e3:
									break;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_00a3:
					num = 5;
					break;
				}
			}
		}

		protected unsafe override void EvaluateTarget(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			ExtraRewardCondition extraRewardCondition = default;
						goto __obf_state_80_default;
			__obf_state_80_0:
				dataSource.RequiredSing = Math.Max(0, dataSource.RequiredSing + ((ExtraRewardCondition)(extraRewardCondition)).Sing);
				dataSource.RequiredDance = Math.Max(0, dataSource.RequiredDance + ((ExtraRewardCondition)(extraRewardCondition)).Dance);
				dataSource.RequiredGame = Math.Max(0, ExprUtility.Add((dataSource.RequiredGame), (((ExtraRewardCondition)(extraRewardCondition)).Game)));
				dataSource.RequiredTalk = Math.Max(0, dataSource.RequiredTalk + ((ExtraRewardCondition)(extraRewardCondition)).Talk);
				return;
			__obf_state_80_default:
				if (((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase == (CultivationEffectBase.ValueOneofCase)9)
				{
					goto __obf_state_80_2;
				}
				return;
			__obf_state_80_2:
				extraRewardCondition = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ExtraRewardCondition;
				if (extraRewardCondition == null)
				{
					return;
				}
				goto __obf_state_80_0;


		}

		protected override void Notify()
		{
			int num = 2;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (CultivationUtil.IsScheduleArrangeStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType)))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((EventDispatcherComponent)(((Entity)(((Entity)(((CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>)(this)).Owner)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
				CultivationComponent cultivationComponent = ((CultivationSnapshotComponent)(((CultivationEffectSnapshot<CultivationLiveExtraConditionSnapShot.DataSource>)(this)).Owner)).CultivationComp();
				cfg.Cultivation.EScheduleType eScheduleType = ((CultivationComponent)(cultivationComponent)).GetScheduleType();
				eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
				if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)eScheduleType)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
