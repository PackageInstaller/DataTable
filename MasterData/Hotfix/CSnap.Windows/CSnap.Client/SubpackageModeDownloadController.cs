using System.Collections.Generic;
using CSnap.UIFramework;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class SubpackageModeDownloadController : AWindowController
{
	private MonoSubpackageModeDownloadController monoData;

	private int _modeId;

	private List<int> mapIds = new List<int>();

	private HashSet<string> mapTags = new HashSet<string>();

	private int extraMapId;

	private string extraMapTag;

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSubpackageModeDownloadController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.downloadAll.onClick.AddListener(OnClickDownloadAll);
		monoData.cancel.onClick.AddListener(OnClickCancel);
		Signals.Get<UpdateDownloadPackageSignal>().AddListener(UpdateDownloadPackage);
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(DownloadedEvent);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(UpdateDownloadPackage);
		Signals.Get<SubpackageTagCompletedSignal>().RemoveListener(DownloadedEvent);
	}

	private void OnClickDownloadAll()
	{
		mapTags = SubpackageDownloadUnitManager.Instance.GetNecessaryMapsTag(_modeId);
		if (extraMapId > 0)
		{
			string tagBySceneId = SubpackageDownloadUnitManager.Instance.GetTagBySceneId(extraMapId);
			if (!string.IsNullOrEmpty(tagBySceneId) && !mapTags.Contains(tagBySceneId))
			{
				extraMapTag = tagBySceneId;
				mapTags.Add(tagBySceneId);
			}
		}
		if (mapTags == null)
		{
			return;
		}
		foreach (string mapTag in mapTags)
		{
			SubpackageDownloadUnitManager.Instance.DownloadTag(mapTag);
		}
	}

	private void OnClickCancel()
	{
		CloseUI();
	}

	private void InitDatas(SubpackageModeDownloadParam data)
	{
		mapTags.Clear();
		mapIds.Clear();
		extraMapId = 0;
		extraMapTag = "";
		if (data == null || !AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			return;
		}
		_modeId = data.modeId;
		mapIds.AddRange(SubpackageDownloadUnitManager.Instance.GetNecessaryMaps(data.modeId));
		HashSet<int> hashSet = new HashSet<int>();
		if (data.extraMapId > 0)
		{
			TbGameModesConfig tbGameModesConfig = PbConfigManager.GetTables().TbGameModesConfig;
			foreach (int mapId in mapIds)
			{
				SceneGameModeConfig sceneGameModeConfig = tbGameModesConfig.Get(mapId);
				hashSet.Add(sceneGameModeConfig.IdScene);
			}
			SceneGameModeConfig sceneGameModeConfig2 = tbGameModesConfig.Get(data.extraMapId);
			if (!hashSet.Contains(sceneGameModeConfig2.IdScene))
			{
				extraMapId = data.extraMapId;
				mapIds.Add(data.extraMapId);
			}
		}
		if (monoData.title != null)
		{
			monoData.title.text = LocalizationManager.Instance.GetLanguage(2211uL);
		}
		monoData.title2.text = LocalizationManager.Instance.GetLanguage(104uL);
		monoData.scrollContent.UpdateScrollView(mapIds);
		monoData.scrollContent.UpdateData();
	}

	protected override void OnOpen()
	{
		SubpackageModeDownloadParam data = Data as SubpackageModeDownloadParam;
		InitDatas(data);
	}

	protected override void OnClose()
	{
	}

	private void UpdateDownloadPackage(string unitName)
	{
	}

	private void DownloadedEvent(string tagName)
	{
		bool flag = true;
		foreach (string mapTag in mapTags)
		{
			if (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(mapTag))
			{
				flag = false;
			}
		}
		if (monoData.title != null)
		{
			monoData.title.text = LocalizationManager.Instance.GetLanguage(2211uL);
		}
		if (flag)
		{
			CloseUI();
		}
	}
}
