using System.Collections.Generic;
using System.Text;

public class BattleEdit_ElementData
{
	public string id;

	public string nameId;

	public string descId;

	public List<string> effects = new List<string>();

	public List<string> effectsParamPreset;

	public bool canClick;

	public bool needHideWhenStart = true;

	public bool isVisibleInFOW;

	public bool showInBattle = true;

	public bool needCameraFocusWhenTrigger;

	public bool needFocusEffectRotate;

	public bool isRotateByCamera;

	public bool canBeDestroy;

	public bool isRandomRotation;

	public int hp;

	public ArmyType armyType = ArmyType.Land;

	public string headPath;

	public string originModel;

	public List<ElementBrokenData> brokenDatas = new List<ElementBrokenData>();

	public string finalBrokenModel;

	public string extraEffect;

	public GridMobilityCostData gridMobilityCostData;

	public List<string> dxAfterBroken;

	public BattleEdit_ElementData()
	{
		nameId = string.Empty;
		descId = string.Empty;
		gridMobilityCostData = new GridMobilityCostData();
		dxAfterBroken = new List<string>
		{
			GridEffect.DX00,
			GridEffect.DX01,
			GridEffect.DX02,
			GridEffect.DX03
		};
	}

	public string GetName()
	{
		return GetLabel(nameId);
	}

	public string GetDesc()
	{
		return GetLabel(descId);
	}

	private string GetLabel(string labelId)
	{
		try
		{
			int key = int.Parse(labelId);
			if (LogicCache.DicBattleEditLanguageConfig.ContainsKey(key))
			{
				return LogicCache.DicBattleEditLanguageConfig.get_Item(key).get_Item("label");
			}
			return string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static BattleEdit_ElementData DeSerialize(object dicObj)
	{
		BattleEdit_ElementData battleEdit_ElementData = new BattleEdit_ElementData();
		Dictionary<string, object> dictionary = dicObj as Dictionary<string, object>;
		battleEdit_ElementData.id = dictionary.get_Item("id").ToString();
		battleEdit_ElementData.nameId = dictionary.get_Item("name").ToString();
		battleEdit_ElementData.descId = dictionary.get_Item("desc").ToString();
		battleEdit_ElementData.effects = LogicUtils.ListSplit(dictionary.get_Item("effects").ToString(), ',');
		battleEdit_ElementData.effectsParamPreset = ((!dictionary.ContainsKey("effectsParams")) ? null : LogicUtils.ListSplit(dictionary.get_Item("effectsParams").ToString(), ','));
		battleEdit_ElementData.canBeDestroy = dictionary.get_Item("canBeDestroy").ToString() == "1";
		battleEdit_ElementData.isRandomRotation = dictionary.ContainsKey("isRandomRotation") && dictionary.get_Item("isRandomRotation").ToString() == "1";
		battleEdit_ElementData.hp = int.Parse(dictionary.get_Item("hp").ToString());
		battleEdit_ElementData.armyType = ((!dictionary.ContainsKey("armyType")) ? ArmyType.Land : ((ArmyType)int.Parse(dictionary.get_Item("armyType").ToString())));
		battleEdit_ElementData.finalBrokenModel = dictionary.get_Item("finalBrokenModel").ToString();
		battleEdit_ElementData.originModel = dictionary.get_Item("originModel").ToString();
		battleEdit_ElementData.canClick = dictionary.ContainsKey("canClick") && dictionary.get_Item("canClick").ToString() == "1";
		battleEdit_ElementData.needHideWhenStart = !dictionary.ContainsKey("needHideWhenStart") || dictionary.get_Item("needHideWhenStart").ToString() == "1";
		battleEdit_ElementData.isVisibleInFOW = dictionary.ContainsKey("isVisibleInFOW") && dictionary.get_Item("isVisibleInFOW").ToString() == "1";
		battleEdit_ElementData.showInBattle = !dictionary.ContainsKey("showInBattle") || dictionary.get_Item("showInBattle").ToString() == "1";
		battleEdit_ElementData.needCameraFocusWhenTrigger = dictionary.ContainsKey("needCameraFocusWhenTrigger") && dictionary.get_Item("needCameraFocusWhenTrigger").ToString() == "1";
		battleEdit_ElementData.needFocusEffectRotate = dictionary.ContainsKey("needFocusEffectRotate") && dictionary.get_Item("needFocusEffectRotate").ToString() == "1";
		battleEdit_ElementData.isRotateByCamera = dictionary.ContainsKey("isRotateByCamera") && dictionary.get_Item("isRotateByCamera").ToString() == "1";
		battleEdit_ElementData.headPath = ((!dictionary.ContainsKey("headName")) ? string.Empty : dictionary.get_Item("headName").ToString());
		battleEdit_ElementData.extraEffect = ((!dictionary.ContainsKey("extraEffect")) ? string.Empty : dictionary.get_Item("extraEffect").ToString());
		if (dictionary.ContainsKey("brokenDatas") && !string.IsNullOrEmpty(dictionary.get_Item("brokenDatas").ToString()))
		{
			string[] array = dictionary.get_Item("brokenDatas").ToString().Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				ElementBrokenData elementBrokenData = new ElementBrokenData();
				elementBrokenData.Deserialize(array[i]);
				battleEdit_ElementData.brokenDatas.Add(elementBrokenData);
			}
		}
		battleEdit_ElementData.gridMobilityCostData = new GridMobilityCostData();
		battleEdit_ElementData.gridMobilityCostData.costForLightLand = ((!dictionary.ContainsKey("costForLightLand")) ? 1 : int.Parse(dictionary.get_Item("costForLightLand").ToString()));
		battleEdit_ElementData.gridMobilityCostData.costForMediumLand = ((!dictionary.ContainsKey("costForMediumLand")) ? 1 : int.Parse(dictionary.get_Item("costForMediumLand").ToString()));
		battleEdit_ElementData.gridMobilityCostData.costForHeavyLand = ((!dictionary.ContainsKey("costForHeavyLand")) ? 1 : int.Parse(dictionary.get_Item("costForHeavyLand").ToString()));
		battleEdit_ElementData.gridMobilityCostData.costForLightAir = ((!dictionary.ContainsKey("costForLightAir")) ? 1 : int.Parse(dictionary.get_Item("costForLightAir").ToString()));
		battleEdit_ElementData.gridMobilityCostData.costForMediumAir = ((!dictionary.ContainsKey("costForMediumAir")) ? 1 : int.Parse(dictionary.get_Item("costForMediumAir").ToString()));
		battleEdit_ElementData.gridMobilityCostData.costForHeavyAir = ((!dictionary.ContainsKey("costForHeavyAir")) ? 1 : int.Parse(dictionary.get_Item("costForHeavyAir").ToString()));
		battleEdit_ElementData.dxAfterBroken = new List<string>();
		if (dictionary.ContainsKey("dxAfterBroken"))
		{
			string[] array2 = dictionary.get_Item("dxAfterBroken").ToString().Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				battleEdit_ElementData.dxAfterBroken.Add(array2[j]);
			}
		}
		else
		{
			battleEdit_ElementData.dxAfterBroken.Add(GridEffect.DX00);
			battleEdit_ElementData.dxAfterBroken.Add(GridEffect.DX01);
			battleEdit_ElementData.dxAfterBroken.Add(GridEffect.DX02);
			battleEdit_ElementData.dxAfterBroken.Add(GridEffect.DX03);
		}
		return battleEdit_ElementData;
	}

	public object Serialize()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("id", (object)id);
		dictionary.set_Item("name", (object)nameId);
		dictionary.set_Item("desc", (object)descId);
		dictionary.set_Item("effects", (object)LogicUtils.ListJoin(effects, ','));
		if (effectsParamPreset != null)
		{
			dictionary.set_Item("effectsParams", (object)LogicUtils.ListJoin(effectsParamPreset, ','));
		}
		dictionary.set_Item("canBeDestroy", (object)((!canBeDestroy) ? "0" : "1"));
		dictionary.set_Item("isRandomRotation", (object)((!isRandomRotation) ? "0" : "1"));
		dictionary.set_Item("hp", (object)hp.ToString());
		dictionary.set_Item("armyType", (object)(int)armyType);
		dictionary.set_Item("finalBrokenModel", (object)finalBrokenModel);
		dictionary.set_Item("originModel", (object)originModel);
		dictionary.set_Item("canClick", (object)((!canClick) ? "0" : "1"));
		dictionary.set_Item("needHideWhenStart", (object)((!needHideWhenStart) ? "0" : "1"));
		dictionary.set_Item("isVisibleInFOW", (object)((!isVisibleInFOW) ? "0" : "1"));
		dictionary.set_Item("showInBattle", (object)((!showInBattle) ? "0" : "1"));
		dictionary.set_Item("needCameraFocusWhenTrigger", (object)((!needCameraFocusWhenTrigger) ? "0" : "1"));
		dictionary.set_Item("needFocusEffectRotate", (object)((!needFocusEffectRotate) ? "0" : "1"));
		dictionary.set_Item("isRotateByCamera", (object)((!isRotateByCamera) ? "0" : "1"));
		dictionary.set_Item("headName", (object)headPath);
		dictionary.set_Item("extraEffect", (object)extraEffect);
		string text = string.Empty;
		for (int i = 0; i < brokenDatas.Count; i++)
		{
			text = text + brokenDatas.get_Item(i).Serialize() + ";";
		}
		text = text.TrimEnd(';');
		dictionary.set_Item("brokenDatas", (object)text);
		dictionary.set_Item("costForLightLand", (object)gridMobilityCostData.costForLightLand);
		dictionary.set_Item("costForMediumLand", (object)gridMobilityCostData.costForMediumLand);
		dictionary.set_Item("costForHeavyLand", (object)gridMobilityCostData.costForHeavyLand);
		dictionary.set_Item("costForLightAir", (object)gridMobilityCostData.costForLightAir);
		dictionary.set_Item("costForMediumAir", (object)gridMobilityCostData.costForMediumAir);
		dictionary.set_Item("costForHeavyAir", (object)gridMobilityCostData.costForHeavyAir);
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 0; j < dxAfterBroken.Count; j++)
		{
			stringBuilder.Append(dxAfterBroken.get_Item(j));
			if (j != dxAfterBroken.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		dictionary.set_Item("dxAfterBroken", (object)stringBuilder.ToString());
		return dictionary;
	}
}
