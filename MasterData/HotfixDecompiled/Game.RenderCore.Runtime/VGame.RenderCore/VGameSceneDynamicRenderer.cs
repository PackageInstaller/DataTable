namespace VGame.RenderCore
{
	[Serializable]
	internal struct VGameSceneDynamicRenderer
	{
		[SerializeField]
		internal short RendererIndex;

		[SerializeField]
		internal Vector3 LastPosition;
	}
}
