using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapEliteBossNode : MapNode
{
	public LTextMeshProUGUI txtNode;

	public Transform imgNodeMaskTrans;

	private LImage nodeIconBg;

	public MapEliteBossNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapEliteBossNode.prefab";
	}

	public MapEliteBossNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapEliteBossNode.prefab";
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNodeMaskTrans = trans.Find("aniRoot/mask");
		imgNode = trans.Find("aniRoot/mask/nodeIcon").gameObject.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
		nodeIconBg = trans.Find("aniRoot/mask/nodebg").gameObject.GetComponent<LImage>();
		imgNodeBg = imgNodeGo.GetComponent<LImage>();
		btnNode = go.GetComponent<LButton>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/mask/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		location.SetActive(value: false);
		txtNode = trans.Find("aniRoot/Txt_Name").gameObject.GetComponent<LTextMeshProUGUI>();
		nodeIconBg.LoadSprite("UI/Atlas/MapNode/tex_icon_mapnode_boss_sjbg.png", isAtlas: true, ELImageLoadType.ForceAsync);
		trans.Reset(parent);
		SetMaskScale(Vector2.one);
		SetLocationImg();
		ResetBigMip();
		RefreshView();
	}

	public override void RefreshRelativeHeightPos(bool canShow, int index)
	{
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

	public override void LoadIconsSync()
	{
		LoadEliteBossIcons(ELImageLoadType.ForceSync);
	}

	public override void LoadIconsAsync()
	{
		LoadEliteBossIcons(ELImageLoadType.ForceAsync);
	}

	public override void RefreshLockState()
	{
		if (!(trans == null))
		{
			LoadIconsSync();
			RefreshView();
		}
	}

	public override void LoadMaterial(bool needShow)
	{
		if (!(trans == null))
		{
			LImage[] componentsInChildren = trans.GetComponentsInChildren<LImage>(includeInactive: true);
			string path = "UI/MapMask/Sdf/mat_minimap_mask_bossbg";
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].LoadMaterial(path);
			}
		}
	}

	public override void RefreshView()
	{
		if (IsMiniMap)
		{
			SetNameVisible(isVisible: false);
			return;
		}
		SetNameVisible(isVisible: true);
		txtNode.text = GetLevelNameText();
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		if (!ShouldShowByServerState())
		{
			return false;
		}
		return base.CheckShow(mapData);
	}

	private bool ShouldShowByServerState()
	{
		int worldMapObjectId = GetWorldMapObjectId();
		if (worldMapObjectId <= 0)
		{
			return true;
		}
		return (AzurWorld.service?.map)?.IsDynamicObjectActive(sceneId, worldMapObjectId) ?? true;
	}

	private int GetWorldMapObjectId()
	{
		if (worldMapId <= 0)
		{
			return id;
		}
		return worldMapId;
	}

	private ObjectServerData GetServerData()
	{
		return AzurWorld.service?.map?.GetServerData(GetWorldMapObjectId());
	}

	private void LoadEliteBossIcons(ELImageLoadType loadType)
	{
		if (filterMarkId > 0)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
			if (data.icon != null && data.icon.Length != 0)
			{
				iconPath = data.icon[0];
			}
			if (data.iconBg != null && data.iconBg.Length != 0)
			{
				iconBg = data.iconBg[0];
			}
		}
		if (nodeIconBg != null)
		{
			nodeIconBg.gameObject.SetActive(value: true);
		}
		if (!string.IsNullOrEmpty(iconPath) && imgNode != null)
		{
			imgNode.LoadSprite(iconPath, isAtlas: true, loadType);
			imgNode.enabled = true;
		}
		else if (imgNode != null)
		{
			imgNode.enabled = false;
		}
		if (imgNodeGo == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(iconBg))
		{
			if (iconBgResize && trans != null)
			{
				imgNodeGo.GetComponent<RectTransform>().offsetMin = Vector2.zero;
				imgNodeGo.GetComponent<RectTransform>().offsetMax = Vector2.zero;
			}
			imgNodeGo.transform.ActiveTrans(isActive: true);
			imgNodeBg.LoadSprite(iconBg, isAtlas: true, loadType);
		}
		else
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
	}

	private string GetLevelNameText()
	{
		if (param <= 0)
		{
			return name ?? string.Empty;
		}
		int worldMapObjectId = ((worldMapId > 0) ? worldMapId : id);
		return "Lv." + EntityLevelUtility.GetMapNodeEnemyLevel(param, worldMapObjectId, sceneId) + " " + name;
	}

	public override void OnReset()
	{
		base.OnReset();
		imgNodeMaskTrans = null;
		nodeIconBg = null;
		txtNode = null;
	}
}
