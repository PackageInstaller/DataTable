namespace VGame.Function
{
	[CultivationEffectInspect(new ECultivationEffectInspectType[] { ECultivationEffectInspectType.ScheduleRewardBonus })]
	public class CultivationScheduleRewardBonusSnapshot : CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>
	{
		public class DataSource : CultivationEffectSnapshotDataSource
		{
			internal List<CultivationScheduleRewardData> ScheduleRewards;

			internal cfg.Cultivation.ERewardType RewardType;

			internal int BasicValue;

			internal int Multiplier;

			internal int FixedValue;

			internal cfg.ip_character.IPCharacterEnum EvaluatedMemoryStatusOwner;
		}

		internal Dictionary<int, int> GetBonusMap(IScheduleDetailData schedule, CultivationCharacterData focusedCharacter, Func<CultivationScheduleRewardData, bool> filter = null)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, int> bonuses = new Dictionary<int, int>();
				using DataSource dataSource = new DataSource();
				switch (0)
				{
				default:
					((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule = (IScheduleDetailData)(schedule);
					((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter = (CultivationCharacterData)(focusedCharacter);
					dataSource.ScheduleRewards = ((IScheduleDetailData)(schedule)).RewardList;
					((CultivationScheduleRewardBonusSnapshot)(this)).GetBonusValues((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (Action<int, int>)(new Action<int, int>(AggregateBonus)), (Func<CultivationScheduleRewardData, bool>)(filter));
					return bonuses;
				}
			}
			}
		}

		internal List<int> GetBonusList(IScheduleDetailData schedule, CultivationCharacterData focusedCharacter, Func<CultivationScheduleRewardData, bool> filter = null)
		{
			switch (0)
			{
			default:
			{
				List<int> bonuses = new List<int>();
				using DataSource dataSource = new DataSource();
				switch (0)
				{
				default:
					((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule = (IScheduleDetailData)(schedule);
					((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter = (CultivationCharacterData)(focusedCharacter);
					dataSource.ScheduleRewards = ((IScheduleDetailData)(schedule)).RewardList;
					((CultivationScheduleRewardBonusSnapshot)(this)).GetBonusValues((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (Action<int, int>)(new Action<int, int>(AggregateBonus)), (Func<CultivationScheduleRewardData, bool>)(filter));
					return bonuses;
				}
			}
			}
		}

		private void GetBonusValues(DataSource dataSource, Action<int, int> bonusAggregate, Func<CultivationScheduleRewardData, bool> filter = null)
		{
			switch (0)
			{
			default:
			{
				List<CultivationScheduleRewardData>.Enumerator enumerator = dataSource.ScheduleRewards.GetEnumerator();
				try
				{
					CultivationScheduleRewardData current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								bonusAggregate((int)current.RewardType, current.Number);
								break;
							default:
								current = enumerator.Current;
								if (!CultivationUtil.IsTeamReward((cfg.Cultivation.ERewardType)((int)current.RewardType)))
								{
									num = 5;
									continue;
								}
								goto IL_0143;
							case 3:
							{
								dataSource.RewardType = current.RewardType;
								dataSource.BasicValue = current.Number;
								dataSource.Multiplier = 0;
								dataSource.FixedValue = 0;
								((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).Evaluate((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource));
								int arg = CultivationEffectSnapshotUtil.ApplyEffectFormula((dataSource.BasicValue), (dataSource.Multiplier), (dataSource.FixedValue));
								bonusAggregate((int)current.RewardType, arg);
								break;
							}
							case 4:
								if (!filter(current))
								{
									break;
								}
								goto IL_008f;
							case 5:
								if (!CultivationUtil.IsAttributeReward((cfg.Cultivation.ERewardType)((int)current.RewardType)))
								{
									num = 0;
									continue;
								}
								goto IL_0143;
							case 2:
								{
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								IL_0143:
								if (filter != null)
								{
									num = 4;
									continue;
								}
								goto IL_008f;
								IL_008f:
								num = 3;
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

		protected unsafe override bool IsEffectMatch(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 14;
			CultivationEffectBase.ValueOneofCase valueOneofCase = default;
			ModifyScheduleReward modifyScheduleReward = default;
			cfg.Cultivation.ERewardType eRewardType = default;
			MemoryCardAura memoryCardAura = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 11:
					num = ((valueOneofCase != (CultivationEffectBase.ValueOneofCase)(35)) ? 7 : 6);
					break;
				case 4:
					num = (CultivationEffectSnapshotUtil.IsEffectModeMatch((((ModifyScheduleReward)(modifyScheduleReward)).RewardMode)) ? 3 : 1);
					break;
				case 5:
					return CultivationEffectSnapshotUtil.IsEffectRewardMatch(((int)eRewardType), (cfg.Cultivation.ERewardType)((int)dataSource.RewardType));
				case 3:
					num = ((!CultivationEffectSnapshotUtil.IsEffectRewardMatch(((int)((ModifyScheduleReward)(modifyScheduleReward)).RewardType), (cfg.Cultivation.ERewardType)((int)dataSource.RewardType))) ? 2 : 0);
					break;
				case 13:
					num = (CultivationUtil.TryConvertMemoryCardEffectTypeToRewardType((StateEffectType)((int)((MemoryCardAura)(memoryCardAura)).AttrType), out *(cfg.Cultivation.ERewardType*)((UIntPtr)(&eRewardType))) ? 5 : 9);
					break;
				default:
					valueOneofCase = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase;
					num = ((valueOneofCase != (CultivationEffectBase.ValueOneofCase)23) ? 11 : 8);
					break;
				case 0:
					return CultivationEffectSnapshotUtil.IsEffectScheduleTypeMatch(((int)((ModifyScheduleReward)(modifyScheduleReward)).ScheduleType), (((ModifyScheduleReward)(modifyScheduleReward)).ScheduleSubType), (IScheduleDetailData)(((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule));
				case 2:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 8:
					modifyScheduleReward = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ModifyScheduleReward;
					num = ((modifyScheduleReward == null) ? 10 : 4);
					break;
				case 6:
					memoryCardAura = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).MemoryCardAura;
					num = ((memoryCardAura != null) ? 13 : 12);
					break;
				case 7:
					return (byte)(0) != 0;
				}
			}
		}

		protected unsafe override void EvaluateTarget(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 1;
			CultivationEffectBase.ValueOneofCase valueOneofCase = default;
			MemoryCardAura memoryCardAura = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (dataSource.EvaluatedMemoryStatusOwner != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 3;
						break;
					}
					goto IL_00cb;
				case 8:
					if (valueOneofCase == (CultivationEffectBase.ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
					{
						num = 2;
						break;
					}
					return;
				default:
					valueOneofCase = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase;
					num = ((valueOneofCase == (CultivationEffectBase.ValueOneofCase)23) ? 4 : 8);
					break;
				case 0:
					if (((CultivationScheduleRewardBonusSnapshot)(this)).IsEffectCharacterMatch((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (identifier), (cfg.Cultivation.ERewardType)((int)dataSource.RewardType)))
					{
						num = 7;
						break;
					}
					return;
				case 7:
					CultivationEffectSnapshotUtil.AggregateEffectValue((Cfg.Cultivation.EValueModifierType)((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ModificationType), (((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ModificationValue), ref dataSource.BasicValue, ref dataSource.Multiplier, ref dataSource.FixedValue);
					return;
				case 3:
					if (dataSource.EvaluatedMemoryStatusOwner != ((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner)
					{
						return;
					}
					goto IL_00cb;
				case 5:
					dataSource.Multiplier += ((MemoryCardAura)(memoryCardAura)).Value;
					dataSource.EvaluatedMemoryStatusOwner = ((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner;
					return;
				case 2:
					memoryCardAura = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).MemoryCardAura;
					if (memoryCardAura != null)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					{
						if (((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ModifyScheduleReward == null)
						{
							return;
						}
						num = 0;
						break;
					}
					IL_00cb:
					num = 5;
					break;
				}
			}
		}

		private unsafe bool IsEffectCharacterMatch(DataSource dataSource, CultivationEffectIdentifier identifier, cfg.Cultivation.ERewardType rewardType)
		{
			int num = 5;
			bool result = default;
			CultivationCharacterData cultivationCharacterData = default;
			int objectType = default;
			int targetIP = default;
			int num5 = default;
			int num2 = default;
			cfg.Cultivation.ECharacterScheduleType eCharacterScheduleType = default;
			while (true)
			{
				int num4;
				int num3;
				switch (num)
				{
				case 7:
					result = ((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).IsEffectAnyCharacterMatchWithCondition((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(cultivationCharacterData), (objectType), (targetIP));
					break;
				case 8:
					if (((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter != null)
					{
						num = 3;
						continue;
					}
					goto IL_01eb;
				case 6:
					result = (byte)num5 != 0;
					break;
				case 4:
					if (((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).IsEffectCharacterMatch((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (CultivationCharacterData)(cultivationCharacterData), (objectType), (targetIP), (CultivationCharacterData)(((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter)))
					{
						num = 9;
						continue;
					}
					goto IL_007a;
				case 11:
					result = (byte)num2 != 0;
					break;
				default:
					result = (byte)(0) != 0;
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationSnapshotComponent)(((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).Owner)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner));
					objectType = (int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ObjectType;
					targetIP = (int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.TargetIP;
					eCharacterScheduleType = ((IScheduleDetailData)(((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule)).ScheduleType;
					num = ((eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)2) ? 12 : 13);
					continue;
				case 9:
					num4 = (((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).EvaluateConditionListSelf((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter)) ? 1 : 0);
					goto IL_029c;
				case 1:
					num3 = 0;
					goto IL_028e;
				case 3:
					if (((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).IsEffectCharacterMatch((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (CultivationCharacterData)(cultivationCharacterData), (objectType), (targetIP), (CultivationCharacterData)(((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter)))
					{
						num = 0;
						continue;
					}
					goto IL_01eb;
				case 14:
					if (((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter != null)
					{
						num = 4;
						continue;
					}
					goto IL_007a;
				case 10:
					if (eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)8)
					{
						break;
					}
					goto IL_024d;
				case 2:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029c;
				case 0:
					num3 = (((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).EvaluateConditionListSelf((CultivationScheduleRewardBonusSnapshot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter)) ? 1 : 0);
					goto IL_028e;
				case 12:
					if (eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						num = 10;
						continue;
					}
					goto IL_024d;
				case 13:
					{
						num = (CultivationUtil.IsAttributeReward((cfg.Cultivation.ERewardType)((int)rewardType)) ? 8 : 7);
						continue;
					}
					IL_01eb:
					num = 1;
					continue;
					IL_024d:
					num = 14;
					continue;
					IL_007a:
					num = 2;
					continue;
					IL_028e:
					num2 = num3;
					num = 11;
					continue;
					IL_029c:
					num5 = num4;
					num = 6;
					continue;
				}
				break;
			}
			return result;
		}

		protected override void Notify()
		{
			int num = 0;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(((Entity)(((Entity)(((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).Owner)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				case 2:
					if (CultivationUtil.IsScheduleArrangeStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType)))
					{
						num = 1;
						continue;
					}
					return;
				}
				CultivationComponent cultivationComponent = ((CultivationSnapshotComponent)(((CultivationEffectSnapshot<CultivationScheduleRewardBonusSnapshot.DataSource>)(this)).Owner)).CultivationComp();
				cfg.Cultivation.EScheduleType eScheduleType = ((CultivationComponent)(cultivationComponent)).GetScheduleType();
				eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
				if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)eScheduleType)))
				{
					num = 2;
					continue;
				}
				return;
			}
		}
	}
}
