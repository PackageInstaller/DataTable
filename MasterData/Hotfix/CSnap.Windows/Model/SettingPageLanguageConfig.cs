using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;

namespace Model;

public class SettingPageLanguageConfig : SettingPageBaseConfig
{
	public override List<SettingWindowSubPageData> Init()
	{
		return new List<SettingWindowSubPageData>
		{
			new SettingWindowSubPageData
			{
				subPageName = 30055uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30055uL
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						SourcePlayerPrefsName = XGameSettingDefine.KXGamePlayerTextLanguage,
						GetDropDownList = () => LocalizationManager.Instance.GetLanguageList(),
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnDropDownSwitchLanClick(data);
						}
					}
				}
			},
			new SettingWindowSubPageData
			{
				subPageName = 2233uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 2233uL
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						TitleName = 2234uL,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_RoleSkinAnim,
						GetDropDownList = () => new List<string>
						{
							LocalizationManager.Instance.GetLanguage(2236uL),
							LocalizationManager.Instance.GetLanguage(2240uL)
						},
						OnValueChange = (int data) =>
						{
							PlayerPrefsManager.SetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_RoleSkinAnim), data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						TitleName = 2235uL,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_WeaponSkinAnim,
						GetDropDownList = () => new List<string>
						{
							LocalizationManager.Instance.GetLanguage(2236uL),
							LocalizationManager.Instance.GetLanguage(2240uL)
						},
						OnValueChange = (int data) =>
						{
							PlayerPrefsManager.SetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_WeaponSkinAnim), data);
						}
					}
				}
			},
			new SettingWindowSubPageData
			{
				subPageName = 2239uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 2239uL
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_DownLoadNetType,
						GetDropDownList = () => new List<string>
						{
							LocalizationManager.Instance.GetLanguage(416uL),
							LocalizationManager.Instance.GetLanguage(417uL)
						},
						OnValueChange = (int data) =>
						{
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						TitleName = 2235uL,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SubcontractingDownloadType,
						GetDropDownList = () => new List<string>
						{
							LocalizationManager.Instance.GetLanguage(3489uL),
							LocalizationManager.Instance.GetLanguage(3490uL)
						},
						OnValueChange = (int data) =>
						{
						}
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoDownloadBaseResources,
						OnValueChange = (int data) =>
						{
						}
					}
				}
			}
		};
	}
}
