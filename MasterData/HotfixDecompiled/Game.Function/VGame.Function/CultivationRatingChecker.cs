namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.Rating)]
	public class CultivationRatingChecker : CultivationTeamPropertyChecker<CultivationRatingChangeInfo, Evt_CultivationRatingChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 0;
			PlayerCultivateScriptRatingMsg playerCultivateScriptRatingMsg = default;
			while (true)
			{
				switch (num)
				{
				default:
					playerCultivateScriptRatingMsg = ((ZoneCultivatInfoMsg)(nextTeamInfo)).RatingInfo;
					if (playerCultivateScriptRatingMsg == null)
					{
						return;
					}
					break;
				case 1:
				{
					CultivationComponent cultivationComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationRatingChangeInfo, Evt_CultivationRatingChanged>)(this)).Owner)).CultivationComp();
					CultivationRatingData cultivationRatingData = ((CultivationComponent)(cultivationComponent)).GetRating();
					CultivationRatingData cultivationRatingData2 = ServerDataConverter.GetCultivationRatingData((PlayerCultivateScriptRatingMsg)(playerCultivateScriptRatingMsg));
					((CultivationTeamPropertyChecker<CultivationRatingChangeInfo, Evt_CultivationRatingChanged>)(this)).Changed = (((byte)(1))) != 0;
					ChangeInfo = new CultivationRatingChangeInfo
					{
						PrevRatingGradeName = cultivationRatingData.NameTextID,
						NextRatingGradeName = cultivationRatingData2.NameTextID,
						PrevRatingGradeLevel = cultivationRatingData.Level,
						NextRatingGradeLevel = cultivationRatingData2.Level,
						PrevRatingScore = cultivationRatingData.Score,
						NextRatingScore = cultivationRatingData2.Score
					};
					((CultivationComponent)(cultivationComponent)).SyncFromCultivateNotify((CultivationRatingData)(cultivationRatingData2));
					return;
				}
				}
				num = 1;
			}
		}
	}
}
