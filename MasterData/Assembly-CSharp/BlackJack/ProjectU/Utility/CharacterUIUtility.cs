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
	public static void SetPropItem(PropertiesId p1, int p2, GameObject p3)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		Text text = UIUtility.FindChildComponent<Text>(p3, "TitleText", p3: false);
		Text text2 = UIUtility.FindChildComponent<Text>(p3, "AddValueText", p3: false);
		Image image = UIUtility.FindChildComponent<Image>(p3, "IconImage", p3: false);
		if ((bool)text2)
		{
			text2.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p2);
		}
		if ((bool)image)
		{
			UIUtility.SetCharacterPropImg(image, p1);
		}
		if ((bool)text)
		{
			text.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		}
	}

	public static void SetPropItem2(PropertiesId p1, int p2, GameObject p3)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		Text text = UIUtility.FindChildComponent<Text>(p3, "NameText", p3: false);
		Text text2 = UIUtility.FindChildComponent<Text>(p3, "ValueText", p3: false);
		Image image = UIUtility.FindChildComponent<Image>(p3, "IconImage", p3: false);
		if ((bool)text2)
		{
			text2.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p2);
		}
		if ((bool)image)
		{
			UIUtility.SetCharacterPropImg(image, p1);
		}
		if ((bool)text)
		{
			text.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		}
	}

	public static string GetCharacterFrameBg(bool p1, bool p2, ActorSign p3)
	{
		string result = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero.png@Frame_Hero";
		if (!p1)
		{
			return result;
		}
		switch (p3)
		{
		case ActorSign.ActorSign_Fire:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_11.png@Frame_Hero_11" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_04.png@Frame_Hero_04");
			break;
		case ActorSign.ActorSign_Ice:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_10.png@Frame_Hero_10" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_06.png@Frame_Hero_06");
			break;
		case ActorSign.ActorSign_Electricity:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_08.png@Frame_Hero_08" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_03.png@Frame_Hero_03");
			break;
		case ActorSign.ActorSign_Light:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_09.png@Frame_Hero_09" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_05.png@Frame_Hero_05");
			break;
		case ActorSign.ActorSign_Shadow:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_07.png@Frame_Hero_07" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_02.png@Frame_Hero_02");
			break;
		case ActorSign.ActorSign_Dusk:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_12.png@Frame_Hero_12" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_13.png@Frame_Hero_13");
			break;
		case ActorSign.ActorSign_Demon:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_15.png@Frame_Hero_15" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_13.png@Frame_Hero_13");
			break;
		case ActorSign.ActorSign_God:
			result = (p2 ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_14.png@Frame_Hero_14" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero_13.png@Frame_Hero_13");
			break;
		}
		return result;
	}

	public static bool ShowLackItem(List<ItemInfo> p1, UIIntent p2)
	{
		foreach (ItemInfo item in p1)
		{
			if (GameStaticVar.gamePlayer._0024tud(item.ItemType, item.ItemId) < item.Count)
			{
				int count = item.Count;
				ItemGetApproachUITask.StartUITask(item.ItemType, item.ItemId, p2, count);
				return true;
			}
		}
		return false;
	}

	public static string GetEquipTypeImg(CharacterEquipType p1)
	{
		string text = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Icon/";
		return p1 switch
		{
			CharacterEquipType.CharacterEquipType_Cuirass => text + "Icon_Helmet.png@Icon_Helmet", 
			CharacterEquipType.CharacterEquipType_Helmet => text + "Icon_Armour.png@Icon_Armour", 
			CharacterEquipType.CharacterEquipType_Hangings => text + "Icon_Belt.png@Icon_Belt", 
			_ => text + "Icon_Jewelry.png@Icon_Jewelry", 
		};
	}

	public static void ShowSign(ActorSign p1, CommonUIStateController p2)
	{
		string text = "None";
		p2.SetToUIStateExtra(p1 switch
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

	public static bool IsSoulRefineOpen(bool p1 = false)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulPropRefine, p1))
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine, p1))
		{
			return false;
		}
		return true;
	}

	public static void SetSortText(Button p1, SoulFilterPanel_V2 p2)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulArrangeTip9);
		bool flag = false;
		if (p2 != null)
		{
			text = p2.SortToggleName;
			flag = p2.IsInFilter;
		}
		if (text.Equals(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulArrangeTip10)))
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulArrangeTip9);
		}
		CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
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
		Text text2 = UIUtility.FindChildComponent<Text>(p1.gameObject, "TextNormal", p3: false);
		if (text2 != null)
		{
			text2.text = text;
			return;
		}
		text2 = UIUtility.FindChildComponent<Text>(p1.gameObject, "Text", p3: false);
		if (text2 != null)
		{
			text2.text = text;
		}
	}

	public static void SetCharIdToPrevIntent(UIIntent p1, int p2)
	{
		UIIntentCustom uIIntentCustom = ((!(p1 is UIIntentReturnable uIIntentReturnable)) ? null : (uIIntentReturnable.PrevTaskIntent as UIIntentCustom));
		if (uIIntentCustom != null && uIIntentCustom.TargetTaskName == typeof(CharacterListUITask).Name)
		{
			uIIntentCustom.SetParam("CharacterCharID", p2);
		}
	}
}
