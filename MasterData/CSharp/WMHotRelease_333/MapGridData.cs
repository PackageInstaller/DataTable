using System.Collections.Generic;
using UnityEngine;

public class MapGridData
{
	public const char SplitChar = '*';

	public const float ITEM_SIZE = 1f;

	public const float ITEM_PADDING = 0.1f;

	public static int SERIALIZE_VER = 1000;

	public static float DEFALUT_ROTATE = 55f;

	public Vector3 cameraLookAtGridPos = Vector3.zero;

	public MapGridItemData cameraGrid;

	public List<UnitForcesData> unitForcesDatas = new List<UnitForcesData>();

	public Dictionary<int, UnitForcesData> corpsId2ForcesData = new Dictionary<int, UnitForcesData>();

	public bool canDrag = true;

	public bool openFOW;

	public bool openShadow;

	public int baseWeatherIndex;

	public List<WeatherData> weatherDatas = new List<WeatherData>();

	public bool openRoguelike;

	public bool useCertainEnemyOrder;

	public string scanInOffset = "0";

	public bool openChangeUnit;

	public int changeUnitCount = -1;

	public int maxUnitCount;

	private Dictionary<string, MapExtraGridOrDecorationData> _decorationMap = new Dictionary<string, MapExtraGridOrDecorationData>();

	private Dictionary<int, MapGridItemData> _posToItemData = new Dictionary<int, MapGridItemData>();

	public int cameraTempleteIndex;

	public CameraTempleteData cameraTemplete;

	public static CameraTempleteReference cameraTempleteReference;

	public int countX { get; private set; }

	public int countY { get; private set; }

	public GridVector leftBottomPos { get; private set; }

	public GridVector rightTopPos { get; private set; }

	public List<MapGridItemData> lstDatas { get; private set; } = new List<MapGridItemData>();

	public List<MapPointDecorationData> lstDecorationPoints { get; private set; } = new List<MapPointDecorationData>();

	public List<MapPointUnitData> dicMonsterPoints { get; private set; } = new List<MapPointUnitData>();

	public List<MapExtraGridOrDecorationData> lstExtraGridOrDecorations { get; private set; } = new List<MapExtraGridOrDecorationData>();

	public List<MapPointBlockData> dicBlocksPoints { get; private set; } = new List<MapPointBlockData>();

	public int GetMaxUnitCount()
	{
		if (maxUnitCount > 0)
		{
			return maxUnitCount;
		}
		return MapCtrl.inst.mapData.limitUnitCount;
	}

	public object SerializeArt()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("serializeVer", (object)(SERIALIZE_VER + string.Empty));
		dictionary.set_Item("fow", (object)((!openFOW) ? "0" : "1"));
		dictionary.set_Item("shadow", (object)((!openShadow) ? "0" : "1"));
		dictionary.set_Item("roguelike", (object)((!openRoguelike) ? "0" : "1"));
		dictionary.set_Item("useCertainEnemyOrder", (object)((!useCertainEnemyOrder) ? "0" : "1"));
		dictionary.set_Item("baseWeather", (object)baseWeatherIndex);
		List<object> list = new List<object>();
		dictionary.set_Item("items", (object)list);
		for (int i = 0; i < lstDatas.Count; i++)
		{
			list.Add(lstDatas.get_Item(i).SerializeArt());
		}
		List<object> list2 = new List<object>();
		dictionary.set_Item("decorations", (object)list2);
		for (int j = 0; j < lstDecorationPoints.Count; j++)
		{
			list2.Add(lstDecorationPoints.get_Item(j).Serialize());
		}
		List<object> list3 = new List<object>();
		dictionary.set_Item("extraGD", (object)list3);
		for (int k = 0; k < lstExtraGridOrDecorations.Count; k++)
		{
			list3.Add(lstExtraGridOrDecorations.get_Item(k).SerializeArt());
		}
		return dictionary;
	}

	public object SerializeLogic()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("serializeVer", (object)(SERIALIZE_VER + string.Empty));
		dictionary.set_Item("cameraTempleteIndex", (object)cameraTempleteIndex.ToString());
		dictionary.set_Item("fow", (object)((!openFOW) ? "0" : "1"));
		dictionary.set_Item("shadow", (object)((!openShadow) ? "0" : "1"));
		dictionary.set_Item("roguelike", (object)((!openRoguelike) ? "0" : "1"));
		dictionary.set_Item("useCertainEnemyOrder", (object)((!useCertainEnemyOrder) ? "0" : "1"));
		dictionary.set_Item("scanInOffset", (object)scanInOffset);
		dictionary.set_Item("baseWeather", (object)baseWeatherIndex);
		List<object> list = new List<object>();
		dictionary.set_Item("weatherDatas", (object)list);
		for (int i = 0; i < weatherDatas.Count; i++)
		{
			list.Add(weatherDatas.get_Item(i).Serialize());
		}
		List<object> list2 = new List<object>();
		dictionary.set_Item("items", (object)list2);
		for (int j = 0; j < lstDatas.Count; j++)
		{
			list2.Add(lstDatas.get_Item(j).SerializeLogic());
			if (lstDatas.get_Item(j).isCameraOriginPos)
			{
				Vector3 v = MapGridLayout.inst.ToWorldPos(lstDatas.get_Item(j).pos);
				dictionary.set_Item("cameraLookAtGridPos", (object)WMUtils.Vector3ToString(v));
			}
		}
		List<object> list3 = new List<object>();
		dictionary.set_Item("monsterPoints", (object)list3);
		for (int k = 0; k < dicMonsterPoints.Count; k++)
		{
			MapPointUnitData mapPointUnitData = dicMonsterPoints.get_Item(k);
			if (mapPointUnitData.gridsPos.Count != 0 && MapGridLayout.inst.GetByPos(mapPointUnitData.pos) != null)
			{
				list3.Add(mapPointUnitData.Serialize('*'));
			}
		}
		List<object> list4 = new List<object>();
		dictionary.set_Item("blockPoints", (object)list4);
		for (int l = 0; l < dicBlocksPoints.Count; l++)
		{
			if (MapGridLayout.inst.GetByPos(dicBlocksPoints.get_Item(l).pos) != null)
			{
				list4.Add(dicBlocksPoints.get_Item(l).Serialize());
			}
		}
		List<object> list5 = new List<object>();
		dictionary.set_Item("extraGD", (object)list5);
		for (int m = 0; m < lstExtraGridOrDecorations.Count; m++)
		{
			object obj = lstExtraGridOrDecorations.get_Item(m).SerializeLogic();
			if (obj != null)
			{
				list5.Add(obj);
			}
		}
		List<object> list6 = new List<object>();
		dictionary.set_Item("unitForces", (object)list6);
		for (int n = 0; n < unitForcesDatas.Count; n++)
		{
			list6.Add(unitForcesDatas.get_Item(n).Serialize());
		}
		dictionary.set_Item("openChangeUnit", (object)((!openChangeUnit) ? "0" : "1"));
		dictionary.set_Item("changeUnitCount", (object)changeUnitCount);
		dictionary.set_Item("maxUnitCount", (object)maxUnitCount);
		return dictionary;
	}

	private void CalcBounds()
	{
		int num = int.MaxValue;
		int num2 = -2147483647;
		int num3 = int.MaxValue;
		int num4 = -2147483647;
		for (int i = 0; i < lstDatas.Count; i++)
		{
			GridVector pos = lstDatas.get_Item(i).pos;
			num = Mathf.Min(num, pos.x);
			num2 = Mathf.Max(num2, pos.x);
			num3 = Mathf.Min(num3, pos.y);
			num4 = Mathf.Max(num4, pos.y);
		}
		countX = num2 - num + 1;
		countY = num4 - num3 + 1;
		leftBottomPos = new GridVector(num, num3);
		rightTopPos = new GridVector(num2, num4);
	}

	public MapGridData DeSerializeArt(object dicObj)
	{
		Dictionary<string, object> dictionary = dicObj as Dictionary<string, object>;
		int serializeVer = int.Parse(dictionary.get_Item("serializeVer").ToString());
		lstDatas = new List<MapGridItemData>();
		List<object> list = dictionary.get_Item("items") as List<object>;
		_posToItemData.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			MapGridItemData mapGridItemData = MapGridItemData.DeSerializeArt(serializeVer, list.get_Item(i));
			lstDatas.Add(mapGridItemData);
			_posToItemData.Add(mapGridItemData.pos.ToInt(), mapGridItemData);
		}
		CalcBounds();
		lstDecorationPoints = new List<MapPointDecorationData>();
		List<object> list2 = dictionary.get_Item("decorations") as List<object>;
		for (int j = 0; j < list2.Count; j++)
		{
			MapPointDecorationData item = MapPointDecorationData.DeSerialize(serializeVer, list2.get_Item(j));
			lstDecorationPoints.Add(item);
		}
		lstExtraGridOrDecorations = new List<MapExtraGridOrDecorationData>();
		if (dictionary.ContainsKey("extraGD"))
		{
			List<object> list3 = dictionary.get_Item("extraGD") as List<object>;
			for (int k = 0; k < list3.Count; k++)
			{
				MapExtraGridOrDecorationData mapExtraGridOrDecorationData = MapExtraGridOrDecorationData.DeSerializeArt(serializeVer, list3.get_Item(k));
				lstExtraGridOrDecorations.Add(mapExtraGridOrDecorationData);
				_decorationMap.set_Item(mapExtraGridOrDecorationData.gridPos.ToInt() + "_" + mapExtraGridOrDecorationData.path, mapExtraGridOrDecorationData);
			}
		}
		return this;
	}

	public void InjectionLogic(object dicObj)
	{
		Dictionary<string, object> dictionary = dicObj as Dictionary<string, object>;
		int serializeVer = int.Parse(dictionary.get_Item("serializeVer").ToString());
		cameraLookAtGridPos = ((!dictionary.ContainsKey("cameraLookAtGridPos")) ? Vector3.zero : WMUtils.StringToVector3(dictionary.get_Item("cameraLookAtGridPos").ToString()));
		TryGetCameraInfo(dictionary);
		openFOW = dictionary.ContainsKey("fow") && dictionary.get_Item("fow").ToString() == "1";
		openShadow = dictionary.ContainsKey("shadow") && dictionary.get_Item("shadow").ToString() == "1";
		openRoguelike = dictionary.ContainsKey("roguelike") && dictionary.get_Item("roguelike").ToString() == "1";
		useCertainEnemyOrder = dictionary.ContainsKey("useCertainEnemyOrder") && dictionary.get_Item("useCertainEnemyOrder").ToString() == "1";
		scanInOffset = ((!dictionary.ContainsKey("scanInOffset")) ? "0" : dictionary.get_Item("scanInOffset").ToString());
		baseWeatherIndex = (dictionary.ContainsKey("baseWeather") ? int.Parse(dictionary.get_Item("baseWeather").ToString()) : 0);
		weatherDatas = new List<WeatherData>();
		if (dictionary.ContainsKey("weatherDatas"))
		{
			List<object> list = dictionary.get_Item("weatherDatas") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				weatherDatas.Add(WeatherData.Deserialize(list.get_Item(i)));
			}
		}
		List<object> list2 = dictionary.get_Item("items") as List<object>;
		for (int j = 0; j < list2.Count; j++)
		{
			string text = list2.get_Item(j).ToString();
			string[] array = text.Split('*');
			int key = int.Parse(array[0]);
			if (_posToItemData.ContainsKey(key))
			{
				MapGridItemData mapGridItemData = _posToItemData.get_Item(key);
				mapGridItemData.InjectionLogic(serializeVer, array);
				if (mapGridItemData.isCameraCenter)
				{
					cameraGrid = mapGridItemData;
				}
				else if (mapGridItemData.HasEffect(GridEffect.CAMERA_POS))
				{
					cameraGrid = mapGridItemData;
				}
			}
		}
		dicMonsterPoints = new List<MapPointUnitData>();
		if (dictionary.ContainsKey("monsterPoints"))
		{
			List<object> list3 = dictionary.get_Item("monsterPoints") as List<object>;
			for (int k = 0; k < list3.Count; k++)
			{
				MapPointUnitData item = MapPointUnitData.DeSerialize(serializeVer, list3.get_Item(k).ToString(), '*');
				dicMonsterPoints.Add(item);
			}
		}
		dicBlocksPoints = new List<MapPointBlockData>();
		if (dictionary.ContainsKey("blockPoints"))
		{
			List<object> list4 = dictionary.get_Item("blockPoints") as List<object>;
			for (int l = 0; l < list4.Count; l++)
			{
				MapPointBlockData mapPointBlockData = MapPointBlockData.DeSerialize(serializeVer, list4.get_Item(l));
				if (MapGridElementsData.inst.IsEnable(mapPointBlockData.cardId.ToString()))
				{
					dicBlocksPoints.Add(mapPointBlockData);
				}
			}
		}
		if (dictionary.ContainsKey("unitForces"))
		{
			unitForcesDatas.Clear();
			corpsId2ForcesData.Clear();
			List<object> list5 = dictionary.get_Item("unitForces") as List<object>;
			for (int m = 0; m < list5.Count; m++)
			{
				UnitForcesData unitForcesData = new UnitForcesData();
				unitForcesData.Deserialize(list5.get_Item(m));
				unitForcesDatas.Add(unitForcesData);
				corpsId2ForcesData.set_Item(unitForcesData.corpsIndex, unitForcesData);
			}
		}
		else
		{
			CreateDefaultUnitForcesData();
		}
		if (dictionary.ContainsKey("openChangeUnit"))
		{
			openChangeUnit = dictionary.get_Item("openChangeUnit").ToString() == "1";
		}
		if (dictionary.ContainsKey("changeUnitCount"))
		{
			changeUnitCount = int.Parse(dictionary.get_Item("changeUnitCount").ToString());
		}
		if (dictionary.ContainsKey("maxUnitCount"))
		{
			maxUnitCount = int.Parse(dictionary.get_Item("maxUnitCount").ToString());
		}
	}

	private void TryGetCameraInfo(Dictionary<string, object> dic)
	{
		try
		{
			MapData mapData = MapCtrl.inst.mapData;
			bool flag = mapData.cameraId != -1;
			int num = ((!flag) ? (dic.ContainsKey("cameraTempleteIndex") ? int.Parse(dic.get_Item("cameraTempleteIndex").ToString()) : 0) : mapData.cameraId);
			LoadCameraTemplete(num);
			if (flag)
			{
				canDrag = mapData.canDrag;
			}
			else
			{
				canDrag = cameraTemplete.canDrag;
			}
		}
		catch
		{
			int num = (dic.ContainsKey("cameraTempleteIndex") ? int.Parse(dic.get_Item("cameraTempleteIndex").ToString()) : 0);
			LoadCameraTemplete(num);
			canDrag = cameraTemplete.canDrag;
		}
	}

	public static string GetOldConfigPath(string mapId)
	{
		return "Scenes/BattleMapData/MapConfig/map_config_" + mapId + ".json.txt";
	}

	public static string GetArtConfigPath(string mapId)
	{
		return "Scenes/BattleMapData/MapConfig/map_config_" + mapId + "_art.json.txt";
	}

	public static string GetLogicConfigPath(string mapId)
	{
		return "Scenes/BattleMapData/MapConfig/map_config_" + mapId + "_logic.json.txt";
	}

	public MapGridData InitFromConfig(string mapId, string artConfigId, string logicConfigId = "-1")
	{
		string artConfigPath = GetArtConfigPath(artConfigId);
		TextAsset textAsset = WMResources.Load<TextAsset>(artConfigPath, showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			return InitDefaultData();
		}
		MapGridData mapGridData = InitFromArtConfigInternal(artConfigId);
		if (logicConfigId != "-1")
		{
			mapGridData.InitWithLogicConfigInternal(logicConfigId);
		}
		return mapGridData;
	}

	private MapGridData InitFromArtConfigInternal(string mapId)
	{
		string artConfigPath = GetArtConfigPath(mapId);
		TextAsset textAsset = WMResources.Load<TextAsset>(artConfigPath, showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			Debug.Log("没有找到美术配置文件，使用默认地图数据，地图ID：" + mapId);
			return InitDefaultData();
		}
		object dicObj = WMJson.Deserialize(textAsset.text);
		return DeSerializeArt(dicObj);
	}

	private void InitWithLogicConfigInternal(string mapId)
	{
		string logicConfigPath = GetLogicConfigPath(mapId);
		TextAsset textAsset = WMResources.Load<TextAsset>(logicConfigPath, showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			Debug.Log("没有找到逻辑配置文件，地图ID：" + mapId);
			LoadCameraTemplete(0);
			CreateDefaultUnitForcesData();
		}
		else
		{
			object dicObj = WMJson.Deserialize(textAsset.text);
			InjectionLogic(dicObj);
		}
	}

	public void CreateDefaultUnitForcesData()
	{
		unitForcesDatas.Clear();
		corpsId2ForcesData.Clear();
		UnitForcesData unitForcesData = new UnitForcesData();
		unitForcesData.turnIndex = 0;
		unitForcesData.corpsIndex = 0;
		unitForcesData.unitCtrlType = UnitCtrlType.Player;
		unitForcesData.forces = UnitForces.Forces1;
		unitForcesDatas.Add(unitForcesData);
		corpsId2ForcesData.Add(unitForcesData.corpsIndex, unitForcesData);
		UnitForcesData unitForcesData2 = new UnitForcesData();
		unitForcesData2.turnIndex = 1;
		unitForcesData2.corpsIndex = 1;
		unitForcesData2.unitCtrlType = UnitCtrlType.AI;
		unitForcesData2.forces = UnitForces.Forces2;
		unitForcesDatas.Add(unitForcesData2);
		corpsId2ForcesData.Add(unitForcesData2.corpsIndex, unitForcesData2);
	}

	public MapGridData InitDefaultData()
	{
		countX = 20;
		countY = 10;
		leftBottomPos = GridVector.zero;
		rightTopPos = new GridVector(19, 9);
		lstDatas.Clear();
		for (int i = 0; i < countX; i++)
		{
			for (int j = 0; j < countY; j++)
			{
				MapGridItemData mapGridItemData = CreateDefaultGrid(i, j);
				mapGridItemData.enableForm = i <= countX / 2;
				mapGridItemData.isOriginPos = i == Mathf.FloorToInt((float)countX / 2f) - 3 && Mathf.Abs(j - Mathf.FloorToInt((float)countY / 2f)) <= 2;
				lstDatas.Add(mapGridItemData);
			}
		}
		LoadCameraTemplete(0);
		return this;
	}

	private MapGridItemData CreateDefaultGrid(int i, int j)
	{
		MapGridItemData mapGridItemData = new MapGridItemData();
		mapGridItemData.enableForm = false;
		mapGridItemData.isOriginPos = false;
		mapGridItemData.InitDefaultGridType();
		mapGridItemData.areaId = 0;
		mapGridItemData.pos = new GridVector(i, j);
		mapGridItemData.path = (((i % 2 != 0 || j % 2 != 0) && (i % 2 != 1 || j % 2 != 1)) ? "Ground/Forest/G_forest_grassland_12c" : "Ground/Forest/G_forest_dirt_04");
		return mapGridItemData;
	}

	public void BattleEdit_SetGridCount(int changeX, int changeY, Direction dir)
	{
		int num = countX + changeX;
		int num2 = countY + changeY;
		switch (dir)
		{
		case Direction.Left:
			leftBottomPos.x -= changeX;
			break;
		case Direction.Bottom:
			leftBottomPos.y -= changeY;
			break;
		}
		if (num > 200 || num2 > 100)
		{
			Debug.LogError("目前限制横向最多200,个格子，纵向最懂100个格子");
			return;
		}
		countX = Mathf.Max(1, num);
		countY = Mathf.Max(1, num2);
		List<MapGridItemData> list = new List<MapGridItemData>();
		for (int i = leftBottomPos.x; i < leftBottomPos.x + countX; i++)
		{
			for (int j = leftBottomPos.y; j < leftBottomPos.y + countY; j++)
			{
				MapGridItemData mapGridItemData = null;
				for (int k = 0; k < lstDatas.Count; k++)
				{
					GridVector pos = lstDatas.get_Item(k).pos;
					if (pos.x == i && pos.y == j)
					{
						mapGridItemData = lstDatas.get_Item(k);
						break;
					}
				}
				if (mapGridItemData == null)
				{
					mapGridItemData = CreateDefaultGrid(i, j);
				}
				list.Add(mapGridItemData);
			}
		}
		lstDatas.Clear();
		lstDatas = list;
	}

	public bool HadBlockInBattleEditScene(GridVector pos)
	{
		if (BattleEditScene.inst == null)
		{
			Debug.LogError("此接口仅地编中使用，正常战斗中不应该访问");
			return false;
		}
		List<MapPointBlockData> list = MapGridLayout.inst.gridData.dicBlocksPoints;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).pos == pos)
			{
				return true;
			}
		}
		return false;
	}

	private GridVector CalcLeftBottom()
	{
		GridVector gridVector = new GridVector(int.MaxValue, int.MaxValue);
		for (int i = 0; i < lstDatas.Count; i++)
		{
			GridVector pos = lstDatas.get_Item(i).pos;
			if (pos.x < gridVector.x || pos.y < gridVector.y)
			{
				gridVector.x = pos.x;
				gridVector.y = pos.y;
			}
		}
		return gridVector;
	}

	public Vector3 GetCurveParam(float rate, bool withAngleChange)
	{
		float x = Mathf.Lerp(cameraTemplete.minHeight, cameraTemplete.maxHeight, (!withAngleChange) ? rate : cameraTemplete.curveHeight.Evaluate(rate));
		float y = Mathf.Lerp(cameraTemplete.minRotate, cameraTemplete.maxRotate, cameraTemplete.curveRotate.Evaluate((!withAngleChange) ? cameraTemplete.startRate : rate));
		float z = Mathf.Lerp(cameraTemplete.minFov, cameraTemplete.maxFov, cameraTemplete.curveFov.Evaluate((!withAngleChange) ? cameraTemplete.startRate : rate));
		return new Vector3(x, y, z);
	}

	public void LoadCameraTemplete(int cameraTempleteIndex)
	{
		this.cameraTempleteIndex = cameraTempleteIndex;
		cameraTemplete = CameraTempleteReference.inst.GetCameraTemplete(cameraTempleteIndex);
	}
}
