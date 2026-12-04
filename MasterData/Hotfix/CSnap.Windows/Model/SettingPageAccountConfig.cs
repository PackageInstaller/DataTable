using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;

namespace Model;

public class SettingPageAccountConfig : SettingPageBaseConfig
{
	public override List<SettingWindowSubPageData> Init()
	{
		return new List<SettingWindowSubPageData>
		{
			new SettingWindowSubPageData
			{
				subPageName = 30058uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				redDot = "MAIN_SETTING/PAGE_ACCOUNT/SUB_PAGE_ACCOUNT",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30058uL
					},
					new SettingItemData
					{
						Type = SettingItemType.BtnGo,
						TitleName = 30179uL,
						btnStr = 810uL,
						OnValueChange = OnClickOpenUserZone
					},
					new SettingItemData
					{
						Type = SettingItemType.BtnGo,
						TitleName = 30180uL,
						btnStr = 810uL,
						redCheckFunc = () => MonoSingleton<ChannelSDKManager>.Instance.IsCustomerServiceMsg(),
						OnValueChange = OnClickOpenCustomerService
					},
					new SettingItemData
					{
						Type = SettingItemType.BtnGo,
						TitleName = 761uL,
						btnStr = 810uL,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnClickServiceBtn(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.BtnGo,
						TitleName = 762uL,
						btnStr = 810uL,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnClickPolicyBtn(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.BtnGo,
						TitleName = 30107uL,
						btnStr = 810uL,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnClickFontPolicyBtn(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.BtnGo,
						TitleName = 312uL,
						btnStr = 810uL,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnClickCDKBtn(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.BtnGo,
						TitleName = 8492uL,
						btnStr = 0uL,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnClickBindInviteBtn(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 133uL
					},
					new SettingContentTxtItemData
					{
						Type = (MonoSingleton<ChannelSDKManager>.Instance.GetIsGuest() ? SettingItemType.BtnGo : SettingItemType.ContentTxt),
						TitleName = 990uL,
						redCheckFunc = () => MonoSingleton<ChannelSDKManager>.Instance.GetIsGuest(),
						btnStr = 786uL,
						titleImgPath = "Assets/GameRes/UI/Common/Atlas/Com/Function/Icon_Log_Mica.png",
						OnValueChange = (MonoSingleton<ChannelSDKManager>.Instance.GetIsGuest() ? new Action<int>(OnClickOpenUserZone) : null),
						contentStr = ((!MonoSingleton<ChannelSDKManager>.Instance.GetIsGuest()) ? GetEmail() : null),
						endStr = ((!MonoSingleton<ChannelSDKManager>.Instance.GetIsGuest()) ? GetEmailEndStr() : null),
						endImgPath = "Assets/GameRes/UI/Common/Atlas/Com/Dec/com_img_gou.png"
					}
				}
			},
			new SettingWindowSubPageData
			{
				subPageName = 8252uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				redDot = string.Empty,
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 8252uL
					},
					new SettingItemData
					{
						Type = SettingItemType.CommunityJump
					}
				}
			}
		};
	}

	private void OnClickOpenUserZone(int index)
	{
		if (!RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			ModelFacade4All.GetModel<ModelLogin>().StartListenOnSDKSignOut();
			MonoSingleton<ChannelSDKManager>.Instance.OpenUserZone();
		}
	}

	private void OnClickOpenCustomerService(int index)
	{
		if (!RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			MonoSingleton<ChannelSDKManager>.Instance.ClearCustomerServiceMsg();
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.CustomerServiceRed);
			MonoSingleton<ChannelSDKManager>.Instance.OpenCustomerService();
		}
	}

	private void BindGuest(int index)
	{
		ModelFacade4All.GetModel<ModelLogin>().BindGuset();
	}

	private string GetEmail()
	{
		return MonoSingleton<ChannelSDKManager>.Instance.GetUserEmail();
	}

	private string GetEmailEndStr()
	{
		return LocalizationManager.Instance.GetLanguage(30086uL);
	}
}
