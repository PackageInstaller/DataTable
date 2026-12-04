using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Performance;
using UnityEngine;

namespace Model;

public class SettingPageDisplayConfig : SettingPageBaseConfig
{
	public override List<SettingWindowSubPageData> Init()
	{
		return new List<SettingWindowSubPageData>
		{
			new SettingWindowSubPageData
			{
				subPageName = 30036uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30036uL
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_QualitySetting,
						GetDropDownList = () =>
						{
							List<string> list = new List<string>
							{
								LocalizationManager.Instance.GetLanguage(30038uL),
								LocalizationManager.Instance.GetLanguage(30039uL),
								LocalizationManager.Instance.GetLanguage(30040uL)
							};
							if ((float)SystemInfo.systemMemorySize > 3072f)
							{
								list.Add(LocalizationManager.Instance.GetLanguage(110228uL));
								list.Add(LocalizationManager.Instance.GetLanguage(110229uL));
							}
							return list;
						},
						OnValueChange = SetQualityLevel
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_FrameSetting,
						GetDropDownList = () => new List<string>
						{
							LocalizationManager.Instance.GetLanguage(30176uL),
							LocalizationManager.Instance.GetLanguage(30177uL),
							LocalizationManager.Instance.GetLanguage(30178uL)
						},
						OnValueChange = (int value) =>
						{
							MonoSingleton<QualityManager>.Instance.SetFPSDirty(value);
						}
					}
				}
			}
		};
	}

	private void SetQualityLevel(int value)
	{
		float num = SystemInfo.systemMemorySize;
		CSnap.Performance.QualityLevel qualityLevel = CSnap.Performance.QualityLevel.Ultimate;
		if (num <= 3072f)
		{
			qualityLevel = CSnap.Performance.QualityLevel.Balance;
		}
		if (value < (int)qualityLevel || PlayerPrefsManager.IsTodayNoTips("TodayNoTips_SetQualityLevel"))
		{
			MonoSingleton<QualityManager>.Instance.SetQualityLevel((CSnap.Performance.QualityLevel)value);
			return;
		}
		int lastIndex = (int)MonoSingleton<QualityManager>.Instance.CurQualityLevel;
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(30267uL, 104uL, 4, () =>
		{
			MonoSingleton<QualityManager>.Instance.SetQualityLevel((CSnap.Performance.QualityLevel)value);
		}, () =>
		{
			string playerPrefsWithUserId = MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_QualitySetting);
			Signals.Get<SettingDropItemCancelChoose>().Dispatch(playerPrefsWithUserId, lastIndex);
		}, null, (bool isOn) =>
		{
			if (isOn)
			{
				PlayerPrefsManager.SetTodayNoTips("TodayNoTips_SetQualityLevel");
			}
		}, 0uL);
	}
}
