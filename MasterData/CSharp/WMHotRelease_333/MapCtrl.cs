using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapCtrl : HotBehaviour, IDarkAndLit
{
	public delegate bool FilterSearchUnits(BaseUnitCtrl unit, float distance);

	public OceanQualitySetting[] oceanQualitySetting;

	public Transform DynamicObjsAnchor;

	public Transform MarkGridsAnchor;

	private bool _inited;

	private MapGridLayout _gridCtrl;

	private UnitForcesManager _unitForcesManager;

	private RoundManager _roundManager;

	private MapLightCtrl _mapLightCtrl;

	private SelectGridManager _selectGrids;

	private RoleEffectPool _roleEffectPool;

	private PathIndicator _pathIndicator;

	private UnitsIndicatorLine _unitsIndicatorLine;

	private FogOfWarCtrl _FOW;

	private BattleFogOfWarLogic _FOWLogic;

	private RoguelikeRoomCtrl _roguelikeRoomCtrl;

	private MapWeather _mapWeather;

	private MapDisplayAnimCtrl _mapDisplayAnimCtrl;

	public FakeSky[] fakeSkies;

	private Dictionary<Renderer, Color> _originColorMap;

	private List<Color> _waterColors;

	private List<Color> _waterBlackColors;

	private List<Renderer> _waterRenderer;

	public GameObject effectGO { get; set; }

	public bool OpenFOW { get; private set; }

	public static MapCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.mapCtrl;
		}
	}

	public string mapId { get; private set; }

	public MapData mapData { get; private set; }

	public MapGridLayout gridCtrl
	{
		[CompilerGenerated]
		get
		{
			return _gridCtrl;
		}
	}

	public UnitForcesManager unitForcesManager
	{
		[CompilerGenerated]
		get
		{
			return _unitForcesManager;
		}
	}

	public RoundManager roundManager
	{
		[CompilerGenerated]
		get
		{
			return _roundManager;
		}
	}

	public MapLightCtrl mapLightCtrl
	{
		[CompilerGenerated]
		get
		{
			return _mapLightCtrl;
		}
	}

	public SelectGridManager selectGrids
	{
		[CompilerGenerated]
		get
		{
			return _selectGrids;
		}
	}

	public RoleEffectPool roleEffectPool
	{
		[CompilerGenerated]
		get
		{
			return _roleEffectPool;
		}
	}

	public PathIndicator pathIndicator
	{
		[CompilerGenerated]
		get
		{
			return _pathIndicator;
		}
	}

	public UnitsIndicatorLine unitsIndicatorLine
	{
		[CompilerGenerated]
		get
		{
			return _unitsIndicatorLine;
		}
	}

	public BattleFogOfWarLogic FOWLogic
	{
		[CompilerGenerated]
		get
		{
			return _FOWLogic;
		}
	}

	public bool hasFOW { get; private set; }

	public RoguelikeRoomCtrl roguelikeRoomCtrl
	{
		[CompilerGenerated]
		get
		{
			return _roguelikeRoomCtrl;
		}
	}

	public FormationCtrl formCtrl { get; private set; }

	public BattleMask battleMask { get; private set; }

	public MapRhythmCtrl mapRhythmCtrl { get; private set; }

	public MapWeather mapWeather
	{
		[CompilerGenerated]
		get
		{
			return _mapWeather;
		}
	}

	public MapDisplayAnimCtrl mapDisplayAnim
	{
		[CompilerGenerated]
		get
		{
			return _mapDisplayAnimCtrl;
		}
	}

	public static Vector3 ToWorldPos(GridVector gridPos)
	{
		return inst.gridCtrl.ToWorldPos(gridPos);
	}

	public static Vector3 ToWorldPosWithHeight(GridVector gridPos, bool offsetForZFight = false)
	{
		return inst.gridCtrl.ToWorldPosWithHeight(gridPos, offsetForZFight);
	}

	public static GridVector ToGridPos(Vector3 worldPos)
	{
		return inst.gridCtrl.ToGridPos(worldPos);
	}

	private void Awake()
	{
		Camera[] componentsInChildren = gameObject.GetComponentsInChildren<Camera>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActive(value: false);
		}
	}

	public void Init(MapData mapData, bool useMapVillage)
	{
		if (!_inited)
		{
			_inited = true;
			transform.position = Vector3.zero;
			transform.rotation = Quaternion.Euler(Vector3.zero);
			transform.localScale = Vector3.one;
			DynamicObjsAnchor = new GameObject("DynamicObjsAnchor").transform;
			DynamicObjsAnchor.SetParent(transform);
			MarkGridsAnchor = new GameObject("MarkGridsAnchor").transform;
			MarkGridsAnchor.SetParent(transform);
			mapId = mapData.id;
			this.mapData = mapData;
			mapRhythmCtrl = new MapRhythmCtrl();
			MapGridData mapGridData = new MapGridData().InitFromConfig(mapId, mapData.artConfigId, mapData.logicConfigId);
			_gridCtrl = MapGridLayout.Show(transform, mapGridData);
			_unitForcesManager = new UnitForcesManager();
			_roundManager = new RoundManager(mapData);
			_selectGrids = SelectGridManager.Show(transform);
			_roleEffectPool = RoleEffectPool.Show(transform);
			_pathIndicator = new PathIndicator();
			_unitsIndicatorLine = new UnitsIndicatorLine();
			formCtrl = gameObject.AddHotComponent<FormationCtrl>();
			formCtrl.InitFormation();
			battleMask = gameObject.AddHotComponent<BattleMask>();
			battleMask.InitMaskColor();
			_mapDisplayAnimCtrl = gameObject.RequireHotComponent<MapDisplayAnimCtrl>();
			_mapWeather = new MapWeather();
			_mapWeather.Init(GameCamera.inst.transform, mapData.weather, mapGridData.weatherDatas, mapData);
			LoadMapEffect(mapData.artConfigId, useMapVillage);
			_mapLightCtrl = new MapLightCtrl(this);
			_mapLightCtrl.LoadMapLight(mapData.artConfigId, useMapVillage);
			RecordEffectGridRenderers();
			if (mapGridData.openFOW)
			{
				CreateFOW(mapGridData, mapData.battleTime != BattleTime.Daytime);
				OpenFOW = true;
			}
			else if (mapGridData.openRoguelike)
			{
				_roguelikeRoomCtrl = new RoguelikeRoomCtrl();
			}
			Lit(new MaterialPropertyBlock());
		}
	}

	private void RecordEffectGridRenderers()
	{
		_originColorMap = new Dictionary<Renderer, Color>();
		GameObject gameObject = GameObject.Find("Environment");
		if (!(gameObject != null))
		{
			return;
		}
		try
		{
			WMUtils.SetLayerWithChildren(gameObject.transform, LayerDefine.LayerMap);
		}
		catch (Exception ex)
		{
			Debug.LogError("设置Environment的Layer失败, 异常：" + ex.Message);
		}
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer renderer = componentsInChildren[i];
			try
			{
				if (componentsInChildren[i].gameObject.name.StartsWith("Water"))
				{
					if (_waterRenderer == null)
					{
						_waterRenderer = new List<Renderer>();
					}
					Renderer renderer2 = componentsInChildren[i];
					_waterRenderer.Add(renderer2);
					_waterColors = new List<Color>();
					_waterBlackColors = new List<Color>();
					Material sharedMaterial = renderer2.sharedMaterial;
					_waterColors.Add(sharedMaterial.GetColor(ShaderPropertyToID._Color));
					_waterColors.Add(sharedMaterial.GetColor(ShaderPropertyToID._HorizontalColor));
					_waterColors.Add(sharedMaterial.GetColor(ShaderPropertyToID._VerticalColor));
					_waterBlackColors.Add(new Color(0f, 0f, 0f, _waterColors.get_Item(0).a));
					_waterBlackColors.Add(new Color(0f, 0f, 0f, _waterColors.get_Item(1).a));
					_waterBlackColors.Add(new Color(0f, 0f, 0f, _waterColors.get_Item(2).a));
				}
				else if (renderer.sharedMaterial.HasProperty("_Color"))
				{
					_originColorMap.set_Item(renderer, renderer.sharedMaterial.color);
				}
				else
				{
					_originColorMap.set_Item(renderer, Color.white);
				}
			}
			catch
			{
				Debug.LogWarning("材质球丢失(影响不大，需要地编重新保存地图可修复)", renderer);
			}
		}
		fakeSkies = gameObject.GetHotComponentsInChildren<FakeSky>();
	}

	private void LitEffectGrids(MaterialPropertyBlock prop)
	{
		foreach (KeyValuePair<Renderer, Color> item in _originColorMap)
		{
			Color value = item.Value;
			prop.SetColor(ShaderPropertyToID._Color, value);
			item.Key.SetPropertyBlock(prop);
		}
		if (_waterColors != null && _waterColors.Count == 3 && _waterRenderer != null)
		{
			prop.SetColor(ShaderPropertyToID._Color, _waterColors.get_Item(0));
			prop.SetColor(ShaderPropertyToID._HorizontalColor, _waterColors.get_Item(1));
			prop.SetColor(ShaderPropertyToID._VerticalColor, _waterColors.get_Item(2));
			for (int i = 0; i < _waterRenderer.Count; i++)
			{
				_waterRenderer.get_Item(i).SetPropertyBlock(prop);
			}
		}
	}

	private void DarkEffectGrids(MaterialPropertyBlock prop)
	{
		foreach (KeyValuePair<Renderer, Color> item in _originColorMap)
		{
			prop.SetColor(ShaderPropertyToID._Color, BattleMask.MASK_COLOR);
			item.Key.SetPropertyBlock(prop);
		}
		if (_waterColors != null && _waterColors.Count == 3 && _waterRenderer != null)
		{
			prop.SetColor(ShaderPropertyToID._Color, _waterBlackColors.get_Item(0));
			prop.SetColor(ShaderPropertyToID._HorizontalColor, _waterBlackColors.get_Item(1));
			prop.SetColor(ShaderPropertyToID._VerticalColor, _waterBlackColors.get_Item(2));
			for (int i = 0; i < _waterRenderer.Count; i++)
			{
				_waterRenderer.get_Item(i).SetPropertyBlock(prop);
			}
		}
	}

	private void LoadMapEffect(string mapId, bool useMapVillage)
	{
		try
		{
			GameObject gameObject;
			if (useMapVillage)
			{
				gameObject = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>("Scenes/BattleMapData/Effects/MapEffect_" + mapId));
				gameObject.transform.parent = transform;
			}
			else
			{
				gameObject = GameObject.Find("MapEffect_" + mapId);
			}
			effectGO = gameObject;
			GameObject gameObject2 = GameObject.Find("Environment");
			if (gameObject2 != null)
			{
				oceanQualitySetting = gameObject2.GetHotComponentsInChildren<OceanQualitySetting>();
			}
		}
		catch
		{
			Debug.LogWarning(mapId + "无场景特效.");
		}
	}

	public BaseUnitModel GetUnitModel(int dynamicId)
	{
		UnitManager.Inst.TryGetModel(dynamicId, out var model);
		return model;
	}

	public void DestroyMap()
	{
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int i = 0; i < gridsByAreaId.Count; i++)
		{
			gridsByAreaId.get_Item(i).OnDestroy();
		}
		HotBehaviourAnimEvent.ClearClipEvents();
		UnityEngine.Object.Destroy(gameObject);
		_mapWeather.Destroy();
		if (_FOWLogic != null)
		{
			_FOWLogic.Clear();
		}
		if (_roguelikeRoomCtrl != null)
		{
			_roguelikeRoomCtrl.Clear();
		}
		_mapLightCtrl.Destroy();
	}

	private void CreateFOW(MapGridData mapGridData, bool isNight)
	{
		_FOW = LogicUtils.AddChild<FogOfWarCtrl>(transform, "ScenePrefabs/Battle/Others/FogOfWar.prefab", -1, string.Empty);
		List<GridVector> list = new List<GridVector>();
		for (int i = 0; i < mapGridData.lstDatas.Count; i++)
		{
			list.Add(mapGridData.lstDatas.get_Item(i).pos);
		}
		RectInt rectBoundary = GridVectorHelper.GetRectBoundary(list);
		GridVector gridVector = new GridVector(rectBoundary.x + rectBoundary.width / 2, rectBoundary.y + rectBoundary.height / 2);
		Vector3 vector = MapGridLayout.inst.ToWorldPos(GridVector.zero);
		_FOW.SetOrigin(new Vector2(gridVector.x, gridVector.y), new Vector2(vector.x, vector.z));
		_FOWLogic = new BattleFogOfWarLogic(_FOW, rectBoundary, isNight);
		hasFOW = true;
	}

	public bool IsGridVisibleInRoguelike(GridVector grid)
	{
		if (_roguelikeRoomCtrl == null)
		{
			return true;
		}
		return !_roguelikeRoomCtrl.IsInFOW(grid);
	}

	public bool IsGridVisible(BaseUnitModel unit)
	{
		if ((hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit)) || !IsGridVisibleInRoguelike(unit.pos))
		{
			return false;
		}
		return true;
	}

	public void Dark(MaterialPropertyBlock prop)
	{
		DarkEffectGrids(prop);
	}

	public void Lit(MaterialPropertyBlock prop)
	{
		LitEffectGrids(prop);
	}
}
