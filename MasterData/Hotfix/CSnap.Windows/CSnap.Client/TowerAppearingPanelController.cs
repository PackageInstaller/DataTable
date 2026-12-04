using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;

namespace CSnap.Client;

public class TowerAppearingPanelController : APanelController
{
	private MonoTowerAppearingPanelController monoData;

	protected override void OnOpen()
	{
		base.OnOpen();
		InitPanel();
	}

	private void InitPanel()
	{
		SingleGameConfigData curSingleGameConfigData = GameConfigManager.GetCurSingleGameConfigData(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (curSingleGameConfigData != null)
		{
			monoData.txtMapName.SetText(GetAppearingPanelText(curSingleGameConfigData.AppearingPannelMapName));
			monoData.txtDes.SetText(GetAppearingPanelText(curSingleGameConfigData.AppearingPannelDesc));
			monoData.txtWeather.SetText(GetAppearingPanelText(curSingleGameConfigData.AppearingPannelWeather));
			monoData.txtWeatherDes.SetText(GetAppearingPanelText(curSingleGameConfigData.AppearingPannelWeatherDesc));
			monoData.txtEffect.SetText(GetAppearingPanelText(curSingleGameConfigData.AppearingPannelEff));
			monoData.txtEffectDes.SetText(GetAppearingPanelText(curSingleGameConfigData.AppearingPannelEffDesc));
		}
	}

	private string GetAppearingPanelText(int? _languageId)
	{
		if (!_languageId.HasValue)
		{
			return string.Empty;
		}
		if (LocalizationManager.Instance.TryGetLanguage((ulong)_languageId.Value, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTowerAppearingPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
