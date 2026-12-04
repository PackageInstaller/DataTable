using CSnap.Core;
using CSnap.UIFramework;
using Model;
using TMPro;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class BanPickMapDisplayPanelController : APanelController
{
	private MonoBanPickMapDisplayPanelController monoData;

	private ModelBanPick _modelBanPick;

	[SerializeField]
	private TMP_Text[] animatedTmpTexts;

	protected override void OnOpen()
	{
		AddUpdate(15);
		_modelBanPick = ModelFacade4Lobby.GetModel<ModelBanPick>();
		int gameModeSceneId = _modelBanPick.GetGameModeSceneId();
		if (gameModeSceneId != 0)
		{
			Tables tables = PbConfigManager.GetTables();
			SceneGameModeConfig sceneGameModeConfig = tables.TbGameModesConfig.Get(gameModeSceneId);
			ModeSceneConfig modeSceneConfig = tables.TbModeSceneConfig.Get(sceneGameModeConfig.IdGameMode);
			monoData.txtMapName.SetTBText(sceneGameModeConfig.SceneName);
			monoData.txtModeName.SetTBText(modeSceneConfig.GameModeName);
			Texture texture = AssetFacadeAdapter.LoadAsset<Texture>(sceneGameModeConfig.GetBaseSceneConfig().SceneMap);
			monoData.rawimgMapImage.texture = texture;
		}
		TMP_Text[] array = animatedTmpTexts;
		foreach (TMP_Text tMP_Text in array)
		{
			if (tMP_Text != null)
			{
				tMP_Text.ForceMeshUpdate();
			}
		}
	}

	protected override void OnClose()
	{
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		_modelBanPick.GetCurrentPhase(serverTimeStampMs, out var currentPhase, out var _);
		if (currentPhase > EBanPickPhase.MapDisplay)
		{
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BanPickMainWindowController");
			Close(animate: true);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBanPickMapDisplayPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
