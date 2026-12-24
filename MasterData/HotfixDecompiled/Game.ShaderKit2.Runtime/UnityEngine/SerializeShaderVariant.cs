namespace UnityEngine
{
	[Serializable]
	public struct SerializeShaderVariant
	{
		public ShaderWarmUpType WarmUpType;

		public byte ShaderIndex;

		public PassType PassType;

		public EGraphicQuality Quality;

		public byte[] KeywordsIndex;

		public byte[] DisabledPassIndex;
	}
}
