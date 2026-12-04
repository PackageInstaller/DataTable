using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class WallFurnitureEntity : HomeLandVirtualWallMountedEntity
{
	public const string CharacterPath = "Res/03_Prefabs/HomeLand/Furniture/Window.prefab";

	public static WallFurnitureEntity CreateBuilding(HomeLandEntityData homeLandEntityData)
	{
		WallFurnitureEntity wallFurnitureEntity = ClassPool<WallFurnitureEntity>.Get();
		wallFurnitureEntity.Init(homeLandEntityData);
		wallFurnitureEntity.OnEntityCreate();
		return wallFurnitureEntity;
	}

	public override string GetEntityLoadPath()
	{
		return "Res/03_Prefabs/HomeLand/Furniture/Window.prefab";
	}
}
