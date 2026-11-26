using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapNestCoopNode : MapNode
{
	public new int worldMapId;

	public int areaId;

	public int poolID;

	private RectTransform icon_mask;

	public MapNestCoopNode()
	{
		type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapNestCoopNode.prefab";
	}

	public MapNestCoopNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapNestCoopNode.prefab";
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNode = trans.Find("aniRoot/mask/nodeIcon").gameObject.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
		imgNodeBg = imgNodeGo.GetComponent<LImage>();
		btnNode = go.GetComponent<LButton>();
		animation = go.GetComponent<Animation>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/mask/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		icon_mask = trans.Find("aniRoot/mask").GetComponent<RectTransform>();
		float num = (IsMiniMap ? 0.5f : 1f);
		icon_mask.localScale = Vector3.one * num;
		trans.Reset(parent);
		ResetBigMip();
		SetLocationImg();
	}

	public override void SetLocationImg()
	{
		locationImg = location?.GetComponent<LImage>();
		if (locationImg == null)
		{
			locationImg = trans.Find("aniRoot/mask/nodeIcon/location/icon")?.gameObject.GetComponent<LImage>();
		}
		locationImg?.LoadSprite("UI/Atlas/MapNode/tex_icon_mapnode_location.png", isAtlas: true, ELImageLoadType.ForceAsync);
	}

	public override void SetWorldMapId(int worldMapId)
	{
		this.worldMapId = worldMapId;
	}

	public override int GetWorldMapId()
	{
		return worldMapId;
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		bool flag = isShow;
		bool flag2 = CheckShow(mapData);
		bool flag3 = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(2001) & flag2;
		SetShow(flag3);
		if (flag3 && !flag)
		{
			RefreshPosByMapData(mapData);
		}
	}
}
