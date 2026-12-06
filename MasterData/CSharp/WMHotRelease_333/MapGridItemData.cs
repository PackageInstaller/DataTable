using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapGridItemData
{
	public string elementId = "-1";

	public const string NewGridPrefabPath = "UIPrefabsInMap/Scene/Grid/";

	public GridVector pos;

	public string path;

	public bool enableForm;

	public FaceTo faceTo;

	public bool isOriginPos;

	public List<string> effects = new List<string>();

	public List<string> defaultEffects = new List<string>();

	public List<string> effectsParams = new List<string>();

	public List<string> defaultEffectsParams = new List<string>();

	public List<string> destroyEffects = new List<string>();

	public List<string> destroyEffectsParams = new List<string>();

	private List<string> _lastEffects = new List<string>();

	private List<string> _lasteffectsParams = new List<string>();

	public List<string> effectsGridMark = new List<string>();

	public int areaId;

	public int groupId;

	public int roomId;

	public float yOffset;

	public int yRotate;

	public bool isMirror;

	public int heightLevel;

	private GridMobilityCostData _gridMobilityCostData = new GridMobilityCostData();

	public bool isCameraCenter;

	public SlopeDirection slopeDir;

	public float slopeOffsetForward;

	public float slopeOffsetX;

	public float slopeAngle;

	private bool _dx81ParamInit;

	private WeaponShootWay _dx81Param_cannotAttackShotWay;

	private List<ArmyType> _dx81Param_cannotAttackArmyType;

	private List<int> _dx81Param_canAttackAreas;

	public float heightOffset
	{
		[CompilerGenerated]
		get
		{
			return (float)heightLevel * Define.HeightLevelVal - (float)heightLevel * Define.HeightLevelValOff;
		}
	}

	public string hotPath
	{
		[CompilerGenerated]
		get
		{
			return "UIPrefabsInMap/Scene/Grid/" + path;
		}
	}

	public GridMobilityCostData gridMobilityCostData
	{
		[CompilerGenerated]
		get
		{
			return _gridMobilityCostData;
		}
	}

	public bool isCameraOriginPos
	{
		[CompilerGenerated]
		get
		{
			return isCameraCenter || HasEffect(GridEffect.CAMERA_POS);
		}
	}

	public bool isAttackRange
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX00);
		}
	}

	public bool isBlockDirectShot
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX04);
		}
	}

	public bool isTeleport
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX27);
		}
	}

	public bool isEnemyEscapePoint
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX57);
		}
	}

	public string enemyEscapePointParam
	{
		[CompilerGenerated]
		get
		{
			return GetEffectParam(GridEffect.DX57);
		}
	}

	public bool isNPCEscapePoint
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX51);
		}
	}

	public bool isNPCTargetPoint
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX37);
		}
	}

	public bool isRoomDoor
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX61);
		}
	}

	public bool isDeepSnow
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX68);
		}
	}

	public bool isWalkablePoint
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX01) || HasEffect(GridEffect.DX02) || HasEffect(GridEffect.DX03);
		}
	}

	public bool isSpecialBlockShot
	{
		[CompilerGenerated]
		get
		{
			return HasEffect(GridEffect.DX81);
		}
	}

	public bool HasEffect(string effectId)
	{
		return effects.Contains(effectId);
	}

	public void AddEffect(string effectId, string strParam = "")
	{
		if (!effects.Contains(effectId))
		{
			effects.Add(effectId);
			effectsParams.Add(strParam);
		}
	}

	public void RemoveEffect(string effectId)
	{
		int num = effects.IndexOf(effectId);
		if (num != -1)
		{
			effects.RemoveAt(num);
			effectsParams.RemoveAt(num);
		}
	}

	public void ClearEffect(bool clearDestroyEffects)
	{
		effects.Clear();
		effectsParams.Clear();
		if (clearDestroyEffects)
		{
			destroyEffects.Clear();
			destroyEffectsParams.Clear();
		}
	}

	public void CopyEffect(MapGridItemData gridItemData)
	{
		effects.Clear();
		effects.AddRange(gridItemData.effects);
		effectsParams.Clear();
		effectsParams.AddRange(gridItemData.effectsParams);
		destroyEffects.Clear();
		destroyEffects.AddRange(gridItemData.destroyEffects);
		destroyEffectsParams.Clear();
		destroyEffectsParams.AddRange(gridItemData.destroyEffectsParams);
	}

	public void AddElementEffect(string elementId)
	{
		_lastEffects.Clear();
		_lastEffects.AddRange(effects);
		_lasteffectsParams.Clear();
		_lasteffectsParams.AddRange(effectsParams);
		ClearEffect(clearDestroyEffects: true);
		this.elementId = elementId;
		BattleEdit_ElementData byId = MapGridElementsData.inst.GetById(elementId);
		for (int i = 0; i < byId.effects.Count; i++)
		{
			string text = byId.effects.get_Item(i);
			effects.Add(text);
			if (byId.effectsParamPreset == null)
			{
				effectsParams.Add(LogicCache.DicGridEffects.get_Item(text).get_Item("params_default"));
			}
			else
			{
				effectsParams.AddRange(byId.effectsParamPreset);
			}
		}
		for (int j = 0; j < byId.dxAfterBroken.Count; j++)
		{
			string text2 = byId.dxAfterBroken.get_Item(j);
			destroyEffects.Add(text2);
			destroyEffectsParams.Add(LogicCache.DicGridEffects.get_Item(text2).get_Item("params_default"));
		}
	}

	public void RemoveBlock()
	{
		elementId = "-1";
		ClearEffect(clearDestroyEffects: true);
		effects.AddRange(_lastEffects);
		effectsParams.AddRange(_lasteffectsParams);
	}

	public void CheckElementEffect()
	{
		if (elementId == "-1")
		{
			return;
		}
		BattleEdit_ElementData byId = MapGridElementsData.inst.GetById(elementId);
		if (byId == null)
		{
			return;
		}
		List<string> list = byId.effects;
		for (int num = effects.Count - 1; num >= 0; num--)
		{
			if (!list.Contains(effects.get_Item(num)))
			{
				effects.RemoveAt(num);
				effectsParams.RemoveAt(num);
			}
		}
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			string text = list.get_Item(num2);
			if (!effects.Contains(text))
			{
				effects.Add(text);
				effectsParams.Add(LogicCache.DicGridEffects.get_Item(text).get_Item("params_default"));
			}
		}
	}

	public List<string> GetSkills()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < effects.Count; i++)
		{
			if (GridEffect.IsSkill(effects.get_Item(i)))
			{
				list.Add(effects.get_Item(i));
			}
		}
		return list;
	}

	public string GetEffectParam(string effectId)
	{
		int num = effects.IndexOf(effectId);
		if (num == -1)
		{
			return string.Empty;
		}
		return effectsParams.get_Item(num);
	}

	public bool IsKeptOut(UnitForces unitForces)
	{
		if (HasEffect(GridEffect.DX55))
		{
			string effectParam = GetEffectParam(GridEffect.DX55);
			if (effectParam == "1" && UnitForcesManager.Inst.IsPlayerFriend(unitForces))
			{
				return true;
			}
			if (effectParam == "2" && !UnitForcesManager.Inst.IsPlayerFriend(unitForces))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public int GetWZDId()
	{
		if (!HasEffect(GridEffect.DX54))
		{
			return -1;
		}
		string effectParam = GetEffectParam(GridEffect.DX54);
		try
		{
			return int.Parse(effectParam.Split(';')[0]);
		}
		catch
		{
			Debug.LogError("物资点参数配置错误:" + effectParam + "  格子:" + pos);
			return -1;
		}
	}

	public object SerializeArt()
	{
		if (MapGridData.SERIALIZE_VER == 1000)
		{
			string str = string.Empty;
			Connect(ref str, pos.ToInt());
			Connect(ref str, path);
			Connect(ref str, heightLevel);
			Connect(ref str, yOffset.ToString("0.00"));
			Connect(ref str, yRotate);
			Connect(ref str, isMirror ? 1 : 0);
			Connect(ref str, (int)slopeDir);
			Connect(ref str, slopeOffsetForward.ToString("0.00"));
			Connect(ref str, slopeAngle.ToString("0.0"));
			Connect(ref str, slopeOffsetX.ToString("0.00"));
			return TrimEndConnect(str);
		}
		throw new Exception("ERROR SERIALIZE VERSION");
	}

	public object SerializeLogic()
	{
		if (MapGridData.SERIALIZE_VER == 1000)
		{
			string str = string.Empty;
			Connect(ref str, pos.ToInt());
			Connect(ref str, elementId);
			Connect(ref str, LogicUtils.ListJoin(effects, ','));
			Connect(ref str, LogicUtils.ListJoin(effectsParams, '`'));
			Connect(ref str, LogicUtils.ListJoin(destroyEffects, ','));
			Connect(ref str, LogicUtils.ListJoin(destroyEffectsParams, '`'));
			Connect(ref str, enableForm ? 1 : 0);
			Connect(ref str, (int)faceTo);
			Connect(ref str, isOriginPos ? 1 : 0);
			Connect(ref str, areaId);
			Connect(ref str, groupId);
			Connect(ref str, roomId);
			Connect(ref str, isCameraCenter ? 1 : 0);
			return TrimEndConnect(str);
		}
		throw new Exception("ERROR SERIALIZE VERSION");
	}

	private void Connect(ref string str, object connectStr)
	{
		str = string.Concat(str, connectStr, '*'.ToString());
	}

	private string TrimEndConnect(string str)
	{
		return str.TrimEnd('*');
	}

	public static MapGridItemData DeSerializeArt(int serializeVer, object obj)
	{
		MapGridItemData mapGridItemData = new MapGridItemData();
		if (serializeVer == 1000)
		{
			string[] array = obj.ToString().Split('*');
			int num = 0;
			mapGridItemData.pos = GridVector.FromInt(int.Parse(array[num++]));
			mapGridItemData.path = array[num++];
			string text = "UIPrefabsInMap/Scene/Grid/" + mapGridItemData.path + ".prefab";
			bool flag = WMResources.Load(text, AppOptions.inst.ShowLog) != null;
			if (BaseBattleScene.inst != null && (!flag || text.Contains("grid_transparence")))
			{
				mapGridItemData.path = "Ground/Common/grid_transparence_withoutMesh";
			}
			else if (!flag)
			{
				mapGridItemData.path = "Ground/Common/grid_transparence";
			}
			mapGridItemData.heightLevel = int.Parse(array[num++]);
			mapGridItemData.yOffset = float.Parse(array[num++]);
			mapGridItemData.yRotate = int.Parse(array[num++]);
			mapGridItemData.isMirror = array[num++] == "1";
			mapGridItemData.slopeDir = ((array.Length > num) ? ((SlopeDirection)int.Parse(array[num++])) : SlopeDirection.None);
			mapGridItemData.slopeOffsetForward = ((array.Length <= num) ? 0.05f : float.Parse(array[num++]));
			mapGridItemData.slopeAngle = ((array.Length <= num) ? 35f : float.Parse(array[num++]));
			mapGridItemData.slopeOffsetX = ((array.Length <= num) ? 0f : float.Parse(array[num++]));
			return mapGridItemData;
		}
		throw new Exception("ERROR SERIALIZE VERSION:" + serializeVer);
	}

	public void InjectionLogic(int serializeVer, string[] arr)
	{
		if (serializeVer == 1000)
		{
			int num = 1;
			elementId = arr[num++];
			effects = LogicUtils.ListSplit(arr[num++], ',');
			defaultEffects.AddRange(effects);
			effectsParams = LogicUtils.ListSplit(arr[num++], '`');
			defaultEffectsParams.AddRange(effectsParams);
			destroyEffects = LogicUtils.ListSplit(arr[num++], ',');
			destroyEffectsParams = LogicUtils.ListSplit(arr[num++], '`');
			effectsGridMark = new List<string>();
			for (int i = 0; i < effects.Count; i++)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGridEffects.get_Item(effects.get_Item(i));
				if (readOnlyDictionary.ContainsKey("grid"))
				{
					if (effects.get_Item(i) == GridEffect.DX54)
					{
						int wZDId = GetWZDId();
						if (BaseBattleScene.inst != null && wZDId != -1 && !MapCtrl.inst.mapData.WZDCanReGet(wZDId) && !MapData.wzdServerRecord.Contains(wZDId))
						{
						}
					}
				}
				else
				{
					effectsGridMark.Add(string.Empty);
				}
			}
			enableForm = arr[num++] == "1";
			faceTo = (FaceTo)int.Parse(arr[num++]);
			isOriginPos = arr[num++] == "1";
			areaId = int.Parse(arr[num++]);
			groupId = int.Parse(arr[num++]);
			roomId = int.Parse(arr[num++]);
			isCameraCenter = arr.Length > num && arr[num++] == "1";
			CheckElementEffect();
			return;
		}
		throw new Exception("ERROR SERIALIZE VERSION:" + serializeVer);
	}

	public void InitDefaultGridType()
	{
		effects = new List<string>();
		effectsParams = new List<string>();
	}

	private bool IsCannotStayForArmyType(ArmyType armyType, bool canWalkOnTheSea)
	{
		if (armyType == ArmyType.Air && HasEffect(GridEffect.DX30))
		{
			return true;
		}
		return (armyType != ArmyType.Land || !HasEffect(GridEffect.DX01)) && ((armyType != ArmyType.Sea && !canWalkOnTheSea) || !HasEffect(GridEffect.DX02)) && (armyType != ArmyType.Air || !HasEffect(GridEffect.DX03));
	}

	private bool IsCannotStayForArmyType(List<ArmyType> armyTypes, bool canWalkOnTheSea)
	{
		for (int i = 0; i < armyTypes.Count; i++)
		{
			if (!IsCannotStayForArmyType(armyTypes.get_Item(i), canWalkOnTheSea))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsCannotStay(List<ArmyType> armyTypes, UnitForces unitForces, bool canWalkOnTheSea)
	{
		if (IsKeptOut(unitForces))
		{
			return false;
		}
		return IsCannotStayForArmyType(armyTypes, canWalkOnTheSea);
	}

	public bool IsCannotStay(BaseUnitModel model)
	{
		return IsCannotStay(model.ArmyTypes, model.unitForce, model.canWalkOnTheSea);
	}

	public void UpdateGridMobilityCost(GridMobilityCostData data)
	{
		_gridMobilityCostData = data;
	}

	public bool IsBlockBySpecialDX81(ArmyType attackerArmyType, WeaponShootWay shootWay, int attackerGridAreaId)
	{
		InitDX81Param();
		if (_dx81Param_canAttackAreas.Contains(attackerGridAreaId))
		{
			return false;
		}
		if (_dx81Param_cannotAttackShotWay == WeaponShootWay.Undefined || _dx81Param_cannotAttackShotWay == shootWay)
		{
			return true;
		}
		if (_dx81Param_cannotAttackArmyType.Contains(ArmyType.Undefined) || _dx81Param_cannotAttackArmyType.Contains(attackerArmyType))
		{
			return true;
		}
		return false;
	}

	private void InitDX81Param()
	{
		if (_dx81ParamInit)
		{
			return;
		}
		_dx81ParamInit = true;
		string[] array = GetEffectParam(GridEffect.DX81).Split(';');
		_dx81Param_cannotAttackShotWay = (WeaponShootWay)int.Parse(array[0]);
		_dx81Param_cannotAttackArmyType = new List<ArmyType>();
		string[] array2 = array[1].Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			_dx81Param_cannotAttackArmyType.Add((ArmyType)int.Parse(array2[i]));
		}
		string text = array[2];
		_dx81Param_canAttackAreas = new List<int>();
		if (text != "-1")
		{
			string[] array3 = text.Split('#');
			for (int j = 0; j < array3.Length; j++)
			{
				_dx81Param_canAttackAreas.Add(int.Parse(array3[j]));
			}
		}
	}
}
