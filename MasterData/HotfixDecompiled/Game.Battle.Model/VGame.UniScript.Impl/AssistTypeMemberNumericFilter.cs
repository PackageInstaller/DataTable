namespace VGame.UniScript.Impl
{
	public static class AssistTypeMemberNumericFilter
	{
		public static bool Matches(cfg.Style.EStyleChangeType memberType, cfg.Style.EStyleChangeType requiredType)
		{
			return ((requiredType != cfg.Style.EStyleChangeType.Nan) ? 0 : 1) switch
			{
				1 => (byte)(0) != 0, 
				_ => ExprUtility.And(((int)memberType), ((int)requiredType)) == (int)requiredType, 
			};
		}
	}
}
