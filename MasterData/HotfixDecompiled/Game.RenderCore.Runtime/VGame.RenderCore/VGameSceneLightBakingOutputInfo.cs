namespace VGame.RenderCore
{
	[Serializable]
	internal struct VGameSceneLightBakingOutputInfo
	{
		[SerializeField]
		internal Light Target;

		[SerializeField]
		internal VGameLightBakingOutputData BakingOutput;
	}
}
