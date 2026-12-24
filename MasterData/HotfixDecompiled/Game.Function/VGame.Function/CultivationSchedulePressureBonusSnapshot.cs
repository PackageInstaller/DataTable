namespace VGame.Function
{
	[CultivationEffectInspect(new ECultivationEffectInspectType[] { ECultivationEffectInspectType.SchedulePressureBonus })]
	public class CultivationSchedulePressureBonusSnapshot : CultivationEffectSnapshot<CultivationSchedulePressureBonusSnapshot.DataSource>
	{
		public class DataSource : CultivationEffectSnapshotDataSource
		{
			public int BasicValue;

			public int Multiplier;

			public int FixedValue;

			public override bool IsValid()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CultivationEffectSnapshotDataSource)(this)).FocusedCharacter != null;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((!((CultivationEffectSnapshotDataSource)(this)).IsValid()) ? 2 : 0);
				}
			}
		}

		internal int GetBonusValue(IScheduleDetailData schedule, CultivationCharacterData focusedCharacter)
		{
			using DataSource dataSource = new DataSource();
			switch (0)
			{
			default:
				((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule = (IScheduleDetailData)(schedule);
				((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter = (CultivationCharacterData)(focusedCharacter);
				dataSource.BasicValue = ((IScheduleDetailData)(schedule)).Pressure;
				dataSource.Multiplier = ExprUtility.Multiply((-1691519837), (0));
				dataSource.FixedValue = ExprUtility.Multiply((-1691519837), (0));
				((CultivationEffectSnapshot<CultivationSchedulePressureBonusSnapshot.DataSource>)(this)).Evaluate((CultivationSchedulePressureBonusSnapshot.DataSource)(dataSource));
				return CultivationEffectSnapshotUtil.ApplyEffectFormula((dataSource.BasicValue), (dataSource.Multiplier), (dataSource.FixedValue));
			}
		}

		protected unsafe override bool IsEffectMatch(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 3;
			ScheduleStressModification scheduleStressModification = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CultivationSchedulePressureBonusSnapshot)(this)).IsEffectCharacterMatch((CultivationSchedulePressureBonusSnapshot.DataSource)(dataSource), (identifier));
				case 0:
					num = ((!CultivationEffectSnapshotUtil.IsEffectScheduleTypeMatch(((int)((ScheduleStressModification)(scheduleStressModification)).ScheduleType), (((ScheduleStressModification)(scheduleStressModification)).ScheduleSubType), (IScheduleDetailData)(((CultivationEffectSnapshotDataSource)(dataSource)).TargetSchedule))) ? 4 : 2);
					break;
				default:
					num = ((((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase == (CultivationEffectBase.ValueOneofCase)(21)) ? 1 : 6);
					break;
				case 1:
					scheduleStressModification = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ScheduleStressModification;
					num = ((scheduleStressModification == null) ? 5 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				}
			}
		}

		private unsafe bool IsEffectCharacterMatch(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationSnapshotComponent)(((CultivationEffectSnapshot<CultivationSchedulePressureBonusSnapshot.DataSource>)(this)).Owner)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner));
					if (!((CultivationEffectSnapshot<CultivationSchedulePressureBonusSnapshot.DataSource>)(this)).IsEffectCharacterMatch((CultivationSchedulePressureBonusSnapshot.DataSource)(dataSource), (CultivationCharacterData)(cultivationCharacterData), ((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ObjectType), ((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.TargetIP), (CultivationCharacterData)(((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter)))
					{
						num = 4;
						break;
					}
					goto IL_00d9;
				}
				default:
					num = ((((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter == null) ? 5 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					if (((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 3;
						break;
					}
					goto IL_00d9;
				case 4:
					return (byte)(0) != 0;
				case 1:
					{
						return ((CultivationEffectSnapshot<CultivationSchedulePressureBonusSnapshot.DataSource>)(this)).EvaluateConditionListSelf((CultivationSchedulePressureBonusSnapshot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter));
					}
					IL_00d9:
					num = 1;
					break;
				}
			}
		}

		protected unsafe override void EvaluateTarget(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			ScheduleStressModification scheduleStressModification = default;
			int num2 = default;
						goto __obf_state_82_default;
			__obf_state_82_4:
				scheduleStressModification = ((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ScheduleStressModification;
				if (scheduleStressModification != null)
				{
					goto __obf_state_82_1;
				}
				return;
			__obf_state_82_default:
				if (((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase == (CultivationEffectBase.ValueOneofCase)(21))
				{
					goto __obf_state_82_4;
				}
				return;
			__obf_state_82_1:
				num2 = ((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ModificationValue;
				if (((ScheduleStressModification)(scheduleStressModification)).ScheduleType == (Cfg.Cultivation.ECharacterScheduleType)8)
				{
					goto __obf_state_82_0;
				}
				goto IL_00d2;
			__obf_state_82_3:
				CultivationEffectSnapshotUtil.AggregateEffectValue((Cfg.Cultivation.EValueModifierType)((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ModificationType), (num2), ref dataSource.BasicValue, ref dataSource.Multiplier, ref dataSource.FixedValue);
				return;
			__obf_state_82_0:
				{
					num2 = ExprUtility.Negate((num2));
					goto IL_00d2;
				}
			IL_00d2:
				goto __obf_state_82_3;


		}

		protected override void Notify()
		{
			int num = 0;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EventDispatcherComponent)(((Entity)(((Entity)(((CultivationEffectSnapshot<CultivationSchedulePressureBonusSnapshot.DataSource>)(this)).Owner)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				case 1:
					if (CultivationUtil.IsScheduleArrangeStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType)))
					{
						num = 2;
						continue;
					}
					return;
				}
				CultivationComponent cultivationComponent = ((CultivationSnapshotComponent)(((CultivationEffectSnapshot<CultivationSchedulePressureBonusSnapshot.DataSource>)(this)).Owner)).CultivationComp();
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
