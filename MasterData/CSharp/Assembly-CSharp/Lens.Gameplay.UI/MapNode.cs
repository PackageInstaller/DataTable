using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Events;
using YooAsset;

namespace Lens.Gameplay.UI;

public class MapNode : MapNodeBase
{
	protected Animation animation;

	protected LImage imgNode;

	protected LImage imgNodeBg;

	public GameObject imgNodeGo;

	protected LButton btnNode;

	protected LImage imgNodeP;

	protected GameObject choose;

	protected RectTransform chooseParent;

	protected RectTransform sharedChooseTrans;

	protected UIEffectControl traceEffect;

	protected RectTransform traceEffectParent;

	protected GameObject location;

	protected Transform locationTrans;

	protected Transform areaGuideTrans;

	protected GameObject areaGuideGo;

	protected GameObject isDoneGo;

	protected int playEffectTimerId;

	protected GameObject fx1;

	protected GameObject fx2;

	protected GameObject aniRootGo;

	public LImage locationImg;

	public bool IsMiniMap;

	private bool m_iconsLoadRequested;

	private bool isRecycled;

	private static float lastLogTime = 0f;

	private const float LOG_INTERVAL = 1f;

	private GameObject effectGo;

	public string PATH_MAPNODE = "";

	public string PATH_MINIMAPNODE = "UI/Pages/Map/BigMap/cellMiniMapNode.prefab";

	public string PATH_BIGMAPNODE = "UI/Pages/Map/BigMap/cellMapNode.prefab";

	public string traceEffectPath = "UI/Pages/Map/BigMap/pre_ui_guide.prefab";

	private bool isCompletedCondition;

	public const string MINIMAP_AREAMASK_MATERIAL = "UI/MapMask/Sdf/mat_minimap_mask";

	public const string MINIMAP_NO_AREAMASK_MATERIAL = "UI/MapMask/Sdf/mat_minimap_no_mask";

	private const string DefaultNodeIconBgPath = "Assets/Arts/UI/Icon/MapNode/tex_areamap_bg_O03.png";

	private static readonly Vector2 CellMapNodeIconBgSizeDelta = new Vector2(72f, 80f);

	private static readonly Vector3 CellMapNodeIconBgLocalScale = new Vector3(1.2f, 1.2f, 1.2f);

	private LSortingOrderFromCanvas sortingOrder;

	private uint m_miniMapAsyncInstanceId;

	private GameObject m_miniMapAsyncGo;

	private bool m_miniMapCellReady;

	private Action<uint, GameObject> m_onMiniMapCellSpawned;

	public bool IsMiniMapCellReady => m_miniMapCellReady;

	public bool IsMiniMapCellSpawning => m_miniMapAsyncInstanceId != 0;

	protected GOLoader loader
	{
		get
		{
			if (m_Loader == null || m_Loader.isDispose)
			{
				m_Loader = PrefabManager.Instance.GetLoader("MapNode");
				m_Loader.UpdateSetting(GetGOLoaderSetting());
			}
			return m_Loader;
		}
	}

	protected void ResetRecycled()
	{
		isRecycled = false;
	}

	public bool TryBeginMiniMapAsyncCell()
	{
		if (m_miniMapCellReady || m_miniMapAsyncInstanceId != 0 || m_miniMapAsyncGo != null)
		{
			return false;
		}
		string text = PATH_MAPNODE;
		if (string.IsNullOrEmpty(text) || text == PATH_MINIMAPNODE || text == PATH_BIGMAPNODE)
		{
			text = PATH_MINIMAPNODE;
		}
		if (m_onMiniMapCellSpawned == null)
		{
			m_onMiniMapCellSpawned = OnMiniMapCellSpawned;
		}
		m_miniMapAsyncInstanceId = loader.SpawnAsync(text, m_onMiniMapCellSpawned, null, defaultActive: true, EAssetOperationModule.GOLoader, LoadPriority.High, instantiateAsync: true);
		return m_miniMapAsyncInstanceId != 0;
	}

	public void CancelMiniMapAsyncCell()
	{
		if (m_miniMapAsyncInstanceId != 0 || !(m_miniMapAsyncGo == null))
		{
			m_miniMapCellReady = false;
			if (m_miniMapAsyncInstanceId != 0)
			{
				uint miniMapAsyncInstanceId = m_miniMapAsyncInstanceId;
				m_miniMapAsyncInstanceId = 0u;
				m_miniMapAsyncGo = null;
				PrefabManager.Instance.RecycleByLoader(miniMapAsyncInstanceId);
			}
			else
			{
				GameObject miniMapAsyncGo = m_miniMapAsyncGo;
				m_miniMapAsyncGo = null;
				m_Loader?.Recycle(miniMapAsyncGo);
			}
		}
	}

	private void OnMiniMapCellSpawned(uint instanceId, GameObject go)
	{
		if (m_miniMapAsyncInstanceId != instanceId)
		{
			if (go != null)
			{
				PrefabManager.Instance.RecycleByLoader(instanceId);
			}
			return;
		}
		m_miniMapAsyncInstanceId = 0u;
		if (!(go == null))
		{
			m_miniMapAsyncGo = go;
			m_miniMapCellReady = true;
		}
	}

	protected GameObject TakeMiniMapAsyncCellOrSpawn()
	{
		if (!IsMiniMap)
		{
			if (m_miniMapAsyncInstanceId != 0 || m_miniMapAsyncGo != null)
			{
				CancelMiniMapAsyncCell();
			}
			return loader.Spawn(PATH_MAPNODE);
		}
		if (m_miniMapAsyncGo == null)
		{
			return loader.Spawn(PATH_MAPNODE);
		}
		GameObject miniMapAsyncGo = m_miniMapAsyncGo;
		m_miniMapAsyncGo = null;
		m_miniMapCellReady = false;
		return miniMapAsyncGo;
	}

	public MapNode()
	{
	}

	public MapNode(int type)
		: base(type)
	{
		base.type = type;
	}

	protected GOLoaderSetting GetGOLoaderSetting()
	{
		return GOLoaderSetting.Get(20, 30, 5, 3, 60f);
	}

	public override void SetName(string n)
	{
		name = n;
	}

	public override string GetName()
	{
		return null;
	}

	public override void SetDesc(string d)
	{
		desc = d;
	}

	public override string GetDesc()
	{
		return null;
	}

	public override void SetRewardShow(List<List<int>> reward)
	{
		rewardShow = reward;
	}

	public override int GetType()
	{
		return type;
	}

	public override void SetShow(bool canShow)
	{
		if (isShow != canShow && go != null)
		{
			go.transform.ActiveTrans(canShow);
			isShow = canShow;
			if ((bool)animation && isShow)
			{
				animation.Stop();
				animation.Play("anim_tipnode_show");
			}
		}
	}

	public override void SetIsUnlock(bool isUnlock)
	{
		base.isUnlock = isUnlock;
		if (imgNode != null)
		{
			float num = 0.627f;
			imgNode.color = (base.isUnlock ? Color.white : new Color(num, num, num, 0.7f));
		}
	}

	public override void GenerateWithoutIcons(Transform parent, bool bIsMiniMap = false)
	{
		IsMiniMap = bIsMiniMap;
		SetIsBigMap(!bIsMiniMap);
		isRecycled = false;
		GenerateNode(parent);
		go.name = id + "t" + type;
		if (areaGuideGo != null)
		{
			areaGuideGo.transform.ActiveTrans(isActive: false);
		}
		if (sharedChooseTrans != null)
		{
			SetChoose(sharedChooseTrans);
			sharedChooseTrans = null;
		}
		SetShow(true);
		RefreshAll();
	}

	public override void Generate(Transform parent, bool bIsMiniMap = false)
	{
		IsMiniMap = bIsMiniMap;
		SetIsBigMap(!bIsMiniMap);
		isRecycled = false;
		GenerateNode(parent);
		go.name = id + "t" + type;
		LoadIconsSync();
		if (areaGuideGo != null)
		{
			areaGuideGo.transform.ActiveTrans(isActive: false);
		}
		if (sharedChooseTrans != null)
		{
			SetChoose(sharedChooseTrans);
			sharedChooseTrans = null;
		}
		SetShow(true);
		RefreshAll();
	}

	public new virtual void GenerateWithAsyncIcon(Transform parent, bool bIsMiniMap = false)
	{
		IsMiniMap = bIsMiniMap;
		SetIsBigMap(!bIsMiniMap);
		isRecycled = false;
		GenerateNode(parent);
		go.name = id + "t" + type;
		LoadIconsAsync();
		if (areaGuideGo != null)
		{
			areaGuideGo.transform.ActiveTrans(isActive: false);
		}
		if (sharedChooseTrans != null)
		{
			SetChoose(sharedChooseTrans);
			sharedChooseTrans = null;
		}
		SetShow(true);
		RefreshAll();
	}

	public override void ApplyQueryData(MapNodeBase source)
	{
		string text = iconPath;
		string text2 = iconBg;
		base.ApplyQueryData(source);
		if (!(imgNode == null) && (!(text == iconPath) || !(text2 == iconBg)))
		{
			LoadIconsSync();
		}
	}

	public virtual void LoadIconsSync()
	{
		m_iconsLoadRequested = true;
		ApplyBigMapWumiIconSize();
		if (!string.IsNullOrEmpty(iconPath) && imgNode != null)
		{
			imgNode.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceSync);
			imgNode.enabled = true;
		}
		LoadIconBg();
	}

	public virtual void LoadIconBg()
	{
		if (imgNodeGo == null)
		{
			return;
		}
		if (IsMiniMap)
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
		else if (!string.IsNullOrEmpty(iconBg))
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
			imgNodeGo.transform.ActiveTrans(isBigMap);
			if (isBigMap && UsesCellMapNodePrefab())
			{
				ResetNodeIconBgToPrefabDefault();
			}
		}
	}

	private bool UsesCellMapNodePrefab()
	{
		string text;
		if (string.IsNullOrEmpty(PATH_MAPNODE))
		{
			text = (IsMiniMap ? PATH_MINIMAPNODE : PATH_BIGMAPNODE);
		}
		else
		{
			text = PATH_MAPNODE;
		}
		return text == PATH_BIGMAPNODE;
	}

	private void ResetNodeIconBgToPrefabDefault()
	{
		if (!(imgNodeBg == null))
		{
			ResetCellMapNodeIconBgRectTransform((imgNodeGo != null) ? imgNodeGo.GetComponent<RectTransform>() : imgNodeBg.rectTransform);
			imgNodeBg.ClearLoadSpriteData();
			imgNodeBg.LoadSprite("Assets/Arts/UI/Icon/MapNode/tex_areamap_bg_O03.png", isAtlas: true, ELImageLoadType.ForceSync);
		}
	}

	private static void ResetCellMapNodeIconBgRectTransform(RectTransform nodeIconBgRect)
	{
		if (!(nodeIconBgRect == null))
		{
			nodeIconBgRect.sizeDelta = CellMapNodeIconBgSizeDelta;
			nodeIconBgRect.localScale = CellMapNodeIconBgLocalScale;
		}
	}

	public virtual void LoadIconsAsync()
	{
		m_iconsLoadRequested = true;
		ApplyBigMapWumiIconSize();
		if (!string.IsNullOrEmpty(iconPath) && imgNode != null)
		{
			imgNode.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceAsync);
			imgNode.enabled = true;
		}
		LoadIconBg();
	}

	private void ApplyBigMapWumiIconSize()
	{
		if (isBigMap && type == 25 && !(imgNode == null))
		{
			SetNodeIconSize(new Vector2(20f, 20f));
		}
	}

	protected void ReloadIconsIfLoaded()
	{
		if (m_iconsLoadRequested)
		{
			LoadIconsSync();
		}
	}

	public virtual void RefreshView()
	{
	}

	public virtual void RefreshAll()
	{
		RefreshNodeTraceState();
		RefreshLockState();
		if (sharedChooseTrans != null)
		{
			SetChoose(sharedChooseTrans);
			sharedChooseTrans = null;
		}
	}

	protected virtual void GenerateNode(Transform parent)
	{
		if (PATH_MAPNODE == "" || PATH_MAPNODE == PATH_MINIMAPNODE || PATH_MAPNODE == PATH_BIGMAPNODE)
		{
			PATH_MAPNODE = (IsMiniMap ? PATH_MINIMAPNODE : PATH_BIGMAPNODE);
		}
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
		imgNode = trans.Find("aniRoot/nodeIcon").gameObject.GetComponent<LImage>();
		if (imgNode != null)
		{
			imgNode.color = Color.white;
		}
		imgNodeBg = trans.Find("aniRoot/nodeIconBg").gameObject.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
		btnNode = go.GetComponent<LButton>();
		imgNodeP = go.GetComponent<LImage>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffectParent = trans;
		location = trans.Find("aniRoot/nodeIcon/location")?.gameObject;
		locationTrans = location?.GetComponent<RectTransform>();
		location?.SetActive(value: false);
		showLocation = false;
		locationIndex = 1;
		if (locationTrans != null)
		{
			locationTrans.localEulerAngles = Vector3.zero;
		}
		areaGuideTrans = trans.Find("aniRoot/areaGuide");
		areaGuideGo = areaGuideTrans?.gameObject;
		isDoneGo = trans.Find("aniRoot/nodeIsDone")?.gameObject;
		isDoneGo?.SetActive(value: false);
		fx1 = trans.Find("aniRoot/fx_csd_root")?.gameObject;
		fx2 = trans.Find("aniRoot/nodeIcon/fx_csd_root")?.gameObject;
		RectTransform component = imgNode.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0f);
		component.anchorMax = new Vector2(1f, 1f);
		component.offsetMax = new Vector2(0f, 0f);
		component.offsetMin = new Vector2(0f, 0f);
		SetLocationImg();
		trans.Reset(parent);
		ResetBigMip();
	}

	protected void BindAniRootFromTrans()
	{
		aniRootGo = ((!(trans != null)) ? null : trans.Find("aniRoot")?.gameObject);
		if (aniRootGo != null)
		{
			aniRootGo.transform.localScale = Vector3.one;
		}
	}

	public override void SetAniRootScale(float scale)
	{
		if (aniRootGo != null)
		{
			aniRootGo.transform.localScale = new Vector3(scale, scale, scale);
		}
	}

	public virtual void SetLocationImg()
	{
		locationImg = location?.GetComponent<LImage>();
		if (locationImg == null)
		{
			locationImg = trans.Find("aniRoot/nodeIcon/location/icon")?.gameObject.GetComponent<LImage>();
		}
		locationImg?.LoadSprite("UI/Atlas/MapNode/tex_icon_mapnode_location.png", isAtlas: true, ELImageLoadType.ForceAsync);
	}

	public override void HideBtn()
	{
		if (btnNode != null)
		{
			btnNode.enabled = false;
		}
		if (imgNodeP != null)
		{
			imgNodeP.raycastTarget = false;
		}
	}

	public override void AddClick(UnityAction callback)
	{
		if (!(btnNode == null))
		{
			btnNode.onClick.RemoveAllListeners();
			btnNode.onClick.AddListener(callback);
		}
	}

	public override Vector3 GetNodePos()
	{
		return configPos;
	}

	public override object GetPosition()
	{
		if (!(trans != null))
		{
			return null;
		}
		return trans.position;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (!(trans == null) && trans.gameObject.activeSelf)
		{
			Vector3 vector = mapData.WorldToLocal(configPos);
			if (trans != null)
			{
				trans.SetAnchoredPosition(vector.x, vector.y);
				trans.SetScale(1f / mapData.imgScale, 1f / mapData.imgScale, 1f / mapData.imgScale);
			}
		}
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		bool flag = true;
		if (filterMarkId > 0)
		{
			string unlockCondition = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId).unlockCondition;
			if (!isCompletedCondition)
			{
				isCompletedCondition = WorldAdapter.CheckConditionIsComplete(unlockCondition, isGroup: true);
				if (!isCompletedCondition)
				{
					return false;
				}
			}
		}
		if (mapData.isBigMap)
		{
			TDWorldFilter data = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(type);
			if (data != null)
			{
				IReadOnlyList<int> resizingShowList = data.ResizingShowList;
				float num = (float)resizingShowList.get_Item(0) / 100f;
				float num2 = (float)resizingShowList.get_Item(1) / 100f;
				float percent = mapData.GetPercent();
				flag = num <= percent && percent <= num2;
				if (!flag && IsTracedOnBigMap())
				{
					flag = true;
				}
			}
			if (mapData.GetFilterType(type))
			{
				return false;
			}
		}
		if (hideNode)
		{
			return false;
		}
		return flag;
	}

	public override void ClearRedDot()
	{
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		bool flag = isShow;
		bool flag2 = CheckShow(mapData);
		SetShow(flag2);
		if (flag2 && !flag)
		{
			RefreshPosByMapData(mapData);
		}
	}

	private bool IsTracedOnBigMap()
	{
		MapStore store = StoreManager.GetStore<MapStore>();
		if (MatchNodeTarget(store.GetCurNodeTargetTracing()))
		{
			return true;
		}
		if (store.IsExploreNodeTargetTracing(type, id))
		{
			return true;
		}
		IReadOnlyList<NodeTargetInfo> battleExploreTraceInfos = store.GetBattleExploreTraceInfos();
		if (battleExploreTraceInfos != null)
		{
			for (int i = 0; i < battleExploreTraceInfos.Count; i++)
			{
				if (MatchNodeTarget(battleExploreTraceInfos.get_Item(i)))
				{
					return true;
				}
			}
		}
		if (type == 33 && AzurWorld.TaskMgr.GetTraceTaskList().Contains(id))
		{
			return true;
		}
		if (type == 43 && AzurWorld.JourneyMgr != null && AzurWorld.JourneyMgr.TryGetCurrentTraceInfo(out var traceInfo) && traceInfo.canTrace && traceInfo.journeyTaskId == id)
		{
			return true;
		}
		if (type == 100)
		{
			return store.GetCurTraceCollectionId() > 0;
		}
		return false;
	}

	private bool MatchNodeTarget(NodeTargetInfo info)
	{
		if (info != null && info.id == id)
		{
			return info.nodeType == type;
		}
		return false;
	}

	public override void ResetBigMip()
	{
		trans.SetScale(1f, 1f, 1f);
		SetAniRootScale(1f);
		ResetBigMipExtraScale();
	}

	public void ResetBigMipExtraScale()
	{
		fx1?.SetActive(value: false);
		fx2?.SetActive(value: false);
		if (!IsMiniMap)
		{
			SetSize(new Vector2(100f, 100f));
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

	public override void RefreshNodeTraceState()
	{
		MapStore store = StoreManager.GetStore<MapStore>();
		NodeTargetInfo curNodeTargetTracing = store.GetCurNodeTargetTracing();
		if (IsMatchingTraceTarget(curNodeTargetTracing) || store.IsExploreNodeTargetTracing(type, id))
		{
			PlayTraceEffect();
		}
		else
		{
			StopTraceEffect();
		}
	}

	private bool IsMatchingTraceTarget(NodeTargetInfo tracedNode)
	{
		if (tracedNode != null && tracedNode.id > 0 && tracedNode.nodeType == type)
		{
			return tracedNode.id == id;
		}
		return false;
	}

	public void StopTraceEffect()
	{
		TimerMgr.instance.Stop(playEffectTimerId);
		playEffectTimerId = 0;
		if (effectGo != null)
		{
			m_Loader?.Recycle(effectGo);
			effectGo = null;
			traceEffect = null;
		}
	}

	public void ClearTraceEffectForRadarOverlay()
	{
		StopTraceEffect();
	}

	public void PlayTraceEffect()
	{
		if (!(trans == null) && !isRecycled)
		{
			RectTransform parent = GetTraceEffectParent();
			if (traceEffect == null)
			{
				effectGo = loader.Spawn(traceEffectPath, parent);
				effectGo.transform.localPosition = Vector3.zero;
				traceEffect = effectGo.GetComponent<UIEffectControl>();
				sortingOrder = effectGo.GetComponent<LSortingOrderFromCanvas>();
			}
			SetVxSortingOrderCanvas();
			effectGo.transform.localScale = (IsMiniMap ? new Vector3(90f, 90f, 0f) : new Vector3(180f, 180f, 0f));
			if (!TimerMgr.instance.Find(playEffectTimerId))
			{
				playEffectTimerId = TimerMgr.instance.Repeat(PlayEffect, 1.1f);
			}
		}
	}

	private void PlayEffect(float time)
	{
		if ((bool)traceEffect)
		{
			traceEffect.Play();
		}
	}

	public override void RefreshLockState()
	{
		SetIsUnlock(isUnlock: true);
	}

	public override void SetChoose(RectTransform sharedChooseTrans)
	{
		RectTransform rectTransform = ((chooseParent != null) ? chooseParent : trans);
		if (trans == null || rectTransform == null)
		{
			this.sharedChooseTrans = sharedChooseTrans;
			return;
		}
		sharedChooseTrans.SetParent(rectTransform, worldPositionStays: false);
		sharedChooseTrans.localPosition = Vector3.zero;
		sharedChooseTrans.localScale = Vector3.one;
		sharedChooseTrans.anchoredPosition = Vector3.zero;
		sharedChooseTrans.gameObject.SetActive(value: true);
	}

	public new virtual RectTransform GetTraceEffectParent()
	{
		return traceEffectParent ?? trans;
	}

	public virtual void GetTraceMiniMapUiRefs(out LImage imgNodeOut, out GameObject locationOut, out RectTransform transOut)
	{
		imgNodeOut = imgNode;
		locationOut = location;
		transOut = trans;
	}

	public void ActiveChoose(bool show)
	{
	}

	public override void RefreshRelativeHeightPos(bool canShow, int index)
	{
		if (isRecycled || go == null || !go.activeSelf)
		{
			return;
		}
		if (location == null || locationTrans == null)
		{
			if (Time.time - lastLogTime > 1f)
			{
				lastLogTime = Time.time;
			}
			return;
		}
		if (showLocation != canShow)
		{
			showLocation = canShow;
			location.transform.ActiveTrans(showLocation);
		}
		if (locationIndex != index)
		{
			locationIndex = index;
			if (index == 1 || index == 2)
			{
				int num = ((index != 1) ? 180 : 0);
				locationTrans.localEulerAngles = new Vector3(0f, 0f, num);
			}
		}
	}

	public override void LoadMaterial(bool needShow)
	{
		if (trans == null)
		{
			return;
		}
		LImage[] componentsInChildren = trans.GetComponentsInChildren<LImage>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i] == null))
			{
				string text = ((componentsInChildren[i].material != null) ? componentsInChildren[i].material.name.Replace(" (Instance)", "").Trim() : "");
				bool flag = false;
				if (componentsInChildren[i].material == null)
				{
					flag = true;
				}
				else if (text.ToLower().Contains("default") || text == "mat_minimap_mask" || text == "mat_minimap_no_mask")
				{
					flag = true;
				}
				if (flag)
				{
					string path = (needShow ? "UI/MapMask/Sdf/mat_minimap_no_mask" : "UI/MapMask/Sdf/mat_minimap_mask");
					componentsInChildren[i].LoadMaterial(path);
				}
			}
		}
	}

	public void SetVxSortingOrderCanvas()
	{
		if (!(trans == null) && (bool)sortingOrder)
		{
			sortingOrder.parentCanvas = trans.GetComponentInParent<Canvas>();
		}
	}

	protected static void ReleaseMiniMapMaskMaterial(LImage image)
	{
		if (!(image == null))
		{
			bool flag = false;
			Material material = image.material;
			if (material != null)
			{
				string text = material.name.Replace(" (Instance)", "").Trim();
				flag = text == "mat_minimap_mask" || text == "mat_minimap_no_mask";
			}
			if (!flag && image.assetOperation.IsValid)
			{
				string addressKey = image.assetOperation.addressKey;
				flag = addressKey.Contains("UI/MapMask/Sdf/mat_minimap_mask") || addressKey.Contains("UI/MapMask/Sdf/mat_minimap_no_mask");
			}
			if (flag)
			{
				image.material = null;
				image.matHandle?.Release();
				image.assetOperation.Dispose();
			}
		}
	}

	public override void UnLoadMaterial()
	{
		if (trans == null || go == null)
		{
			return;
		}
		try
		{
			LImage[] componentsInChildren = trans.GetComponentsInChildren<LImage>(includeInactive: true);
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					ReleaseMiniMapMaskMaterial(componentsInChildren[i]);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public override void SetSize(Vector2 size)
	{
		trans.sizeDelta = size;
	}

	public void SetNodeIconSize(Vector2 offset)
	{
		RectTransform rectTransform = imgNode.rectTransform;
		rectTransform.offsetMin = new Vector2(offset.x, offset.y);
		rectTransform.offsetMax = new Vector2(0f - offset.x, 0f - offset.y);
	}

	public virtual void SetIconScale(Vector3 scale)
	{
		if (imgNode != null)
		{
			imgNode.transform.localScale = scale;
		}
	}

	public override Vector2 GetNodeScreenPos(RectTransform parentRect)
	{
		if (!isShow || isRecycled || trans == null)
		{
			return Vector2.negativeInfinity;
		}
		Vector3 position = trans.transform.position;
		Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(position);
		Vector2 screenPoint = new Vector2(vector.x, vector.y);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, CameraManager.uiCamera, out var localPoint))
		{
			return localPoint;
		}
		return Vector2.negativeInfinity;
	}

	public override void RefreshOverlapMarkIconVisual()
	{
		if (go == null || isRecycled || aniRootGo == null)
		{
			return;
		}
		if (overlapIconSuppressed)
		{
			aniRootGo.SetActive(value: false);
			return;
		}
		aniRootGo.SetActive(value: true);
		ResetBigMipExtraScale();
		if (!string.IsNullOrEmpty(iconPath) && imgNode != null)
		{
			imgNode.enabled = true;
		}
		LoadIconBg();
	}

	public override void OnReset()
	{
		CancelMiniMapAsyncCell();
		iconBg = string.Empty;
		iconBgResize = false;
		overlapIconSuppressed = false;
		m_iconsLoadRequested = false;
		SetShow(false);
		isDoneGo?.SetActive(value: false);
		isRecycled = true;
		StopTraceEffect();
		UnLoadMaterial();
		m_Loader?.Recycle(effectGo);
		m_Loader?.Recycle(go);
		m_Loader = null;
		go = null;
		trans = null;
		ResetMapNodeId();
		animation = null;
		imgNode = null;
		imgNodeBg = null;
		imgNodeGo = null;
		btnNode = null;
		choose = null;
		sharedChooseTrans = null;
		traceEffect = null;
		traceEffectParent = null;
		location = null;
		locationTrans = null;
		areaGuideTrans = null;
		areaGuideGo = null;
		isDoneGo = null;
		fx1 = null;
		fx2 = null;
		aniRootGo = null;
		TimerMgr.instance.Stop(playEffectTimerId);
		playEffectTimerId = 0;
		isShow = false;
		isUnlock = false;
		showLocation = false;
		locationIndex = 1;
		isCompletedCondition = false;
		IsMiniMap = false;
		SetIsBigMap(isBigMap: false);
	}

	public override void OnDestroy()
	{
		UnLoadMaterial();
		BoundGameObject.Unbind(go);
		StopTraceEffect();
		m_Loader?.Recycle(effectGo);
		m_Loader?.Recycle(go);
		effectGo = null;
		go = null;
		trans = null;
		isShow = false;
	}
}
