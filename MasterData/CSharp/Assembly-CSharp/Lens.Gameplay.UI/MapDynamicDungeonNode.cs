using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapDynamicDungeonNode : MapNode
{
	public MapDynamicDungeonNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapDungeonNode.prefab";
	}

	public MapDynamicDungeonNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapDungeonNode.prefab";
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNode = trans.Find("aniRoot/nodeIcon").gameObject.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
		imgNodeBg = imgNodeGo.GetComponent<LImage>();
		btnNode = go.GetComponent<LButton>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
	}
}
