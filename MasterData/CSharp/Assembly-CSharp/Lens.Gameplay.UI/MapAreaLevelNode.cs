using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapAreaLevelNode : MapNode
{
	private Transform reddotNormal;

	public MapAreaLevelNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelAreaLevelNode.prefab";
	}

	public MapAreaLevelNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelAreaLevelNode.prefab";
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
		if (IsMiniMap)
		{
			reddotNormal.gameObject.SetActive(value: false);
		}
		else if (filterMarkId > 0)
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer("KiboDuel_MapNodeDisplay", new RedDotRenderConfig(reddotNormal.gameObject));
			AzurWorld.RedDotMgr.RefreshRedDot("KiboDuel_MapNodeDisplay");
		}
		else
		{
			reddotNormal.gameObject.SetActive(value: false);
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (!IsMiniMap)
		{
			LuaShitManager.L_ReddotManager.DoAction("clearNew", "kiBoDuelAreaLevel");
		}
	}
}
