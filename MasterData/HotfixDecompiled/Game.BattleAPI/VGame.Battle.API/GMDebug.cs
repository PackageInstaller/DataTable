namespace VGame.Battle.API
{
	internal static class GMDebug
	{
		internal static void StartInitFakeSpt(Scene scene)
		{
			BattleAPI.StartInitFakeSpt((Scene)(scene));
		}

		internal static void SetLogicFakeSptName(Scene scene, string name)
		{
			BattleAPI.SetFakeSptName((Scene)(scene), (string)(name));
		}
	}
}
