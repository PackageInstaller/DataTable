using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditUtils
{
	private static Dictionary<MapGridItemCtrl, GameObject> dicSign = new Dictionary<MapGridItemCtrl, GameObject>();

	private static Dictionary<GameObject, Color> _dicDecoration2Color = new Dictionary<GameObject, Color>();

	public static void SetGridEnableColor(GridVector grid)
	{
		SetGridEnableColor(MapGridLayout.inst.GetByPos(grid));
	}

	public static void SetGridDisableColor(GridVector grid)
	{
		SetGridColor(MapGridLayout.inst.GetByPos(grid), enable: false);
	}

	public static void SetGridEnableColor(MapGridItemCtrl item)
	{
		SetGridColor(item, enable: true);
	}

	private static void SetGridColor(MapGridItemCtrl item, bool enable)
	{
		if (item == null)
		{
			return;
		}
		MeshRenderer componentInChildren = item.gameObject.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren == null)
		{
			return;
		}
		if (componentInChildren.material.color.a <= 0.5f)
		{
			componentInChildren.material.color = ((!enable) ? new Color(1f, 0f, 0f, 0.2f) : new Color(0f, 1f, 0f, 0.2f));
		}
		else
		{
			componentInChildren.material.color = ((!enable) ? Color.red : Color.green);
		}
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Logic)
		{
			List<GameObject> extraDecorations = item.extraDecorations;
			for (int i = 0; i < extraDecorations.Count; i++)
			{
				Renderer componentInChildren2 = extraDecorations.get_Item(i).GetComponentInChildren<MeshRenderer>();
				if (componentInChildren2 != null)
				{
					if (componentInChildren2.material.color.a <= 0.5f)
					{
						componentInChildren2.material.color = ((!enable) ? new Color(1f, 0f, 0f, 0.2f) : new Color(0f, 1f, 0f, 0.2f));
					}
					else
					{
						componentInChildren2.material.color = ((!enable) ? Color.red : Color.green);
					}
				}
			}
		}
		if (!dicSign.ContainsKey(item))
		{
			GameObject gameObject = ((!enable) ? UnityEngine.Object.Instantiate(WMResources.Load("UIPrefabsInMap/SelectGrid/SelectGrid_NoActionSign_red.prefab") as GameObject) : UnityEngine.Object.Instantiate(WMResources.Load("UIPrefabsInMap/SelectGrid/SelectGrid_repair.prefab") as GameObject));
			gameObject.name = "sign";
			gameObject.transform.SetParent(componentInChildren.transform.parent);
			gameObject.transform.position = MapGridLayout.inst.ToWorldPosWithHeight(item.gridPos, offsetForZFight: true);
			BaseSelectGrid.GridProcessWithSlope(item.data, gameObject.transform, needAnim: false);
			dicSign.Add(item, gameObject);
		}
	}

	public static void RefreshSignBySlopeChange(List<MapGridItemCtrl> items)
	{
		for (int i = 0; i < items.Count; i++)
		{
			RefreshSignBySlopeChange(items.get_Item(i));
		}
	}

	public static void RefreshSignBySlopeChange(MapGridItemCtrl item)
	{
		if (dicSign.ContainsKey(item))
		{
			GameObject gameObject = dicSign.get_Item(item);
			gameObject.transform.position = MapGridLayout.inst.ToWorldPosWithHeight(item.gridPos, offsetForZFight: true);
			BaseSelectGrid.GridProcessWithSlope(item.data, gameObject.transform, needAnim: false);
		}
	}

	public static void ClearGridColor(MapGridItemCtrl item)
	{
		if (item == null)
		{
			return;
		}
		MeshRenderer componentInChildren = item.gameObject.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren == null)
		{
			return;
		}
		Color rendererOriColor = item.GetRendererOriColor(componentInChildren);
		componentInChildren.material.color = rendererOriColor;
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Logic)
		{
			List<GameObject> extraDecorations = item.extraDecorations;
			for (int i = 0; i < extraDecorations.Count; i++)
			{
				Renderer componentInChildren2 = extraDecorations.get_Item(i).GetComponentInChildren<MeshRenderer>();
				if (componentInChildren2 != null)
				{
					componentInChildren2.material.color = rendererOriColor;
				}
			}
		}
		if (dicSign.ContainsKey(item))
		{
			UnityEngine.Object.Destroy(dicSign.get_Item(item));
			dicSign.Remove(item);
		}
	}

	public static void ClearAllGridsColor()
	{
		List<MapGridItemData> lstDatas = MapGridLayout.inst.gridData.lstDatas;
		for (int i = 0; i < lstDatas.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(lstDatas.get_Item(i).pos);
			ClearGridColor(byPos);
		}
	}

	public static void SetDecorationColor(GameObject decoration)
	{
		if (decoration == null)
		{
			return;
		}
		Renderer componentInChildren = decoration.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren == null)
		{
			componentInChildren = decoration.GetComponentInChildren<SkinnedMeshRenderer>();
			if (componentInChildren == null)
			{
				return;
			}
		}
		if (componentInChildren.material.HasProperty("_Color"))
		{
			Color color = componentInChildren.material.color;
			componentInChildren.material.color = Color.cyan;
			_dicDecoration2Color.set_Item(decoration, color);
		}
	}

	public static void ClearDecorationColor(GameObject decoration)
	{
		if (decoration == null)
		{
			return;
		}
		Renderer componentInChildren = decoration.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren == null)
		{
			componentInChildren = decoration.GetComponentInChildren<SkinnedMeshRenderer>();
			if (componentInChildren == null)
			{
				return;
			}
		}
		if (componentInChildren.material.HasProperty("_Color"))
		{
			componentInChildren.material.color = _dicDecoration2Color.get_Item(decoration);
			_dicDecoration2Color.Remove(decoration);
		}
	}

	public static void ClearAllDecorationsColor()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<GameObject, Color> item in _dicDecoration2Color)
		{
			list.Add(item.Key);
		}
		while (list.Count > 0)
		{
			ClearDecorationColor(list.get_Item(0));
			list.RemoveAt(0);
		}
	}

	public static void ClearAllColor()
	{
		ClearAllGridsColor();
		ClearAllDecorationsColor();
	}

	public static Vector3 ToWorldPosWithHeight(GridVector gridPos, bool offsetForZFight = false)
	{
		float heightByPos = MapGridLayout.inst.GetHeightByPos(gridPos);
		Vector3 result = MapGridLayout.inst.ToWorldPos(gridPos);
		result.y = heightByPos;
		if (offsetForZFight)
		{
			result.y += 0.01f;
		}
		return result;
	}

	public static void RefreshToggle(Type type, object data, Toggle toggle, string fieldName, bool value, CallBackVoid onChanged = null)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo field = type.GetField(fieldName, bindingAttr);
		if (field == null)
		{
			Debug.LogError("没有找到成员变量：" + fieldName);
			return;
		}
		toggle.onValueChanged.RemoveAllListeners();
		toggle.isOn = value;
		ProcessListener(data, toggle, field, onChanged);
	}

	public static void RefreshQtumToggle(Type type, object data, QtumToggle toggle, string fieldName, bool value, CallBackVoid onChanged = null)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo field = type.GetField(fieldName, bindingAttr);
		if (field == null)
		{
			Debug.LogError("没有找到成员变量：" + fieldName);
			return;
		}
		toggle.onValueChanged.RemoveAllListeners();
		toggle.SetValue((!value) ? QtumBool.No : QtumBool.Yes);
		ProcessListener(data, toggle, field, onChanged);
	}

	public static void RefreshInput(Type type, object data, InputField input, string fieldName, string value, bool isInt, CallBackVoid onChanged = null)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo field = type.GetField(fieldName, bindingAttr);
		if (field == null)
		{
			Debug.LogError("没有找到成员变量：" + fieldName);
			return;
		}
		input.onEndEdit.RemoveAllListeners();
		input.text = value;
		if (isInt)
		{
			ProcessListener(data, input, field, onChanged);
		}
		else
		{
			ProcessListenerForString(data, input, field, onChanged);
		}
	}

	public static void RefreshDropdown(Type type, object data, Dropdown dropdown, string fieldName, List<string> names, List<int> values, int curIndex, CallBackVoid onChanged = null)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo field = type.GetField(fieldName, bindingAttr);
		if (field == null)
		{
			Debug.LogError("没有找到成员变量：" + fieldName);
			return;
		}
		dropdown.onValueChanged.RemoveAllListeners();
		dropdown.ClearOptions();
		List<Dropdown.OptionData> list = new List<Dropdown.OptionData>();
		for (int i = 0; i < names.Count; i++)
		{
			Dropdown.OptionData item = new Dropdown.OptionData(names.get_Item(i));
			list.Add(item);
		}
		dropdown.AddOptions(list);
		dropdown.GetComponent<AutoSetupDropItems>()?.RefreshGrid();
		curIndex = ((curIndex != 0) ? curIndex : (-1));
		dropdown.value = curIndex;
		dropdown.onValueChanged.AddListener((int selectIndex) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			field.SetValue(data, values.get_Item(selectIndex));
			onChanged?.Invoke();
		});
	}

	public static List<string> GetForcesStrLst(bool exceptDecoration)
	{
		Array values = Enum.GetValues(typeof(UnitForces));
		List<string> list = new List<string>();
		for (int i = 0; i < values.Length; i++)
		{
			int num = (int)values.GetValue(i);
			if (num != 0)
			{
				UnitForces unitForces = (UnitForces)num;
				string item = unitForces.ToString();
				list.Add(item);
			}
		}
		return list;
	}

	public static List<int> GetForcesIntLst(bool exceptDecoration)
	{
		Array values = Enum.GetValues(typeof(UnitForces));
		List<int> list = new List<int>();
		for (int i = 0; i < values.Length; i++)
		{
			int num = (int)values.GetValue(i);
			if (num != 0)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public static float GetBaseHeight(MapGridItemCtrl item)
	{
		List<BattleEditMapPointExtraGD> extraGDByPos = BattleEditMapGridLayoutExt.inst.GetExtraGDByPos(item.gridPos);
		float num = float.MinValue;
		for (int i = 0; i < extraGDByPos.Count; i++)
		{
			if (!(extraGDByPos.get_Item(i).gameObject == null))
			{
				float y = extraGDByPos.get_Item(i).gameObject.transform.localPosition.y;
				BoxCollider componentInChildren = extraGDByPos.get_Item(i).gameObject.GetComponentInChildren<BoxCollider>();
				float num2 = 0f;
				num2 = ((!(componentInChildren.transform.localRotation != Quaternion.identity)) ? (componentInChildren.size.y * componentInChildren.transform.localScale.y) : (componentInChildren.size.z * componentInChildren.transform.localScale.z));
				if (num < y + num2)
				{
					num = y + num2;
				}
			}
		}
		return Mathf.Max(num, item.height);
	}

	public static AIType GetDefaultAI(int cardId)
	{
		string text = string.Empty;
		bool flag = false;
		ArmySoldier armySoldier = ArmySoldier.Undefined;
		if (Define.CardIdIsSelf(cardId))
		{
			armySoldier = (ArmySoldier)int.Parse(LogicCache.DicCardConfig.get_Item(cardId).get_Item("army_soldier"));
			flag = false;
			text = LogicCache.DicCardConfig.get_Item(cardId).get_Item("ai");
		}
		else if (Define.CardIdIsMonster(cardId))
		{
			armySoldier = (ArmySoldier)int.Parse(LogicCache.DicMonsterConfig.get_Item(cardId).get_Item("army_soldier"));
			flag = true;
			text = LogicCache.DicMonsterConfig.get_Item(cardId).get_Item("ai");
		}
		if (!string.IsNullOrEmpty(text))
		{
			return (AIType)int.Parse(text);
		}
		switch (armySoldier)
		{
		case ArmySoldier.AttackableDecoration:
			return AIType.AttackableDecorationBaseAI;
		case ArmySoldier.LandSelfGun:
			return (!flag) ? AIType.SelfPropelledArtilleryAI : AIType.EnemyAI_SPG;
		case ArmySoldier.AirBomber:
			return (!flag) ? AIType.AirBomberAI : AIType.EnemyAI_AirBomber;
		case ArmySoldier.RepairVehicle:
		case ArmySoldier.AirTransport:
			return (!flag) ? AIType.RepairVehicleAI : AIType.EnemyAI_Repair;
		default:
			if (cardId == 10058)
			{
				return AIType.EnemyAI_10058;
			}
			return flag ? AIType.EnemyAI_Normal : AIType.BaseAI;
		}
	}

	public static void ShowUnitBaseInfo(MapPointUnitData unitData)
	{
		if (unitData.isMonster)
		{
			MonsterStaticModel monsterStaticModel = new MonsterStaticModel(unitData.cardId, unitData.elite, unitData.lv);
			AlertManager.Show(string.Concat("移动力:", monsterStaticModel.EliteStaticInfo.MoveValue, "     耐久值:", monsterStaticModel.Hp, "     质量盾:", monsterStaticModel.Armor, "     护甲值:", monsterStaticModel.Defense, "\n火力值:", monsterStaticModel.WeaponForce, "      连击数:", monsterStaticModel.EliteStaticInfo.MainWeapon.WeaponCombo, "      机动值:", monsterStaticModel.MotorValue, "     暴击率:", monsterStaticModel.EliteStaticInfo.Crit, "\n穿甲修正值:", monsterStaticModel.Destroy, "     因果修正值:", monsterStaticModel.CausalAmend));
		}
		else
		{
			CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(unitData.cardId, unitData.elite, unitData.lv);
			AlertManager.Show("移动力:" + cardBaseModel.EliteStaticInfo.MoveValue + "     耐久值:" + cardBaseModel.Hp + "     质量盾:" + cardBaseModel.Armor + "     护甲值:" + cardBaseModel.Defense + "\n火力值:" + cardBaseModel.WeaponForce + "      连击数:" + cardBaseModel.EliteStaticInfo.MainWeapon.WeaponCombo + "      机动值:" + cardBaseModel.MotorValue + "     暴击率:" + cardBaseModel.EliteStaticInfo.Crit + "\n穿甲修正值:" + cardBaseModel.Destroy + "     因果修正值:" + cardBaseModel.CausalAmend);
		}
	}

	public static int GetAttribute(MapPointUnitData unitData, AttributeType attribute)
	{
		if (unitData.isMonster)
		{
			MonsterStaticModel monsterStaticModel = new MonsterStaticModel(unitData.cardId, unitData.elite, unitData.lv);
			return attribute switch
			{
				AttributeType.Hp => (int)monsterStaticModel.Hp, 
				AttributeType.Armor => (int)monsterStaticModel.Armor, 
				AttributeType.WeaponForce => (int)monsterStaticModel.WeaponForce, 
				AttributeType.Destroy => (int)monsterStaticModel.Destroy, 
				AttributeType.Defense => (int)monsterStaticModel.Defense, 
				AttributeType.FireCtrl => (int)monsterStaticModel.FireCtrl, 
				AttributeType.MotorValue => (int)monsterStaticModel.MotorValue, 
				AttributeType.Causal => (int)monsterStaticModel.CausalAmend, 
				_ => 0, 
			};
		}
		CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(unitData.cardId, unitData.elite, unitData.lv);
		return attribute switch
		{
			AttributeType.Hp => cardBaseModel.Hp, 
			AttributeType.Armor => cardBaseModel.Armor, 
			AttributeType.WeaponForce => cardBaseModel.WeaponForce, 
			AttributeType.Destroy => cardBaseModel.Destroy, 
			AttributeType.Defense => cardBaseModel.Defense, 
			AttributeType.FireCtrl => cardBaseModel.FireCtrl, 
			AttributeType.MotorValue => cardBaseModel.MotorValue, 
			AttributeType.Causal => cardBaseModel.CausalAmend, 
			_ => 0, 
		};
	}

	public static void SetCardSkill(MapPointUnitData data, string cardId)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = null;
		bool flag = false;
		if (LogicCache.DicCardSkillConfig.ContainsKey(cardId))
		{
			readOnlyDictionary = LogicCache.DicCardSkillConfig.get_Item(cardId);
			flag = true;
		}
		else if (LogicCache.DicMonsterSkillConfig.ContainsKey(cardId))
		{
			readOnlyDictionary = LogicCache.DicMonsterSkillConfig.get_Item(cardId);
			flag = true;
		}
		else
		{
			flag = false;
		}
		if (!flag)
		{
			return;
		}
		string text = readOnlyDictionary.get_Item("active_skill");
		if (text == string.Empty || text == "0")
		{
			data.skillId = -1;
		}
		else
		{
			string[] array = text.Split(';');
			if (array.Length > 0)
			{
				data.skillId = int.Parse(array[0]);
			}
			if (array.Length > 1)
			{
				data.skillId2 = int.Parse(array[1]);
			}
		}
		string text2 = readOnlyDictionary.get_Item("append_skill");
		if (text2 == string.Empty || text2 == "0")
		{
			data.appendSkillId = -1;
		}
		else
		{
			data.appendSkillId = int.Parse(text2.Split(';')[0]);
		}
		string text3 = readOnlyDictionary.get_Item("passive_skill");
		if (text3 == string.Empty || text3 == "0")
		{
			data.passiveId = -1;
		}
		else
		{
			data.passiveId = int.Parse(text3);
		}
		data.specialitySkillId = readOnlyDictionary.get_Item("speciality_skill").Replace(";", "_");
	}

	public static void DeleteDragElement(IBattleEditDragElement element)
	{
		if (element is BattleEditMapPointUnit)
		{
			BattleEditScene.inst.monsterSetting.DeleteSelectUnit(element as BattleEditMapPointUnit);
		}
		else if (element is BattleEditMapPointBlock)
		{
			BattleEditScene.inst.blockSetting.DeleteSelectBlock(element as BattleEditMapPointBlock);
		}
		else
		{
			Debug.LogError("未知的可拖拽元件类型");
		}
	}

	public static void SelectDragElement(IBattleEditDragElement element)
	{
		if (element is BattleEditMapPointUnit)
		{
			BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.MonsterSetting);
			BattleEditScene.inst.monsterSetting.SelectMonster(element as BattleEditMapPointUnit);
		}
		else if (element is BattleEditMapPointBlock)
		{
			BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.BlockSetting);
			BattleEditScene.inst.blockSetting.SelectBlock(element as BattleEditMapPointBlock);
		}
		else
		{
			Debug.LogError("未知的可拖拽元件类型");
		}
	}

	public static Dictionary<string, BattleEditGridArtData> GetEnemyCardArtDatas()
	{
		Dictionary<string, BattleEditGridArtData> dictionary = new Dictionary<string, BattleEditGridArtData>();
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in LogicCache.DicMonsterCardSkinConfig)
		{
			string text = item.Key + string.Empty;
			IReadOnlyDictionary<string, string> value = item.Value;
			try
			{
				string text2 = value.get_Item("cardId");
				string text3 = LogicUtils.BattleModleSex(text2.ToString(), value.get_Item("battle_model"));
				string resPath = Define.ModelPathRoot + text3;
				string title = text2;
				dictionary.set_Item(text2, new BattleEditGridArtData(BattleEditGridArtType.Card, text2, title, resPath));
			}
			catch
			{
				Debug.LogError("3Skin配置错误,没有找到对应的id:" + text);
			}
		}
		return dictionary;
	}

	public static Dictionary<string, BattleEditGridArtData> GetFriendCardArtDatas()
	{
		Dictionary<string, BattleEditGridArtData> dictionary = new Dictionary<string, BattleEditGridArtData>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicCardConfig)
		{
			string text = item.Key + string.Empty;
			IReadOnlyDictionary<string, string> value = item.Value;
			try
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkinConfig.get_Item(text.ToString() + "_1");
				string text2 = value.get_Item("id");
				string text3 = LogicUtils.BattleModleSex(text2.ToString(), readOnlyDictionary.get_Item("battle_model"));
				string resPath = Define.ModelPathRoot + text3;
				string title = text;
				dictionary.set_Item(text, new BattleEditGridArtData(BattleEditGridArtType.Card, text, title, resPath));
			}
			catch
			{
				Debug.LogError("4Skin配置错误,没有找到对应的id:" + text);
			}
		}
		return dictionary;
	}

	public static List<int> GetCardAllSkin(int cardId)
	{
		if (Define.CardIdIsSelf(cardId))
		{
			List<int> list = new List<int>();
			string text = cardId.ToString();
			{
				foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in LogicCache.DicCardSkinConfig)
				{
					IReadOnlyDictionary<string, string> value = item.Value;
					if (value.get_Item("cardId") == text)
					{
						list.Add(int.Parse(value.get_Item("skinId")));
					}
				}
				return list;
			}
		}
		List<int> list2 = new List<int>();
		list2.Add(1);
		return list2;
	}

	private static void ProcessListener(object data, Toggle toggle, FieldInfo field, CallBackVoid onChanged = null)
	{
		toggle.onValueChanged.AddListener((bool bValue) =>
		{
			toggle.onValueChanged.RemoveAllListeners();
			BattleEditScene.inst.MarkBeforeEdit();
			field.SetValue(data, bValue);
			ProcessListener(data, toggle, field, onChanged);
			onChanged?.Invoke();
		});
	}

	private static void ProcessListener(object data, QtumToggle toggle, FieldInfo field, CallBackVoid onChanged = null)
	{
		toggle.onValueChanged.AddListener((bool bValue) =>
		{
			toggle.onValueChanged.RemoveAllListeners();
			BattleEditScene.inst.MarkBeforeEdit();
			toggle.SetValue((!bValue) ? QtumBool.No : QtumBool.Yes);
			field.SetValue(data, bValue);
			ProcessListener(data, toggle, field, onChanged);
			onChanged?.Invoke();
		});
	}

	private static void ProcessListener(object data, InputField input, FieldInfo field, CallBackVoid onChanged = null)
	{
		input.onEndEdit.AddListener((string strValue) =>
		{
			int result = 0;
			if (int.TryParse(strValue, out result))
			{
				BattleEditScene.inst.MarkBeforeEdit();
				field.SetValue(data, result);
				onChanged?.Invoke();
			}
		});
	}

	private static void ProcessListenerForString(object data, InputField input, FieldInfo field, CallBackVoid onChanged = null)
	{
		input.onEndEdit.AddListener((string strValue) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			field.SetValue(data, strValue);
			onChanged?.Invoke();
		});
	}
}
