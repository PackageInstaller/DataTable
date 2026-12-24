namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.Inquiry)]
	public class CultivationInquiryChecker : CultivationTeamPropertyChecker<CultivationInquiryChangeInfo, Evt_CultivationInquiryChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 0;
			ZoneCultivateInquiryInfo zoneCultivateInquiryInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					zoneCultivateInquiryInfo = ((ZoneCultivatInfoMsg)(nextTeamInfo)).InquiryInfo;
					if (zoneCultivateInquiryInfo == null)
					{
						return;
					}
					break;
				case 1:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationInquiryChangeInfo, Evt_CultivationInquiryChanged>)(this)).Owner)).ScriptComp();
					((CultivationScriptComponent)(cultivationScriptComponent)).SyncFromCultivateNotify((ZoneCultivateInquiryInfo)(zoneCultivateInquiryInfo), (notifyCmdID));
					((CultivationTeamPropertyChecker<CultivationInquiryChangeInfo, Evt_CultivationInquiryChanged>)(this)).Changed = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					(int, bool) tuple = ((CultivationScriptComponent)(cultivationScriptComponent)).GetInvestigateRedDotCount();
					ChangeInfo = new CultivationInquiryChangeInfo
					{
						Count = tuple.Item1,
						Expired = tuple.Item2
					};
					return;
				}
				}
				num = 1;
			}
		}
	}
}
