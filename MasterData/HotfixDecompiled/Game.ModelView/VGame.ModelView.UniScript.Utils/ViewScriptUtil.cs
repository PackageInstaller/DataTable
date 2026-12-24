namespace VGame.ModelView.UniScript.Utils
{
	public static class ViewScriptUtil
	{
		[UniTypeCollect(UniCollectType.Basic, 1)]
		public static List<System.Type> s_preferedTypes = new List<System.Type>
		{
			typeof(AnimationCurve),
			typeof(GameObject)
		};

		[UniTypeCollect(UniCollectType.Enum, 1)]
		public static List<System.Type> s_enumTypes = new List<System.Type> { typeof(AT_PlayEffect.EEffectPosMode) };
	}
}
