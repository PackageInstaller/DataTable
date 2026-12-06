using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapGridLayout : HotBehaviour
{
	private static MapGridLayout _inst;

	public List<Renderer> renderers = new List<Renderer>();

	private Transform _mapTransform;

	private Dictionary<int, List<MapGridItemCtrl>> _dicAreaItems = new Dictionary<int, List<MapGridItemCtrl>>();

	private Dictionary<int, MapGridItemCtrl> _lstItems = new Dictionary<int, MapGridItemCtrl>();

	public List<GridVector> enemyEscapeGrids = new List<GridVector>();

	public List<int[]> enemyEscapeParams = new List<int[]>();

	public List<GridVector> npcEscapeGrids = new List<GridVector>();

	public List<GridVector> dx58Range = new List<GridVector>();

	public List<GridVector> dx83Range = new List<GridVector>();

	public SkillDX79EnableCtrl skillDX79EnableCtrl;

	public SkillDX80Trigger skillDX80Trigger;

	public List<GridVector> validGrids = new List<GridVector>();

	private DeepSnowInteraction _deepSnowInteraction;

	public const int DEFAULT_AREA_ID = 0;

	private int _curAreaId;

	private MapGridData _gridData;

	private Vector2 _gridsSize = Vector2.zero;

	private Vector3 _offset;

	private GridMobilityCost _gridMobilityCost;

	private BuffGridMobilityCost _buffGridMobilityCost = new BuffGridMobilityCost();

	public Dictionary<string, GameObject> Record2GO = new Dictionary<string, GameObject>();

	public static MapGridLayout inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public List<GridVector> AllGrids { get; protected set; } = new List<GridVector>();

	public Dictionary<int, MapGridItemCtrl> lstItems
	{
		[CompilerGenerated]
		get
		{
			return _lstItems;
		}
	}

	public MapGridData gridData
	{
		[CompilerGenerated]
		get
		{
			return _gridData;
		}
	}

	public Vector2 gridSize
	{
		[CompilerGenerated]
		get
		{
			return _gridsSize;
		}
	}

	public BuffGridMobilityCost buffGridMobilityCost
	{
		[CompilerGenerated]
		get
		{
			return _buffGridMobilityCost;
		}
	}

	public GridVector center { get; protected set; }

	private void Awake()
	{
		_inst = this;
	}

	private void OnDestroy()
	{
		_inst = null;
		if (_deepSnowInteraction != null)
		{
			_deepSnowInteraction.Destroy();
		}
		if (skillDX79EnableCtrl != null)
		{
			skillDX79EnableCtrl.DestroySelf();
		}
		if (skillDX80Trigger != null)
		{
			skillDX80Trigger.DestroySelf();
		}
	}

	public static MapGridLayout Show(Transform mapTransform, MapGridData gridData)
	{
		GameObject gameObject = GameObject.Find("MapGrids");
		if (gameObject == null)
		{
			gameObject = new GameObject("MapGrid");
			Transform transform = gameObject.transform;
			transform.SetParent(mapTransform);
			transform.rotation = Quaternion.Euler(Vector3.zero);
			transform.position = Vector3.zero;
			transform.localScale = Vector3.one;
		}
		MapGridLayout mapGridLayout = gameObject.AddHotComponent<MapGridLayout>();
		mapGridLayout.Init(gridData, mapTransform);
		return mapGridLayout;
	}

	public void Recreate()
	{
		if (_mapTransform == null)
		{
			Debug.LogError("ERROR: _mapTransform==null");
			return;
		}
		LogicUtils.ClearAllOldContents(transform, true);
		Init(gridData, _mapTransform);
	}

	private void Init(MapGridData gridData, Transform mapTransform)
	{
		Transform transform = base.transform;
		if (BaseBattleScene.inst != null && !BaseBattleScene.inst.useMapVillage)
		{
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				Record2GO.set_Item(child.name, child.gameObject);
			}
		}
		renderers.Clear();
		_gridData = gridData;
		center = new GridVector((gridData.rightTopPos.x + gridData.leftBottomPos.x) / 2, (gridData.rightTopPos.y + gridData.leftBottomPos.y) / 2);
		_mapTransform = mapTransform;
		_dicAreaItems.Clear();
		_dicAreaItems.set_Item(0, new List<MapGridItemCtrl>());
		base.transform.position = Vector3.zero;
		_offset = new Vector3((float)gridData.countX * 1f / 2f, 0f, (float)gridData.countY * 1f / 2f);
		_offset += new Vector3((float)gridData.leftBottomPos.x * 1f, 0f, (float)gridData.leftBottomPos.y * 1f);
		_lstItems.Clear();
		for (int j = 0; j < gridData.lstDatas.Count; j++)
		{
			MapGridItemData mapGridItemData = gridData.lstDatas.get_Item(j);
			MapGridItemCtrl mapGridItemCtrl = new MapGridItemCtrl(base.transform, ToWorldPos(mapGridItemData.pos), mapGridItemData);
			if (!_dicAreaItems.ContainsKey(mapGridItemData.areaId))
			{
				_dicAreaItems.set_Item(mapGridItemData.areaId, new List<MapGridItemCtrl>());
			}
			_dicAreaItems.get_Item(mapGridItemData.areaId).Add(mapGridItemCtrl);
			_lstItems.set_Item(mapGridItemData.pos.ToInt(), mapGridItemCtrl);
			AllGrids.Add(mapGridItemData.pos);
			if (mapGridItemData.HasEffect(GridEffect.DX00))
			{
				validGrids.Add(mapGridItemData.pos);
			}
			if (mapGridItemData.isEnemyEscapePoint)
			{
				enemyEscapeGrids.Add(mapGridItemData.pos);
				string enemyEscapePointParam = mapGridItemData.enemyEscapePointParam;
				if (string.IsNullOrEmpty(enemyEscapePointParam) || enemyEscapePointParam == "0")
				{
					enemyEscapeParams.Add(null);
					continue;
				}
				string[] arr = enemyEscapePointParam.Split('#');
				enemyEscapeParams.Add(Common.stringArrToIntArr(arr));
			}
			else if (mapGridItemData.isNPCEscapePoint)
			{
				npcEscapeGrids.Add(mapGridItemData.pos);
			}
			else if (mapGridItemData.HasEffect(GridEffect.DX58))
			{
				try
				{
					dx58Range.AddRange(GridVectorHelper.GetSudokuGrids(int.Parse(mapGridItemData.GetEffectParam(GridEffect.DX58)), mapGridItemData.pos));
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Concat(mapGridItemData.pos, " 绿洲参数配置错误: ", ex.ToString()));
				}
			}
			else if (mapGridItemData.HasEffect(GridEffect.DX83))
			{
				try
				{
					dx83Range.AddRange(GridVectorHelper.GetSudokuGrids(int.Parse(mapGridItemData.GetEffectParam(GridEffect.DX83)), mapGridItemData.pos));
				}
				catch (Exception ex2)
				{
					Debug.LogError(string.Concat(mapGridItemData.pos, " 火堆参数配置错误: ", ex2.ToString()));
				}
			}
			else if (mapGridItemData.HasEffect(GridEffect.DX79))
			{
				if (skillDX79EnableCtrl == null)
				{
					skillDX79EnableCtrl = new SkillDX79EnableCtrl();
				}
				skillDX79EnableCtrl.AddDX79Grid(mapGridItemData.pos, mapGridItemData.GetEffectParam(GridEffect.DX79));
			}
			else if (mapGridItemData.isDeepSnow && _deepSnowInteraction == null)
			{
				_deepSnowInteraction = new DeepSnowInteraction();
			}
			else if (mapGridItemData.HasEffect(GridEffect.DX80) && skillDX80Trigger == null)
			{
				skillDX80Trigger = new SkillDX80Trigger();
			}
		}
		if (!(BattleEditScene.inst == null))
		{
			return;
		}
		_gridsSize = new Vector2(gridData.rightTopPos.x - gridData.leftBottomPos.x, gridData.rightTopPos.y - gridData.leftBottomPos.y);
		BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
		boxCollider.center = new Vector3(0f, -1f, 0f);
		boxCollider.size = new Vector3(_gridsSize.x * 5f, 1f, _gridsSize.y * 5f);
		gameObject.layer = LayerDefine.LayerMap;
		for (int k = 0; k < gridData.lstExtraGridOrDecorations.Count; k++)
		{
			CreateExtraGridsOrDecoration(gridData.lstExtraGridOrDecorations.get_Item(k));
		}
		PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
		BattleGridEffectHandler.inst.OnPreSkillBegin(battleData);
		IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
		if (performList.Count > 0)
		{
			for (int l = 0; l < performList.Count; l++)
			{
				BattlePerformData battlePerformData = performList.get_Item(l);
				battlePerformData.OnPerform();
			}
		}
		battleData.Clear();
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public Vector3 ToWorldPos(GridVector gridPos)
	{
		return new Vector3((float)gridPos.x * 1f, 0f, (float)gridPos.y * 1f) - _offset;
	}

	public Vector3 ToWorldPosWithHeight(GridVector gridPos, bool offsetForZFight = false)
	{
		float heightByPos = GetHeightByPos(gridPos);
		Vector3 result = ToWorldPos(gridPos);
		result.y = heightByPos;
		if (offsetForZFight)
		{
			result.y += 0.01f;
		}
		return result;
	}

	public Vector3 ToWorldPosSurface(GridVector gridPos)
	{
		Vector3 result = ToWorldPos(gridPos);
		try
		{
			MapGridItemCtrl mapGridItemCtrl = _lstItems.get_Item(gridPos.ToInt());
			if (mapGridItemCtrl != null)
			{
				float f = (float)Math.PI / 180f * UIRootCtrl.inst.defaultCamera.transform.localEulerAngles.x;
				result.z += mapGridItemCtrl.selfHeight / Mathf.Tan(f);
			}
		}
		catch
		{
			float f2 = (float)Math.PI / 180f * UIRootCtrl.inst.defaultCamera.transform.localEulerAngles.x;
			result.z += 1f / Mathf.Tan(f2);
		}
		return result;
	}

	public GridVector ToGridPos(Vector3 worldPos)
	{
		Vector3 vector = worldPos + _offset;
		return new GridVector(Mathf.RoundToInt(vector.x / 1f), Mathf.RoundToInt(vector.z / 1f));
	}

	public void RecordRenderer(Renderer renderer)
	{
		renderers.Add(renderer);
	}

	public void RecordRenderer(Renderer[] renderers)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			RecordRenderer(renderers[i]);
		}
	}

	public MapGridItemCtrl GetByPos(GridVector pos)
	{
		return GetByPos(pos.x, pos.y);
	}

	public MapGridItemCtrl GetByPos(int x, int y)
	{
		int key = GridVector.ToInt(x, y);
		return GetByPos(key);
	}

	public MapGridItemCtrl GetByPos(int key)
	{
		if (!_lstItems.ContainsKey(key))
		{
			return null;
		}
		return _lstItems.get_Item(key);
	}

	public float GetHeightByPos(GridVector pos)
	{
		return GetByPos(pos.x, pos.y)?.height ?? 0f;
	}

	public List<float> GetHeightByPos(List<GridVector> pos)
	{
		List<float> list = new List<float>();
		for (int i = 0; i < pos.Count; i++)
		{
			list.Add(GetHeightByPos(pos.get_Item(i)));
		}
		return list;
	}

	public List<MapGridItemCtrl> GetByFilters(GridItemSelectorDelegate filter)
	{
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		GridVector leftBottomPos = gridData.leftBottomPos;
		for (int i = leftBottomPos.x; i < gridData.countX + leftBottomPos.x; i++)
		{
			for (int j = leftBottomPos.y; j < gridData.countY + leftBottomPos.y; j++)
			{
				int key = GridVector.ToInt(i, j);
				if (_lstItems.ContainsKey(key))
				{
					MapGridItemCtrl item = _lstItems.get_Item(key);
					if (IsSelected(item, filter))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private static bool IsSelected(MapGridItemCtrl item, GridItemSelectorDelegate selector)
	{
		return selector(item);
	}

	public List<MapGridItemCtrl> GetGridsByAreaId(int area)
	{
		if (_dicAreaItems.ContainsKey(area))
		{
			return _dicAreaItems.get_Item(area);
		}
		return null;
	}

	public void DestroyNormalDecoration(GridVector pos)
	{
		MapGridItemCtrl byPos = inst.GetByPos(pos);
		if (byPos.curNormalDecoration != null)
		{
			UnityEngine.Object.Destroy(byPos.curNormalDecoration);
			byPos.UnRegisterNormalDecoration();
		}
	}

	public GameObject CreateExtraGridsOrDecoration(MapExtraGridOrDecorationData data, bool needAnim = false)
	{
		MapGridItemCtrl byPos = inst.GetByPos(data.gridPos);
		if (byPos == null)
		{
			Debug.LogWarning("创建额外的地格与装饰物为null,可能母地格被删了了.? :" + data.path + "  " + data.gridPos);
			return null;
		}
		Vector3 position = inst.ToWorldPos(data.gridPos);
		position.y += data.baseHeight + data.heightOffset;
		position += data.position;
		string hotPath = data.hotPath;
		GameObject gameObject = WMResources.Load<GameObject>(hotPath);
		if (gameObject == null)
		{
			Debug.LogWarning("物料不存在:" + hotPath);
			return null;
		}
		GameObject gameObject2;
		if (BaseBattleScene.inst != null && !BaseBattleScene.inst.useMapVillage)
		{
			string text = "decoration_" + data.gridPos.x + "_" + data.gridPos.y + "_" + data.index;
			try
			{
				gameObject2 = Record2GO.get_Item(text);
				BoxCollider componentInChildren = gameObject2.GetComponentInChildren<BoxCollider>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = false;
				}
			}
			catch
			{
				Debug.LogError("本关卡的场景文件未保存最新的地编信息,缺失:" + text);
				return null;
			}
		}
		else
		{
			gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			gameObject2.transform.parent = transform;
			Vector3 localScale = Vector3.one * data.scale;
			if (data.isMirror)
			{
				localScale.x *= -1f;
			}
			gameObject2.transform.localScale = localScale;
			gameObject2.transform.position = position;
			gameObject2.transform.localEulerAngles = new Vector3(0f, (float)(data.yRotate * 90) + data.yRotateOffset, 0f);
			gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
		}
		byPos.RegisterExtraDecoration(data.index, gameObject2);
		inst.RecordRenderer(gameObject2.GetComponentsInChildren<Renderer>());
		return gameObject2;
	}

	public GameObject FindElementGO(MapGridItemCtrl gridItem)
	{
		BaseUnitCtrl block = gridItem.block;
		if (block != null)
		{
			return block.gameObject;
		}
		return null;
	}

	public GameObject CreateEffectOnGrid(MapGridItemCtrl gridItem, string effectHotPath, float delayDestroy = 2f)
	{
		if (gridItem != null && !string.IsNullOrEmpty(effectHotPath))
		{
			GameObject gameObject = Common.CreateObj<GameObject>(effectHotPath);
			gameObject.transform.SetParent(gridItem.gameObject.transform);
			gameObject.transform.position = ToWorldPosWithHeight(gridItem.gridPos, offsetForZFight: true);
			if (delayDestroy > 0f)
			{
				UnityEngine.Object.Destroy(gameObject, delayDestroy);
			}
			return gameObject;
		}
		return new GameObject("Null Effect");
	}

	public void CreateEffectOnGrid(GridVector pos, string effectHotPath, float delayDestroy = 2f)
	{
		MapGridItemCtrl byPos = GetByPos(pos);
		CreateEffectOnGrid(byPos, effectHotPath, delayDestroy);
	}

	public void LoadGridMobilityCost()
	{
		_gridMobilityCost = new GridMobilityCost();
	}

	public int GetMobilityCost(GridVector pos, BaseUnitModel model)
	{
		if (model.isMoveIgnoreMobilityCost)
		{
			return 1;
		}
		ArmyType armyType = model.ArmyTypes.get_Item(0);
		if (model.isImmuneSnowfield)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(pos);
			if (byPos != null && byPos.block != null && byPos.block.model.cardId >= 100040 && byPos.block.model.cardId <= 100047)
			{
				armyType = ArmyType.Air;
			}
		}
		if (model.isMoveIgnoreWall)
		{
			armyType = ArmyType.Air;
		}
		int mobilityCost = _gridMobilityCost.GetMobilityCost(pos, model.ArmySpecify, armyType);
		int mobilityCost_debuff = _buffGridMobilityCost.GetMobilityCost_debuff(pos, model);
		return Mathf.Max(mobilityCost, mobilityCost_debuff);
	}

	public void ClearBuffRecord()
	{
		_buffGridMobilityCost.ClearBuffRecord();
	}

	public int GetBuffMobilityCost(GridVector pos, BaseUnitModel model)
	{
		return _buffGridMobilityCost.GetMobilityCost_buff(pos, model);
	}

	public List<MapGridItemCtrl> GetGridsByEffect(string dx)
	{
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		List<MapGridItemCtrl> list2 = _dicAreaItems.get_Item(0);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2.get_Item(i) != null && list2.get_Item(i).data.HasEffect(dx))
			{
				list.Add(list2.get_Item(i));
			}
		}
		return list;
	}
}
