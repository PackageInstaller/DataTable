using System.Linq;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapKiboDuelGroupNode : MapNode
{
	private KiBoDuelStore PetDuelStore;

	private Transform reddotNormal;

	private LTextMeshProUGUI txt_level;

	public Transform imgNodeMaskTrans;

	private bool IsSuccess;

	private int SelectShowAreaLevel = -1;

	private int _selectedDuelId;

	private PageBigMap _pageBigMap;

	public bool isSelectByKiboDuel;

	private const string KiboDuelGroupBigMapNodePath = "UI/Pages/Map/BigMap/cellMapKiboDuelNode.prefab";

	private const string KiboDuelGroupMiniMapNodePath = "UI/Pages/Map/BigMap/cellMiniMapKiboDuelNode.prefab";

	public int selectedDuelId
	{
		get
		{
			return _selectedDuelId;
		}
		set
		{
			_selectedDuelId = value;
			CheckIsDone();
		}
	}

	public int level
	{
		get
		{
			TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(param);
			int num = data.levelGroup.IndexOf(selectedDuelId);
			if (num >= 0)
			{
				return TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(data.levelGroup.get_Item(num)).recommendLevel;
			}
			return TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(data.levelGroup.Last()).recommendLevel;
		}
	}

	public MapKiboDuelGroupNode()
	{
		PATH_BIGMAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelNode.prefab";
		PATH_MINIMAPNODE = "UI/Pages/Map/BigMap/cellMiniMapKiboDuelNode.prefab";
		PATH_MAPNODE = PATH_BIGMAPNODE;
	}

	public MapKiboDuelGroupNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_BIGMAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelNode.prefab";
		PATH_MINIMAPNODE = "UI/Pages/Map/BigMap/cellMiniMapKiboDuelNode.prefab";
		PATH_MAPNODE = PATH_BIGMAPNODE;
	}

	public override void OnReset()
	{
		base.OnReset();
		imgNodeMaskTrans = null;
		isSelectByKiboDuel = false;
		SelectShowAreaLevel = -1;
		_selectedDuelId = 0;
		_pageBigMap = null;
		PetDuelStore = null;
	}

	public void SetMaskScale(Vector2 scale)
	{
		imgNodeMaskTrans.localScale = scale;
	}

	protected override void GenerateNode(Transform parent)
	{
		PATH_MAPNODE = (IsMiniMap ? PATH_MINIMAPNODE : PATH_BIGMAPNODE);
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
		imgNodeBg = trans.Find("aniRoot/nodeIconBg").gameObject.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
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
		areaGuideTrans = trans.Find("aniRoot/areaGuide");
		areaGuideGo = areaGuideTrans?.gameObject;
		isDoneGo = trans.Find("aniRoot/nodeIsDone")?.gameObject;
		fx1 = trans.Find("aniRoot/fx_csd_root")?.gameObject;
		fx2 = trans.Find("aniRoot/mask/nodeIcon/fx_csd_root")?.gameObject;
		GetSelectdDuelId();
		SetLocationImg();
		trans.Reset(parent);
		ResetBigMip();
		reddotNormal = trans.Find("aniRoot/reddotNormal");
		txt_level = trans.Find("aniRoot/Level").gameObject.GetComponent<LTextMeshProUGUI>();
		if (IsMiniMap)
		{
			reddotNormal?.gameObject.SetActive(value: false);
			return;
		}
		LuaShitManager.L_ReddotManager.DoAction("registerReddot", reddotNormal, "KiboDuel_Group_New_" + param);
		CheckIsDone();
	}

	private void GetSelectdDuelId()
	{
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		if (selectedDuelId != 0)
		{
			return;
		}
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(param);
		selectedDuelId = ((data.levelGroup.Count > 0) ? data.levelGroup.get_Item(0) : 0);
		for (int i = 0; i < data.levelGroup.Count; i++)
		{
			int levelId = data.levelGroup.get_Item(i);
			bool isSuccess = PetDuelStore.GetIsSuccess(levelId);
			if (PetDuelStore.GetIsUnlockLevelInGroup(levelId, param) && !isSuccess)
			{
				selectedDuelId = levelId;
			}
		}
	}

	private PageBigMap.EMapStatus CheckBigMapStatus(MapBuilderData mapData)
	{
		if (!mapData.isBigMap)
		{
			return PageBigMap.EMapStatus.None;
		}
		if (_pageBigMap == null)
		{
			_pageBigMap = UIManager.GetPage<PageBigMap>("pageBigMap");
		}
		return _pageBigMap.mapStatus;
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		if (base.CheckShow(mapData) && CheckConditionAllFinished())
		{
			return AzurWorld.worldNpcMgr.ShouldShowNpcOnMapIcon(sceneId, id);
		}
		return false;
	}

	public bool CheckShowByAreaLevel(MapBuilderData mapData, int areaLevel)
	{
		SelectShowAreaLevel = areaLevel;
		if (CheckConditionAllFinishedByAreaLevel(areaLevel))
		{
			return AzurWorld.worldNpcMgr.ShouldShowNpcOnMapIcon(sceneId, id);
		}
		return false;
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		bool flag = isShow;
		bool flag2 = false;
		if (isSelectByKiboDuel)
		{
			if (CheckBigMapStatus(mapData) == PageBigMap.EMapStatus.KiboArena)
			{
				flag2 = CheckShowByAreaLevel(mapData, SelectShowAreaLevel);
			}
		}
		else if (CheckBigMapStatus(mapData) != PageBigMap.EMapStatus.KiboArena)
		{
			flag2 = CheckShow(mapData);
		}
		SetShow(flag2);
		if (flag2 && !flag)
		{
			RefreshPosByMapData(mapData);
		}
	}

	public override Vector3 GetNodePos()
	{
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!CheckPosIsValid(npcRealPosition))
		{
			return configPos;
		}
		return npcRealPosition;
	}

	private bool CheckConditionAllFinished()
	{
		if (!StoreManager.GetStore<UnlockCSCacheStore>().GetIsUnlock(1010))
		{
			return false;
		}
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		if (!PetDuelStore.IsLevelGroupUnlock(param))
		{
			return false;
		}
		IsSuccess = !GetIsNotCondition();
		return !IsSuccess;
	}

	private bool CheckConditionAllFinishedByAreaLevel(int areaLevel = -1)
	{
		if (!StoreManager.GetStore<UnlockCSCacheStore>().GetIsUnlock(1010))
		{
			return false;
		}
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		if (!PetDuelStore.IsLevelGroupUnlock(param))
		{
			return false;
		}
		return true;
	}

	private bool CheckPosIsValid(Vector3 pos)
	{
		if (pos.x == 0f && pos.y == 0f && pos.z == 0f)
		{
			return false;
		}
		if (pos == Vector3.negativeInfinity)
		{
			return false;
		}
		return true;
	}

	private Vector3 GetNpcRealPosition()
	{
		AzurWorld.worldNpcMgr.TryGetNpcCurrentPos(sceneId, id, out var pos);
		if (pos == Vector3.negativeInfinity)
		{
			return WorldHelper.GetWorldNpcBornPos(id, sceneId);
		}
		return pos;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (trans == null || !trans.gameObject.activeSelf)
		{
			return;
		}
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (CheckPosIsValid(npcRealPosition))
		{
			configPos = npcRealPosition;
			if (!isShow)
			{
				SetShow(true);
			}
			Vector3 vector = mapData.WorldToLocal(npcRealPosition);
			trans.SetAnchoredPosition(vector.x, vector.y);
			float num = 1f / mapData.imgScale;
			if (IsMiniMap)
			{
				num = 1f;
			}
			trans.SetScale(num, num, num);
		}
	}

	public override void ClearRedDot()
	{
		base.ClearRedDot();
		LuaShitManager.L_ReddotManager.DoAction("clearNew", "KiboDuel_Group_New_%s", param);
	}

	public bool GetIsNotCondition()
	{
		int num = param;
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(num);
		if (data.levelGroup == null || data.levelGroup.Count == 0)
		{
			return false;
		}
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		for (int i = 0; i < data.levelGroup.Count; i++)
		{
			int levelId = data.levelGroup.get_Item(i);
			bool isSuccess = PetDuelStore.GetIsSuccess(levelId);
			if (PetDuelStore.GetIsUnlockLevelInGroup(levelId, num) && !isSuccess)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetIsNotConditionFinish()
	{
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		int groupId = param;
		return !PetDuelStore.IsGroupAllSuccessClear(groupId);
	}

	private void ApplyNpcHeadIcon()
	{
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(selectedDuelId);
		iconPath = ((data != null && data.npcIcon.Length != 0) ? data.npcIcon[0] : iconPath);
	}

	public override void LoadIconsSync()
	{
		ApplyNpcHeadIcon();
		if (!string.IsNullOrEmpty(iconPath) && imgNode != null)
		{
			imgNode.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceSync);
			imgNode.enabled = true;
		}
		LoadIconBg();
		txt_level.text = (isSelectByKiboDuel ? $"Lv.{level}" : string.Empty);
	}

	public override void LoadIconsAsync()
	{
		ApplyNpcHeadIcon();
		base.LoadIconsAsync();
		txt_level.text = (isSelectByKiboDuel ? $"Lv.{level}" : string.Empty);
	}

	public override void LoadIconBg()
	{
		imgNodeGo.transform.ActiveTrans(isActive: true);
		if (!string.IsNullOrEmpty(iconBg))
		{
			imgNodeBg.LoadSprite(iconBg, isAtlas: true, ELImageLoadType.ForceSync);
		}
	}

	private void CheckIsDone()
	{
		if (trans == null)
		{
			return;
		}
		GameObject gameObject = trans.Find("aniRoot/nodeIsDone").gameObject;
		if (!isSelectByKiboDuel)
		{
			gameObject?.SetActive(value: false);
			return;
		}
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		bool isSuccess = PetDuelStore.GetIsSuccess(selectedDuelId);
		if (gameObject.activeSelf != isSuccess)
		{
			gameObject?.SetActive(isSuccess);
		}
	}
}
