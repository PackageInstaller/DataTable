using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Utility;

public static class CharacterUIUtility
{
	public static void SetPropItem(PropertiesId _1, int _1, GameObject _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		Text text = UIUtility.FindChildComponent<Text>(_1, "TitleText", _1: false);
		Text text2 = UIUtility.FindChildComponent<Text>(_1, "AddValueText", _1: false);
		Image image = UIUtility.FindChildComponent<Image>(_1, "IconImage", _1: false);
		if ((bool)text2)
		{
			text2.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		}
		if ((bool)image)
		{
			UIUtility.SetCharacterPropImg(image, _1);
		}
		if ((bool)text)
		{
			text.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		}
	}

	public static void SetPropItem2(PropertiesId _1, int _1, GameObject _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		Text text = UIUtility.FindChildComponent<Text>(_1, "NameText", _1: false);
		Text text2 = UIUtility.FindChildComponent<Text>(_1, "ValueText", _1: false);
		Image image = UIUtility.FindChildComponent<Image>(_1, "IconImage", _1: false);
		if ((bool)text2)
		{
			text2.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		}
		if ((bool)image)
		{
			UIUtility.SetCharacterPropImg(image, _1);
		}
		if ((bool)text)
		{
			text.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		}
	}

	public static string GetCharacterFrameBg(bool _1, bool _1, ActorSign _1)
	{
		string result = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero.png@Frame_Hero";
		if (!_1)
		{
			return result;
		}
		switch (_1)
		{
		case ActorSign.ActorSign_Fire:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_11.png@Frame_Hero_11" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_04.png@Frame_Hero_04");
			break;
		case ActorSign.ActorSign_Ice:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_10.png@Frame_Hero_10" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_06.png@Frame_Hero_06");
			break;
		case ActorSign.ActorSign_Electricity:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_08.png@Frame_Hero_08" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_03.png@Frame_Hero_03");
			break;
		case ActorSign.ActorSign_Light:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_09.png@Frame_Hero_09" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_05.png@Frame_Hero_05");
			break;
		case ActorSign.ActorSign_Shadow:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_07.png@Frame_Hero_07" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_02.png@Frame_Hero_02");
			break;
		case ActorSign.ActorSign_Dusk:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_12.png@Frame_Hero_12" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_13.png@Frame_Hero_13");
			break;
		case ActorSign.ActorSign_Demon:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_15.png@Frame_Hero_15" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_13.png@Frame_Hero_13");
			break;
		case ActorSign.ActorSign_God:
			result = (_1 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_14.png@Frame_Hero_14" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_13.png@Frame_Hero_13");
			break;
		}
		return result;
	}

	public static bool ShowLackItem(List<ItemInfo> _1, UIIntent _1)
	{
		foreach (ItemInfo item in _1)
		{
			if (GameStaticVar.gamePlayer._0024rtd(item.ItemType, item.ItemId) < item.Count)
			{
				int count = item.Count;
				ItemGetApproachUITask.StartUITask(item.ItemType, item.ItemId, _1, count);
				return true;
			}
		}
		return false;
	}

	public static string GetEquipTypeImg(CharacterEquipType _1)
	{
		string text = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Icon/";
		return _1 switch
		{
			CharacterEquipType.CharacterEquipType_Cuirass => text + "Icon_Helmet.png@Icon_Helmet", 
			CharacterEquipType.CharacterEquipType_Helmet => text + "Icon_Armour.png@Icon_Armour", 
			CharacterEquipType.CharacterEquipType_Hangings => text + "Icon_Belt.png@Icon_Belt", 
			_ => text + "Icon_Jewelry.png@Icon_Jewelry", 
		};
	}

	public static void ShowSign(ActorSign _1, CommonUIStateController _1)
	{
		string text = "None";
		_1.SetToUIStateExtra(_1 switch
		{
			ActorSign.ActorSign_Fire => "Fire", 
			ActorSign.ActorSign_Ice => "Ice", 
			ActorSign.ActorSign_Electricity => "Electricty", 
			ActorSign.ActorSign_Light => "Light", 
			ActorSign.ActorSign_Shadow => "Shadow", 
			ActorSign.ActorSign_Dusk => "You", 
			ActorSign.ActorSign_None => "None", 
			ActorSign.ActorSign_God => "God", 
			ActorSign.ActorSign_Demon => "Demon", 
			_ => "None", 
		});
	}

	public static bool IsSoulRefineOpen(bool _1 = false)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulPropRefine, _1))
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine, _1))
		{
			return false;
		}
		return true;
	}

	public static void SetSortText(Button _1, SoulFilterPanel_V2 _1)
	{
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulArrangeTip9);
		bool flag = false;
		if (_1 != null)
		{
			text = _1.SortToggleName;
			flag = _1.IsInFilter;
		}
		if (text.Equals(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulArrangeTip10)))
		{
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulArrangeTip9);
		}
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			if (flag)
			{
				component.SetToUIStateExtra("Filitering");
			}
			else
			{
				component.SetToUIStateExtra((text == string.Empty) ? "Filiter" : "Normal");
			}
		}
		if (!(text != string.Empty))
		{
			return;
		}
		Text text2 = UIUtility.FindChildComponent<Text>(_1.gameObject, "TextNormal", _1: false);
		if (text2 != null)
		{
			text2.text = text;
			return;
		}
		text2 = UIUtility.FindChildComponent<Text>(_1.gameObject, "Text", _1: false);
		if (text2 != null)
		{
			text2.text = text;
		}
	}

	public static void SetCharIdToPrevIntent(UIIntent _1, int _1)
	{
		UIIntentCustom uIIntentCustom = ((!(_1 is UIIntentReturnable uIIntentReturnable)) ? null : (uIIntentReturnable.PrevTaskIntent as UIIntentCustom));
		if (uIIntentCustom != null && uIIntentCustom.TargetTaskName == typeof(CharacterListUITask).Name)
		{
			uIIntentCustom.SetParam("CharacterCharID", _1);
		}
	}
}
