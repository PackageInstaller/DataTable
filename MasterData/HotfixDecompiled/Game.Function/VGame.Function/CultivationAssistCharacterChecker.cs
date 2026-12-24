namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.AssistCharacter)]
	public class CultivationAssistCharacterChecker : CultivationTeamPropertyChecker<CultivationAssistCharacterChangeInfo, Evt_CultivationAssistCharacterChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 4;
			ZoneCultivateMercenaryInfo zoneCultivateMercenaryInfo = default;
			RepeatedField<ZoneCultivateMercenaryItemInfo> repeatedField = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = null;
					goto IL_0079;
				default:
				{
					ZoneCultivateMercenaryInfo zoneCultivateMercenaryInfo2 = ((ZoneCultivatInfoMsg)(nextTeamInfo)).MercenaryChangeInfo;
					if (zoneCultivateMercenaryInfo2 == null)
					{
						zoneCultivateMercenaryInfo = zoneCultivateMercenaryInfo2;
						num = 3;
					}
					else
					{
						zoneCultivateMercenaryInfo = zoneCultivateMercenaryInfo2;
						num = 2;
					}
					break;
				}
				case 1:
					repeatedField = (RepeatedField<ZoneCultivateMercenaryItemInfo>)obj2;
					if (repeatedField == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					obj = ((ZoneCultivateMercenaryInfo)(zoneCultivateMercenaryInfo)).MercenaryList;
					goto IL_0079;
				case 0:
					{
						CultivationScheduleComponent cultivationScheduleComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationAssistCharacterChangeInfo, Evt_CultivationAssistCharacterChanged>)(this)).Owner)).ScheduleComp();
						bool flag = CultivationScheduleComponentSystem.HasAnyAssistCharacters((IReadOnlyList<ZoneCultivateMercenaryItemInfo>)(repeatedField));
						((CultivationTeamPropertyChecker<CultivationAssistCharacterChangeInfo, Evt_CultivationAssistCharacterChanged>)(this)).Changed = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						ChangeInfo = new CultivationAssistCharacterChangeInfo
						{
							PrevHasAssistFlag = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetHasAssistCharacterFlag(),
							NextHasAssistFlag = flag
						};
						((CultivationScheduleComponent)(cultivationScheduleComponent)).SetHasAssistCharacterFlag(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0079:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}
	}
}
