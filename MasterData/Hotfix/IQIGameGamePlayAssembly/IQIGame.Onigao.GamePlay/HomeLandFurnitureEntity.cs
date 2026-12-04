using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandFurnitureEntity : BaseHomeLandEntity
{
	public const string CharacterPath = "Res/03_Prefabs/HomeLand/Furniture/Sofa.prefab";

	public override int Height => 0;

	protected override void Init(HomeLandEntityData homeLandEntityData)
	{
		base.Init(homeLandEntityData);
		canInteract = true;
	}

	public static HomeLandFurnitureEntity CreateBuilding(HomeLandEntityData homeLandEntityData)
	{
		HomeLandFurnitureEntity homeLandFurnitureEntity = ClassPool<HomeLandFurnitureEntity>.Get();
		homeLandFurnitureEntity.Init(homeLandEntityData);
		homeLandFurnitureEntity.OnEntityCreate();
		return homeLandFurnitureEntity;
	}

	public override bool EditEnd(bool save)
	{
		bool flag = base.EditEnd(save);
		if (flag)
		{
			HomeLandInteractComponent component = GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
			if (component == null)
			{
				return flag;
			}
			component.RefreshInteractPoints();
		}
		return flag;
	}

	public override async UniTask LoadAndInstantiate()
	{
		await base.LoadAndInstantiate();
		GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent)?.RefreshInteractPoints();
	}

	public override string GetEntityLoadPath()
	{
		return "Res/03_Prefabs/HomeLand/Furniture/Sofa.prefab";
	}
}
