namespace VGame.Function
{
	[CultivationEffectInspect(new ECultivationEffectInspectType[] { ECultivationEffectInspectType.NightChatPressureBonus })]
	public class CultivationNightChatPressureBonusSnapshot : CultivationEffectSnapshot<CultivationNightChatPressureBonusSnapshot.DataSource>
	{
		public class DataSource : CultivationEffectSnapshotDataSource
		{
			public int BasicValue;

			public int Multiplier;

			public int FixedValue;

			public override bool IsValid()
			{
				return ((CultivationEffectSnapshotDataSource)(this)).FocusedCharacter != null;
			}
		}

		internal int GetBonusValue(INightScheduleDetailData schedule, CultivationCharacterData focusedCharacter)
		{
			using DataSource dataSource = new DataSource();
			switch (0)
			{
			default:
				((CultivationEffectSnapshotDataSource)(dataSource)).TargetNightSchedule = (INightScheduleDetailData)(schedule);
				((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter = (CultivationCharacterData)(focusedCharacter);
				dataSource.BasicValue = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).BasicNightChatPressureDecrease;
				dataSource.Multiplier = 0;
				dataSource.FixedValue = 0;
				((CultivationEffectSnapshot<CultivationNightChatPressureBonusSnapshot.DataSource>)(this)).Evaluate((CultivationNightChatPressureBonusSnapshot.DataSource)(dataSource));
				return CultivationEffectSnapshotUtil.ApplyEffectFormula((dataSource.BasicValue), (dataSource.Multiplier), (dataSource.FixedValue));
			}
		}

		protected unsafe override bool IsEffectMatch(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).NightChatPressureDecreaseModification == null) ? 1 : 4);
					break;
				default:
					num = ((((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase != (CultivationEffectBase.ValueOneofCase)ExprUtility.Xor((886044102), (886044123))) ? 3 : 0);
					break;
				case 4:
					return ((CultivationNightChatPressureBonusSnapshot)(this)).IsEffectCharacterMatch((CultivationNightChatPressureBonusSnapshot.DataSource)(dataSource), (identifier));
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private unsafe bool IsEffectCharacterMatch(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter == null) ? 0 : 5);
					break;
				case 5:
					if (((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 1;
						break;
					}
					goto IL_0035;
				case 1:
					if (((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter.IP != ((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner)
					{
						num = 2;
						break;
					}
					goto IL_0035;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					{
						return ((CultivationEffectSnapshot<CultivationNightChatPressureBonusSnapshot.DataSource>)(this)).EvaluateConditionListSelf((CultivationNightChatPressureBonusSnapshot.DataSource)(dataSource), (identifier), (CultivationCharacterData)(((CultivationEffectSnapshotDataSource)(dataSource)).FocusedCharacter));
					}
					IL_0035:
					num = 4;
					break;
				}
			}
		}

		protected unsafe override void EvaluateTarget(DataSource dataSource, CultivationEffectIdentifier identifier)
		{
						goto __obf_state_81_default;
			__obf_state_81_0:
				CultivationEffectSnapshotUtil.AggregateEffectValue((Cfg.Cultivation.EValueModifierType)((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ModificationType), (((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ModificationValue), ref dataSource.BasicValue, ref dataSource.Multiplier, ref dataSource.FixedValue);
				return;
			__obf_state_81_1:
				if (((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).NightChatPressureDecreaseModification != null)
				{
					goto __obf_state_81_0;
				}
				return;
			__obf_state_81_default:
				if (((CultivationEffectBase)(((CultivationEffectIdentifier*)((nint)(&identifier)))->Effect)).ValueCase == (CultivationEffectBase.ValueOneofCase)(29))
				{
					goto __obf_state_81_1;
				}
				return;


		}

		protected override void Notify()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(((Entity)(((Entity)(((CultivationEffectSnapshot<CultivationNightChatPressureBonusSnapshot.DataSource>)(this)).Owner)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
				if (CultivationUtil.IsChatArrangeStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(((CultivationSnapshotComponent)(((CultivationEffectSnapshot<CultivationNightChatPressureBonusSnapshot.DataSource>)(this)).Owner)).CultivationComp())).GetScheduleStage())))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
