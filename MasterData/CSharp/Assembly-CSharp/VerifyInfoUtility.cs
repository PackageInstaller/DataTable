using Protocal.Cs;

public static class VerifyInfoUtility
{
	public static string ConvertToString(this BattleVerifyInfo verifyInfo)
	{
		return $"battleIndex:{verifyInfo.battleIndex} relatedIndex:{verifyInfo.relatedIndex} skillVerifyType:{verifyInfo.sourceType.ToString()} source_id:{verifyInfo.sourceId} opTime:{verifyInfo.opTime}";
	}
}
