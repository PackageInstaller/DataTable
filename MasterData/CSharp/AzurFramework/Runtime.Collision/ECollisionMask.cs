namespace Runtime.Collision;

public enum ECollisionMask
{
	None = 0,
	All = int.MaxValue,
	Default = 1,
	NPC = 2,
	Hero = 4,
	ControllableEntity = 8,
	WorldInteractHud = 16,
	WorldInteract = 32,
	WorldAreaUnit = 64,
	Monster = 128,
	Pet = 256,
	WorldItem = 512,
	MoveVehicle = 1024,
	LocalWeather = 2048
}
