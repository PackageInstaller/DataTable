using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class BaseHomeBlock
{
	private const string PrefabPath = "Program/Home/pre_home_block.prefab";

	public int blockId;

	public int groupType;

	public int blockLevel;

	public HomeBuildBlockConfig.BlockLayer BuildBlockLayer;

	public TDHomeBlock tdConfig;

	protected Transform root;

	public Transform followNode;

	public RectTransform gridViewRoot;

	public Animation lightNodeAni;

	public RectTransform editNode;

	private AssetOperation _configBuildBlockAssetOperation;

	public BaseHomeBlock(int configID)
	{
		blockId = configID;
	}

	public Transform GetRoot()
	{
		return root;
	}

	public virtual int Init()
	{
		root = PrefabManager.Instance.defaultLoader.Spawn("Program/Home/pre_home_block.prefab", AzurWorld.HomeMgr.root).transform;
		root.gameObject.name = "[Home Block]-" + blockId;
		gridViewRoot = root.Find("HomeGirdShow").GetComponent<RectTransform>();
		tdConfig = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData(blockId);
		groupType = tdConfig.groupType;
		blockLevel = tdConfig.level;
		BuildBlockLayer = AzurWorld.HomeMgr.BlockModule.OnGetBlockLayer(blockId);
		gridViewRoot.sizeDelta = new Vector2(BuildBlockLayer.OnGridWidth(), BuildBlockLayer.OnGridHeight());
		root.SetPositionAndRotation(BuildBlockLayer.BirthPos, Quaternion.Euler(Vector3.zero));
		gridViewRoot.GetComponent<Canvas>().worldCamera = Camera.main;
		lightNodeAni = gridViewRoot.Find("areaLight").GetComponent<Animation>();
		editNode = gridViewRoot.Find("editRoot").GetComponent<RectTransform>();
		lightNodeAni.gameObject.SetActive(value: false);
		editNode.gameObject.SetActive(value: false);
		followNode = root.Find("followNode");
		List<float> blockLens = tdConfig.blockLens;
		if (blockLens.Count >= 6)
		{
			followNode.localPosition = new Vector3(blockLens.get_Item(0), blockLens.get_Item(1), blockLens.get_Item(2));
			followNode.localEulerAngles = new Vector3(blockLens.get_Item(4), blockLens.get_Item(5), 0f);
		}
		return 0;
	}

	public virtual int GetLoadCount()
	{
		return 0;
	}

	protected virtual void RefreshUsedGrid()
	{
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void Dispose()
	{
		_configBuildBlockAssetOperation.Dispose();
		PrefabManager.Instance.defaultLoader.Recycle(root.gameObject);
	}

	public Vector3 GetWorldPosByGridId(uint gridId)
	{
		Vector2 vector = HomeUtil.GridId2Pos(gridId);
		return new Vector3(vector.x, BuildBlockLayer.BirthPos.y, vector.y);
	}

	public void GetPlayerRelativeGridPos(out Vector2 playerRelativeGridPos)
	{
		playerRelativeGridPos = HomeUtil.OnGetPlayerGridPos();
	}

	public bool CheckRelativeGridPosIsInBlockArea(Vector2 gridPos)
	{
		return HomeUtil.OnCheckGridPosIsInBlockArea(gridPos, BuildBlockLayer.StartPos, BuildBlockLayer.EndPos);
	}

	public virtual void GetInteractGridIdWithPlayerInHomeBlockByOffset(float offset, out uint gridId)
	{
		GetPlayerRelativeGridPos(out var playerRelativeGridPos);
		if (playerRelativeGridPos.Equals(Vector2.negativeInfinity))
		{
			gridId = 0u;
		}
		else if (HomeUtil.OnCheckGridPosIsInBlockArea(playerRelativeGridPos, BuildBlockLayer.StartPos, BuildBlockLayer.EndPos))
		{
			gridId = HomeUtil.Pos2GridId(playerRelativeGridPos);
		}
		else
		{
			gridId = 0u;
		}
	}

	public virtual void GetBlockPetBirthInfo(out Vector3 birthPos, out Vector3 birthRotEuler, ulong petGuid)
	{
		tdConfig.GetBirthInfo(out birthPos, out birthRotEuler);
	}

	public int OnGetBlockLevel()
	{
		return tdConfig.level;
	}
}
