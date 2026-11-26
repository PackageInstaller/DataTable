using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapRebornDoorNode : MapNode
{
	private const string RebornDoorNodePath = "UI/Pages/Map/BigMap/cellMapRebornDoorNode.prefab";

	public Transform imgNodeMaskTrans;

	public LTextMeshProUGUI txtNode;

	public MapRebornDoorNode()
	{
		InitPrefabPath();
	}

	public MapRebornDoorNode(int type)
		: base(type)
	{
		base.type = type;
		InitPrefabPath();
	}

	private void InitPrefabPath()
	{
		PATH_BIGMAPNODE = "UI/Pages/Map/BigMap/cellMapRebornDoorNode.prefab";
		PATH_MINIMAPNODE = "UI/Pages/Map/BigMap/cellMapRebornDoorNode.prefab";
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapRebornDoorNode.prefab";
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		if (worldMapId <= 0)
		{
			return false;
		}
		if (!RebornDoorMapQuery.IsActivated(sceneId, worldMapId))
		{
			return false;
		}
		return base.CheckShow(mapData);
	}

	protected override void GenerateNode(Transform parent)
	{
		PATH_MAPNODE = (IsMiniMap ? PATH_MINIMAPNODE : PATH_BIGMAPNODE);
		if (go != null)
		{
			m_Loader?.Recycle(go);
			go = null;
			trans = null;
		}
		go = TakeMiniMapAsyncCellOrSpawn();
		if (go == null)
		{
			MJLog.LogError("[MapNode] GenerateNode failed! go is null. PATH={0}, type={1}, id={2}, loader={3}", PATH_MAPNODE, type, id, (loader != null) ? "valid" : "null");
			return;
		}
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNodeMaskTrans = trans.Find("aniRoot/mask");
		imgNodeMaskTrans.localScale = Vector3.one;
		imgNode = trans.Find("aniRoot/mask/nodeIcon").gameObject.GetComponent<LImage>();
		if (imgNode != null)
		{
			imgNode.color = Color.white;
		}
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
		imgNodeGo.transform.localScale = Vector3.one;
		imgNodeBg = imgNodeGo.GetComponent<LImage>();
		btnNode = go.GetComponent<LButton>();
		imgNodeP = go.GetComponent<LImage>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffectParent = trans;
		location = trans.Find("aniRoot/mask/nodeIcon/location")?.gameObject;
		locationTrans = location?.GetComponent<RectTransform>();
		location?.SetActive(value: false);
		showLocation = false;
		txtNode = trans.Find("aniRoot/Txt_Name").gameObject.GetComponent<LTextMeshProUGUI>();
		SetLocationImg();
		trans.Reset(parent);
		ResetBigMip();
		RefreshView();
	}

	public void SetMaskScale(Vector2 scale)
	{
		if (imgNodeMaskTrans != null)
		{
			imgNodeMaskTrans.localScale = scale;
		}
		if (imgNodeGo != null)
		{
			imgNodeGo.transform.localScale = scale;
		}
	}

	public void SetNameVisible(bool isVisible)
	{
		if (txtNode != null)
		{
			txtNode.gameObject.SetActive(isVisible);
		}
	}

	public override void RefreshView()
	{
		if (!(txtNode == null))
		{
			if (IsMiniMap)
			{
				SetNameVisible(isVisible: false);
				return;
			}
			SetNameVisible(isVisible: true);
			txtNode.text = name;
		}
	}

	public override void LoadIconBg()
	{
		if (!(imgNodeGo == null))
		{
			imgNodeGo.transform.ActiveTrans(isActive: true);
			if (!string.IsNullOrEmpty(iconBg))
			{
				imgNodeBg.LoadSprite(iconBg, isAtlas: true, ELImageLoadType.ForceSync);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		imgNodeMaskTrans = null;
		txtNode = null;
	}
}
