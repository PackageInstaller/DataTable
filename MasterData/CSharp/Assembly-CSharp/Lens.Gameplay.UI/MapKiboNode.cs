using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapKiboNode : MapNode
{
	public LTextMeshProUGUI txtNode;

	public Transform imgNodeMaskTrans;

	private new LImage locationImg;

	public bool isMiniMap;

	public int petId;

	public int enemyPackId;

	public int enemyIndex;

	public bool fromServerTrack;

	public MapKiboNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboNode.prefab";
	}

	public MapKiboNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboNode.prefab";
	}

	public override void Generate(Transform parent, bool bIsMiniMap = false)
	{
		isMiniMap = bIsMiniMap;
		base.Generate(parent, bIsMiniMap);
		RefreshView();
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNodeMaskTrans = trans.Find("aniRoot/mask");
		imgNode = trans.Find("aniRoot/mask/nodeIcon").gameObject.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
		imgNodeBg = imgNodeGo.GetComponent<LImage>();
		btnNode = go.GetComponent<LButton>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/mask/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		txtNode = trans.Find("aniRoot/Txt_Name").gameObject.GetComponent<LTextMeshProUGUI>();
		locationImg = trans.Find("aniRoot/mask/nodeIcon/location")?.gameObject.GetComponent<LImage>();
		locationImg?.LoadSprite("UI/Atlas/MapNode/tex_icon_mapnode_location.png", isAtlas: true, ELImageLoadType.ForceAsync);
		trans.Reset(parent);
		ResetBigMip();
	}

	public override void ResetBigMip()
	{
		if (!IsMiniMap)
		{
			SetSize(new Vector2(100f, 100f));
			SetMaskScale(Vector2.one);
			if (btnNode != null)
			{
				btnNode.enabled = true;
			}
			if (imgNodeP != null)
			{
				imgNodeP.raycastTarget = true;
			}
		}
	}

	public void SetMaskScale(Vector2 scale)
	{
		imgNodeMaskTrans.localScale = scale;
	}

	public override void RefreshNodeTraceState()
	{
		if (IsMiniMap)
		{
			StopTraceEffect();
		}
		else
		{
			base.RefreshNodeTraceState();
		}
	}

	public new void RefreshView()
	{
		txtNode.text = name;
	}

	public override void OnReset()
	{
		base.OnReset();
		txtNode = null;
		imgNodeMaskTrans = null;
		petId = 0;
		enemyPackId = 0;
		enemyIndex = 0;
		fromServerTrack = false;
	}

	public void InitDataFromLuaTable(LuaTable luaNode)
	{
		id = luaNode.Get<int>("id");
		configPos = luaNode.Get<Vector3>("configPos");
		iconPath = luaNode.Get<string>("iconPath");
		name = luaNode.Get<string>("name");
		sceneId = luaNode.Get<int>("sceneId");
		petId = luaNode.Get<int>("petId");
		enemyPackId = luaNode.Get<int>("enemyPackId");
		enemyIndex = luaNode.Get<int>("enemyIndex");
	}

	public void InitDataFromTrackInfo(KiboTrackNodeInfo trackInfo)
	{
		if (trackInfo != null)
		{
			id = trackInfo.id;
			configPos = trackInfo.pos;
			iconPath = trackInfo.icon;
			iconBg = trackInfo.iconBg;
			name = trackInfo.name;
			desc = trackInfo.desc;
			sceneId = (int)trackInfo.sceneId;
			worldMapId = trackInfo.worldMapId;
			filterMarkId = trackInfo.filterMarkId;
			param = trackInfo.param;
			petId = trackInfo.petId;
			enemyPackId = trackInfo.enemyPackId;
			enemyIndex = trackInfo.enemyIndex;
			fromServerTrack = trackInfo.fromServerTrack;
		}
	}
}
