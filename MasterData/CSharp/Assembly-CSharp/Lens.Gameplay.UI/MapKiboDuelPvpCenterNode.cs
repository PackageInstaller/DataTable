using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapKiboDuelPvpCenterNode : MapNode
{
	private Transform reddotNormal;

	public MapKiboDuelPvpCenterNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelPvpCenterNode.prefab";
	}

	public MapKiboDuelPvpCenterNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelPvpCenterNode.prefab";
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		bool flag = base.CheckShow(mapData);
		return CheckOtherCondition() & flag;
	}

	public bool CheckOtherCondition()
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1110);
	}

	protected override void GenerateNode(Transform parent)
	{
		base.GenerateNode(parent);
		reddotNormal = trans.Find("aniRoot/reddot");
		reddotNormal.gameObject.SetActive(value: false);
	}
}
