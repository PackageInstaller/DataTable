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

public class MapMonsterBossNode : MapNode
{
	public bool isMiniMap;

	public LTextMeshProUGUI txtNode;

	public Transform imgNodeMaskTrans;

	private GameObject _firstChestBox;

	private RectTransform _transChestBox;

	private LImage nodeIconBg;

	private GameObject nodeTxt;

	private GameObject goImgFinished;

	private int commonLockBossID = 9702;

	private LTextMeshProUGUI txtTime;

	private LImage cdImage;

	private int cdTimerId = -1;

	private const double SecondsPerDay = 86400.0;

	private GameObject effMask;

	private GameObject effRoot;

	public MapMonsterBossNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapMonsterBossNode.prefab";
	}

	public MapMonsterBossNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapMonsterBossNode.prefab";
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

	private void fixPosByMiniMap(bool bIsMiniMap)
	{
		if (nodeTxt != null)
		{
			float y = (bIsMiniMap ? 25f : (-5f));
			nodeTxt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, y);
		}
		if (_transChestBox != null)
		{
			float y2 = (bIsMiniMap ? (-60f) : (-35f));
			_transChestBox.anchoredPosition = new Vector2(0f, y2);
		}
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
		nodeTxt = trans.Find("aniRoot/nodeTxt").gameObject;
		btnNode = go.GetComponent<LButton>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/mask/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		location.SetActive(value: false);
		txtNode = trans.Find("aniRoot/nodeTxt/Txt_Name").gameObject.GetComponent<LTextMeshProUGUI>();
		txtTime = trans.Find("aniRoot/nodeTxt/txt_time").gameObject.GetComponent<LTextMeshProUGUI>();
		_firstChestBox = trans.Find("aniRoot/firstChestBox").gameObject;
		_transChestBox = trans.Find("aniRoot/firstChestBox/box").gameObject.GetComponent<RectTransform>();
		cdImage = trans.Find("aniRoot/mask/cd")?.gameObject.GetComponent<LImage>();
		goImgFinished = trans.Find("aniRoot/nodeIconBg/imgFinished").gameObject;
		effMask = trans.Find("aniRoot/tx_mask_1").gameObject;
		effRoot = trans.Find("aniRoot/Tx_root").gameObject;
		RefreshRelationStatus(status: false);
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
		fixPosByMiniMap(isMiniMap);
	}

	public void SetNameVisiable(bool isVisiable)
	{
		txtNode.gameObject.SetActive(isVisiable);
	}

	public void RefreshRelationStatus(bool status)
	{
		goImgFinished.SetActive(status);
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
	}

	public override void RefreshView()
	{
		RefreshFirstChestBox();
		effMask.SetActive(!isMiniMap);
		effRoot.SetActive(!isMiniMap);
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
			int mapNodeEnemyLevel = EntityLevelUtility.GetMapNodeEnemyLevel(param, GetWorldMapObjectId(), sceneId);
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
			return GetSpawnRefreshTargetTime() >= TimeUtility.NowServer;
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
		if (serverData == null || serverData.active || CheckFirstChestBoxStatus())
		{
			return false;
		}
		if (MapBossRefreshInfo.IsRefreshCountExhausted(sceneId, param))
		{
			return GetSpawnRefreshTargetTime() > TimeUtility.NowServer;
		}
		return (double)serverData.nextRefreshTime > TimeUtility.NowServer;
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

	private void SetCountTime(string time)
	{
		if (txtTime != null)
		{
			txtTime.text = time;
		}
	}

	private void RefreshCdImage(float deltaTime = 0f)
	{
		bool flag = ShouldShowCd();
		if (cdImage == null || !flag)
		{
			SetCdImageVisible(visible: false, 0f);
			StopCdTimer();
			return;
		}
		double spawnRefreshTargetTime = GetSpawnRefreshTargetTime();
		double num = spawnRefreshTargetTime - TimeUtility.NowServer;
		if (num < 0.0)
		{
			SetCdImageVisible(visible: false, 0f);
			StopCdTimer();
		}
		else
		{
			double spawnTotalSeconds = GetSpawnTotalSeconds(spawnRefreshTargetTime);
			SetCdImageVisible(visible: true, (spawnTotalSeconds > 0.0) ? Mathf.Clamp01((float)(num / spawnTotalSeconds)) : 1f);
			SetCountTime(TimeUtility.SecondToString((float)num));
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
			if (cdTimerId > 0)
			{
				TimerMgr.instance.Stop(cdTimerId);
				cdTimerId = 0;
			}
			cdTimerId = TimerMgr.instance.Repeat(RefreshCdImage, 1f);
		}
	}

	private void StopCdTimer()
	{
		if (cdTimerId > 0)
		{
			TimerMgr.instance.Stop(cdTimerId);
		}
		SetCountTime("");
		cdTimerId = -1;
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
		worldMapId = 0;
		txtTime = null;
		nodeTxt = null;
		_transChestBox = null;
	}

	public override void OnDestroy()
	{
		StopCdTimer();
		SetCdImageVisible(visible: false, 0f);
		base.OnDestroy();
	}
}
