using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapAbbysNode : MapNode
{
	public MapAbbysNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapAbbysNode.prefab";
	}

	public MapAbbysNode(int type)
		: base(type)
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapAbbysNode.prefab";
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNode = trans.Find("aniRoot/mask/nodeIcon").gameObject.GetComponent<LImage>();
		imgNodeBg = trans.Find("aniRoot/nodeIconBg").gameObject.GetComponent<LImage>();
		imgNodeBg.gameObject.SetActive(value: true);
		btnNode = go.GetComponent<LButton>();
		animation = go.GetComponent<Animation>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/mask/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		trans.Reset(parent);
		ResetBigMip();
	}

	public override void SetWorldMapId(int worldMapId)
	{
		base.worldMapId = worldMapId;
	}

	public override int GetWorldMapId()
	{
		return worldMapId;
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		bool flag = isShow;
		bool flag2 = CheckShow(mapData);
		bool flag3 = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700) & flag2;
		SetShow(flag3);
		if (flag3 && !flag)
		{
			RefreshPosByMapData(mapData);
		}
	}
}
