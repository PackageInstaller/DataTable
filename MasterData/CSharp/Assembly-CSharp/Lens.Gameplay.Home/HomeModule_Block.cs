using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Home;

public class HomeModule_Block : BaseHomeModule
{
	private const string PATH_BUILD_BLOCK = "Program/Home/HomeBlockConfig/ast_HomeBuildBlockConfig.asset";

	private List<BaseHomeBlock> m_blocks = new List<BaseHomeBlock>();

	private uint m_CachedInteractBlockId;

	private TDHomeBlock m_CachedTDHomeBlock;

	private HomeBuildBlockConfig m_BuildBlockConfig;

	private AssetOperation m_BuildBlockAssetOperation;

	public HomeBlockEditor BlockEditor;

	private BaseHomeBuild m_currEditBuild;

	private Vector2 m_lastRefreshedEditBuildGridPos;

	public BaseHomeBuild currEditBuild => m_currEditBuild;

	public BaseHomeBuild DefaultEditBuild { get; private set; }

	protected override string MODULE_NAME => "Block";

	public BaseHomeBuild curUpdateEditBuild { get; private set; }

	public List<BaseHomeBuild> curOverlapBuildList { get; private set; } = new List<BaseHomeBuild>();

	public List<BaseHomeBuild> tmpOverlapBuildList { get; private set; } = new List<BaseHomeBuild>();

	public uint curUpdateSelectCropBuildGuid { get; private set; }

	protected override void OnInitialize()
	{
		base.OnInitialize();
	}

	protected override void OnInitHomeScene()
	{
		OnLoadBlockConfig();
		if (m_blocks.Count == 0)
		{
			foreach (int item in OnGetAllBlockWithOverlay())
			{
				TDHomeBlock data = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData(item);
				if (data.blockType == 0)
				{
					m_blocks.Add(new HomeBuildBlock(data.id));
				}
				if (data.blockType == 2)
				{
					m_blocks.Add(new HomeRanchBlock(data.id));
				}
				if (data.blockType == 99)
				{
					m_blocks.Add(new HomeRestBlock(data.id));
				}
			}
		}
		if (m_blocks.Count <= 0)
		{
			MJLog.LogError("家园区域，创建失败， TDHomeBlockTable dataDictCount = {0}", TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().count);
		}
		ResetBlockDictCache();
	}

	protected override int OnGetInitSceneResourceNumber()
	{
		int num = 0;
		foreach (BaseHomeBlock block in m_blocks)
		{
			num += block.Init();
		}
		return num;
	}

	protected override int OnGetLoadSceneResourceNumber()
	{
		int num = 0;
		int count = m_blocks.Count;
		for (int i = 0; i < count; i++)
		{
			num += m_blocks.get_Item(i).GetLoadCount();
		}
		return num;
	}

	protected override void OnEnterHomeScene()
	{
	}

	protected override void OnExitHomeScene()
	{
		DisposeBlockBuildEdit();
		if (DefaultEditBuild != null)
		{
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.BeforeBaseHomeBuildRemoved, VarList.Get() < DefaultEditBuild);
			DefaultEditBuild.Dispose();
			DefaultEditBuild = null;
		}
		m_currEditBuild = null;
		foreach (BaseHomeBlock block in m_blocks)
		{
			block.Dispose();
		}
		m_blocks.Clear();
		m_BuildBlockAssetOperation.Dispose();
		m_BuildBlockConfig = null;
		ResetBlockDictCache();
		base.OnExitHomeScene();
	}

	protected override void OnUpdate(float deltaTime)
	{
		for (int i = 0; i < m_blocks.Count; i++)
		{
			m_blocks.get_Item(i).OnUpdate();
		}
		UpdateBlockBuildEdit();
	}

	protected override void OnDispose()
	{
	}

	protected override void OnRegisterSceneEvents()
	{
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeLevelChange, OnEventMessageHomeLevelChange);
	}

	protected override void OnUnregisterSceneEvents()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeLevelChange, OnEventMessageHomeLevelChange);
	}

	private void OnEventMessageHomeLevelChange(EHomeEvents id, VarList args = null)
	{
		OnDelLowLevelBlock();
	}

	public BaseHomeBlock GetHomeBlock(uint blockId)
	{
		int count = m_blocks.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_blocks.get_Item(i).blockId == blockId)
			{
				return m_blocks.get_Item(i);
			}
		}
		return null;
	}

	public List<BaseHomeBlock> GetHomeBlockByBlockGroup(uint blockGroupId, ref List<BaseHomeBlock> blockList)
	{
		int count = m_blocks.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_blocks.get_Item(i).groupType == blockGroupId)
			{
				blockList.Add(m_blocks.get_Item(i));
			}
		}
		return blockList;
	}

	public List<BaseHomeBlock> GetHomeBlockByBlockId(uint blockId, ref List<BaseHomeBlock> blockList)
	{
		TDHomeBlock data = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId);
		if (data == null)
		{
			return blockList;
		}
		int groupType = data.groupType;
		return GetHomeBlockByBlockGroup((uint)groupType, ref blockList);
	}

	public List<BaseHomeBlock> GetAllBlocks()
	{
		return m_blocks;
	}

	private void ResetBlockDictCache()
	{
		m_CachedInteractBlockId = 0u;
	}

	public TDHomeBlock GetCachedTDHomeBlock(uint blockId)
	{
		if (m_CachedInteractBlockId != blockId || m_CachedTDHomeBlock == null)
		{
			m_CachedInteractBlockId = blockId;
			m_CachedTDHomeBlock = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId);
		}
		return m_CachedTDHomeBlock;
	}

	public void GetInteractBlockIdAndGridIdWithPlayerByOffset(out uint blockId, out uint gridId, float offset = 0f, bool needUnLock = true)
	{
		blockId = 0u;
		gridId = 0u;
		List<BaseHomeBlock> list = ListPool<BaseHomeBlock>.Get();
		list.Clear();
		foreach (BaseHomeBlock block in m_blocks)
		{
			block.GetInteractGridIdWithPlayerInHomeBlockByOffset(offset, out var gridId2);
			if (gridId2 != 0 && block is HomeBuildBlock)
			{
				list.Add(block);
			}
		}
		list.Sort((BaseHomeBlock a, BaseHomeBlock b) => a.blockLevel.CompareTo(b.blockLevel));
		for (int num = list.Count - 1; num >= 0; num--)
		{
			BaseHomeBlock baseHomeBlock = list.get_Item(num);
			if ((num == 0 && !needUnLock) || OnIsUnLockByBlockId((uint)baseHomeBlock.blockId))
			{
				blockId = (uint)baseHomeBlock.blockId;
				baseHomeBlock.GetInteractGridIdWithPlayerInHomeBlockByOffset(offset, out var gridId3);
				gridId = gridId3;
			}
		}
		ListPool<BaseHomeBlock>.Release(list);
	}

	public bool OnIsUnLockByBlockId(uint blockId)
	{
		TDHomeBlock cachedTDHomeBlock = GetCachedTDHomeBlock(blockId);
		if (cachedTDHomeBlock == null)
		{
			return false;
		}
		List<List<int>> retList = ListPool<List<int>>.Get();
		cachedTDHomeBlock.unlockCondi.ToListList(ref retList, '#', '|');
		bool result = ConditionHelper.CheckConditions(retList);
		ListPool<List<int>>.Release(retList);
		return result;
	}

	public BaseHomeBuild GetHomeBuild(uint guid)
	{
		return AzurWorld.HomeMgr.BuildModule.GetHomeBuild(guid);
	}

	public HomeRestBlock GetRestBlock()
	{
		return GetRestBlockById(0);
	}

	public HomeRestBlock GetRestBlockById(int configId)
	{
		int count = m_blocks.Count;
		HomeRestBlock homeRestBlock = null;
		for (int i = 0; i < count; i++)
		{
			if (m_blocks.get_Item(i) is HomeRestBlock homeRestBlock2)
			{
				if (configId <= 0)
				{
					return homeRestBlock2;
				}
				if (homeRestBlock == null)
				{
					homeRestBlock = homeRestBlock2;
				}
				if (homeRestBlock2.blockId == configId)
				{
					return homeRestBlock2;
				}
			}
		}
		return homeRestBlock;
	}

	public void LookAtBuild(uint guid, out float dis, out Transform focusTrans, out Transform centerTrans, out Transform mainUIFocusTrans)
	{
		dis = 0f;
		focusTrans = null;
		centerTrans = null;
		mainUIFocusTrans = null;
		foreach (BaseHomeBlock block in m_blocks)
		{
			if (block is HomeBuildBlock homeBuildBlock)
			{
				homeBuildBlock.FocusBuild(guid, out var dis2, out var focusTrans2, out var centerTrans2, out var mainUIFocusTrans2);
				if (focusTrans2 != null)
				{
					dis = dis2;
					focusTrans = focusTrans2;
					centerTrans = centerTrans2;
					mainUIFocusTrans = mainUIFocusTrans2;
				}
			}
		}
	}

	public void LookAtBuilding(uint guid, out float dis, out Transform focusTrans, out Transform centerTrans, out Transform mainUIFocusTrans)
	{
		LookAtBuild(guid, out dis, out focusTrans, out centerTrans, out mainUIFocusTrans);
	}

	public void ExitLookAtBuilding()
	{
	}

	public void LookAtBlock(uint blockId, out float dis, out Transform focusTrans)
	{
		dis = 0f;
		focusTrans = null;
		foreach (BaseHomeBlock block in m_blocks)
		{
			if (blockId == block.blockId)
			{
				List<float> blockLens = block.tdConfig.blockLens;
				dis = ((blockLens.Count >= 4) ? blockLens.get_Item(3) : 2f);
				focusTrans = block.followNode;
			}
		}
	}

	public void SetEditBuild(BaseHomeBuild build)
	{
		if (m_currEditBuild != null)
		{
			if (m_currEditBuild.IsPreBuild())
			{
				m_currEditBuild.CancelBuild();
			}
			else
			{
				m_currEditBuild.isEditing = false;
			}
		}
		if (build != null)
		{
			build.isEditing = true;
		}
		m_currEditBuild = build;
		DefaultEditBuild?.SetShow(build == DefaultEditBuild, isForce: true);
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.EditBuildChange);
	}

	public void InitDefaultEditBuild(uint groupType, uint blockId)
	{
		if (DefaultEditBuild == null)
		{
			DefaultEditBuild = new BaseHomeBuild(groupType, blockId);
			DefaultEditBuild.Init();
			DefaultEditBuild.isEditing = true;
			DefaultEditBuild.SetShow(state: false);
		}
	}

	public BaseHomeBuild GetDefaultEditBuild()
	{
		return DefaultEditBuild;
	}

	public void OnSetDefaultEditBuild(uint buildId)
	{
		DefaultEditBuild.buildId = buildId;
	}

	public void ClearEditBuild()
	{
		if (m_currEditBuild != null)
		{
			m_currEditBuild.isEditing = false;
			if (m_currEditBuild.IsPreBuild())
			{
				m_currEditBuild.CancelBuild();
			}
		}
		m_currEditBuild = null;
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.EditBuildChange);
	}

	public bool IsCurEditBuildCropBuild()
	{
		if (currEditBuild.HomeBuildGroupType != EHomeBuildGroupType.DRY_FARMLAND)
		{
			return currEditBuild.HomeBuildGroupType == EHomeBuildGroupType.FERTILE_FARMLAND;
		}
		return true;
	}

	private void OnLoadBlockConfig()
	{
		if (m_BuildBlockConfig == null)
		{
			m_BuildBlockAssetOperation = AssetManager.Instance.LoadAssetSync<HomeBuildBlockConfig>("Program/Home/HomeBlockConfig/ast_HomeBuildBlockConfig.asset", EAssetOperationModule.Home);
			m_BuildBlockConfig = m_BuildBlockAssetOperation.GetAsset<HomeBuildBlockConfig>();
		}
	}

	public HomeBuildBlockConfig.BlockLayer OnGetBlockLayer(int blockId)
	{
		if (m_BuildBlockConfig == null)
		{
			MJLog.LogError("家园区域数据未加载！！！", ELogModule.Home);
			return null;
		}
		HomeBuildBlockConfig.BlockLayer blockLayer = m_BuildBlockConfig.OnGetBlockLayerByBlockId(blockId);
		if (blockLayer == null)
		{
			MJLog.LogError("no find the {0} layer, in asset path = {1}", blockId, "Program/Home/HomeBlockConfig/ast_HomeBuildBlockConfig.asset", ELogModule.Home);
		}
		return blockLayer;
	}

	public List<HomeBuildBlockConfig.BlockLayer> OnGetBlockLayerList(HomeBlockType blockType)
	{
		if (m_BuildBlockConfig == null)
		{
			MJLog.LogError("家园区域数据未加载！！！", ELogModule.Home);
			return new List<HomeBuildBlockConfig.BlockLayer>();
		}
		List<HomeBuildBlockConfig.BlockLayer> list = new List<HomeBuildBlockConfig.BlockLayer>();
		foreach (HomeBuildBlockConfig.BlockLayer bockLayer in m_BuildBlockConfig.BockLayers)
		{
			if (TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData(bockLayer.BlockId).blockType == (int)blockType)
			{
				list.Add(bockLayer);
			}
		}
		return list;
	}

	private void OnDelLowLevelBlock()
	{
		Dictionary<int, List<HomeBuildBlock>> dictionary = new Dictionary<int, List<HomeBuildBlock>>();
		foreach (BaseHomeBlock block in m_blocks)
		{
			if (block is HomeBuildBlock { groupType: var groupType } homeBuildBlock)
			{
				if (dictionary.TryGetValue(groupType, out var value))
				{
					value.Add(homeBuildBlock);
					continue;
				}
				value = new List<HomeBuildBlock> { homeBuildBlock };
				dictionary.Add(groupType, value);
			}
		}
		List<int> list = dictionary.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			List<HomeBuildBlock> list2 = dictionary.get_Item(list.get_Item(i));
			if (list2.Count <= 1)
			{
				continue;
			}
			list2.Sort((HomeBuildBlock a, HomeBuildBlock b) => a.OnGetBlockLevel().CompareTo(b.OnGetBlockLevel()));
			int count = list2.Count;
			bool flag = false;
			for (int num = count - 1; num >= 0; num--)
			{
				HomeBuildBlock homeBuildBlock2 = list2.get_Item(num);
				if (flag)
				{
					homeBuildBlock2.Dispose();
					m_blocks.Remove(homeBuildBlock2);
				}
				if (!flag && OnIsUnLockByBlockId((uint)homeBuildBlock2.blockId))
				{
					flag = true;
				}
			}
		}
	}

	private List<int> OnGetAllBlockWithOverlay()
	{
		List<int> list = new List<int>();
		Dictionary<int, List<TDHomeBlock>> dictionary = new Dictionary<int, List<TDHomeBlock>>();
		foreach (KeyValuePair<int, TDHomeBlock> item in TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance())
		{
			TDHomeBlock value = item.Value;
			if (value.blockType == 0)
			{
				if (dictionary.TryGetValue(value.groupType, out var value2))
				{
					value2.Add(value);
					continue;
				}
				value2 = new List<TDHomeBlock> { value };
				dictionary.Add(value.groupType, value2);
			}
			else
			{
				list.Add(value.id);
			}
		}
		List<int> list2 = dictionary.Keys.ToList();
		for (int i = 0; i < list2.Count; i++)
		{
			List<TDHomeBlock> list3 = dictionary.get_Item(list2.get_Item(i));
			list3.Sort((TDHomeBlock a, TDHomeBlock b) => a.level.CompareTo(b.level));
			for (int num = list3.Count - 1; num >= 0; num--)
			{
				TDHomeBlock tDHomeBlock = list3.get_Item(num);
				list.Add(tDHomeBlock.id);
				if (OnIsUnLockByBlockId((uint)tDHomeBlock.id))
				{
					break;
				}
			}
		}
		return list;
	}

	public HomeBuildBlock OnGetBlockByType(uint groupType, uint blockId)
	{
		HomeBuildBlock homeBuildBlock = null;
		foreach (BaseHomeBlock block in m_blocks)
		{
			if (block.blockId == blockId)
			{
				homeBuildBlock = block as HomeBuildBlock;
			}
			if (block.groupType == groupType && OnIsUnLockByBlockId((uint)block.blockId))
			{
				return block as HomeBuildBlock;
			}
		}
		if (homeBuildBlock == null)
		{
			MJLog.LogError("家园区域： no find the groupType = {0} layer， Count = {1}", groupType, m_blocks.Count);
		}
		return homeBuildBlock;
	}

	public bool OnCheckGridIdInBlockArea(uint blockId, uint gridId)
	{
		HomeBuildBlockConfig.BlockLayer blockLayer = OnGetBlockLayer((int)blockId);
		if (blockLayer == null)
		{
			return false;
		}
		return HomeUtil.OnCheckGridPosIsInBlockArea(gridId, blockLayer);
	}

	public bool OnCheckGridIdInBlockArea(uint blockId, Vector2 gridPos)
	{
		HomeBuildBlockConfig.BlockLayer blockLayer = OnGetBlockLayer((int)blockId);
		if (blockLayer == null)
		{
			return false;
		}
		return HomeUtil.OnCheckGridPosIsInBlockArea(gridPos, blockLayer);
	}

	private void DisposeBlockBuildEdit()
	{
		if (curUpdateSelectCropBuildGuid != 0)
		{
			AzurWorld.HomeMgr.BuildModule.GetHomeBuild(curUpdateSelectCropBuildGuid).HideLightGrid();
		}
		curUpdateSelectCropBuildGuid = 0u;
		tmpOverlapBuildList.Clear();
		foreach (BaseHomeBuild curOverlapBuild in curOverlapBuildList)
		{
			if (!(curOverlapBuild is HomeCropBuild))
			{
				curOverlapBuild.HideLightGrid();
			}
		}
		curOverlapBuildList.Clear();
		if (curUpdateEditBuild != null)
		{
			curUpdateEditBuild.OnSetEditorBuildEntityActive(active: true);
			curUpdateEditBuild.HideLightGrid();
		}
		curUpdateEditBuild = null;
	}

	private void UpdateBlockBuildEdit()
	{
		RefreshCurUpdateEditBuild(out var isCurUpdateEditBuildChange);
		if (curUpdateEditBuild != null)
		{
			RefreshCurUpdateEditAndOverlapBuild(isCurUpdateEditBuildChange);
		}
	}

	private void RefreshCurUpdateEditBuild(out bool isCurUpdateEditBuildChange)
	{
		isCurUpdateEditBuildChange = true;
		BaseHomeBuild baseHomeBuild = curUpdateEditBuild;
		curUpdateEditBuild = currEditBuild;
		if (baseHomeBuild == curUpdateEditBuild)
		{
			isCurUpdateEditBuildChange = false;
			return;
		}
		if (baseHomeBuild != null)
		{
			baseHomeBuild.OnSetEditorBuildEntityActive(active: true);
			baseHomeBuild.HideLightGrid();
		}
		if (curUpdateEditBuild == null)
		{
			DisposeBlockBuildEdit();
		}
	}

	private void RefreshCurUpdateEditAndOverlapBuild(bool isCurUpdateEditBuildChange)
	{
		RefreshEditBuildPos(out var lastBuildPos, out var targetBuildPos);
		if (!isCurUpdateEditBuildChange && lastBuildPos == targetBuildPos)
		{
			return;
		}
		if (currEditBuild.IsPreBuild() && IsCurEditBuildCropBuild())
		{
			RefreshCurUpdateSelectCropBuild(targetBuildPos);
			if (curUpdateSelectCropBuildGuid != 0)
			{
				BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(curUpdateSelectCropBuildGuid);
				if (homeBuild != null && !(homeBuild.gridPos != targetBuildPos))
				{
					currEditBuild.OnSetEditorBuildEntityActive(active: false);
					currEditBuild.HideLightGrid();
					goto IL_00ad;
				}
			}
			currEditBuild.OnSetEditorBuildEntityActive(active: true);
			currEditBuild.RefreshEditingLightGrid();
			RefreshBaseBuildOverlapWithEditingBuildGridShow();
		}
		else
		{
			currEditBuild.RefreshEditingLightGrid();
			RefreshBaseBuildOverlapWithEditingBuildGridShow();
		}
		goto IL_00ad;
		IL_00ad:
		m_lastRefreshedEditBuildGridPos = currEditBuild.gridPos;
	}

	private void RefreshEditBuildPos(out Vector2 lastBuildPos, out Vector2 targetBuildPos)
	{
		lastBuildPos = Vector2.zero;
		targetBuildPos = Vector2.zero;
		if (IsCurEditBuildCropBuild())
		{
			if (currEditBuild.IsCustomPosModel)
			{
				lastBuildPos = m_lastRefreshedEditBuildGridPos;
				targetBuildPos = currEditBuild.gridPos;
				return;
			}
			RefreshFruitTreeBuildPos(out lastBuildPos, out targetBuildPos);
			if (lastBuildPos != targetBuildPos)
			{
				AzurWorld.HomeMgr.CropModule.PlayFruitTreeMoveAudio();
			}
		}
		else
		{
			RefreshBaseBuildPos(out lastBuildPos, out targetBuildPos);
		}
	}

	private void RefreshFruitTreeBuildPos(out Vector2 lastFruitTreeBuildGridPos, out Vector2 targetGridPos)
	{
		lastFruitTreeBuildGridPos = currEditBuild.gridPos;
		Vector2 vector = currEditBuild.GetSize() / 2f;
		Vector2 vector2 = HomeUtil.OnGetPlayerGridPos();
		targetGridPos = vector2 - vector;
		targetGridPos = new Vector2(math.round(targetGridPos.x), math.round(targetGridPos.y));
		currEditBuild.SetLocate(targetGridPos, currEditBuild.rotId);
		if (currEditBuild.IsPreBuild())
		{
			return;
		}
		Vector2 gridPos = currEditBuild.gridPos;
		Vector2 vector3 = HomeUtil.GridId2Pos(currEditBuild.GetStoreData().gridId);
		Vector2 vector4 = gridPos - vector3;
		foreach (uint followedBuildGuid in currEditBuild.GetStoreData().crop.homeBuildCropNxNData.followedBuildGuidList)
		{
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(followedBuildGuid);
			if (homeBuild != null)
			{
				Vector2 vector5 = HomeUtil.GridId2Pos(homeBuild.GetStoreData().gridId);
				homeBuild.SetLocate(vector5 + vector4, currEditBuild.rotId);
			}
		}
	}

	private void RefreshBaseBuildPos(out Vector2 lastBuildPos, out Vector2 targetBuildPos)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || (object)CameraManager.mainCamera == null)
		{
			lastBuildPos = Vector2.zero;
			targetBuildPos = Vector2.zero;
			return;
		}
		Vector3 eulerAngles = CameraManager.mainCamera.transform.eulerAngles;
		Vector2 vector = HomeUtil.OnGetPlayerGridPos();
		Vector2 vector2 = currEditBuild.GetSize() / 2f;
		float num = math.min(y: math.sqrt(math.pow(vector2.x, 2f) + math.pow(vector2.y, 2f)) + 1f, x: aliveEntity.data.unitConfig.fallowCamShift / math.tan(math.max((eulerAngles.x > 90f) ? 10f : eulerAngles.x, 10f) / 180f * MathF.PI));
		Vector3 vector3 = Quaternion.Euler(Vector3.up * eulerAngles.y) * Vector3.forward * num;
		Vector2 vector4 = vector + new Vector2(vector3.x, vector3.z);
		targetBuildPos = vector4 - vector2;
		targetBuildPos = new Vector2(math.round(targetBuildPos.x), math.round(targetBuildPos.y));
		lastBuildPos = currEditBuild.gridPos;
		currEditBuild.SetLocate(targetBuildPos, currEditBuild.rotId);
	}

	private void RefreshCurUpdateSelectCropBuild(Vector2 targetEditBuildPos)
	{
		uint num = curUpdateSelectCropBuildGuid;
		curUpdateSelectCropBuildGuid = BlockEditor.BuildSelectGuid;
		HomeModule_Build buildModule = AzurWorld.HomeMgr.BuildModule;
		if (num != curUpdateSelectCropBuildGuid && num != 0 && buildModule.GetHomeBuild(num) is HomeCropBuild homeCropBuild)
		{
			homeCropBuild.HideLightGrid();
		}
		if (curUpdateSelectCropBuildGuid != 0 && buildModule.GetHomeBuild(curUpdateSelectCropBuildGuid) is HomeCropBuild homeCropBuild2)
		{
			if (homeCropBuild2.gridPos == targetEditBuildPos)
			{
				homeCropBuild2.RefreshSelectedCropBuildLightGrid();
			}
			else
			{
				homeCropBuild2.HideLightGrid();
			}
		}
	}

	private void RefreshBaseBuildOverlapWithEditingBuildGridShow()
	{
		tmpOverlapBuildList.Clear();
		foreach (BaseHomeBuild item in AzurWorld.HomeMgr.BuildModule.OnGetBuildList())
		{
			if (!(item is HomeCropBuild) && item != currEditBuild && HomeUtil.CheckBuildOverlap(item, currEditBuild))
			{
				tmpOverlapBuildList.Add(item);
			}
		}
		foreach (BaseHomeBuild curOverlapBuild in curOverlapBuildList)
		{
			if (!tmpOverlapBuildList.Contains(curOverlapBuild))
			{
				curOverlapBuild.HideLightGrid();
			}
		}
		foreach (BaseHomeBuild tmpOverlapBuild in tmpOverlapBuildList)
		{
			if (!curOverlapBuildList.Contains(tmpOverlapBuild))
			{
				tmpOverlapBuild.RefreshOverlapWithEditingBuildLightGrid();
			}
		}
		List<BaseHomeBuild> list = tmpOverlapBuildList;
		List<BaseHomeBuild> list2 = curOverlapBuildList;
		List<BaseHomeBuild> list3 = (curOverlapBuildList = list);
		list3 = (tmpOverlapBuildList = list2);
		tmpOverlapBuildList.Clear();
	}

	public bool OnIsEditorState()
	{
		if (currEditBuild == null)
		{
			return false;
		}
		return true;
	}

	public bool OnIsRanchBlockWithPlay(int offset = 0)
	{
		Vector2 worldPos = HomeUtil.OnGetPlayerGridPos();
		HomeBuildBlockConfig.BlockLayer buildBlockLayer = OnGetBlockLayer(201);
		return HomeUtil.OnCheckGridPosIsInBlockArea(worldPos, buildBlockLayer, offset);
	}

	public bool OnIsIdleBlockWithPlay(int offsetBuild = 0, int offsetRanch = 0)
	{
		Vector2 worldPos = HomeUtil.OnGetPlayerGridPos();
		OnGetIdleBuildAreaPos(out var minPos, out var maxPos);
		if (HomeUtil.OnCheckGridPosIsInBlockArea(worldPos, minPos, maxPos, offsetBuild))
		{
			return true;
		}
		return OnIsRanchBlockWithPlay(offsetRanch);
	}

	public bool OnIsBuildBlockWithPlay(int offsetBuild = 0)
	{
		Vector2 worldPos = HomeUtil.OnGetPlayerGridPos();
		AzurWorld.HomeMgr.SceneModule.OnGetHomeLevel();
		OnGetIdleBuildAreaPos(out var minPos, out var maxPos);
		return HomeUtil.OnCheckGridPosIsInBlockArea(worldPos, minPos, maxPos, offsetBuild);
	}

	private float CalculateMaxDistanceToRectEdge(Vector2 startPos, Vector2 direction, Vector2 rectMin, Vector2 rectMax)
	{
		float num = float.MaxValue;
		if (direction.x < 0f)
		{
			float num2 = (rectMin.x - startPos.x) / direction.x;
			if (num2 > 0f)
			{
				float num3 = startPos.y + direction.y * num2;
				if (num3 >= rectMin.y && num3 <= rectMax.y)
				{
					num = Mathf.Min(num, num2);
				}
			}
		}
		if (direction.x > 0f)
		{
			float num4 = (rectMax.x - startPos.x) / direction.x;
			if (num4 > 0f)
			{
				float num5 = startPos.y + direction.y * num4;
				if (num5 >= rectMin.y && num5 <= rectMax.y)
				{
					num = Mathf.Min(num, num4);
				}
			}
		}
		if (direction.y < 0f)
		{
			float num6 = (rectMin.y - startPos.y) / direction.y;
			if (num6 > 0f)
			{
				float num7 = startPos.x + direction.x * num6;
				if (num7 >= rectMin.x && num7 <= rectMax.x)
				{
					num = Mathf.Min(num, num6);
				}
			}
		}
		if (direction.y > 0f)
		{
			float num8 = (rectMax.y - startPos.y) / direction.y;
			if (num8 > 0f)
			{
				float num9 = startPos.x + direction.x * num8;
				if (num9 >= rectMin.x && num9 <= rectMax.x)
				{
					num = Mathf.Min(num, num8);
				}
			}
		}
		if (num != float.MaxValue)
		{
			return num;
		}
		return 0f;
	}

	public Vector2 OnGetPlayBackPosition(float minDis, float maxDis)
	{
		if (EntityManager.ControllingEntity?.GetEntity<AliveEntity>() == null || (object)CameraManager.mainCamera == null)
		{
			return Vector2.zero;
		}
		OnGetIdleBuildAreaPos(out var minPos, out var maxPos);
		Camera mainCamera = CameraManager.mainCamera;
		Vector2 vector = HomeUtil.OnGetPlayerGridPos();
		Vector3 eulerAngles = mainCamera.transform.eulerAngles;
		float num = UnityEngine.Random.Range(-60f, 60f);
		float num2 = eulerAngles.y + 180f + num;
		Vector3 vector2 = Quaternion.Euler(Vector3.up * num2) * Vector3.forward;
		Vector2 normalized = new Vector2(vector2.x, vector2.z).normalized;
		float b = CalculateMaxDistanceToRectEdge(vector, normalized, minPos, maxPos);
		float b2 = Mathf.Min(maxDis, b);
		float num3 = UnityEngine.Random.Range(minDis, Mathf.Max(minDis, b2));
		Vector2 vector3 = vector + normalized * num3;
		if (!(vector3.x >= minPos.x) || !(vector3.x <= maxPos.x) || !(vector3.y >= minPos.y) || !(vector3.y <= maxPos.y))
		{
			int num4 = 10;
			for (int i = 0; i < num4; i++)
			{
				vector3 = new Vector2(UnityEngine.Random.Range(minPos.x, maxPos.x), UnityEngine.Random.Range(minPos.y, maxPos.y));
				float num5 = Vector2.Distance(vector, vector3);
				if (num5 >= minDis && num5 <= maxDis)
				{
					break;
				}
			}
		}
		return vector3;
	}

	public void OnGetIdleBuildAreaPos(out Vector2 minPos, out Vector2 maxPos)
	{
		if (AzurWorld.HomeMgr.SceneModule.OnGetHomeLevel() == 1)
		{
			minPos = new Vector2(-67f, -30f);
			maxPos = new Vector2(-4f, 30f);
		}
		else
		{
			minPos = new Vector2(-67f, -52f);
			maxPos = new Vector2(4f, 52f);
		}
	}
}
