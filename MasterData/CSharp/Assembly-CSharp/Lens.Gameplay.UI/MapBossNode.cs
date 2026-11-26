using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapBossNode : MapNode
{
	private const string BossMiniMapNodePath = "UI/Pages/Map/BigMap/cellMiniMapBossNode.prefab";

	private const string BossBigMapNodePath = "UI/Pages/Map/BigMap/cellMapBossNode.prefab";

	public bool isMiniMap;

	public LTextMeshProUGUI txtNode;

	public Transform imgNodeMaskTrans;

	private GameObject _firstChestBox;

	private int commonLockBossID = 9701;

	private LImage nodeIconBg;

	private LImage cdImage;

	private int cdTimerId;

	private GameObject effMask;

	private GameObject effRoot;

	private const double SecondsPerDay = 86400.0;

	public MapBossNode()
	{
		InitPrefabPaths();
	}

	public MapBossNode(int type)
		: base(type)
	{
		base.type = type;
		InitPrefabPaths();
	}

	private void InitPrefabPaths()
	{
		PATH_MINIMAPNODE = "UI/Pages/Map/BigMap/cellMiniMapBossNode.prefab";
		PATH_BIGMAPNODE = "UI/Pages/Map/BigMap/cellMapBossNode.prefab";
		PATH_MAPNODE = "";
	}

	public override void Generate(Transform parent, bool bIsMiniMap = false)
	{
		isMiniMap = bIsMiniMap;
		base.Generate(parent, bIsMiniMap);
	}

	public override void GenerateWithoutIcons(Transform parent, bool bIsMiniMap = false)
	{
		isMiniMap = bIsMiniMap;
		base.GenerateWithoutIcons(parent, bIsMiniMap);
	}

	protected override void GenerateNode(Transform parent)
	{
		PATH_MAPNODE = (IsMiniMap ? PATH_MINIMAPNODE : PATH_BIGMAPNODE);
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
		effMask = trans.Find("aniRoot/tx_mask_1").gameObject;
		effRoot = trans.Find("aniRoot/Tx_root").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		location.SetActive(value: false);
		txtNode = trans.Find("aniRoot/Txt_Name").gameObject.GetComponent<LTextMeshProUGUI>();
		_firstChestBox = trans.Find("aniRoot/firstChestBox").gameObject;
		cdImage = trans.Find("aniRoot/mask/cd")?.gameObject.GetComponent<LImage>();
		if (filterMarkId > 0)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
			if (data.id != 0)
			{
				bossType = data.bossType;
			}
		}
		commonLockBossID = ((bossType == 1) ? 9701 : 9703);
		txtNode.style.outlineColor = ((bossType == 1) ? new Color(205f / 255f, 55f / 255f, 55f / 255f, 0.8f) : new Color(143f / 255f, 128f / 255f, 27f / 255f, 0.8f));
		txtNode.RefreshStyle();
		SetCdImageVisible(visible: false, 0f);
		RefreshFirstChestBox();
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
		imgNodeMaskTrans.localScale = scale;
		_firstChestBox.transform.localScale = scale;
		if (imgNodeGo != null)
		{
			imgNodeGo.transform.localScale = scale;
		}
	}

	public void SetNameVisiable(bool isVisiable)
	{
		txtNode.gameObject.SetActive(isVisiable);
	}

	public override void LoadIconsSync()
	{
		if (!AzurWorld.MapMgr.IsUnLockBossNodeByID(id))
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(commonLockBossID);
			iconPath = ((data.icon.Length != 0) ? data.icon[0] : "");
			if (data.iconBg.Length != 0)
			{
				iconPath = ((data.mapMaskIcon.Length != 0) ? data.mapMaskIcon[0] : "");
				iconBg = data.iconBg[0];
			}
			nodeIconBg.gameObject.SetActive(value: false);
		}
		else if (filterMarkId > 0)
		{
			TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
			if (data2 != null && data2.icon != null && data2.icon.Length != 0)
			{
				iconPath = data2.icon[0];
			}
			if (data2 != null && data2.iconBg != null && data2.iconBg.Length != 0)
			{
				iconBg = data2.iconBg[0];
			}
			nodeIconBg.gameObject.SetActive(value: true);
		}
		if (!string.IsNullOrEmpty(iconPath) && imgNode != null)
		{
			imgNode.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceSync);
			imgNode.enabled = true;
		}
		else
		{
			imgNode.enabled = false;
		}
		if (!(imgNodeGo != null))
		{
			return;
		}
		if (!string.IsNullOrEmpty(iconBg))
		{
			if (iconBgResize)
			{
				trans.Find("aniRoot/nodeIconBg").gameObject.GetComponent<RectTransform>().offsetMin = Vector2.zero;
				trans.Find("aniRoot/nodeIconBg").gameObject.GetComponent<RectTransform>().offsetMax = Vector2.zero;
			}
			imgNodeGo.transform.ActiveTrans(isActive: true);
			imgNodeBg.LoadSprite(iconBg, isAtlas: true, ELImageLoadType.ForceSync);
		}
		else
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
	}

	public override void LoadIconsAsync()
	{
		if (!AzurWorld.MapMgr.IsUnLockBossNodeByID(id))
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(commonLockBossID);
			iconPath = ((data.icon.Length != 0) ? data.icon[0] : "");
			if (data.iconBg.Length != 0)
			{
				iconPath = ((data.mapMaskIcon.Length != 0) ? data.mapMaskIcon[0] : "");
			}
		}
		else if (filterMarkId > 0)
		{
			TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
			if (data2 != null && data2.icon != null && data2.icon.Length != 0)
			{
				iconPath = data2.icon[0];
			}
			if (data2 != null && data2.iconBg != null && data2.iconBg.Length != 0)
			{
				iconBg = data2.iconBg[0];
			}
		}
		if (!string.IsNullOrEmpty(iconPath) && imgNode != null)
		{
			imgNode.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceAsync);
			imgNode.enabled = true;
		}
		else
		{
			imgNode.enabled = false;
		}
		if (!(imgNodeGo != null))
		{
			return;
		}
		if (!string.IsNullOrEmpty(iconBg))
		{
			if (iconBgResize)
			{
				trans.Find("aniRoot/nodeIconBg").gameObject.GetComponent<RectTransform>().offsetMin = Vector2.zero;
				trans.Find("aniRoot/nodeIconBg").gameObject.GetComponent<RectTransform>().offsetMax = Vector2.zero;
			}
			imgNodeGo.transform.ActiveTrans(isActive: true);
			imgNodeBg.LoadSprite(iconBg, isAtlas: true, ELImageLoadType.ForceAsync);
		}
		else
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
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
		RefreshFirstChestBox();
		effMask.SetActive(!isMiniMap && bossType == 1);
		effRoot.SetActive(!isMiniMap && bossType == 1);
		if (isMiniMap)
		{
			SetNameVisiable(isVisiable: false);
			return;
		}
		SetNameVisiable(isVisiable: true);
		if (!AzurWorld.MapMgr.IsUnLockBossNodeByID(id))
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(commonLockBossID);
			txtNode.text = data.name.value;
		}
		else
		{
			int worldMapObjectId = ((worldMapId > 0) ? worldMapId : id);
			int mapNodeEnemyLevel = EntityLevelUtility.GetMapNodeEnemyLevel(param, worldMapObjectId, sceneId);
			txtNode.text = "Lv." + mapNodeEnemyLevel + " " + name;
		}
	}

	public void RefreshFirstChestBox()
	{
		if (!(_firstChestBox == null))
		{
			bool flag = CheckFirstChestBoxStatus();
			if (_firstChestBox.activeSelf != flag)
			{
				_firstChestBox.SetActive(flag);
			}
			RefreshCdImage();
			StartOrStopCdTimer();
		}
	}

	private bool CheckFirstChestBoxStatus()
	{
		if (AzurWorld.BossFirstChestMgr != null)
		{
			return AzurWorld.BossFirstChestMgr.ShouldShowBossChestIcon(id);
		}
		return false;
	}

	public bool IsWaitingForSpawn()
	{
		if (ShouldShowCd())
		{
			return GetSpawnRefreshTargetTime() > TimeUtility.NowServer;
		}
		return false;
	}

	public double GetSpawnRemainSeconds()
	{
		return Math.Max(0.0, GetSpawnRefreshTargetTime() - TimeUtility.NowServer);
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

	private bool ShouldShowCd()
	{
		if (!AzurWorld.MapMgr.IsUnLockBossNodeByID(id))
		{
			return false;
		}
		ObjectServerData serverData = GetServerData();
		if (serverData != null && !serverData.active)
		{
			return !CheckFirstChestBoxStatus();
		}
		return false;
	}

	private void SetCdImageVisible(bool visible, float fillAmount)
	{
		if (!(cdImage == null))
		{
			cdImage.fillAmount = 0f;
			cdImage.gameObject.SetActive(value: false);
			if (visible)
			{
				cdImage.fillAmount = fillAmount;
				cdImage.gameObject.SetActive(value: true);
			}
		}
	}

	private double GetSpawnRefreshTargetTime()
	{
		return TDWorldFilterMarkTable.GetBossDisplayRefreshTargetTime(GetServerData(), sceneId, param);
	}

	private double GetSpawnTotalSeconds(double targetTime)
	{
		ObjectServerData serverData = GetServerData();
		if (serverData == null || targetTime <= 0.0)
		{
			return 0.0;
		}
		if (MapBossRefreshInfo.IsRefreshCountExhausted(sceneId, param))
		{
			if ((double)serverData.lastInteractTime > 0.0 && targetTime > (double)serverData.lastInteractTime)
			{
				return targetTime - (double)serverData.lastInteractTime;
			}
			return 86400.0;
		}
		if (serverData.complete || serverData.lastInteractTime > 0)
		{
			if (targetTime > (double)serverData.lastInteractTime)
			{
				return targetTime - (double)serverData.lastInteractTime;
			}
			double bossRespawnSeconds = GetBossRespawnSeconds();
			if (bossRespawnSeconds > 0.0)
			{
				return bossRespawnSeconds;
			}
		}
		return 86400.0;
	}

	private static double GetBossRespawnSeconds()
	{
		return (double)Math.Max(0, TDGameTable.GetData("BOSS_ELITE_INTO_CD").intVal) * 60.0;
	}

	private void RefreshCdImage(float deltaTime = 0f)
	{
		if (cdImage == null || !ShouldShowCd())
		{
			SetCdImageVisible(visible: false, 0f);
			StopCdTimer();
			return;
		}
		double spawnRefreshTargetTime = GetSpawnRefreshTargetTime();
		double num = spawnRefreshTargetTime - TimeUtility.NowServer;
		if (num <= 0.0)
		{
			SetCdImageVisible(visible: false, 0f);
			StopCdTimer();
		}
		else
		{
			double spawnTotalSeconds = GetSpawnTotalSeconds(spawnRefreshTargetTime);
			SetCdImageVisible(visible: true, (spawnTotalSeconds > 0.0) ? Mathf.Clamp01((float)(num / spawnTotalSeconds)) : 1f);
		}
	}

	private void StartOrStopCdTimer()
	{
		if (cdImage == null || !IsWaitingForSpawn())
		{
			StopCdTimer();
		}
		else if (!TimerMgr.instance.Find(cdTimerId))
		{
			cdTimerId = TimerMgr.instance.Repeat(RefreshCdImage, 1f);
		}
	}

	private void StopCdTimer()
	{
		if (TimerMgr.instance.Find(cdTimerId))
		{
			TimerMgr.instance.Stop(cdTimerId);
		}
		cdTimerId = 0;
	}

	public override void OnReset()
	{
		StopCdTimer();
		SetCdImageVisible(visible: false, 0f);
		base.OnReset();
		imgNodeMaskTrans = null;
		nodeIconBg = null;
		txtNode = null;
		_firstChestBox = null;
		cdImage = null;
	}

	public override void OnDestroy()
	{
		StopCdTimer();
		SetCdImageVisible(visible: false, 0f);
		base.OnDestroy();
	}
}
