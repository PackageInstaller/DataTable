using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapCollectionNode : MapNode
{
	public TDWorldmap configData;

	private int _collectionId;

	private bool _isMiniMap;

	protected LImage imgIcon;

	protected LImage imgIconCollect;

	protected LImage imgIconCollectLock;

	protected GameObject goImagBg;

	protected GameObject goToggleWorking;

	protected LToggle toggleWorking;

	protected LToggle toggleFullStatus;

	protected GameObject goNotFix;

	protected GameObject goTopHalf;

	protected GameObject goUnlock;

	protected GameObject goLock;

	protected GameObject goImgCollect;

	private readonly Action m_onCollectionIconLoaded;

	protected GameObject goUnBuilt;

	protected GameObject goNoPet;

	protected GameObject goWorking;

	protected GameObject goFull;

	protected GameObject workingCircle;

	protected GameObject goCollectTxt;

	protected LImage workingProgress;

	protected Animation collectAnimation;

	private string iconbgPath;

	private string m_loadingIconPath;

	private int m_iconLoadLeft;

	private float cacheMapDataImgScale = 1f;

	public override bool isUnLock
	{
		get
		{
			EnsureCollectionId();
			MapConst.CollectionStatus collectionStatus = StoreManager.GetStore<HomeStore>().WorldCollectModule.GetCollectionStatus(_collectionId);
			isUnlock = collectionStatus != MapConst.CollectionStatus.UnFixed;
			return isUnlock;
		}
		set
		{
			isUnlock = value;
		}
	}

	public MapCollectionNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapCollectionNode.prefab";
		iconBg = "UI/Atlas/AreaMap/tex_areamap_icon_fieldbg.png";
		m_onCollectionIconLoaded = OnCollectionIconLoaded;
	}

	public MapCollectionNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapCollectionNode.prefab";
		iconBg = "UI/Atlas/AreaMap/tex_areamap_icon_fieldbg.png";
		m_onCollectionIconLoaded = OnCollectionIconLoaded;
	}

	public override void Generate(Transform parent, bool isMiniMap = false)
	{
		ResetRecycled();
		_isMiniMap = isMiniMap;
		GenerateNode(parent);
		if (!(go == null))
		{
			go.name = id + "t" + type;
			RefreshView(ELImageLoadType.ForceAsync);
			CheckRefreshTranScale();
		}
	}

	public override void GenerateWithoutIcons(Transform parent, bool isMiniMap = false)
	{
		ResetRecycled();
		_isMiniMap = isMiniMap;
		GenerateNode(parent);
		if (!(go == null))
		{
			go.name = id + "t" + type;
			CheckRefreshTranScale();
			SetShow(true);
		}
	}

	public override void LoadIconsSync()
	{
		RefreshView(ELImageLoadType.ForceSync);
	}

	public override void LoadIconsAsync()
	{
		RefreshView(ELImageLoadType.ForceAsync);
	}

	protected override void GenerateNode(Transform parent)
	{
		go = SpawnCollectionNode();
		if (go == null)
		{
			trans = null;
			return;
		}
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		goImgCollect = trans.Find("aniRoot/img_collect")?.gameObject;
		goUnlock = trans.Find("aniRoot/img_collect/imgUnlock")?.gameObject;
		goLock = trans.Find("aniRoot/img_collect/imgLock")?.gameObject;
		imgIconCollect = goUnlock?.GetComponent<LImage>();
		imgIconCollectLock = goLock?.GetComponent<LImage>();
		goImagBg = trans.Find("aniRoot/iconBg")?.gameObject;
		btnNode = trans.Find("aniRoot/img_collect/content/tophalf/Button")?.gameObject.GetComponent<LButton>();
		animation = go.GetComponent<Animation>();
		traceEffect = go.GetComponent<UIEffectControl>();
		chooseParent = trans.Find("aniRoot/img_collect/IsChoose")?.GetComponent<RectTransform>();
		traceEffectParent = trans;
		trans.Find("aniRoot/img_collect").transform.localScale = Vector3.one;
		trans.Reset(parent);
		ResetBigMip();
	}

	private GameObject SpawnCollectionNode()
	{
		if (_isMiniMap)
		{
			return TakeMiniMapAsyncCellOrSpawn();
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GameObject>(PATH_MAPNODE, EAssetOperationModule.UI);
		try
		{
			return assetOperation.Success ? TakeMiniMapAsyncCellOrSpawn() : null;
		}
		finally
		{
			assetOperation.Dispose();
		}
	}

	private Transform FindTransformByName(Transform parent, string name)
	{
		if (parent.name == name)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child.name == name)
			{
				return child;
			}
			Transform transform = FindTransformByName(child, name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public int GetCollectionId()
	{
		return _collectionId;
	}

	public void SetCollectionId(int collectId)
	{
		_collectionId = collectId;
		param = collectId;
		RefreshIconData();
	}

	public int GetWorldFilterMarkId()
	{
		if (configData.filterMark <= 0)
		{
			return filterMarkId;
		}
		return configData.filterMark;
	}

	private void RefreshIconData()
	{
		int worldFilterMarkId = GetWorldFilterMarkId();
		if (worldFilterMarkId <= 0)
		{
			return;
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(worldFilterMarkId);
		if (data.id != 0)
		{
			if (data.icon != null && data.icon.Length != 0)
			{
				iconPath = data.icon[0];
			}
			if (data.iconBg != null && data.iconBg.Length != 0)
			{
				iconbgPath = data.iconBg[0];
				iconBg = data.iconBg[0];
			}
		}
	}

	private void EnsureCollectionId()
	{
		if (_collectionId > 0)
		{
			return;
		}
		if (param > 0)
		{
			SetCollectionId(param);
			return;
		}
		int num = ((id > 0) ? id : worldMapId);
		if (num > 0 && TDHomeCollectionWorldTable.GetWorkingPointBuildId(num, out var buildingId))
		{
			SetCollectionId(buildingId);
		}
	}

	private void RefreshView(ELImageLoadType ForceSync)
	{
		bool flag = isUnLock;
		if (_isMiniMap)
		{
			goTopHalf?.SetActive(value: false);
			goImagBg?.SetActive(value: true);
			if (string.IsNullOrEmpty(iconbgPath))
			{
				RefreshIconData();
			}
			goLock?.ActiveTrans(!flag);
		}
		else
		{
			goTopHalf?.SetActive(value: true);
			goImagBg?.SetActive(value: true);
			goLock?.ActiveTrans(!flag);
			goNoPet?.ActiveTrans(isActive: false);
			goFull?.ActiveTrans(isActive: false);
		}
		ShowCollectionIconWhenReady(ForceSync);
	}

	private void ShowCollectionIconWhenReady(ELImageLoadType loadType)
	{
		if (m_loadingIconPath == iconbgPath && !IsCollectionIconLoading())
		{
			goImgCollect?.SetActive(value: true);
			return;
		}
		goImgCollect?.SetActive(value: false);
		if (!(m_loadingIconPath == iconbgPath))
		{
			m_loadingIconPath = iconbgPath;
			m_iconLoadLeft = 0;
			if (imgIconCollect != null)
			{
				m_iconLoadLeft++;
			}
			if (imgIconCollectLock != null)
			{
				m_iconLoadLeft++;
			}
			imgIconCollect?.LoadSprite(iconbgPath, isAtlas: true, loadType, m_onCollectionIconLoaded);
			imgIconCollectLock?.LoadSprite(iconbgPath, isAtlas: true, loadType, m_onCollectionIconLoaded);
		}
	}

	private void OnCollectionIconLoaded()
	{
		if (m_iconLoadLeft > 0 && !(go == null))
		{
			m_iconLoadLeft--;
			if (m_iconLoadLeft <= 0 && !IsCollectionIconLoading())
			{
				goImgCollect?.SetActive(value: true);
			}
		}
	}

	private bool IsCollectionIconLoading()
	{
		if (!(imgIconCollect != null) || !imgIconCollect.IsLoading)
		{
			if (imgIconCollectLock != null)
			{
				return imgIconCollectLock.IsLoading;
			}
			return false;
		}
		return true;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (!(trans == null) && trans.gameObject.activeSelf)
		{
			Vector3 vector = mapData.WorldToLocal(configPos);
			if (trans != null)
			{
				trans.SetAnchoredPosition(vector.x, vector.y);
				cacheMapDataImgScale = 1f / mapData.imgScale;
				CheckRefreshTranScale();
			}
		}
	}

	private void CheckRefreshTranScale()
	{
		float num = (_isMiniMap ? 0.5f : 1f) * cacheMapDataImgScale;
		trans.SetScale(num, num, num);
	}

	private void ShowCanCollectAnim()
	{
		if (!(collectAnimation == null))
		{
			collectAnimation.Stop();
		}
	}

	public override void SetShow(bool canShow)
	{
		base.SetShow(canShow);
	}

	public override void RefreshLockState()
	{
		if (!(go == null))
		{
			RefreshView(ELImageLoadType.ForceAsync);
		}
	}

	public override void SetSize(Vector2 size)
	{
	}

	public override void RefreshRelativeHeightPos(bool canShow, int index)
	{
	}

	public override void GetTraceMiniMapUiRefs(out LImage imgNodeOut, out GameObject locationOut, out RectTransform transOut)
	{
		imgNodeOut = null;
		locationOut = null;
		transOut = trans;
	}

	public override void OnReset()
	{
		base.OnReset();
		_isMiniMap = false;
		imgIconCollect = null;
		imgIconCollectLock = null;
		goUnlock = null;
		goLock = null;
		goImgCollect = null;
		m_loadingIconPath = null;
		m_iconLoadLeft = 0;
		goToggleWorking = null;
		toggleWorking = null;
		toggleFullStatus = null;
		goNotFix = null;
		goTopHalf = null;
		iconbgPath = null;
		goUnBuilt = null;
		goNoPet = null;
		goWorking = null;
		goFull = null;
		workingCircle = null;
		goCollectTxt = null;
		workingProgress = null;
		collectAnimation = null;
		cacheMapDataImgScale = 1f;
	}

	[LuaCallCSharp(GenFlag.No)]
	public int getCollectionId()
	{
		return _collectionId;
	}

	[LuaCallCSharp(GenFlag.No)]
	public int getWorldFilterMarkId()
	{
		return GetWorldFilterMarkId();
	}
}
