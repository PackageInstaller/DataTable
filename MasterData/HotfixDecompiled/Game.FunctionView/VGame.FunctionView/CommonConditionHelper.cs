namespace VGame.FunctionView
{
	public static class CommonConditionHelper
	{
		public static string GetDescription(CultivationConditionBase condition)
		{
			return ConditionDescRenderer.RenderDesc((CultivationConditionBase)(condition));
		}

		public static void GetDescriptions(List<CultivationConditionBase> conditions, List<string> output)
		{
			ConditionDescRenderer.RenderDescList((List<CultivationConditionBase>)(conditions), (List<string>)(output));
		}
	}
}
