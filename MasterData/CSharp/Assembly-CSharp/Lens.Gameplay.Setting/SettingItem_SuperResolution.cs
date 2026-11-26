using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Utility;

namespace Lens.Gameplay.Setting;

public class SettingItem_SuperResolution : SettingItemOptionInt
{
	public override void ApplyPC()
	{
		switch ((ESuperResolution)value)
		{
		case ESuperResolution.Off:
			DeviceGradingManager.SetQualityValue("SuperSampling", "None");
			break;
		case ESuperResolution.Dlss:
			if (SettingUtility.IsSupportDLSS())
			{
				DeviceGradingManager.SetQualityValue("SuperSampling", "DLSS");
				break;
			}
			SetValue(3);
			DeviceGradingManager.SetQualityValue("SuperSampling", "Fsr3");
			break;
		case ESuperResolution.Fsr:
			DeviceGradingManager.SetQualityValue("SuperSampling", "Fsr3");
			break;
		case ESuperResolution.XeSS:
			DeviceGradingManager.SetQualityValue("SuperSampling", "XeSS");
			break;
		}
		ESuperResolution eSuperResolution = (ESuperResolution)value;
		SettingItem_DlssLevel settingData = GameSettingManager.GetSettingData<SettingItem_DlssLevel>(SettingType.DlssLevel);
		if (settingData != null && settingData.value == 4 && eSuperResolution != ESuperResolution.Dlss && eSuperResolution != ESuperResolution.Off)
		{
			settingData.SetValue(3);
			settingData.SaveToLocal();
			settingData.RefreshUI();
		}
		if (eSuperResolution == ESuperResolution.Off)
		{
			int num = GameSettingManager.GetSettingData<SettingItem_RenderAccuracy>(SettingType.RenderAccuracy).GetDisplayValue();
			if (num == 0)
			{
				num = 100;
			}
			DeviceGradingManager.SetQualityValue("RenderScale", ((float)num / 100f).ToString());
		}
		else
		{
			GameSettingManager.ApplySetting(SettingType.DlssLevel);
		}
	}

	public override void SetValueByPage(int v)
	{
		bool flag = false;
		if (v switch
		{
			2 => SettingUtility.IsSupportDLSS(), 
			4 => SettingUtility.IsSupportXeSS(), 
			_ => true, 
		})
		{
			base.SetValueByPage(v);
			SettingItem_DlssLevel settingData = GameSettingManager.GetSettingData<SettingItem_DlssLevel>(SettingType.DlssLevel);
			if (GetValueOrTemp() != 2 && GetValueOrTemp() != 1 && settingData != null && settingData.GetValueOrTemp() == 4)
			{
				settingData.SetValueByPage(3);
			}
			GameSettingManager.RefreshUI(SettingType.DlssLevel);
			GameSettingManager.RefreshUI(SettingType.RenderAccuracy);
		}
		else
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_option_dlss_01"));
		}
	}

	public override void LoadSaveData(string uid)
	{
		base.LoadSaveData(uid);
		ESuperResolution eSuperResolution = (ESuperResolution)value;
		if (Singleton<LaunchArgManager>.Instance.GetValue(ELaunchArg.DisableDLSS, 0) == 1 && eSuperResolution == ESuperResolution.Dlss)
		{
			value = 1;
			InternalSave();
		}
		switch ((ESuperResolution)value)
		{
		case ESuperResolution.Dlss:
			if (!SettingUtility.IsSupportDLSS())
			{
				SetValue(3);
			}
			break;
		case ESuperResolution.XeSS:
			if (!SettingUtility.IsSupportXeSS())
			{
				SetValue(3);
			}
			break;
		}
	}

	public override int GetDefaultValue()
	{
		Dictionary<string, (ESuperResolution, ESuperResolution)> dictionary = new Dictionary<string, (ESuperResolution, ESuperResolution)>
		{
			{
				"NVIDIA",
				(ESuperResolution.Dlss, ESuperResolution.Fsr)
			},
			{
				"AMD",
				(ESuperResolution.Fsr, ESuperResolution.XeSS)
			},
			{
				"Intel",
				(ESuperResolution.XeSS, ESuperResolution.Fsr)
			},
			{
				"Apple",
				(ESuperResolution.Off, ESuperResolution.Off)
			},
			{
				"CPU",
				(ESuperResolution.Fsr, ESuperResolution.Off)
			}
		};
		string gPUMainfacter = SettingUtility.GetGPUMainfacter();
		(ESuperResolution, ESuperResolution) tuple = (dictionary.TryGetValue(gPUMainfacter, out var tuple2) ? tuple2 : dictionary.get_Item("CPU"));
		bool flag = false;
		switch (gPUMainfacter)
		{
		case "NVIDIA":
			flag = SettingUtility.IsSupportDLSS();
			if (Singleton<LaunchArgManager>.Instance.GetValue(ELaunchArg.DisableDLSS, 0) == 1)
			{
				flag = false;
			}
			break;
		case "Intel":
			flag = SettingUtility.IsSupportXeSS();
			break;
		case "AMD":
			flag = true;
			break;
		case "Apple":
			flag = true;
			break;
		default:
			flag = SettingUtility.IsIntegratedGPU();
			break;
		}
		if (!flag)
		{
			return (int)tuple.Item2;
		}
		return (int)tuple.Item1;
	}

	public override List<SettingUIOption> GetOptions()
	{
		List<SettingUIOption> options = base.GetOptions();
		if (Singleton<LaunchArgManager>.Instance.GetValue(ELaunchArg.DisableDLSS, 0) == 1)
		{
			options.RemoveAt(1);
		}
		return options;
	}
}
