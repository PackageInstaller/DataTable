namespace VGame.RenderCore
{
	[Serializable]
	public struct VGameObjectLightmapData
	{
		[SerializeField]
		public byte LightmapIndex;

		[SerializeField]
		public short RendererIndex;

		[SerializeField]
		public Vector4 LightmapST;
	}
}
