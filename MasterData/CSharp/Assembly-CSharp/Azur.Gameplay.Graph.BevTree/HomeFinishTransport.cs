using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.Graph.BevTree;

[Name("结束搬运", 0)]
[Description("结束搬运")]
public class HomeFinishTransport : HomeUpdateBaseAction
{
	[Name("目标bool", 0)]
	public BBParameter<bool> targetValue;

	protected override string info => "结束搬运";

	protected override EStartStatus OnStart()
	{
		if (!(entity.entity is HomePetEntity homePetEntity))
		{
			return EStartStatus.Failure;
		}
		if (homePetEntity == null)
		{
			return EStartStatus.Failure;
		}
		targetValue.SetValue(value: false);
		uint workBuild = homePetEntity.homePetData.GetPetObject().storeData.workBuild;
		List<HomeBuildProductData> products = StoreManager.GetStore<HomeStore>().GetBuildData(workBuild).products;
		for (int i = 0; i < products.Count; i++)
		{
			HomeBuildProductData homeBuildProductData = products.get_Item(i);
			if (!homeBuildProductData.GetIsTransportByPet())
			{
				homeBuildProductData.SetIsTransportByPet();
				break;
			}
		}
		bool flag = true;
		for (int j = 0; j < products.Count; j++)
		{
			if (!products.get_Item(j).GetIsTransportByPet())
			{
				flag = false;
				break;
			}
		}
		(entity.entity as HomePetEntity)?.SetTreeBlackboard("canTransport", !flag);
		EndAction();
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		return true;
	}
}
