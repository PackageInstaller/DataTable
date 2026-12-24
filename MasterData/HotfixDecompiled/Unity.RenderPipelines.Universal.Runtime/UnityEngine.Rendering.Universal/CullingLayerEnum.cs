namespace UnityEngine.Rendering.Universal
{
	[Flags]
	public enum CullingLayerEnum
	{
		Default = 0,
		TransparentFX = 2,
		IgnoreRaycast = 4,
		UINotBlur = 8,
		Water = 0x10,
		UI = 0x20,
		WorldUI = 0x40,
		Npc = 0x80,
		Player = 0x100,
		Ground = 0x200,
		Field = 0x400,
		Plant = 0x800,
		PlayerA = 0x1000,
		WorldUI_Furniture = 0x2000,
		PlayerB = 0x4000,
		PlayerC = 0x8000,
		PlayerD = 0x10000,
		piece = 0x20000,
		Unused3 = 0x40000,
		ghost = 0x80000,
		piece_block = 0x100000,
		Unused4 = 0x200000,
		NotEffect_1 = 0x400000,
		NotEffect_2 = 0x800000,
		Unused5 = 0x1000000,
		FurObject = 0x2000000,
		YIUI3DLayer = 0x4000000,
		PostProcessing = 0x8000000,
		Trail = 0x10000000,
		GrassCulling = 0x20000000,
		VoxelDebug = 0x40000000,
		AirWall = int.MinValue
	}
}
