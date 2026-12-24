namespace VGame.ModelView
{
	[Flags]
	public enum LockMask : byte
	{
		None = 0,
		Rotation = 1,
		Position = 2,
		Both = Rotation | Position,
		PositionX = 4,
		PositionY = 8,
		PositionZ = 0x10,
		RotationX = 0x20,
		RotationY = 0x40,
		RotationZ = 0x80,
		PositionAll = PositionX | PositionY | PositionZ,
		RotationAll = RotationX | RotationY | RotationZ,
		BothAll = PositionAll | RotationAll,
		PositionY_Rotation = Rotation | PositionY
	}
}
