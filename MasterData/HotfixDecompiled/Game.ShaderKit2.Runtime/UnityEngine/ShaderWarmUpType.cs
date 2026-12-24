namespace UnityEngine
{
	[Serializable]
	[Flags]
	public enum ShaderWarmUpType
	{
		Unknown = 0,
		SinglePrefab = 1,
		Character = 2,
		Effect = 4,
		Scene = 8,
		UI = 0x10,
		DynamicMat = 0x20,
		Other = 0x40,
		Common = 0x80,
		CustomSVC_XUZHANG = 0x100,
		CharacterCapture = 0x200,
		CharacterPrefab = 0x400
	}
}
