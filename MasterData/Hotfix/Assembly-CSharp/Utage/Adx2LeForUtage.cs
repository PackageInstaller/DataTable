using System;
using UnityEngine;

namespace Utage;

public class Adx2LeForUtage : MonoBehaviour
{
	[SerializeField]
	private bool enableFadeOnData = true;

	[SerializeField]
	private bool ignoreConfigMasterVolume = true;

	[SerializeField]
	private bool ignoreDuckVolume = true;

	[SerializeField]
	private bool debugLog;

	[SerializeField]
	private string defaultQueSheet = "";

	[SerializeField]
	private string defaultDir = "";

	public bool EnableFadeOnData => enableFadeOnData;

	public bool IgnoreConfigMasterVolume => ignoreConfigMasterVolume;

	public bool IgnoreDuckVolume => ignoreDuckVolume;

	public bool DebugLog => debugLog;

	public string DefaultQueSheet => defaultQueSheet;

	public string DefaultDir => defaultDir;

	public void OnCreateSoundSystem(SoundManager soundManager)
	{
		soundManager.System = new Adx2LeSoundManagerSystem(this);
	}

	private void Awake()
	{
		CustomLoadManager customLoadManager = AssetFileManager.GetCustomLoadManager();
		customLoadManager.OnFindAsset = (CustomLoadManager.FindAsset)Delegate.Combine(customLoadManager.OnFindAsset, new CustomLoadManager.FindAsset(FindAsset));
	}

	private void FindAsset(AssetFileManager mangager, AssetFileInfo fileInfo, IAssetFileSettingData settingData, ref AssetFileBase asset)
	{
		if (fileInfo.Setting.FileType == AssetFileType.Sound)
		{
			asset = new Adx2AssetFile(mangager, fileInfo, settingData, this);
		}
	}
}
