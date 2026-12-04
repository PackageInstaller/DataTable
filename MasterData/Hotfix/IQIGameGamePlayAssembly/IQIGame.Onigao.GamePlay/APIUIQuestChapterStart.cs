namespace IQIGame.Onigao.GamePlay;

public static class APIUIQuestChapterStart
{
	public const float AutoCloseSecond = 2f;

	public static string GetPopViewPath(string assetName)
	{
		return $"Res/03_Prefabs/UI/Quest/{assetName}.prefab";
	}
}
