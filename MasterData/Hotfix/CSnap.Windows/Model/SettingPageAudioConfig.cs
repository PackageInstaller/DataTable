using System.Collections.Generic;
using CSnap.Client;

namespace Model;

public class SettingPageAudioConfig : SettingPageBaseConfig
{
	public override List<SettingWindowSubPageData> Init()
	{
		return new List<SettingWindowSubPageData>
		{
			new SettingWindowSubPageData
			{
				subPageName = 30047uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30047uL
					},
					new AudioSliderSettingItemData
					{
						Type = SettingItemType.AudioSlider,
						SourcePlayerPrefsName = XGameSettingDefine.KXMasterVolumeVPrefs,
						AudioBindPlayerPrefsName = XGameSettingDefine.KXMasterIsMutePrefs,
						BooleanValue = !GameSettingManager.GetMasterAudioSoundMuteState(),
						OnValueChange = (int v) =>
						{
							GameSettingManager.MasterVolumeV = v;
						},
						OnToggleValueChange = (SettingItemData _, bool v) =>
						{
							GameSettingManager.SetMasterAudioSoundMuteState(!v);
						}
					},
					new AudioSliderSettingItemData
					{
						Type = SettingItemType.AudioSlider,
						SourcePlayerPrefsName = XGameSettingDefine.KXBGMVolumeVPrefs,
						AudioBindPlayerPrefsName = XGameSettingDefine.KXBGMIsMutePrefs,
						BooleanValue = !GameSettingManager.GetBGMSoundMuteState(),
						OnValueChange = (int v) =>
						{
							GameSettingManager.BgmVolumeV = v;
						},
						OnToggleValueChange = (SettingItemData _, bool v) =>
						{
							GameSettingManager.SetBGMSoundMuteState(!v);
						}
					},
					new AudioSliderSettingItemData
					{
						Type = SettingItemType.AudioSlider,
						SourcePlayerPrefsName = XGameSettingDefine.KXVfxVolumeVPrefs,
						AudioBindPlayerPrefsName = XGameSettingDefine.KXVfxIsMutePrefs,
						BooleanValue = !GameSettingManager.GetVfxSoundMuteState(),
						OnValueChange = (int v) =>
						{
							GameSettingManager.VfxVolumeV = v;
						},
						OnToggleValueChange = (SettingItemData _, bool v) =>
						{
							GameSettingManager.SetVFXSoundMuteState(!v);
						}
					},
					new AudioSliderSettingItemData
					{
						Type = SettingItemType.AudioSlider,
						SourcePlayerPrefsName = XGameSettingDefine.KXVoxVolumeVPrefs,
						AudioBindPlayerPrefsName = XGameSettingDefine.KXVoxIsMutePrefs,
						BooleanValue = !GameSettingManager.GetVoxSoundMuteState(),
						OnValueChange = (int v) =>
						{
							GameSettingManager.VoxVolumeV = v;
						},
						OnToggleValueChange = (SettingItemData _, bool v) =>
						{
							GameSettingManager.SetVoxSoundMuteState(!v);
						}
					},
					new AudioSliderSettingItemData
					{
						Type = SettingItemType.AudioSlider,
						SourcePlayerPrefsName = XGameSettingDefine.KXTrumpetVolumeVPrefs,
						AudioBindPlayerPrefsName = XGameSettingDefine.KXTrumpetIsMutePrefs,
						BooleanValue = !GameSettingManager.GetTrumpetSoundMuteState(),
						OnValueChange = (int v) =>
						{
							GameSettingManager.TrumpetVolumeV = v;
						},
						OnToggleValueChange = (SettingItemData _, bool v) =>
						{
							GameSettingManager.SetTrumpetSoundMuteState(!v);
						}
					},
					new AudioSliderSettingItemData
					{
						Type = SettingItemType.AudioSlider,
						SourcePlayerPrefsName = XGameSettingDefine.KXMicrophoneVolumeVPrefs,
						AudioBindPlayerPrefsName = XGameSettingDefine.KXMicrophoneIsMutePrefs,
						BooleanValue = !GameSettingManager.GetMicrophoneSoundMuteState(),
						OnValueChange = (int v) =>
						{
							GameSettingManager.MicrophoneVolumeV = v;
						},
						OnToggleValueChange = (SettingItemData _, bool v) =>
						{
							GameSettingManager.SetMicrophoneSoundMuteState(!v);
						}
					}
				}
			}
		};
	}
}
