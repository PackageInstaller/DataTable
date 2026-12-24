namespace UnityEngine
{
	[Serializable]
	public struct CharacterCaptureVariantGroup
	{
		public int characterId;

		public string prefab;

		public List<SerializeShaderVariant> shaderVariants;
	}
}
