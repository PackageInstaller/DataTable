using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class DoorEntity : HomeLandVirtualWallMountedEntity
{
	public const string CharacterPath = "Res/03_Prefabs/HomeLand/Furniture/Door.prefab";

	public override bool AlignToWallBottom => true;

	protected override HomeLandWallSurfaceSide OccupiedSurfaceSides => HomeLandWallSurfaceSide.Both;

	public static DoorEntity CreateBuilding(HomeLandEntityData homeLandEntityData)
	{
		DoorEntity doorEntity = ClassPool<DoorEntity>.Get();
		doorEntity.Init(homeLandEntityData);
		doorEntity.OnEntityCreate();
		return doorEntity;
	}

	public override string GetEntityLoadPath()
	{
		return "Res/03_Prefabs/HomeLand/Furniture/Door.prefab";
	}
}
