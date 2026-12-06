using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_voiceSet : MonoBehaviour
{
	public static readonly string UI_LOCALIZE_KEY = "UI_LocalizeVoice_";

	public UILabel uiLabel_title;

	public UILabel uiLabel_size;

	public GameObject uiObj_download;

	public GameObject uiObj_switch;

	public GameObject uiObj_using;

	private WwiseAudioMgr.AudioLanguageData _data;

	public string Key
	{
		get
		{
			if (_data == null)
			{
				return string.Empty;
			}
			return _data.Language;
		}
	}

	public void CB_Switch()
	{
		if (_data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Set_SwitchVoice>()?.Invoke(_data.Language);
		}
	}

	public void CB_Download()
	{
		if (_data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Set_DownloadVoice>()?.Invoke(_data.Language, ((float)_data.RemoteLength / 1048576f).ToString("f2"));
		}
	}

	public void RefreshData(WwiseAudioMgr.AudioLanguageData data)
	{
		_data = data;
		RefreshText();
	}

	public void RefreshState(bool inUsing)
	{
		if (inUsing)
		{
			GLMisc.SetActive(uiObj_download, in_enable: false);
			GLMisc.SetActive(uiObj_switch, in_enable: false);
			GLMisc.SetActive(uiObj_using, in_enable: true);
			GLMisc.SetActive(uiLabel_size.gameObject, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_using, in_enable: false);
		if (_data != null && _data.Valid)
		{
			GLMisc.SetActive(uiObj_download, in_enable: false);
			GLMisc.SetActive(uiObj_switch, in_enable: true);
			GLMisc.SetActive(uiLabel_size.gameObject, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_download, in_enable: true);
			GLMisc.SetActive(uiObj_switch, in_enable: false);
			GLMisc.SetActive(uiLabel_size.gameObject, in_enable: true);
		}
	}

	private void RefreshText()
	{
		if (_data != null)
		{
			uiLabel_title.text = Localization.Get(UI_LOCALIZE_KEY + _data.Language);
			uiLabel_size.text = "(" + ((float)_data.RemoteLength / 1048576f).ToString("f2") + "MB)";
		}
	}
}
